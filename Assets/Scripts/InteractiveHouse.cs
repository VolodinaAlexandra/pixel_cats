using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class InteractiveHouse : MonoBehaviour
{
    [Header("House Sprites")]
    [SerializeField] private Sprite houseFull;       // Дом целиком
    [SerializeField] private Sprite houseOpenWalls;  // Дом с открытыми стенами
    
    [Header("House Colliders")]
    [SerializeField] private GameObject collidersFull;
    [SerializeField] private GameObject collidersOpenWalls;
    
    [Header("Мебель (для открытого вида)")]
    [SerializeField] private GameObject interiorFurniture; // Вся мебель для открытого вида
    
    [Header("UI Elements")]
    [SerializeField] private Button buttonEnter;
    [SerializeField] private Vector2 screenOffset = new Vector2(0, 150f); // Смещение кнопки
    
    [Header("Настройки")]
    [SerializeField] private SpriteRenderer houseSpriteRenderer;
    [SerializeField] private float interactionDistance = 10f; // Расстояние для взаимодействия
    [SerializeField] private float autoCloseDistance = 15f;   // Расстояние для автоматического закрытия
    
    [Header("Input System")]
    [SerializeField] private InputActionReference interactAction;
    
    [Header("Debug")]
    [SerializeField] private bool showDebugInfo = true;
    
    public enum HouseState { Full, OpenWalls }
    public HouseState CurrentState { get; private set; } = HouseState.Full;
    
    private Transform player;
    private bool isPlayerNear = false;
    private RectTransform buttonRect;
    private Camera mainCamera;
    private Canvas parentCanvas;
    private RectTransform canvasRect;
    private Collider2D houseCollider;

    private void Awake()
    {
        mainCamera = Camera.main;
        houseCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        // Находим Canvas
        if (buttonEnter != null)
        {
            parentCanvas = buttonEnter.GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                canvasRect = parentCanvas.GetComponent<RectTransform>();
            }
        }
        
        // Находим игрока
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        // Настраиваем кнопку
        if (buttonEnter != null)
        {
            buttonEnter.onClick.AddListener(ToggleHouseView);
            buttonRect = buttonEnter.GetComponent<RectTransform>();
            
            // СРАЗУ СКРЫВАЕМ КНОПКУ
            buttonEnter.gameObject.SetActive(false);
        }

        // Настраиваем Input System
        if (interactAction != null)
        {
            interactAction.action.performed += OnInteractPerformed;
            interactAction.action.Enable();
        }

        // Инициализируем состояние дома
        UpdateHouseAppearance();
        
        if (interiorFurniture != null) 
            interiorFurniture.SetActive(false);
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (context.performed && isPlayerNear)
        {
            ToggleHouseView();
        }
    }

    private void Update()
    {
        if (player == null) return;
        
        CheckPlayerDistance();
        CheckAutoClose();
        
        // Обновляем позицию кнопки, только если она активна
        if (buttonEnter != null && buttonEnter.gameObject.activeSelf)
        {
            UpdateButtonPosition();
        }
        
        // Обработка клика мышкой по дому
        HandleMouseClick();
    }
    
    private void HandleMouseClick()
    {
        // Проверяем клик левой кнопкой мыши
        if (Input.GetMouseButtonDown(0) && houseCollider != null && mainCamera != null)
        {
            Vector2 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            
            // Проверяем попал ли клик по дому
            if (houseCollider.OverlapPoint(mousePos))
            {
                // Если игрок рядом и дом закрыт, показываем кнопку
                if (isPlayerNear && CurrentState == HouseState.Full)
                {
                    ShowEnterButton();
                }
                // Если кликнули по открытому дому и игрок рядом
                else if (isPlayerNear && CurrentState == HouseState.OpenWalls)
                {
                    ToggleHouseView();
                }
            }
        }
    }
    
    private void ShowEnterButton()
    {
        if (buttonEnter == null) return;
        
        // Показываем кнопку только если дом закрыт и игрок рядом
        if (CurrentState == HouseState.Full && isPlayerNear)
        {
            buttonEnter.gameObject.SetActive(true);
            UpdateButtonPosition();
        }
    }
    
    private void HideEnterButton()
    {
        if (buttonEnter != null)
        {
            buttonEnter.gameObject.SetActive(false);
        }
    }

    private void UpdateButtonPosition()
    {
        if (mainCamera == null || buttonRect == null || canvasRect == null)
            return;
        
        // Получаем позицию дома на экране
        Vector3 worldPosition = transform.position;
        Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPosition);
        
        // Проверяем, виден ли дом на экране
        if (screenPos.z > 0)
        {
            Vector2 canvasPos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, 
                screenPos, 
                parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : mainCamera, 
                out canvasPos
            );
            
            // Применяем смещение
            Vector2 buttonPosition = canvasPos + screenOffset;
            
            // Устанавливаем позицию кнопки
            buttonRect.anchoredPosition = buttonPosition;
        }
    }

    private void CheckPlayerDistance()
    {
        if (player == null) return;
        
        float distance = Vector2.Distance(transform.position, player.position);
        bool wasPlayerNear = isPlayerNear;
        isPlayerNear = distance <= interactionDistance;
        
        if (isPlayerNear != wasPlayerNear)
        {
            UpdateButtonVisibility();
            
            if (showDebugInfo)
                Debug.Log($"Игрок {(isPlayerNear ? "подошел" : "отошел")}. Расстояние: {distance:F1}");
        }
    }
    
    private void CheckAutoClose()
    {
        if (player == null) return;
        
        float distance = Vector2.Distance(transform.position, player.position);
        
        // Если дом открыт и игрок отошел дальше autoCloseDistance - закрываем дом
        if (CurrentState == HouseState.OpenWalls && distance > autoCloseDistance)
        {
            if (showDebugInfo)
                Debug.Log($"Автоматическое закрытие дома. Расстояние: {distance:F1}");
            
            CurrentState = HouseState.Full;
            UpdateHouseAppearance();
        }
    }

    private void UpdateButtonVisibility()
    {
        if (buttonEnter == null) return;
        
        // Показываем кнопку только если:
        // 1. Игрок рядом
        // 2. Дом в состоянии "полный"
        // 3. Игрок не слишком далеко для автоматического закрытия
        bool shouldShow = isPlayerNear && CurrentState == HouseState.Full;
        
        buttonEnter.gameObject.SetActive(shouldShow);
        
        if (shouldShow)
        {
            UpdateButtonPosition();
        }
    }

    private void UpdateHouseAppearance()
    {
        // Обновляем спрайт
        if (houseSpriteRenderer != null)
        {
            houseSpriteRenderer.sprite = CurrentState == HouseState.Full ? houseFull : houseOpenWalls;
        }

        // Обновляем коллайдеры
        UpdateHouseColliders();

        // Обновляем мебель
        UpdateFurniture();
        
        // Обновляем видимость кнопки
        UpdateButtonVisibility();
    }
    
    private void UpdateFurniture()
    {
        if (interiorFurniture != null)
        {
            bool shouldShow = CurrentState == HouseState.OpenWalls;
            interiorFurniture.SetActive(shouldShow);
        }
    }
    
    private void UpdateHouseColliders()
    {
        if (collidersFull != null) 
        {
            collidersFull.SetActive(CurrentState == HouseState.Full);
        }
        
        if (collidersOpenWalls != null) 
        {
            collidersOpenWalls.SetActive(CurrentState == HouseState.OpenWalls);
        }
    }

    private void ToggleHouseView()
    {
        if (!isPlayerNear) 
        {
            if (showDebugInfo)
                Debug.LogWarning("Не могу войти - игрок слишком далеко!");
            return;
        }
        
        // Переключаем состояние
        CurrentState = CurrentState == HouseState.Full ? HouseState.OpenWalls : HouseState.Full;
        
        if (showDebugInfo)
            Debug.Log($"Дом переключен: {CurrentState}");
        
        UpdateHouseAppearance();
    }

    // Метод для выхода из дома
    public void ExitHouse()
    {
        if (CurrentState == HouseState.OpenWalls)
        {
            CurrentState = HouseState.Full;
            UpdateHouseAppearance();
        }
    }

    private void OnDestroy()
    {
        if (buttonEnter != null)
            buttonEnter.onClick.RemoveListener(ToggleHouseView);
            
        // Отписываемся от Input System
        if (interactAction != null)
        {
            interactAction.action.performed -= OnInteractPerformed;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Зона взаимодействия (для показа кнопки)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
        
        // Зона автоматического закрытия
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, autoCloseDistance);
    }
}