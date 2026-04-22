using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{
    private SpriteRenderer backgroundSprite;
    
    void Start()
    {
        backgroundSprite = GetComponent<SpriteRenderer>();
        ScaleBackground();
    }
    
    void ScaleBackground()
    {
        if (backgroundSprite == null) return;
        
        // Получаем размеры камеры
        float cameraHeight = Camera.main.orthographicSize * 2;
        float cameraWidth = cameraHeight * Camera.main.aspect;
        
        // Получаем размеры спрайта
        float spriteWidth = backgroundSprite.sprite.bounds.size.x;
        float spriteHeight = backgroundSprite.sprite.bounds.size.y;
        
        // Масштабируем фон чтобы заполнить экран
        float scaleX = cameraWidth / spriteWidth;
        float scaleY = cameraHeight / spriteHeight;
        
        // Применяем масштаб
        transform.localScale = new Vector3(scaleX, scaleY, 1);
    }
}