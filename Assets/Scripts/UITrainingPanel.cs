using TMPro;
using UnityEngine;

public class UITrainingPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text stepText;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private TMP_Text statusText;

    public void UpdateStep(int current, int total)
    {
        stepText.text = $"Paso {current} / {total}";
    }

    public void ShowInstruction(string message)
    {
        instructionText.text = message;
    }

    public void ShowStatus(string message)
    {
        statusText.text = message;
    }
}