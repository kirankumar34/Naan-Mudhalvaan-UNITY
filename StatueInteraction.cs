using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StatueInteraction : MonoBehaviour
{
    public GameObject infoPanel;
    public TextMeshProUGUI infoText;
    public Button[] answerButtons;

    void Start()
    {
        infoPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ShowInfo();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            infoPanel.SetActive(false);
        }
    }

    void ShowInfo()
    {
        infoPanel.SetActive(true);
        infoText.text = "🗿 Statue of Unity\nBuilt in honor of Sardar Vallabhbhai Patel.";

        string question = "\n\nWho built the Statue of Unity?";
        infoText.text += question;

        answerButtons[0].GetComponentInChildren<TextMeshProUGUI>().text = "Larsen & Toubro";
        answerButtons[1].GetComponentInChildren<TextMeshProUGUI>().text = "Infosys";
        answerButtons[2].GetComponentInChildren<TextMeshProUGUI>().text = "Tata Group";

        // Clear previous listeners
        foreach (Button btn in answerButtons)
            btn.onClick.RemoveAllListeners();

        answerButtons[0].onClick.AddListener(CorrectAnswer);
        answerButtons[1].onClick.AddListener(WrongAnswer);
        answerButtons[2].onClick.AddListener(WrongAnswer);
    }

    void CorrectAnswer()
    {
        infoText.text = "✅ Correct! Larsen & Toubro built the Statue of Unity.";
    }

    void WrongAnswer()
    {
        infoText.text = "❌ Incorrect. Try again!";
    }
}
