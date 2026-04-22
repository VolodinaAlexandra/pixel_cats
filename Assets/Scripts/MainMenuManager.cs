using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button buttonStart;
    [SerializeField] private Button buttonContinue;
    [SerializeField] private Button buttonSettings;
    
    [Header("Button Sprites")]
    [SerializeField] private Sprite startButtonNormal;
    [SerializeField] private Sprite startButtonPressed;
    [SerializeField] private Sprite continueButtonNormal;
    [SerializeField] private Sprite continueButtonPressed;
    [SerializeField] private Sprite settingsButtonNormal;
    [SerializeField] private Sprite settingsButtonPressed;
    
    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        // Настраиваем обработчики кнопок
        buttonStart.onClick.AddListener(StartNewGame);
        buttonContinue.onClick.AddListener(ContinueGame);
        buttonSettings.onClick.AddListener(ShowSettings);
        
        // Настраиваем спрайты кнопок (опционально)
        SetupButtonSprites();
        
        // Проверяем сохранения
        CheckForSavedGame();
        
        Debug.Log("Главное меню загружено");
    }

    /// <summary>
    /// Настройка спрайтов для кнопок (если нужно менять через код)
    /// </summary>
    private void SetupButtonSprites()
    {
        // Если спрайты назначены в инспекторе, этот метод можно не использовать
        // Но он полезен если нужно менять спрайты динамически
        
        if (startButtonNormal != null && startButtonPressed != null)
        {
            SpriteState startSpriteState = new SpriteState
            {
                pressedSprite = startButtonPressed,
                highlightedSprite = startButtonNormal
                // selectedSprite и disabledSprite можно оставить null
            };
            buttonStart.spriteState = startSpriteState;
        }
        
        // Аналогично для других кнопок если нужно
    }

    /// <summary>
    /// Временно меняет спрайт кнопки (эффект нажатия)
    /// </summary>
    private System.Collections.IEnumerator AnimateButtonPress(Button button, Sprite pressedSprite, Sprite normalSprite)
    {
        Image buttonImage = button.GetComponent<Image>();
        if (buttonImage != null && pressedSprite != null)
        {
            // Меняем на нажатый спрайт
            buttonImage.sprite = pressedSprite;
            
            // Ждём немного
            yield return new WaitForSeconds(0.1f);
            
            // Возвращаем обычный спрайт
            buttonImage.sprite = normalSprite;
        }
    }

    /// <summary>
    /// Начать новую игру с анимацией кнопки
    /// </summary>
    private void StartNewGame()
    {
        Debug.Log("Запуск новой игры...");
        
        // Запускаем анимацию нажатия
        StartCoroutine(AnimateButtonPress(buttonStart, startButtonPressed, startButtonNormal));
        
        // Делаем кнопку некликабельной на время анимации
        buttonStart.interactable = false;
        
        // Очищаем сохранения
        ClearSaveData();
        
        // Загружаем сцену через некоторое время (для визуального эффекта)
        Invoke(nameof(LoadGameScene), 0.3f);
    }

    /// <summary>
    /// Продолжить игру с анимацией кнопки
    /// </summary>
    private void ContinueGame()
    {
        Debug.Log("Продолжение игры...");
        
        // Анимация нажатия
        StartCoroutine(AnimateButtonPress(buttonContinue, continueButtonPressed, continueButtonNormal));
        buttonContinue.interactable = false;
        
        // Загрузка с задержкой
        Invoke(nameof(LoadGameScene), 0.3f);
    }

    /// <summary>
    /// Показать настройки с анимацией
    /// </summary>
    private void ShowSettings()
    {
        Debug.Log("Открытие настроек...");
        
        // Анимация для кнопки настроек
        StartCoroutine(AnimateButtonPress(buttonSettings, settingsButtonPressed, settingsButtonNormal));
        
        // Здесь можно добавить логику открытия панели настроек
        // Например: settingsPanel.SetActive(true);
    }

    /// <summary>
    /// Загрузка игровой сцены
    /// </summary>
    private void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Проверяет наличие сохраненной игры
    /// </summary>
    private void CheckForSavedGame()
    {
        bool hasSaveData = HasSaveData();
        buttonContinue.gameObject.SetActive(hasSaveData);
        
        Debug.Log($"Сохранения найдены: {hasSaveData}");
    }

    /// <summary>
    /// Проверяет есть ли сохраненные данные игры
    /// </summary>
    private bool HasSaveData()
    {
        if (PlayerPrefs.HasKey("GameSaved") && PlayerPrefs.GetInt("GameSaved") == 1)
            return true;
            
        if (PlayerPrefs.HasKey("PlayerHunger") || 
            PlayerPrefs.HasKey("LastSaveTime") ||
            PlayerPrefs.HasKey("HouseCurrentState"))
            return true;
            
        return false;
    }

    /// <summary>
    /// Очищает все данные сохранений
    /// </summary>
    private void ClearSaveData()
    {
        PlayerPrefs.DeleteKey("GameSaved");
        PlayerPrefs.DeleteKey("PlayerHunger");
        PlayerPrefs.DeleteKey("PlayerHappiness");
        PlayerPrefs.DeleteKey("PlayerHygiene");
        PlayerPrefs.DeleteKey("PlayerEnergy");
        PlayerPrefs.DeleteKey("LastSaveTime");
        PlayerPrefs.DeleteKey("HouseCurrentState");
        
        PlayerPrefs.Save();
        Debug.Log("Все сохранения очищены");
    }

    /// <summary>
    /// Выход из игры
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit();
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    private void OnDestroy()
    {
        // Отписываемся от событий
        buttonStart.onClick.RemoveListener(StartNewGame);
        buttonContinue.onClick.RemoveListener(ContinueGame);
        buttonSettings.onClick.RemoveListener(ShowSettings);
    }
}