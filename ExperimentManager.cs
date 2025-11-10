using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[System.Serializable]
public class ExperimentStep
{
    [Header("Step Description")]
    public string stepName;

    [TextArea(3, 10)]
    public string instruction;
    public AudioClip voiceOverClip;

    [Header("Action & Animation")]
    public string animationTriggerName;
    public float animationLength;

    [Header("Button Logic")]
    public bool waitForPourButton;
    public bool waitForFilterButton;
    // e.g., public bool waitForHeatButton; 

    [Header("Flow Control")]
    public int nextStepIndex;
}


// --- MAIN CLASS ---
public class ExperimentManager : MonoBehaviour
{
    [Header("Core Components")]
    [Tooltip("Drag the GameObject that has your Animator component on it")]
    public Animator labAnimator;
    
    [Tooltip("Drag the GameObject that has your Audio Source for voice-overs")]
    public AudioSource voiceOverSource;
    
    [Tooltip("Drag your on-screen TextMeshPro UI element here")]
    public TextMeshProUGUI instructionText;

    [Header("Experiment Steps")]
    [Tooltip("Define all your experiment steps here, in order")]
    public ExperimentStep[] steps;

    private int currentStepIndex = 0;
    private bool isStepActive = true; 

    void Start()
    {
        if (labAnimator == null || voiceOverSource == null || instructionText == null)
        {
            Debug.LogError("EXPERIMENT MANAGER: A core component is missing! Please drag it in the Inspector.");
            return;
        }

        if (steps.Length == 0)
        {
            Debug.LogError("EXPERIMENT MANAGER: No steps have been defined!");
            return;
        }

        GoToStep(0);
    }

    public void GoToStep(int stepIndex)
    {
        if (stepIndex == -1 || stepIndex >= steps.Length)
        {
            instructionText.text = "Experiment Complete!";
            voiceOverSource.Stop();
            isStepActive = false;
            Debug.Log("Experiment Complete.");
            return;
        }

        isStepActive = true;
        currentStepIndex = stepIndex;
        ExperimentStep currentStep = steps[currentStepIndex];

        instructionText.text = currentStep.instruction;

        voiceOverSource.Stop();
        if (currentStep.voiceOverClip != null)
        {
            voiceOverSource.PlayOneShot(currentStep.voiceOverClip);
        }
    }

    // --- PUBLIC FUNCTIONS FOR YOUR BUTTONS ---

    public void OnPourButtonPress()
    {
        if (isStepActive && steps[currentStepIndex].waitForPourButton)
        {
            TriggerStepAction();
        }
        else
        {
            Debug.Log("Incorrect action.");
        }
    }

    public void OnFilterButtonPress()
    {
        if (isStepActive && steps[currentStepIndex].waitForFilterButton)
        {
            TriggerStepAction();
        }
        else
        {
            Debug.Log("Incorrect action.");
        }
    }

    // --- INTERNAL FUNCTIONS ---

    private void TriggerStepAction()
    {
        isStepActive = false; 

        ExperimentStep currentStep = steps[currentStepIndex];

        if (!string.IsNullOrEmpty(currentStep.animationTriggerName))
        {
            labAnimator.SetTrigger(currentStep.animationTriggerName);
        }

        StartCoroutine(WaitForAnimationAndAdvance(currentStep.animationLength, currentStep.nextStepIndex));
    }

    private IEnumerator WaitForAnimationAndAdvance(float waitTime, int nextStep)
    {
        yield return new WaitForSeconds(waitTime);
        GoToStep(nextStep);
    }
}