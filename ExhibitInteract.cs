using UnityEngine;
using TMPro; // Remember to add this!

public class ExhibitInteract : MonoBehaviour // Or AutoExhibitInfo if you made a new script
{
    [Header("UI Panel")]
    public GameObject exhibitInfoPanel; // The main panel to show/hide

    [Header("Exhibit Details")]
    public string exhibitTitle;
    [TextArea(5, 10)]
    public string exhibitDescription;

    [Header("UI Text Fields")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;


    // This runs when the player ENTERS the trigger zone
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that entered is the player
        if (other.CompareTag("Player"))
        {
            // 1. Update the text fields with this exhibit's info
            titleText.text = exhibitTitle;
            descriptionText.text = exhibitDescription;

            // 2. Show the panel
            exhibitInfoPanel.SetActive(true);
        }
    }

    // This runs when the player LEAVES the trigger zone
    private void OnTriggerExit(Collider other)
    {
        // Check if the object that left is the player
        if (other.CompareTag("Player"))
        {
            // Hide the panel
            exhibitInfoPanel.SetActive(false);
        }
    }
}