using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    
    // Компоненты
    private Vector2 movementInput;
    private Rigidbody2D rb;
    private Animator animator;
    private InputAction moveAction;
    
    // Параметры аниматора
    private readonly int isMovingHash = Animator.StringToHash("IsMoving");
    private readonly int directionHash = Animator.StringToHash("Direction");

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Настройка Input System
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
            
        moveAction.Enable();
    }

    private void Update()
    {
        // Читаем ввод от игрока
        movementInput = moveAction.ReadValue<Vector2>();
        UpdateAnimation();
    }

    private void UpdateAnimation()
    {
        if (animator == null) return;
        
        bool isMoving = movementInput.magnitude > 0.1f;
        animator.SetBool(isMovingHash, isMoving);
        
        if (isMoving)
        {
            UpdateDirection(movementInput);
        }
    }

    private void UpdateDirection(Vector2 direction)
    {
        // Определяем направление с приоритетом вертикального движения
        int animDirection = 0;
        
        // Приоритет вертикальному движению
        if (Mathf.Abs(direction.y) > Mathf.Abs(direction.x))
        {
            if (direction.y > 0.1f) // Вверх
            {
                animDirection = 1;
            }
            else if (direction.y < -0.1f) // Вниз
            {
                animDirection = 3;
            }
        }
        else // Горизонтальное движение
        {
            animDirection = 2;
            if (spriteRenderer != null)
            {
                spriteRenderer.flipX = direction.x < 0;
            }
        }
        
        animator.SetInteger(directionHash, animDirection);
    }

    private void FixedUpdate()
    {
        // Применяем движение
        rb.linearVelocity = movementInput * moveSpeed;
    }

    /// <summary>
    /// Останавливает движение
    /// </summary>
    public void StopMovement()
    {
        movementInput = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        
        if (animator != null)
        {
            animator.SetBool(isMovingHash, false);
        }
    }

    /// <summary>
    /// Получает текущую скорость движения
    /// </summary>
    public Vector2 GetVelocity()
    {
        return rb.linearVelocity;
    }

    private void OnDestroy()
    {
        moveAction?.Disable();
    }

    // ========== ДЕБАГ ==========
    
    #if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        // Визуализация скорости
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, rb.linearVelocity * 0.3f);
    }
    #endif
}