using UnityEngine;

/// <summary>
/// Attach this script to any GameObject that represents an exhibit.
/// Requires a Collider component (like a BoxCollider) on the same GameObject to detect taps.
/// This version is modified for a touch-based Android AR app.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExhibitInteractor : MonoBehaviour
{
    [Header("Exhibit Info")]
    [Tooltip("This ID must match a key in the AITourGuide's database (e.g., 'MonaLisa')")]
    public string exhibitID;

    [Header("References")]
    [Tooltip("Drag the GameObject that has the AITourGuide script onto this field in the Inspector")]
    public AITourGuide tourGuide;

    // We no longer need OnMouseDown, OnMouseEnter, or OnMouseExit.
    // Instead, we will check for taps in the Update() method.

    /// <summary>
    /// Called by Unity every frame.
    /// </summary>
    void Update()
    {
        // Check if the user has touched the screen
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            // A touch has started. We need to check if it hit *this* exhibit.
            // Create a ray from the camera to the touch position
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            RaycastHit hit;

            // Perform the raycast
            if (Physics.Raycast(ray, out hit))
            {
                // The ray hit something. Check if it hit *this* specific GameObject.
                if (hit.collider.gameObject == this.gameObject)
                {
                    // It did! This is the equivalent of OnMouseDown.
                    // Now we tell the tour guide what was clicked.
                    if (tourGuide != null)
                    {
                        tourGuide.OnExhibitClicked(exhibitID);
                    }
                    else
                    {
                        Debug.LogError($"Tour Guide is not assigned on {this.gameObject.name}!");
                    }
                }
            }
        }
    }
}