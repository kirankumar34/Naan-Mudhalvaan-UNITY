using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlacement : MonoBehaviour
{
    // Assign your LabStation prefab (which must have ExperimentManager on it)
    public GameObject labPrefab; 

    private ARRaycastManager raycastManager;
    private bool labPlaced = false;

    void Start()
    {
        raycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began && !labPlaced)
        {
            List<ARRaycastHit> hits = new List<ARRaycastHit>();
            if (raycastManager.Raycast(Input.GetTouch(0).position, hits, TrackableType.PlaneWithinPolygon))
            {
                var hitPose = hits[0].pose;
                GameObject labInstance = Instantiate(labPrefab, hitPose.position, hitPose.rotation);
                
                // --- THIS IS THE FIX ---

                // 1. Get the manager component from the prefab we just created
                ExperimentManager managerOnPrefab = labInstance.GetComponent<ExperimentManager>();
                
                // 2. Check if we actually found it
                if (managerOnPrefab != null)
                {
                    // 3. Call the correct function to start the experiment at step 0
                    managerOnPrefab.GoToStep(0); 
                }
                else
                {
                    Debug.LogError("The 'labPrefab' you are placing does NOT have an ExperimentManager script on it! Please add it.");
                }
                
                // --- END OF FIX ---
                
                labPlaced = true;
            }
        }
    }
}