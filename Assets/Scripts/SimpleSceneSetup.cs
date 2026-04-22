// SimpleSceneSetup.cs - прикрепите к камере
using UnityEngine;

public class SimpleSceneSetup : MonoBehaviour
{
    public Sprite backgroundSprite; // Перетащите сюда ваш спрайт
    
    void Start()
    {
        CreateBackground();
        SetupCamera();
    }
    
    void CreateBackground()
    {
        // Создаем объект для фона
        GameObject background = new GameObject("Background");
        
        // Добавляем SpriteRenderer
        SpriteRenderer renderer = background.AddComponent<SpriteRenderer>();
        renderer.sprite = backgroundSprite;
        renderer.sortingLayerName = "Background";
        renderer.sortingOrder = -100;
        
        // Размер в мире: 1024 пикселей / 32 PPU = 32 юнита
        background.transform.localScale = Vector3.one;
        
        // Центрируем
        background.transform.position = Vector3.zero;
    }
    
    void SetupCamera()
    {
        Camera cam = Camera.main;
        
        // Настраиваем ортографическую камеру
        cam.orthographic = true;
        cam.orthographicSize = 5f; // Начальный зум (увидим часть фона)
        cam.transform.position = new Vector3(0, 0, -10);
    }
}