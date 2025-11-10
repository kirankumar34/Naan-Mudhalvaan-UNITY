using UnityEngine;
using TMPro; // Use TextMeshPro for better text rendering
using System.Collections.Generic;

/// <summary>
/// Main class for the AI Tour Guide.
/// Manages dialogue, exhibit information, and basic conversational logic.
/// </summary>
public class AITourGuide : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("The TextMeshPro UI element where the guide's dialogue will appear")]
    public TextMeshProUGUI guideDialogueText;

    // Private struct to hold information about each exhibit
    private struct ExhibitInfo
    {
        public string Title;
        public string Description;
        public string Artist;
        public int Year;
        public Dictionary<string, string> QandA; // For specific questions
    }

    // A simple database holding all exhibit information.
    // In a real project, this might be loaded from a JSON file or a database.
    private Dictionary<string, ExhibitInfo> exhibitDatabase;

    // The ID of the exhibit the user is currently looking at
    private string currentExhibitID = null;

    /// <summary>
    // Called by Unity when the script instance is being loaded.
    /// </summary>
    void Start()
    {
        InitializeDatabase();
        ShowWelcomeMessage();
    }

    /// <summary>
    /// Populates the exhibit database with sample data.
    /// </summary>
    void InitializeDatabase()
    {
        exhibitDatabase = new Dictionary<string, ExhibitInfo>
        {
            {
                "MonaLisa", new ExhibitInfo
                {
                    Title = "Mona Lisa",
                    Description = "The Mona Lisa is a half-length portrait painting by Italian artist Leonardo da Vinci. It is considered an archetypal masterpiece of the Italian Renaissance.",
                    Artist = "Leonardo da Vinci",
                    Year = 1506,
                    QandA = new Dictionary<string, string>
                    {
                        {"artist", "This masterpiece was painted by Leonardo da Vinci."},
                        {"who", "This masterpiece was painted by Leonardo da Vinci."},
                        {"when", "It was painted between 1503 and 1506."},
                        {"year", "It was painted between 1503 and 1506."},
                        {"style", "It's a prime example of the High Renaissance style."}
                    }
                }
            },
            {
                "StarryNight", new ExhibitInfo
                {
                    Title = "The Starry Night",
                    Description = "The Starry Night is an oil-on-canvas painting by the Dutch Post-Impressionist painter Vincent van Gogh. Painted in June 1889, it depicts the view from his asylum room window.",
                    Artist = "Vincent van Gogh",
                    Year = 1889,
                    QandA = new Dictionary<string, string>
                    {
                        {"artist", "This was painted by the Dutch artist Vincent van Gogh."},
                        {"who", "This was painted by the Dutch artist Vincent van Gogh."},
                        {"when", "Van Gogh painted this in June 1889."},
                        {"year", "Van Gogh painted this in June 1889."},
                        {"style", "It is a key work of Post-Impressionism."}
                    }
                }
            },
            // --- Add more exhibits here ---
            {
                "TRex", new ExhibitInfo
                {
                    Title = "Tyrannosaurus Rex",
                    Description = "This T-Rex skeleton, nicknamed 'Thunder,' is one of the most complete specimens ever found. The Tyrannosaurus Rex lived during the late Cretaceous period.",
                    Artist = "N/A (Fossil)",
                    Year = -66000000, // Approx 66 million years ago
                    QandA = new Dictionary<string, string>
                    {
                        {"diet", "The T-Rex was a carnivore, likely an apex predator."},
                        {"food", "The T-Rex was a carnivore, likely an apex predator."},
                        {"when", "It lived around 68 to 66 million years ago."},
                        {"era", "It lived during the late Cretaceous period."}
                    }
                }
            }
        };
    }

    /// <summary>
    /// Displays a generic welcome message when the museum scene loads.
    /// </summary>
    public void ShowWelcomeMessage()
    {
        UpdateDialogue("Welcome to the virtual museum! Click on any exhibit to learn more about it. You can also ask me questions!");
        currentExhibitID = null;
    }

    /// <summary>
    /// This public method is called by ExhibitInteractor scripts when an exhibit is clicked.
    /// It sets the guide's context to that exhibit and displays its main description.
    /// </summary>
    /// <param name="exhibitID">The unique identifier for the exhibit (must match a key in the database).</param>
    public void OnExhibitClicked(string exhibitID)
    {
        if (exhibitDatabase.ContainsKey(exhibitID))
        {
            currentExhibitID = exhibitID;
            ExhibitInfo info = exhibitDatabase[exhibitID];
            UpdateDialogue($"This is '{info.Title}'. {info.Description} What would you like to know about it?");
        }
        else
        {
            Debug.LogWarning($"Exhibit ID '{exhibitID}' not found in database.");
            UpdateDialogue("I'm sorry, I don't have any information on that exhibit.");
        }
    }

    /// <summary>
    /// This method is called when the user submits a question (e.g., from a UI input field).
    /// It attempts to answer the question based on the current exhibit context.
    /// </summary>
    /// <param name="question">The question text from the user.</param>
    public void AskQuestion(string question)
    {
        if (string.IsNullOrEmpty(currentExhibitID))
        {
            UpdateDialogue("Please select an exhibit first by clicking on it.");
            return;
        }

        if (string.IsNullOrEmpty(question))
        {
            UpdateDialogue("Please ask a full question.");
            return;
        }

        // --- Basic AI/NLP Logic ---
        // This is a simple, rule-based "AI". For a true AI guide, you would
        // replace this section with an API call to a conversational AI model
        // like Google's Gemini, passing the question and exhibit context.

        string response = FindAnswer(currentExhibitID, question.ToLower());
        UpdateDialogue(response);
    }

    /// <summary>
    /// A simple keyword-matching function to find an answer.
    /// </summary>
    private string FindAnswer(string exhibitID, string question)
    {
        if (!exhibitDatabase.ContainsKey(exhibitID))
        {
            return "I'm not sure which exhibit we're talking about. Please click on one.";
        }

        ExhibitInfo info = exhibitDatabase[exhibitID];

        // Check our simple Q&A dictionary for keywords
        foreach (var qaPair in info.QandA)
        {
            if (question.Contains(qaPair.Key))
            {
                return qaPair.Value;
            }
        }

        // --- Placeholder for a real AI API call ---
        // if (no_simple_answer_found) {
        //   string context = $"Exhibit: {info.Title}. Description: {info.Description}.";
        //   string fullPrompt = $"Context: {context} User Question: {question}";
        //   string aiResponse = await CallMyAIApi(fullPrompt);
        //   return aiResponse;
        // }
        
        // Default fallback response
        return "I'm sorry, I don't have a specific answer for that. I can tell you that " + info.Description;
    }


    /// <summary>
    /// Updates the dialogue text on the screen.
    /// </summary>
    /// <param name="text">The text to display.</param>
    private void UpdateDialogue(string text)
    {
        if (guideDialogueText != null)
        {
            guideDialogueText.text = text;
        }
        else
        {
            Debug.LogError("Guide Dialogue Text component is not assigned in the Inspector!");
        }
    }
}