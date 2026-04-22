using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
    [Header("Кнопки")]
    [SerializeField] private Button buttonStart;
    [SerializeField] private Button buttonSettings;

    void Start()
    {
        // Назначаем обработчики кликов
        if (buttonStart != null)
            buttonStart.onClick.AddListener(OnStartClicked);
        
        if (buttonSettings != null)
            buttonSettings.onClick.AddListener(OnSettingsClicked);
    }

    void OnStartClicked()
    {
        Debug.Log("Кнопка 'Начать' нажата!");
        // Загружаем игровую сцену
        SceneManager.LoadScene("GameScene");
    }

    void OnSettingsClicked()
    {
        Debug.Log("Кнопка 'Настройки' нажата!");
        // Здесь можно открыть панель настроек
    }

    void OnDestroy()
    {
        // Отписываемся от событий
        if (buttonStart != null)
            buttonStart.onClick.RemoveListener(OnStartClicked);
        
        if (buttonSettings != null)
            buttonSettings.onClick.RemoveListener(OnSettingsClicked);
    }
}