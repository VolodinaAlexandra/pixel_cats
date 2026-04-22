using UnityEngine;
using UnityEngine.UI;

public class InteractionManager : MonoBehaviour
{
    [Header("Настройки")]
    public float feedAmount = 50f;
    public float playAmount = 40f;
    public float cleanAmount = 60f;
    public float restAmount = 80f;

    [Header("Спрайты кнопок (опционально)")]
    public Sprite feedNormal;
    public Sprite feedPressed;
    public Sprite playNormal;
    public Sprite playPressed;
    public Sprite cleanNormal;
    public Sprite cleanPressed;
    public Sprite restNormal;
    public Sprite restPressed;

    private PetNeeds petNeeds;

    void Start()
    {
        petNeeds = FindObjectOfType<PetNeeds>();
        
        // Автоматическая настройка кнопок если спрайты заданы
        SetupButtonSprites();
    }

    void SetupButtonSprites()
    {
        // Находим все кнопки и настраиваем спрайты если они заданы
        NeedsButtons[] buttons = GetComponentsInChildren<NeedsButtons>();
        
        foreach (var button in buttons)
        {
            string buttonName = button.gameObject.name.ToLower();
            
            if (buttonName.Contains("feed") || buttonName.Contains("eat"))
            {
                if (feedNormal != null) button.normalSprite = feedNormal;
                if (feedPressed != null) button.pressedSprite = feedPressed;
            }
            else if (buttonName.Contains("play"))
            {
                if (playNormal != null) button.normalSprite = playNormal;
                if (playPressed != null) button.pressedSprite = playPressed;
            }
            else if (buttonName.Contains("clean") || buttonName.Contains("wash"))
            {
                if (cleanNormal != null) button.normalSprite = cleanNormal;
                if (cleanPressed != null) button.pressedSprite = cleanPressed;
            }
            else if (buttonName.Contains("rest") || buttonName.Contains("sleep"))
            {
                if (restNormal != null) button.normalSprite = restNormal;
                if (restPressed != null) button.pressedSprite = restPressed;
            }
        }
    }

    public void OnFeedButton() => petNeeds?.Feed(feedAmount);
    public void OnPlayButton() => petNeeds?.Play(playAmount);
    public void OnCleanButton() => petNeeds?.Clean(cleanAmount);
    public void OnRestButton() => petNeeds?.Rest(restAmount);
}