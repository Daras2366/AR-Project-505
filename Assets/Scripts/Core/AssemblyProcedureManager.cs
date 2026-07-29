using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Shared UI and navigation flow for component assembly procedures.
/// Concrete managers provide their instructions and tool mapping.
/// </summary>
public abstract class AssemblyProcedureManager : MonoBehaviour
{
    private CanvasGroupFader startFader;
    private CanvasGroupFader instructionFader;

    // These remain public to preserve the existing Unity inspector assignments.
    public TMP_Text stepText;
    public TMP_Text instructionText;
    public GameObject startPanel;
    public GameObject instructionPanel;

    private int currentStep;

    protected abstract string[] Steps { get; }
    protected abstract ToolHighlighter[] ProcedureTools { get; }

    protected virtual void Start()
    {
        startFader = startPanel.GetComponent<CanvasGroupFader>();
        instructionFader = instructionPanel.GetComponent<CanvasGroupFader>();

        instructionPanel.SetActive(false);
        startPanel.SetActive(true);

        startFader.FadeIn();
    }

    public void NextStep()
    {
        if (currentStep >= Steps.Length - 1)
        {
            return;
        }

        currentStep++;

        if (!HandleStepEntered(currentStep))
        {
            UpdateUI();
        }
    }

    public void PreviousStep()
    {
        if (currentStep <= 0)
        {
            return;
        }

        currentStep--;
        UpdateUI();
    }

    public void StartProcedure()
    {
        StartCoroutine(BeginProcedure());
    }

    private IEnumerator BeginProcedure()
    {
        startFader.FadeOut();

        yield return new WaitForSeconds(0.3f);

        instructionPanel.SetActive(true);
        instructionFader.FadeIn();

        currentStep = 0;
        UpdateUI();
    }

    protected virtual bool HandleStepEntered(int stepIndex)
    {
        return false;
    }

    protected void UpdateUI()
    {
        stepText.text = "Step " + (currentStep + 1) + " / " + Steps.Length;
        instructionText.text = Steps[currentStep];

        ResetHighlights();
        HighlightToolForStep(currentStep);
    }

    protected void ResetHighlights()
    {
        foreach (ToolHighlighter tool in ProcedureTools)
        {
            if (tool != null)
            {
                tool.RemoveHighlight();
            }
        }
    }

    protected abstract void HighlightToolForStep(int stepIndex);
}
