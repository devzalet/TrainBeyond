using UnityEngine;
using UnityEngine.InputSystem;
using System;

[DefaultExecutionOrder(-100)]
public class InputReader : MonoBehaviour
{
    public static InputReader Instance;

    public event Action<float> OnScroll;

    private PlayerInputActions actions;

    private void Awake()
    {
        Instance = this;

        actions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        actions.Enable();

        actions.Player.Scroll.performed += HandleScroll;
    }

    private void OnDisable()
    {
        actions.Player.Scroll.performed -= HandleScroll;

        actions.Disable();
    }

    private void HandleScroll(InputAction.CallbackContext ctx)
    {
        Debug.Log("SCROLL DETECTED");
        Vector2 value = ctx.ReadValue<Vector2>();

        OnScroll?.Invoke(value.y);
    }
}