using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NeedsButtons : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Спрайты")]
    public Sprite normalSprite;
    public Sprite pressedSprite;
    
    [Header("Настройки")]
    public AudioClip clickSound;
    
    [Header("Событие")]
    public UnityEngine.Events.UnityEvent onClick;
    
    private Image buttonImage;
    private AudioSource audioSource;
    
    void Start()
    {
        buttonImage = GetComponent<Image>();
        if (buttonImage != null && normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
        }
        
        
        if (clickSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }
    
    public void OnPointerDown(PointerEventData eventData)
    {
        // Меняем спрайт на нажатый
        if (buttonImage != null && pressedSprite != null)
        {
            buttonImage.sprite = pressedSprite;
        }
        
        
        
        // Проигрываем звук если есть
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        // Возвращаем обычный спрайт
        if (buttonImage != null && normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
        }
        
        
        // Проверяем был ли клик
        if (eventData.pointerPress == gameObject)
        {
            onClick?.Invoke();
        }
    }
    
    public void OnPointerExit(PointerEventData eventData)
    {
        // Если отпустили кнопку за пределами элемента
        if (buttonImage != null && normalSprite != null)
        {
            buttonImage.sprite = normalSprite;
        }
    }
}