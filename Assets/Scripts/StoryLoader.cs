using System;
using System.IO;
using UnityEngine;

[Serializable]
public class RootData
{
    public PageData[] pages;
}

[Serializable]
public class PageData
{
    public string id;
    public string title;
    public MainChoiceData[] mainChoices;
    public EventData[] Events;      // ✅ FIX: events are inside each page
}

[Serializable]
public class MainChoiceData
{
    public string id;
    public string label;
    public string descriptiveText;
    public SubChoiceData[] subChoices;
}

[Serializable]
public class SubChoiceData
{
    public string id;
    public string label;
    public int cost;
    public int socialEffect;
    public int socialSat;
    public int econStab; 
    public int workAcc;
    public int polTrust;
    public int environmentalImpact;
    public string description;
    public string next_Effect_id;
}
[System.Serializable]
public class EventChoiceData
{
    public string id;
    public string label;
    public string description;
    public int cost;
    public int socialEffect;
    public int socialSat;
    public int econStab; 
    public int workAcc;
    public int polTrust;
    public int environmentalImpact;
    
    public string next_event_id; // optional
}

[Serializable]
public class EventData
{
    public string eventID;
    public string event_description;
    public string next_Effect_id;
    public EventChoiceData[] next_choices;
}

public class StoryLoader : MonoBehaviour
{
    public RootData rootData;

    void Awake()
    {
        LoadJson();
    }

     public void LoadJson()
      {
        string streamingPath = Application.streamingAssetsPath;

        // Look for story.json or story.json.txt
        string correctPath = Path.Combine(streamingPath, "story.json");
        string txtPath = Path.Combine(streamingPath, "story.json.txt");

        // If the txt version exists but the correct one doesn't, rename it
        if (!File.Exists(correctPath) && File.Exists(txtPath))
        {
            Debug.LogWarning("Found story.json.txt, renaming to story.json...");
            File.Move(txtPath, correctPath);
        }

        // Final check
        if (!File.Exists(correctPath))
        {
            Debug.LogError("story.json not found at: " + correctPath);
            // Optional: list files in folder for debug
            string[] files = Directory.GetFiles(streamingPath);
            Debug.Log("Files in directory:");
            foreach (string f in files) Debug.Log(" - " + Path.GetFileName(f));
            return;
        }

        Debug.Log("story.json found! Reading file...");

        string jsonText = File.ReadAllText(correctPath);
        Debug.Log("JSON length: " + jsonText.Length);

        rootData = JsonUtility.FromJson<RootData>(jsonText);

        if (rootData == null || rootData.pages == null || rootData.pages.Length == 0)
        {
    Debug.LogError("No pages found in storyLoader");
    return;
        }

Debug.Log("Pages loaded: " + rootData.pages.Length);
        // Example: deserialize into rootData
        // rootData = JsonUtility.FromJson<RootData>(jsonText);
    }

    public PageData GetPageById(string id)
    {
        if (rootData == null || rootData.pages == null) return null;
        foreach (var p in rootData.pages)
            if (p.id == id) return p;
        return null;
    }
}
