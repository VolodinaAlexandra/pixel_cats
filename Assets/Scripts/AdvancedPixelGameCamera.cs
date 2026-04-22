using UnityEngine;
using UnityEngine.InputSystem;

public class AdvancedPixelGameCamera : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float defaultZoom = 5f; // Дефолтный размер камеры
    
    [Header("Movement Settings")]
    public float dragSpeed = 0.5f;
    public Vector4 bounds = new Vector4(-20, -15, 20, 15);

    private Camera cam;
    private Vector3 dragStartPosition;
    private Vector3 cameraStartPosition;
    private bool isDragging = false;

    void Start()
    {
        cam = GetComponent<Camera>();
        // Сохраняем оригинальный размер камеры как дефолтный
        if (defaultZoom <= 0) defaultZoom = cam.orthographicSize;
    }

    void Update()
    {
        HandleZoomInput();
        HandleDragInput();
        ApplyCameraBounds();
    }

    void HandleZoomInput()
    {
        // ПРИБЛИЖЕНИЕ на + (уменьшаем orthographicSize)
        if (Keyboard.current.equalsKey.wasPressedThisFrame || Keyboard.current.numpadPlusKey.wasPressedThisFrame)
        {
            if (cam.orthographicSize > 1f) // Минимальный zoom
            {
                cam.orthographicSize -= 1f;
                Debug.Log($"Zoom In: {cam.orthographicSize}");
            }
        }

        // ОТДАЛЕНИЕ на - (увеличиваем orthographicSize)
        if (Keyboard.current.minusKey.wasPressedThisFrame || Keyboard.current.numpadMinusKey.wasPressedThisFrame)
        {
            if (cam.orthographicSize < defaultZoom && cam.orthographicSize < 20f) // Максимальный zoom
            {
                cam.orthographicSize += 1f;
                Debug.Log($"Zoom Out: {cam.orthographicSize}");
            }
            else if (cam.orthographicSize >= defaultZoom)
            {
                Debug.Log("Cannot zoom out further - already at or beyond default zoom");
            }
        }
        
        // Сброс зума на дефолтный по клавише 0
        if (Keyboard.current.digit0Key.wasPressedThisFrame)
        {
            cam.orthographicSize = defaultZoom;
            Debug.Log("Zoom Reset to default");
        }
    }

    void HandleDragInput()
    {
        if (Mathf.Approximately(cam.orthographicSize, defaultZoom))
        {
            if (isDragging)
            {
                EndDrag();
            }
            return;
        }
        // Начало перетаскивания
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                StartDrag();
            }

        // Процесс перетаскивания
        if (Mouse.current.leftButton.isPressed && isDragging)
        {
            ContinueDrag();
        }

        // Конец перетаскивания
        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            EndDrag();
        }
    }

    void StartDrag()
    {
        isDragging = true;
        dragStartPosition = GetWorldMousePosition();
        cameraStartPosition = transform.position;
    }

    void ContinueDrag()
    {
        Vector3 currentMousePos = GetWorldMousePosition();
        Vector3 difference = dragStartPosition - currentMousePos;
        
        float zoomFactor = Mathf.Clamp(cam.orthographicSize / defaultZoom, 0.1f, 2f);
        float currentDragSpeed = dragSpeed * zoomFactor;
    
        transform.position = cameraStartPosition + difference * currentDragSpeed;
    }

    void EndDrag()
    {
        isDragging = false;
    }

    Vector3 GetWorldMousePosition()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, -transform.position.z));
        return worldPos;
    }

    void ApplyCameraBounds()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, bounds.x, bounds.z);
        pos.y = Mathf.Clamp(pos.y, bounds.y, bounds.w);
        transform.position = pos;
    }
}