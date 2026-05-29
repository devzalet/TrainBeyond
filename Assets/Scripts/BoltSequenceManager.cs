using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class BoltSequenceManager : MonoBehaviour
{
    [SerializeField] private List<Bolt> sequence;
    public UITrainingPanel uiPanel;
    private int currentIndex;

    public Bolt CurrentTarget
    {
        get
        {
            if (currentIndex >= sequence.Count)
                return null;

            return sequence[currentIndex];
        }
    }

    private void Start()
    {
        uiPanel.UpdateStep(currentIndex + 1, sequence.Count);
        uiPanel.ShowInstruction("Apriete el perno resaltado realizando scroll con el mouse");
        foreach (Bolt bolt in sequence)
        {
            Bolt capturedBolt = bolt;

            capturedBolt.OnFullyTightened.AddListener(
                () => HandleBoltTightened(capturedBolt)
            );
        }

        HighlightCurrentBolt();
    }

    private void HandleBoltTightened(Bolt bolt)
    {
        
        if (bolt != CurrentTarget)
        {
            Debug.Log("Wrong Bolt!");
            uiPanel.ShowStatus("Tornillo incorrecto");
            StartCoroutine(HandleIncorrectSequence(bolt));

            return;
        }
        uiPanel.ShowStatus("Tornillo Correcto");
        Debug.Log("Correct Bolt!");

        bolt.ShowCorrectFeedback();

        currentIndex++;
        if (currentIndex >= sequence.Count)
        {
            CompleteSequence();
            return;
        }

        uiPanel.UpdateStep(currentIndex + 1, sequence.Count);
        HighlightCurrentBolt();
    }

    private void HighlightCurrentBolt()
    {
        foreach (Bolt bolt in sequence)
        {
            if (!bolt.IsFullyTightened)
            {
                bolt.SetVisualState(
                    BoltVisualState.Idle
                );
            }
        }

        if (CurrentTarget != null &&
            !CurrentTarget.IsFullyTightened)
        {
            CurrentTarget.SetVisualState(
                BoltVisualState.Target
            );
        }
    }
    private IEnumerator HandleIncorrectSequence(Bolt incorrectBolt)
    {
        incorrectBolt.ShowIncorrectFeedback();

        yield return new WaitForSeconds(1f);

        ResetSequence();
    }
    private void ResetSequence()
    {
        currentIndex = 0;

        foreach (Bolt bolt in sequence)
        {
            bolt.ResetBolt();
        }

        HighlightCurrentBolt();
        uiPanel.UpdateStep(currentIndex + 1, sequence.Count);
        uiPanel.ShowStatus(string.Empty);
        Debug.Log("Sequence Reset");

    }
    public bool IsCurrentBolt(Bolt bolt)
    {
        return bolt == CurrentTarget;
    }

    private void CompleteSequence()
    {
        uiPanel.ShowInstruction("Secuencia terminada");
        uiPanel.ShowStatus("Entrenamiento Completo");
        Debug.Log("Sequence Completed!");
    }
}