using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Parameters")]
    
    [Range(1, 100)] public int budget = 50;
    [Range(1, 100)] public int socialSat = 50;
    [Range(1, 100)] public int econStab = 50;
    [Range(1, 100)] public int workAcc = 50;
    [Range(1, 100)] public int polTrust = 50;
    [Range(1, 100)] public int environmentalImpact = 50;

    [Header("UI References")]
    public Slider socialEffectSlider;
    public Slider budgetSlider; 
    public Slider environmentalImpactSlider;

    public Image socialsSatisfaction;
    public Image economicalStability;
    public Image workAccess;
    public Image politicalTrust;

    [Header("Emoji Sprites (0 = lowest, 3 = highest)")]
    public Sprite[] emojiSprites;  // shared sprites for all stats

    void Start()
    {
        ClampValues();
        UpdateUI();
    }

    // Clamp all values to 1-100
    void ClampValues()
    {
        
        budget = Mathf.Clamp(budget, 1, 100);
        environmentalImpact = Mathf.Clamp(environmentalImpact, 1, 100);
        socialSat = Mathf.Clamp(socialSat, 1, 100);
        econStab = Mathf.Clamp(econStab, 1, 100);
        workAcc = Mathf.Clamp(workAcc, 1, 100);
        polTrust = Mathf.Clamp(polTrust, 1, 100);
    }

    // Change multiple stats at once
    public void ChangeValues(int budgetDelta, int socialSatDelta, int econStabDelta, int workAccDelta, int polTrustDelta, int environmentalImpactDelta)
    {
        
        budget += budgetDelta;
        environmentalImpact += environmentalImpactDelta;
        socialSat += socialSatDelta;
        econStab += econStabDelta;
        workAcc += workAccDelta;
        polTrust += polTrustDelta;

        ClampValues();
        UpdateUI();
    }

    // Individual setters (optional)
    public void SetBudget(int value) { budget = Mathf.Clamp(value, 1, 100); UpdateUI(); }
    public void SetSocialSat(int value) { socialSat = Mathf.Clamp(value, 1, 100); UpdateUI(); }
    public void SetEconStab(int value) { econStab = Mathf.Clamp(value, 1, 100); UpdateUI(); }
    public void SetWorkAcc(int value) { workAcc = Mathf.Clamp(value, 1, 100); UpdateUI(); }
    public void SetPolTrust(int value) { polTrust = Mathf.Clamp(value, 1, 100); UpdateUI(); }
    public void SetEnvironmentalImpact(int value) { environmentalImpact = Mathf.Clamp(value, 1, 100); UpdateUI(); }

    // Update all UI elements
    void UpdateUI()
    {
        if (socialEffectSlider != null) socialEffectSlider.value = Mathf.RoundToInt((socialSat + econStab + workAcc + polTrust) / 4f);
        if (budgetSlider != null) budgetSlider.value = budget;
        if( environmentalImpactSlider != null) environmentalImpactSlider.value = environmentalImpact;

        UpdateEmoji(socialsSatisfaction, socialSat);
        UpdateEmoji(economicalStability, econStab);
        UpdateEmoji(workAccess, workAcc);
        UpdateEmoji(politicalTrust, polTrust);
        UpdateSliderColor(socialEffectSlider);
        UpdateSliderColor( budgetSlider);
        UpdateSliderColor(environmentalImpactSlider);
        Debug.Log($"Updated UI - Budget: {budget}, SocialSat: {socialSat}, EconStab: {econStab}, WorkAcc: {workAcc}, PolTrust: {polTrust}, EnvImpact: {environmentalImpact}");
    }

    // Update a single Image based on stat value using emojiSprites array
    void UpdateEmoji(Image img, int value)
    {
        if (img == null || emojiSprites == null || emojiSprites.Length < 4) return;

        // Map 1-100 to index 0-3
        int index = Mathf.Clamp((value - 1) / 25, 0, 3);
        img.sprite = emojiSprites[index];
    }

    void UpdateSliderColor(Slider slider)
{
    if(slider.value<=25){
    {if (ColorUtility.TryParseHtmlString("#B82525", out Color c))   // Red tone
        slider.fillRect.GetComponent<Image>().color = c;} }
    else if(slider.value>25 && slider.value<=50){
    {if (ColorUtility.TryParseHtmlString("#E47A27", out Color c))   // Orange tone
        slider.fillRect.GetComponent<Image>().color = c;} }
    else if(slider.value>50 && slider.value<=75){ 
    {if (ColorUtility.TryParseHtmlString("#FFC943", out Color c))   // Yellow tone
        slider.fillRect.GetComponent<Image>().color = c;} }
    else if(slider.value>75){
    {if (ColorUtility.TryParseHtmlString("#7DAE2F", out Color c))   // Green tone
        slider.fillRect.GetComponent<Image>().color = c;} }
}
}
