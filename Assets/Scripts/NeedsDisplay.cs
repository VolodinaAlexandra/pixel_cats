using UnityEngine;
using UnityEngine.UI;

public class NeedsDisplay : MonoBehaviour
{
    [System.Serializable]
    public class NeedSprites
    {
        public Sprite fullGreen;
        public Sprite fourLime;  
        public Sprite threeYellow;
        public Sprite twoOrange;
        public Sprite oneRed;
    }
    
    [Header("Дисплеи")]
    public Image hungerDisplay;
    public Image energyDisplay;
    public Image happinessDisplay;
    public Image hygieneDisplay;
    
    [Header("Спрайты для каждой потребности")]
    public NeedSprites hungerSprites;
    public NeedSprites energySprites;
    public NeedSprites happinessSprites;
    public NeedSprites hygieneSprites;

    private PetNeeds petNeeds;

    void Start()
    {
        petNeeds = FindObjectOfType<PetNeeds>();
        if (petNeeds != null)
        {
            petNeeds.OnNeedChanged += UpdateNeedSprite;
        }
    }

    void UpdateNeedSprite(string needName, float value)
    {
        Image display = GetNeedDisplay(needName);
        NeedSprites sprites = GetNeedSprites(needName);
        
        if (display != null && sprites != null)
        {
            display.sprite = ValueToSprite(sprites, value);
        }
    }

    Sprite ValueToSprite(NeedSprites sprites, float value)
    {
        if (value >= 80f) return sprites.fullGreen;
        if (value >= 60f) return sprites.fourLime;
        if (value >= 40f) return sprites.threeYellow;
        if (value >= 20f) return sprites.twoOrange;
        return sprites.oneRed;
    }

    Image GetNeedDisplay(string needName)
    {
        switch (needName)
        {
            case "hunger": return hungerDisplay;
            case "energy": return energyDisplay;
            case "happiness": return happinessDisplay;
            case "hygiene": return hygieneDisplay;
            default: return null;
        }
    }

    NeedSprites GetNeedSprites(string needName)
    {
        switch (needName)
        {
            case "hunger": return hungerSprites;
            case "energy": return energySprites;
            case "happiness": return happinessSprites;
            case "hygiene": return hygieneSprites;
            default: return null;
        }
    }

    void OnDestroy()
    {
        if (petNeeds != null)
        {
            petNeeds.OnNeedChanged -= UpdateNeedSprite;
        }
    }
}