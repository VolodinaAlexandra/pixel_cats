using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PetNeeds : MonoBehaviour
{
    [System.Serializable]
    public class Need
    {
        public string name;
        [Range(0, 100)] public float currentValue = 100f;
        public float decreaseRate = 10f;
    }
    
    [Header("Потребности")]
    public Need hunger = new Need { name = "Голод", decreaseRate = 1.5f };
    public Need energy = new Need { name = "Энергия", decreaseRate = 1f };
    public Need happiness = new Need { name = "Счастье", decreaseRate = 0.8f };
    public Need hygiene = new Need { name = "Чистота", decreaseRate = 0.5f };
    
    [Header("Настройки потребностей")]
    [SerializeField] private float dirtyThreshold = 30f;
    [SerializeField] private float sleepyThreshold = 30f;
    [SerializeField] private float sadThreshold = 30f;
    [SerializeField] private float hungryThreshold = 30f;
    
    [Header("События")]
    public System.Action<string, float> OnNeedChanged;
    public System.Action<bool> OnHygieneStateChanged;
    public System.Action<bool> OnSleepyStateChanged;
    public System.Action<bool> OnSadStateChanged;

    private bool isDirty = false;
    private bool isSleepy = false;
    private bool isSad = false;
    private Keyboard keyboard;

    void Start()
    {
        keyboard = Keyboard.current;
        
        StartCoroutine(DecreaseNeedsOverTime());
        CheckAllStates();
    }
    

    IEnumerator DecreaseNeedsOverTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            
            bool wasDirty = isDirty;
            bool wasSleepy = isSleepy;
            bool wasSad = isSad;
            hunger.currentValue = Mathf.Clamp(hunger.currentValue - hunger.decreaseRate, 0, 100);
            energy.currentValue = Mathf.Clamp(energy.currentValue - energy.decreaseRate, 0, 100);
            happiness.currentValue = Mathf.Clamp(happiness.currentValue - happiness.decreaseRate, 0, 100);
            hygiene.currentValue = Mathf.Clamp(hygiene.currentValue - hygiene.decreaseRate, 0, 100);
            
            CheckAllStates();

            if (wasDirty != isDirty)
            {
                OnHygieneStateChanged?.Invoke(!isDirty);
            }
            if (wasSleepy != isSleepy)
            {
                OnSleepyStateChanged?.Invoke(isSleepy);
            }
            if (wasSad != isSad)
            {
                OnSadStateChanged?.Invoke(isSad);
            }
            
            OnNeedChanged?.Invoke("hunger", hunger.currentValue);
            OnNeedChanged?.Invoke("energy", energy.currentValue);
            OnNeedChanged?.Invoke("happiness", happiness.currentValue);
            OnNeedChanged?.Invoke("hygiene", hygiene.currentValue);
        }
    }

    private void CheckAllStates()
    {
        CheckHygieneState();
        CheckSleepyState();
        CheckSadState();
    }
    private void CheckHygieneState()
    {
        bool newDirtyState = hygiene.currentValue <= dirtyThreshold;

        if (newDirtyState != isDirty)
        {
            isDirty = newDirtyState;
        }
    }
    private void CheckSleepyState()
    {
        bool newSleepyState = energy.currentValue <= sleepyThreshold;
        if (newSleepyState != isSleepy)
        {
            isSleepy = newSleepyState;
        }
    }
    private void CheckSadState()
    {
        bool newSadState = (happiness.currentValue <= sadThreshold) || (hunger.currentValue <= hungryThreshold);
        if (newSadState != isSad)
        {
            isSad = newSadState;
        }
    }

    public void Feed(float amount) 
    { 
        ChangeNeed("hunger", amount);
        CheckSadState();
        if (hunger.currentValue > hungryThreshold && isSad)
        {
            OnSadStateChanged?.Invoke(false);
        }
    }
    public void Play(float amount) 
    { 
        ChangeNeed("happiness", amount);
        CheckSadState();
        if (happiness.currentValue > sadThreshold && isSad)
        {
            OnSadStateChanged?.Invoke(false);
        }
    }
    public void Clean(float amount) => ChangeNeed("hygiene", amount);
    public void Rest(float amount) => ChangeNeed("energy", amount);

    private void ChangeNeed(string needName, float amount)
    {
        bool wasDirty = isDirty;
        bool wasSleepy = isSleepy;
        bool wasSad = isSad;

        switch (needName)
        {
            case "hunger":
                hunger.currentValue = Mathf.Clamp(hunger.currentValue + amount, 0, 100);
                break;
            case "energy":
                energy.currentValue = Mathf.Clamp(energy.currentValue + amount, 0, 100);
                break;
            case "happiness":
                happiness.currentValue = Mathf.Clamp(happiness.currentValue + amount, 0, 100);
                break;
            case "hygiene":
                hygiene.currentValue = Mathf.Clamp(hygiene.currentValue + amount, 0, 100);
                break;
        }

        CheckAllStates();

        if (wasDirty != isDirty) OnHygieneStateChanged?.Invoke(!isDirty);
        if (wasSleepy != isSleepy) OnSleepyStateChanged?.Invoke(isSleepy);
        if (wasSad != isSad) OnSadStateChanged?.Invoke(isSad);

        OnNeedChanged?.Invoke(needName, GetNeedValue(needName));
    }

    private float GetNeedValue(string needName)
    {
        switch (needName)
        {
            case "hunger": return hunger.currentValue;
            case "energy": return energy.currentValue;
            case "happiness": return happiness.currentValue;
            case "hygiene": return hygiene.currentValue;
            default: return 0f;
        }
    }

    public bool IsDirty() => isDirty;
    public bool IsSleepy() => isSleepy;
    public bool IsSad() => isSad;

    private void Update()
    {
        if (keyboard == null) return;

        if (keyboard.tKey.wasPressedThisFrame)
        {
            bool wasDirty = isDirty;
            hygiene.currentValue = 10f;
            Debug.Log($"Искусственно опустили гигиену до: {hygiene.currentValue}");
            CheckAllStates();

            if (wasDirty != isDirty)
            {
                Debug.Log($"Искусственное изменение гигиены вызвало смену состояния! isDirty: {isDirty}");
                OnHygieneStateChanged?.Invoke(!isDirty);
            }
        }

        if (keyboard.yKey.wasPressedThisFrame)
        {
            bool wasDirty = isDirty;
            hygiene.currentValue = 100f;
            Debug.Log($"Искусственно подняли гигиену до: {hygiene.currentValue}");
            CheckAllStates(); // Используем CheckAllStates вместо CheckHygieneState

            // ДОБАВЬ: вызываем событие если состояние изменилось
            if (wasDirty != isDirty)
            {
                Debug.Log($"Искусственное изменение гигиены вызвало смену состояния! isDirty: {isDirty}");
                OnHygieneStateChanged?.Invoke(!isDirty);
            }
        }
        if (keyboard.eKey.wasPressedThisFrame)
        {
            bool wasSleepy = isSleepy;
            energy.currentValue = 10f;
            Debug.Log($"Искусственно опустили энергию до: {energy.currentValue}");
            CheckAllStates();
            if (wasSleepy != isSleepy)
            {
                Debug.Log($"Искусственное изменение энергии вызвало смену сонного состояния! isSleepy: {isSleepy}");
                OnSleepyStateChanged?.Invoke(isSleepy);
            }
        }
        if (keyboard.rKey.wasPressedThisFrame)
        {
            bool wasSleepy = isSleepy;
            energy.currentValue = 100f;
            Debug.Log($"Искусственно подняли энергию до: {energy.currentValue}");
            CheckAllStates();
            if (wasSleepy != isSleepy)
            {
                Debug.Log($"Искусственное изменение энергии вызвало смену сонного состояния! isSleepy: {isSleepy}");
                OnSleepyStateChanged?.Invoke(isSleepy);
            }
        }
        if (keyboard.iKey.wasPressedThisFrame)
        {
            bool wasSad = isSad;
            happiness.currentValue = 10f;
            Debug.Log($"Искусственно опустили счастье до: {happiness.currentValue}");
            CheckAllStates();
            if (wasSad != isSad)
            {
                Debug.Log($"Искусственное изменение счастья вызвало смену грустного состояния! isSad: {isSad}");
                OnSadStateChanged?.Invoke(isSad);
            }
        }
        if (keyboard.oKey.wasPressedThisFrame)
        {
            bool wasSad = isSad;
            happiness.currentValue = 100f;
            Debug.Log($"Искусственно подняли счастье до: {happiness.currentValue}");
            CheckAllStates();
            if (wasSad != isSad)
            {
                Debug.Log($"Искусственное изменение счастья вызвало смену грустного состояния! isSad: {isSad}");
                OnSadStateChanged?.Invoke(isSad);
            }
        }
        if (keyboard.uKey.wasPressedThisFrame)
        {
            Debug.Log($"Статус - Голод: {hunger.currentValue}, Энергия: {energy.currentValue}, " +
                     $"Счастье: {happiness.currentValue}, Гигиена: {hygiene.currentValue}, " +
                     $"isDirty: {isDirty}, isSleepy: {isSleepy}, isSad: {isSad}");
        }
    }
}