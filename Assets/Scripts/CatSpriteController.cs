using UnityEngine;
using UnityEngine.InputSystem;

public class CatSpriteController : MonoBehaviour
{
    [Header("Компоненты")]
    [SerializeField] private PetNeeds petNeeds;
    [SerializeField] private Animator animator;

    [Header("Настройки слоев анимации")]
    [SerializeField] private string cleanLayerName = "CleanLayer";
    [SerializeField] private string dirtyLayerName = "DirtyLayer";

    private int cleanLayerIndex;
    private int dirtyLayerIndex;
    private Keyboard keyboard;

    private bool wasMoving = false;

    private void Awake()
    {
        if (petNeeds == null) petNeeds = GetComponent<PetNeeds>();
        if (animator == null) animator = GetComponent<Animator>();

        cleanLayerIndex = animator.GetLayerIndex(cleanLayerName);
        dirtyLayerIndex = animator.GetLayerIndex(dirtyLayerName);
        keyboard = Keyboard.current;
    }

    private void Start()
    {
        if (petNeeds != null)
        {
            petNeeds.OnHygieneStateChanged += OnHygieneStateChanged;
            petNeeds.OnSleepyStateChanged += OnSleepyStateChanged;
            petNeeds.OnSadStateChanged += OnSadStateChanged;

            UpdateDirtyLayer(petNeeds.IsDirty());
            UpdateSleepyState(petNeeds.IsSleepy());
            UpdateSadState(petNeeds.IsSad());
        }
    }

    private void OnHygieneStateChanged(bool isClean)
    {
        UpdateDirtyLayer(!isClean);
    }

    private void OnSleepyStateChanged(bool isSleepy)
    {
        UpdateSleepyState(isSleepy);
    }

    private void OnSadStateChanged(bool isSad)
    {
        UpdateSadState(isSad);
    }

    private void UpdateDirtyLayer(bool isDirty)
    {
        if (cleanLayerIndex == -1 || dirtyLayerIndex == -1) return;

        if (isDirty)
        {
            animator.SetLayerWeight(cleanLayerIndex, 0f);
            animator.SetLayerWeight(dirtyLayerIndex, 1f);
        }
        else
        {
            animator.SetLayerWeight(cleanLayerIndex, 1f);
            animator.SetLayerWeight(dirtyLayerIndex, 0f);
        }
    }

    private void UpdateSleepyState(bool isSleepy)
    {
        animator.SetBool("IsSleepy", isSleepy);
        Debug.Log($"Установлен параметр IsSleepy: {isSleepy}");
    }

    private void UpdateSadState(bool isSad)
    {
        animator.SetBool("IsSad", isSad);
        Debug.Log($"Установлен параметр IsSad: {isSad}");
    }

    private void Update()
    {
        if (keyboard == null) return;

        bool isMoving = animator.GetBool("IsMoving");
        
        if (isMoving != wasMoving)
        {
            if (isMoving)
            {
                animator.SetBool("IsSleepy", false);
                animator.SetBool("IsSad", false);
                Debug.Log("Начали движение - сбрасываем Sleepy и Sad");
            }
            else
            {
                if (petNeeds != null)
                {
                    animator.SetBool("IsSleepy", petNeeds.IsSleepy());
                    animator.SetBool("IsSad", petNeeds.IsSad());
                    Debug.Log($"Остановились - Sleepy: {petNeeds.IsSleepy()}, Sad: {petNeeds.IsSad()}");
                }
            }
            wasMoving = isMoving;
        }

        if (keyboard.qKey.wasPressedThisFrame)
        {
            Debug.Log($"=== ДЕБАГ ИНФОРМАЦИЯ ===");
            Debug.Log($"PetNeeds состояния: Sleepy={petNeeds.IsSleepy()}, Sad={petNeeds.IsSad()}");
            Debug.Log($"Animator параметры: IsSleepy={animator.GetBool("IsSleepy")}, IsSad={animator.GetBool("IsSad")}");
            Debug.Log($"Движение: текущее={isMoving}, предыдущее={wasMoving}");
            Debug.Log($"Потребности: Голод={petNeeds.hunger.currentValue}, Счастье={petNeeds.happiness.currentValue}");
            Debug.Log($"Веса слоев: Clean={animator.GetLayerWeight(cleanLayerIndex)}, Dirty={animator.GetLayerWeight(dirtyLayerIndex)}");
        }
    }

    private void OnDestroy()
    {
        if (petNeeds != null)
        {
            petNeeds.OnHygieneStateChanged -= OnHygieneStateChanged;
            petNeeds.OnSleepyStateChanged -= OnSleepyStateChanged;
            petNeeds.OnSadStateChanged -= OnSadStateChanged;
        }
    }
}