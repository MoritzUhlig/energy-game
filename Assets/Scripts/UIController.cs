using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class UIController : MonoBehaviour
{
    [Header("References")]
    public StoryLoader storyLoader;
    public GameManager gameManager;

    [Header("Prefabs / UI")]
    public Button choiceButtonPrefab;
    public Transform mainChoicesParent;

    public GameObject popupSubChoices;
    public Transform subChoice;             // Subchoice row prefab
    public Transform choicePanel;           // Container for subchoices



    [Header("Event Popup")]
    public GameObject eventPopupPrefab;     // NEW: Your event popup prefab
    public Transform eventPopupParent;      // Assign Canvas or UI root

    [Header("Second choice popup")]
     public GameObject SecondPopupSubChoices;
    public Transform SecondsubChoice;             // Subchoice row prefab
    public Transform SecondPanel;  
    
      [Header("End Screen UI")]
    public GameObject endScreenPanel;
    public TextMeshProUGUI summaryText;
    public Button endCloseButton;      // Container for subchoices

    // Runtime
    private PageData currentPage;
    private MainChoiceData currentMainChoice;
    

    [Header("Thresholds")]
    public int lowBudgetThreshold = 10;
    public int highSocialThreshold = 80;
    public int lowSocialThreshold = 20;

    public GameObject thresholdPopup;
    public TextMeshProUGUI thresholdPopupText;

    // =====================================================================
    void Start()
    {
        if (storyLoader == null || storyLoader.rootData == null)
        {
            Debug.LogError("StoryLoader missing or empty");
            return;
        }

        currentPage = storyLoader.rootData.pages[0];

        BuildMainChoices();

        if (popupSubChoices != null)
            popupSubChoices.SetActive(false);
    }

    // =====================================================================
    void BuildMainChoices()
    {
        foreach (Transform t in mainChoicesParent)
            Destroy(t.gameObject);

        foreach (var mc in currentPage.mainChoices)
        {
            Button btn = Instantiate(choiceButtonPrefab, mainChoicesParent);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = mc.label;

            MainChoiceData mcCopy = mc;
            btn.onClick.AddListener(() => OnMainChoiceClicked(mcCopy));

          
            
        
            
        }
    }

    void OnMainChoiceClicked(MainChoiceData mc)
    {
        currentMainChoice = mc;
        ShowSubChoicesPopup(mc);
    }

    void ShowSubChoicesPopup(MainChoiceData mc)
    {
        SetMainButtons(false);

        // Clear old entries
        for (int i = choicePanel.childCount - 1; i >= 0; i--)
            Destroy(choicePanel.GetChild(i).gameObject);

        // Create new panels
        foreach (var sc in mc.subChoices)
        {
            SubChoiceData scCopy = sc;
            Transform panel = Instantiate(subChoice, choicePanel);

            // --- Title ---
            TextMeshProUGUI title = panel.Find("Title")?.GetComponent<TextMeshProUGUI>();
            if (title != null) title.text = scCopy.label;

            // --- Description ---
            var infoText = panel.GetComponentInChildren<TextMeshProUGUI>();
            if (infoText != null) infoText.text = scCopy.description;

            // --- Buttons ---
            Button selectBtn = panel.Find("SelectButton")?.GetComponent<Button>();
            

            if (selectBtn == null )
            {
                Debug.LogError("SelectButton missing in subchoice prefab");
                continue;
            }

            selectBtn.interactable = (gameManager.budget >= scCopy.cost);
            selectBtn.onClick.AddListener(() => ConfirmSubChoice(scCopy));            
        }

        popupSubChoices.SetActive(true);
    }

    void ConfirmSubChoice(SubChoiceData sc)
    {

        gameManager.ChangeValues(sc.cost, sc.socialSat, sc.econStab, sc.workAcc, sc.polTrust,sc.environmentalImpact);

        popupSubChoices.SetActive(false);

        CheckThresholds();

        // --- NEW: Trigger event ---
        TriggerEvent(sc.next_Effect_id);

        
    }

    // =====================================================================
    void SetMainButtons(bool enabled)
    {
        foreach (Transform t in mainChoicesParent)
            t.gameObject.SetActive(enabled);
    }

    // =====================================================================
    public void CloseSubChoicesPopup()
    {
        popupSubChoices.SetActive(false);
        SetMainButtons(true);
    }

    // =====================================================================
    private void CheckThresholds()
    {
        
    }

    private void ShowThresholdPopup(string msg)
    {
        thresholdPopupText.text = msg;
        thresholdPopup.SetActive(true);
        SetMainButtons(false);
    }

    // =====================================================================
    private void TriggerEvent(string eventID)
    {
        if (string.IsNullOrEmpty(eventID))
        {
            Debug.Log("Subchoice has no event ID.");
            return;
        }

        EventData[] events = currentPage.Events;

        foreach (var ev in events)
        {
            if (ev.eventID == eventID)
            {
                OpenEventPopup(ev);
                return;
            }
        }

        Debug.LogWarning("No event found with ID: " + eventID);
    }

    // =====================================================================
   private void OpenEventPopup(EventData ev)
{
    GameObject popup = Instantiate(eventPopupPrefab, eventPopupParent);

    // Set the event description
    TextMeshProUGUI txt = popup.transform.Find("event_description")?.GetComponent<TextMeshProUGUI>();
    if (txt != null) txt.text = ev.event_description;

    
    // Close button
    Button closeBtn = popup.transform.Find("CloseButton")?.GetComponent<Button>();
    if (closeBtn != null)
    {
        closeBtn.onClick.AddListener(() =>
        {
            Destroy(popup); // Close the popup

            // Trigger the secondary choices after closing the popup
            TriggerSecondaryChoices(ev);
        });
    }
}

  private void TriggerSecondaryChoices(EventData ev)
{
    if (ev == null || ev.next_choices == null || ev.next_choices.Length == 0)
    {
        Debug.LogWarning("No secondary choices found for this event.");
        return;
    }

    // Enable the existing panel
    SecondPanel.gameObject.SetActive(true);

    // Use the panel itself as the container
    Transform container = SecondPanel.transform;

    // Clear old choices (keep the panel itself)
    foreach (Transform t in container)
    {
        Destroy(t.gameObject);
    }

    // Create a button/panel for each next_choice
    foreach (var choice in ev.next_choices)
    {
        // Instantiate the singular prefab for this choice inside the container
        Transform choiceInstance = Instantiate(SecondsubChoice, container).transform;

        TextMeshProUGUI title = choiceInstance.Find("Title")?.GetComponent<TextMeshProUGUI>();
        if (title != null)
            title.text = choice.label;
        // Set the label/text
        TextMeshProUGUI description = choiceInstance.Find("Description")?.GetComponent<TextMeshProUGUI>();
        if (description != null)
            description.text = choice.description;

        

        // Set up the button
        Button btn = choiceInstance.GetComponentInChildren<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(() =>
            {
                // Apply values
                gameManager.ChangeValues( choice.cost, choice.socialSat, choice.econStab, choice.workAcc, choice.polTrust, choice.environmentalImpact);

                // Hide the panel (do not destroy)
                SecondPanel.gameObject.SetActive(false);
                ShowEndScreen();

                // Trigger next event if it exists
                if (!string.IsNullOrEmpty(choice.next_event_id))
                {
                    EventData nextEvent = Array.Find(storyLoader.rootData.pages[0].Events, e => e.eventID == choice.next_event_id);
                    if (nextEvent != null)
                        OpenEventPopup(nextEvent);
                }
            });
        }
    }

    Debug.Log("Secondary choices populated successfully.");
    SecondPopupSubChoices.SetActive(true);
}

private void ShowEndScreen()
{
    
endScreenPanel.SetActive(true);
endCloseButton.onClick.AddListener(() =>
{
    endScreenPanel.SetActive(false);
    SetMainButtons(true);
   });
}
}


