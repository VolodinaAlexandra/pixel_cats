using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Input Actions Asset")]
    [SerializeField]
    private InputActionAsset inputActions;
    
    [Header("House Reference")]
    [SerializeField] private Transform houseTransform;
    [SerializeField] private InteractiveHouse houseScript;
        
    [Header("Camera Settings")]
    public float zoomSpeed = 2f;
    public float dragSpeed = 3f; // Скорость для колесика (старый драг)
    public float mouseRightMoveSpeed = 10f; // Скорость движения при зажатой правой кнопке
    public float minZoom = 1f;
    public float maxZoom = 20f;
    
    [Header("World Boundaries")]
    [SerializeField] private Transform backgroundTransform;
    [SerializeField] private float worldMinX = -50f;
    [SerializeField] private float worldMaxX = 50f;
    [SerializeField] private float worldMinY = -50f;
    [SerializeField] private float worldMaxY = 50f;
    
    [Header("UI Elements")]
    [SerializeField] private Button fullMapButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button houseButton;
    [SerializeField] private Slider zoomSlider;
    
    // Фиксированное разрешение игры
    private const float TARGET_WIDTH = 1920f;
    private const float TARGET_HEIGHT = 1080f;
    private float targetAspectRatio;
    
    // Input Actions
    private InputAction zoomAction;
    private InputAction dragAction; // Колесико мыши (старый драг)
    private InputAction mouseRightHoldAction; // Зажатие правой кнопки мыши
    private InputAction fullMapAction;
    private InputAction resetAction;
    private InputAction houseAction;
    
    // State
    private bool isDragging = false; // Для колесика мыши
    private bool isRightMouseHeld = false; // Для правой кнопки мыши
    private Vector2 dragStartPos;
    private Vector3 cameraStartPos;
    private float targetZoom;
    private bool ignoreSliderUpdate = false;
    private Camera cam;
    
    void Start()
    {
        cam = Camera.main;
        if (cam == null)
        {
            Debug.LogError("Main Camera не найден!");
            return;
        }
        
        targetAspectRatio = TARGET_WIDTH / TARGET_HEIGHT;
        
        // Автоматически определяем границы фона
        DetectBackgroundBounds();
        
        SetupInputActions();
        SetupUIElements();
        
        targetZoom = Mathf.Clamp(cam.orthographicSize, minZoom, maxZoom);
        
        // Применяем ограничения при старте
        ApplyCameraConstraints();
        
        Debug.Log("Камера готова! Управление:");
        Debug.Log("1. ПРАВАЯ КНОПКА МЫШИ (зажать) + ДВИЖЕНИЕ МЫШИ - двигать карту");
        Debug.Log("2. КОЛЕСИКО МЫШИ (зажать) + ДВИЖЕНИЕ - альтернативное перемещение");
        Debug.Log("3. Колесико - зум");
        Debug.Log("4. F - вся карта, H - дом, R - сброс");
    }
    
    void DetectBackgroundBounds()
    {
        if (backgroundTransform != null)
        {
            SpriteRenderer spriteRenderer = backgroundTransform.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                Bounds bounds = spriteRenderer.bounds;
                worldMinX = bounds.min.x;
                worldMaxX = bounds.max.x;
                worldMinY = bounds.min.y;
                worldMaxY = bounds.max.y;
                Debug.Log($"Границы фона: X({worldMinX:F1}, {worldMaxX:F1}), Y({worldMinY:F1}, {worldMaxY:F1})");
                return;
            }
        }
        
        // Используем значения по умолчанию, если фон не найден
        Debug.LogWarning("Не найден спрайт фона. Используются границы по умолчанию.");
    }
    
    void SetupInputActions()
    {
        if (inputActions == null)
        {
            Debug.LogError("Не назначен Input Actions Asset!");
            return;
        }
        
        // Включаем все Action Maps
        inputActions.Enable();
        
        // Получаем Actions
        zoomAction = inputActions.FindAction("Camera/Zoom");
        dragAction = inputActions.FindAction("Camera/Drag");
        mouseRightHoldAction = inputActions.FindAction("Camera/MouseDrag"); // Переименуем мысленно
        fullMapAction = inputActions.FindAction("Camera/FullMap");
        resetAction = inputActions.FindAction("Camera/Reset");
        houseAction = inputActions.FindAction("Camera/FocusHouse");
        
        // Проверяем что Actions найдены
        if (zoomAction == null) Debug.LogError("Action 'Zoom' не найден!");
        if (dragAction == null) Debug.LogWarning("Action 'Drag' не найден - колесико мыши недоступно");
        if (mouseRightHoldAction == null) Debug.LogWarning("Action 'MouseDrag' не найден - правая кнопка мыши недоступна");
        
        // Подписываемся на события драга колесиком
        if (dragAction != null)
        {
            dragAction.started += ctx => StartDrag();
            dragAction.canceled += ctx => StopDrag();
        }
        
        // Подписываемся на события правой кнопки мыши
        if (mouseRightHoldAction != null)
        {
            mouseRightHoldAction.started += ctx => StartRightMouseHold();
            mouseRightHoldAction.canceled += ctx => StopRightMouseHold();
        }
        
        if (fullMapAction != null)
            fullMapAction.performed += ctx => ShowFullMap();
            
        if (resetAction != null)
            resetAction.performed += ctx => ResetCamera();
            
        if (houseAction != null)
            houseAction.performed += ctx => FocusOnHouse();
    }
    
    void SetupUIElements()
    {
        if (fullMapButton != null)
            fullMapButton.onClick.AddListener(ShowFullMap);
            
        if (resetButton != null)
            resetButton.onClick.AddListener(ResetCamera);
            
        if (houseButton != null)
            houseButton.onClick.AddListener(FocusOnHouse);
        
        if (zoomSlider != null)
        {
            float maxAllowedZoom = CalculateMaxAllowedZoom();
            
            zoomSlider.minValue = minZoom;
            zoomSlider.maxValue = Mathf.Max(maxAllowedZoom, minZoom + 0.1f);
            zoomSlider.value = Mathf.Clamp(targetZoom, minZoom, zoomSlider.maxValue);
            
            zoomSlider.onValueChanged.AddListener(OnZoomSliderChanged);
        }
    }
    
    float CalculateMaxAllowedZoom()
    {
        float worldWidth = worldMaxX - worldMinX;
        float worldHeight = worldMaxY - worldMinY;
        
        float maxZoomByWidth = (worldWidth / 2f) / targetAspectRatio;
        float maxZoomByHeight = worldHeight / 2f;
        
        float calculatedMaxZoom = Mathf.Min(maxZoomByWidth, maxZoomByHeight);
        calculatedMaxZoom = Mathf.Max(calculatedMaxZoom, minZoom + 0.1f);
        
        return Mathf.Min(calculatedMaxZoom, maxZoom);
    }
    
    void Update()
    {
        if (cam == null) return;
        
        // Обработка зума колесиком мыши
        if (zoomAction != null)
        {
            Vector2 scroll = zoomAction.ReadValue<Vector2>();
            if (Mathf.Abs(scroll.y) > 0.01f)
            {
                targetZoom -= scroll.y * zoomSpeed;
                float maxAllowedZoom = CalculateMaxAllowedZoom();
                targetZoom = Mathf.Clamp(targetZoom, minZoom, maxAllowedZoom);
                
                if (zoomSlider != null)
                {
                    ignoreSliderUpdate = true;
                    zoomSlider.maxValue = Mathf.Max(maxAllowedZoom, minZoom + 0.1f);
                    zoomSlider.value = targetZoom;
                    ignoreSliderUpdate = false;
                }
            }
        }
        
        // Проверяем горячие клавиши
        if (fullMapAction != null && fullMapAction.triggered)
            ShowFullMap();
            
        if (resetAction != null && resetAction.triggered)
            ResetCamera();
            
        if (houseAction != null && houseAction.triggered)
            FocusOnHouse();
        
        // Применяем движение правой кнопкой мыши (непрерывное)
        if (isRightMouseHeld)
        {
            ApplyRightMouseMovement();
        }
        
        // Применяем драг колесиком (старый драг)
        ApplyDrag();
        
        // Применяем зум
        ApplyZoom();
        
        // Применяем ограничения
        ApplyCameraConstraints();
    }
    
    void StartDrag()
    {
        isDragging = true;
        if (Mouse.current != null)
        {
            dragStartPos = Mouse.current.position.ReadValue();
            cameraStartPos = transform.position;
        }
    }
    
    void StopDrag()
    {
        isDragging = false;
    }
    
    void StartRightMouseHold()
    {
        isRightMouseHeld = true;
        Cursor.visible = false; // Скрываем курсор при зажатии
    }
    
    void StopRightMouseHold()
    {
        isRightMouseHeld = false;
        Cursor.visible = true; // Восстанавливаем курсор
    }
    
    void ApplyRightMouseMovement()
    {
        if (Mouse.current == null || cam == null) return;
        
        // Получаем текущую позицию мыши
        Vector2 currentMousePos = Mouse.current.position.ReadValue();
        
        // Получаем размеры экрана
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        
        // Рассчитываем направление движения в зависимости от позиции мыши
        Vector2 movementDirection = Vector2.zero;
        
        // Движение вверх (мышь в верхней части экрана)
        if (currentMousePos.y > screenHeight * 0.95f)
        {
            movementDirection.y = 1f;
        }
        // Движение вниз (мышь в нижней части экрана)
        else if (currentMousePos.y < screenHeight * 0.05f)
        {
            movementDirection.y = -1f;
        }
        
        // Движение вправо (мышь в правой части экрана)
        if (currentMousePos.x > screenWidth * 0.95f)
        {
            movementDirection.x = 1f;
        }
        // Движение влево (мышь в левой части экрана)
        else if (currentMousePos.x < screenWidth * 0.05f)
        {
            movementDirection.x = -1f;
        }
        
        // Если есть направление движения
        if (movementDirection != Vector2.zero)
        {
            // Нормализуем скорость в зависимости от зума
            float speedMultiplier = mouseRightMoveSpeed * (cam.orthographicSize / 10f) * Time.deltaTime;
            
            // Применяем движение
            Vector3 movement = new Vector3(movementDirection.x, movementDirection.y, 0) * speedMultiplier;
            transform.position += movement;
        }
    }
    
    void ApplyDrag()
    {
        // Обрабатываем драг колесиком (старый драг)
        if (isDragging && Mouse.current != null && cam != null)
        {
            Vector2 currentMousePos = Mouse.current.position.ReadValue();
            Vector2 mouseDelta = currentMousePos - dragStartPos;
            
            // Инвертируем движение (тянем карту)
            Vector3 movement = new Vector3(-mouseDelta.x, -mouseDelta.y, 0);
            
            // Нормализуем скорость в зависимости от зума
            float dragMultiplier = dragSpeed * (cam.orthographicSize / 10f) * 0.01f;
            
            // Применяем движение
            Vector3 newPosition = cameraStartPos + movement * dragMultiplier;
            transform.position = newPosition;
        }
    }
    
    void OnZoomSliderChanged(float value)
    {
        if (!ignoreSliderUpdate)
        {
            float maxAllowedZoom = CalculateMaxAllowedZoom();
            targetZoom = Mathf.Clamp(value, minZoom, maxAllowedZoom);
            
            if (zoomSlider != null && value > maxAllowedZoom)
            {
                ignoreSliderUpdate = true;
                zoomSlider.maxValue = Mathf.Max(maxAllowedZoom, minZoom + 0.1f);
                zoomSlider.value = targetZoom;
                ignoreSliderUpdate = false;
            }
        }
    }
    
    void ApplyZoom()
    {
        if (cam == null) return;
        
        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            Time.deltaTime * 10f
        );
    }
    
    void ApplyCameraConstraints()
    {
        if (cam == null) return;
        
        float cameraHeight = cam.orthographicSize;
        float cameraWidth = cameraHeight * targetAspectRatio;
        
        float minX = worldMinX + cameraWidth;
        float maxX = worldMaxX - cameraWidth;
        float minY = worldMinY + cameraHeight;
        float maxY = worldMaxY - cameraHeight;
        
        // Проверяем, влезает ли камера в мир
        if (minX > maxX)
        {
            float centerX = (worldMinX + worldMaxX) / 2f;
            transform.position = new Vector3(centerX, transform.position.y, transform.position.z);
        }
        else
        {
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, minX, maxX);
            transform.position = position;
        }
        
        if (minY > maxY)
        {
            float centerY = (worldMinY + worldMaxY) / 2f;
            transform.position = new Vector3(transform.position.x, centerY, transform.position.z);
        }
        else
        {
            Vector3 position = transform.position;
            position.y = Mathf.Clamp(position.y, minY, maxY);
            transform.position = position;
        }
    }
    
    void ShowFullMap()
    {
        if (cam == null) return;
        
        float maxAllowedZoom = CalculateMaxAllowedZoom();
        targetZoom = maxAllowedZoom;
        
        float centerX = (worldMinX + worldMaxX) / 2f;
        float centerY = (worldMinY + worldMaxY) / 2f;
        
        transform.position = new Vector3(centerX, centerY, transform.position.z);
        
        if (zoomSlider != null)
        {
            ignoreSliderUpdate = true;
            zoomSlider.maxValue = Mathf.Max(maxAllowedZoom, minZoom + 0.1f);
            zoomSlider.value = targetZoom;
            ignoreSliderUpdate = false;
        }
            
        Debug.Log($"Показана вся карта. Зум: {targetZoom:F1}");
    }
    
    void FocusOnHouse()
    {
        if (cam == null) return;
        
        float maxAllowedZoom = CalculateMaxAllowedZoom();
        
        if (houseTransform != null)
        {
            Vector3 housePosition = houseTransform.position;
            
            if (houseScript != null)
            {
                switch (houseScript.CurrentState)
                {
                    case InteractiveHouse.HouseState.Full:
                        targetZoom = Mathf.Min(5f, maxAllowedZoom);
                        break;
                    case InteractiveHouse.HouseState.OpenWalls:
                        targetZoom = Mathf.Min(3f, maxAllowedZoom);
                        break;
                }
            }
            else
            {
                targetZoom = Mathf.Min(3f, maxAllowedZoom);
            }
            
            float cameraHeight = targetZoom;
            float cameraWidth = cameraHeight * targetAspectRatio;
            
            float minX = worldMinX + cameraWidth;
            float maxX = worldMaxX - cameraWidth;
            float minY = worldMinY + cameraHeight;
            float maxY = worldMaxY - cameraHeight;
            
            housePosition.x = Mathf.Clamp(housePosition.x, minX, maxX);
            housePosition.y = Mathf.Clamp(housePosition.y, minY, maxY);
            
            transform.position = housePosition;
        }
        else
        {
            targetZoom = Mathf.Min(3f, maxAllowedZoom);
            Vector3 housePosition = new Vector3(10, 10, transform.position.z);
            
            float cameraHeight = targetZoom;
            float cameraWidth = cameraHeight * targetAspectRatio;
            
            float minX = worldMinX + cameraWidth;
            float maxX = worldMaxX - cameraWidth;
            float minY = worldMinY + cameraHeight;
            float maxY = worldMaxY - cameraHeight;
            
            housePosition.x = Mathf.Clamp(housePosition.x, minX, maxX);
            housePosition.y = Mathf.Clamp(housePosition.y, minY, maxY);
            
            transform.position = housePosition;
        }
        
        if (zoomSlider != null)
        {
            ignoreSliderUpdate = true;
            zoomSlider.maxValue = Mathf.Max(maxAllowedZoom, minZoom + 0.1f);
            zoomSlider.value = targetZoom;
            ignoreSliderUpdate = false;
        }
            
        Debug.Log("Фокус на доме");
    }
    
    void ResetCamera()
    {
        if (cam == null) return;
        
        float maxAllowedZoom = CalculateMaxAllowedZoom();
        targetZoom = Mathf.Min(5f, maxAllowedZoom);
        
        float centerX = (worldMinX + worldMaxX) / 2f;
        float centerY = (worldMinY + worldMaxY) / 2f;
        
        transform.position = new Vector3(centerX, centerY, transform.position.z);
        
        if (zoomSlider != null)
        {
            ignoreSliderUpdate = true;
            zoomSlider.maxValue = Mathf.Max(maxAllowedZoom, minZoom + 0.1f);
            zoomSlider.value = targetZoom;
            ignoreSliderUpdate = false;
        }
            
        Debug.Log("Камера сброшена");
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 center = new Vector3(
            (worldMinX + worldMaxX) / 2f,
            (worldMinY + worldMaxY) / 2f,
            0
        );
        Vector3 size = new Vector3(
            worldMaxX - worldMinX,
            worldMaxY - worldMinY,
            0.1f
        );
        Gizmos.DrawWireCube(center, size);
        
        if (Application.isPlaying && cam != null)
        {
            Gizmos.color = Color.yellow;
            float cameraHeight = cam.orthographicSize;
            float cameraWidth = cameraHeight * targetAspectRatio;
            Vector3 cameraBounds = new Vector3(cameraWidth * 2, cameraHeight * 2, 0.1f);
            Gizmos.DrawWireCube(transform.position, cameraBounds);
        }
    }
    
    void OnDestroy()
    {
        if (dragAction != null)
        {
            dragAction.started -= ctx => StartDrag();
            dragAction.canceled -= ctx => StopDrag();
        }
        
        if (mouseRightHoldAction != null)
        {
            mouseRightHoldAction.started -= ctx => StartRightMouseHold();
            mouseRightHoldAction.canceled -= ctx => StopRightMouseHold();
        }
        
        if (fullMapButton != null)
            fullMapButton.onClick.RemoveListener(ShowFullMap);
            
        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetCamera);
            
        if (houseButton != null)
            houseButton.onClick.RemoveListener(FocusOnHouse);
            
        if (zoomSlider != null)
            zoomSlider.onValueChanged.RemoveListener(OnZoomSliderChanged);
    }
}