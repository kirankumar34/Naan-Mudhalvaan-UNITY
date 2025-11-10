using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    // A slot to hold our UI panel
    public PlantDisplay plantDisplayUI;

    // This function is automatically called by Unity *the moment* // this object enters a collider that is marked 'Is Trigger'.
    private void OnTriggerEnter(Collider other)
    {
        // 'other' is the thing we bumped into.
        // We check if it has the "PlantData" script on it.
        PlantData plant = other.GetComponent<PlantData>();

        // If 'plant' is not null (meaning we found the script)
        // and our UI is correctly linked...
        if (plant != null && plantDisplayUI != null)
        {
            // ...tell the UI to show itself and pass it the plant's data.
            plantDisplayUI.ShowDetails(plant);
        }
    }

    // This function is automatically called by Unity *the moment* // we leave the trigger zone.
    private void OnTriggerExit(Collider other)
    {
        // Check if the thing we are leaving has the PlantData script
        if (other.GetComponent<PlantData>() != null && plantDisplayUI != null)
        {
            // ...if so, tell the UI to hide.
            plantDisplayUI.HideDetails();
        }
    }
}