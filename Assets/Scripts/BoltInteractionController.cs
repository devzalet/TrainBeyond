using UnityEngine;

public class BoltInteractionController : MonoBehaviour
{
    [SerializeField] private BoltSelector selector;
    [SerializeField] private BoltSequenceManager sequenceManager;

    private void OnEnable()
    {
        InputReader.Instance.OnScroll += HandleScroll;
    }

    private void OnDisable()
    {
        InputReader.Instance.OnScroll -= HandleScroll;
    }

    private void HandleScroll(float value)
    {
        Debug.Log($"Scroll Value: {value}");

        Bolt bolt = selector.SelectedBolt;

        if (bolt == null)
        {
            Debug.Log("No selected bolt");
            return;
        }

        Debug.Log($"Selected Bolt: {bolt.name}");

        //if (!sequenceManager.IsCurrentBolt(bolt))
        //{
        //    Debug.Log("Wrong sequence bolt");
        //    //sequenceManager.uiPanel.ShowStatus("Tornillo incorrecto");
        //    return;
        //}

        Debug.Log("Calling Adjust");

        bolt.Adjust(value);
    }
}