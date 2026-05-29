// Bolt.cs

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public enum BoltVisualState
{
    Idle,
    Hovered,
    Selected,
    Target,
    Correct,
    Incorrect,
    Completed
}

public class Bolt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform nut;
    [SerializeField] private Transform tightenedPoint;

    [Header("Renderers")]
    [SerializeField] private Renderer[] renderers;

    [Header("Materials")]
    [SerializeField] private Material idleMat;
    [SerializeField] private Material hoverMat;
    [SerializeField] private Material selectedMat;
    [SerializeField] private Material targetMat;
    [SerializeField] private Material correctMat;
    [SerializeField] private Material incorrectMat;
    [SerializeField] private Material completedMat;

    [Header("Settings")]
    [SerializeField] private float maxRotation = 1440f;
    [SerializeField] private float tightenSpeed = 0.2f;

    [Header("Runtime")]
    [Range(0f, 1f)]
    [SerializeField] private float tightness;
    private Vector3 initialLocalPos;
    private Quaternion initialLocalRot;

    public UnityEvent<float> OnTightnessChanged;
    public UnityEvent OnFullyTightened;

    private bool fullyTightened;

    public float Tightness => tightness;

    public bool IsFullyTightened => tightness >= 1f;

    private void Start()
    {
        GetComponentes();
        SetVisualState(BoltVisualState.Idle);
        UpdateVisuals();
    }

    private void GetComponentes()
    {
        nut = this.transform.GetChild(0).transform;
        tightenedPoint= this.transform.GetChild(1).transform;
        initialLocalPos = nut.localPosition;
        initialLocalRot = nut.localRotation;
    }
    public void ResetBolt()
    {
        StopAllCoroutines();

        fullyTightened = false;

        tightness = 0f;

        nut.localPosition = initialLocalPos;
        nut.localRotation = initialLocalRot;

        SetVisualState(BoltVisualState.Idle);
    }
    public void Adjust(float delta)
    {
        Debug.Log($"Adjusting {name} : {delta}");
        if (IsFullyTightened)
            return;

        tightness += delta * tightenSpeed;
        tightness = Mathf.Clamp01(tightness);

        UpdateVisuals();

        OnTightnessChanged?.Invoke(tightness);

        if (!fullyTightened && tightness >= 1f)
        {
            fullyTightened = true;

            SetVisualState(BoltVisualState.Completed);

            OnFullyTightened?.Invoke();
        }
    }

    private void UpdateVisuals()
    {
        float rotation = tightness * maxRotation;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, rotation);

        nut.localRotation = Quaternion.Slerp(
            nut.localRotation,
            targetRotation,
            Time.deltaTime * 15f
        );

        Vector3 targetPos = Vector3.Lerp(Vector3.zero, tightenedPoint.localPosition, tightness);

        nut.localPosition = Vector3.Lerp(
            nut.localPosition,
            targetPos,
            Time.deltaTime * 15f
        );
    }

    public void SetVisualState(BoltVisualState state)
    {
        Material targetMaterial = idleMat;

        switch (state)
        {
            case BoltVisualState.Hovered:
                targetMaterial = hoverMat;
                break;

            case BoltVisualState.Selected:
                targetMaterial = selectedMat;
                break;

            case BoltVisualState.Target:
                targetMaterial = targetMat;
                break;

            case BoltVisualState.Correct:
                targetMaterial = correctMat;
                break;

            case BoltVisualState.Incorrect:
                targetMaterial = incorrectMat;
                break;

            case BoltVisualState.Completed:
                targetMaterial = completedMat;
                break;
        }

        foreach (Renderer rend in renderers)
        {
            rend.material = targetMaterial;
        }
    }

    public void ShowCorrectFeedback()
    {
        StartCoroutine(CorrectFeedbackRoutine());
    }

    public void ShowIncorrectFeedback()
    {
        StartCoroutine(IncorrectFeedbackRoutine());
    }

    private IEnumerator CorrectFeedbackRoutine()
    {
        SetVisualState(BoltVisualState.Correct);

        yield return new WaitForSeconds(0.5f);

        SetVisualState(BoltVisualState.Completed);
    }

    private IEnumerator IncorrectFeedbackRoutine()
    {
        SetVisualState(BoltVisualState.Incorrect);

        yield return new WaitForSeconds(1f);

        if (!IsFullyTightened)
        {
            SetVisualState(BoltVisualState.Idle);
        }
    }
}