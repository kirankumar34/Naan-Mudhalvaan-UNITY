using UnityEngine;
using TMPro; // We MUST add this line to use TextMeshPro text elements

public class PlantDisplay : MonoBehaviour
{
    // Create 'slots' that we will link to our text objects
    public TextMeshProUGUI plantNameText;
    public TextMeshProUGUI botanicalNameText;
    public TextMeshProUGUI usesText;

    // A function to show the panel and fill it with info.
    // We will call this from our Player script later.
    public void ShowDetails(PlantData data)
    {
        // Take the data from the 'PlantData' script and
        // put it into the 'text' property of our UI elements.
        plantNameText.text = "Name: " + data.plantName;
        botanicalNameText.text = "Botanical: " + data.botanicalName;
        usesText.text = "Uses: " + data.uses;

        // This is the command to make the panel (and all its text) visible.
        gameObject.SetActive(true); 
    }

    // A function to hide the panel.
    // We will also call this from our Player script.
    public void HideDetails()
    {
        // This command hides the panel.
        gameObject.SetActive(false);
    }
}
