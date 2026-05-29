// BoltSelector.cs

using UnityEngine;
using UnityEngine.InputSystem;

public class BoltSelector : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask boltLayer;

    private Bolt hoveredBolt;
    private Bolt selectedBolt;

    public Bolt SelectedBolt => selectedBolt;

    private void Update()
    {
        HandleHover();
        HandleSelection();
    }

    private void HandleHover()
    {
        Ray ray = cam.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, boltLayer))
        {
            Bolt bolt = hit.collider.GetComponentInParent<Bolt>();

            if (bolt != hoveredBolt)
            {
                ClearHover();

                hoveredBolt = bolt;

                if (hoveredBolt != selectedBolt &&
                    !hoveredBolt.IsFullyTightened)
                {
                    hoveredBolt.SetVisualState(
                        BoltVisualState.Hovered
                    );
                }
            }
        }
        else
        {
            ClearHover();
        }
    }

    private void HandleSelection()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (hoveredBolt == null)
            return;

        if (selectedBolt != null &&
            !selectedBolt.IsFullyTightened)
        {
            selectedBolt.SetVisualState(
                BoltVisualState.Idle
            );
        }

        selectedBolt = hoveredBolt;

        if (!selectedBolt.IsFullyTightened)
        {
            selectedBolt.SetVisualState(
                BoltVisualState.Selected
            );
        }

        Debug.Log($"Selected: {selectedBolt.name}");
    }

    private void ClearHover()
    {
        if (hoveredBolt != null &&
            hoveredBolt != selectedBolt &&
            !hoveredBolt.IsFullyTightened)
        {
            hoveredBolt.SetVisualState(
                BoltVisualState.Idle
            );
        }

        hoveredBolt = null;
    }
}