using UnityEngine;
using TMPro;

public class FuelPumpAssemblyManager : MonoBehaviour
{
    public TMP_Text stepText;
    public TMP_Text instructionText;

    public GameObject startPanel;
    public GameObject instructionPanel;

    public ToolHighlighter screwdriver;
    public ToolHighlighter spanner;
    public ToolHighlighter wrench;
    public ToolHighlighter hammer;
    public ToolHighlighter paperTowel;
    public ToolHighlighter pliers;
    public ToolHighlighter vernierCalliper;

    private int currentStep = 0;

    string[] steps =
    {
        "Instruction:\nClean the exterior of the fuel feed pump using a paper towel.\n\nTool:\nPaper Towel\n\nTool Size:\n-",

        "Instruction:\nLoosen the fuel line connections and mounting bolts.\n\nTool:\nSpanner\n\nTool Size:\n14 mm",

        "Instruction:\nRemove the remaining mounting bolts and detach the pump.\n\nTool:\nWrench\n\nTool Size:\n14 mm",

        "Instruction:\nRemove the pump cover carefully.\n\nTool:\nFlat Screwdriver\n\nTool Size:\nMedium",

        "Instruction:\nRemove retaining clips and small internal components.\n\nTool:\nNeedle Nose Pliers\n\nTool Size:\nStandard",

        "Instruction:\nGently tap the housing to loosen stuck parts.\n\nTool:\nSoft Hammer\n\nTool Size:\nSmall",

        "Instruction:\nMeasure the plunger and shaft dimensions for wear inspection.\n\nTool:\nVernier Caliper\n\nTool Size:\n0–150 mm",

        "Fuel Feed Pump Overhaul Completed Successfully!\n\nThe pump has been cleaned, dismantled, inspected, measured, and is ready for installation."
    };

    void Start()
    {
        startPanel.SetActive(true);
        instructionPanel.SetActive(false);
    }

    public void NextStep()
    {
        if (currentStep < steps.Length - 1)
        {
            currentStep++;
            UpdateUI();
        }
    }

    public void PreviousStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            UpdateUI();
        }
    }

    public void StartProcedure()
    {
        startPanel.SetActive(false);
        instructionPanel.SetActive(true);

        currentStep = 0;
        UpdateUI();
    }

    void ResetHighlights()
    {
        screwdriver.RemoveHighlight();
        spanner.RemoveHighlight();
        wrench.RemoveHighlight();
        hammer.RemoveHighlight();
        paperTowel.RemoveHighlight();
        pliers.RemoveHighlight();
        vernierCalliper.RemoveHighlight();
    }

    void UpdateUI()
    {
        stepText.text = "Step " + (currentStep + 1) + " / " + steps.Length;
        instructionText.text = steps[currentStep];

        ResetHighlights();

        switch (currentStep)
        {
            case 0:
                paperTowel.Highlight();
                break;

            case 1:
                spanner.Highlight();
                break;

            case 2:
                wrench.Highlight();
                break;

            case 3:
                screwdriver.Highlight();
                break;

            case 4:
                pliers.Highlight();
                break;

            case 5:
                hammer.Highlight();
                break;

            case 6:
                vernierCalliper.Highlight();
                break;
        }
    }
}