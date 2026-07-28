using UnityEngine;
using TMPro;

public class AssemblyManager : MonoBehaviour {
    public TMP_Text stepText;
    public TMP_Text instructionText;

    public GameObject startPanel;
    public GameObject instructionPanel;

    public ToolHighlighter socketWrench;
    public ToolHighlighter screwdriver;
    public ToolHighlighter gearPuller;
    public ToolHighlighter flashlight;

    private int currentStep = 0;

    string[] steps = {
        "Instruction:\nRemove Cover Bolts\n\nTool:\nSocket Wrench\n\nTool Size:\n13 mm",

        "Instruction:\nRemove Front Cover\n\nTool:\nFlat Screwdriver\n\nTool Size:\nMedium",

        "Instruction:\nRemove Gear\n\nTool:\nGear Puller\n\nTool Size:\nSmall",

        "Instruction:\nInspect Bearings\n\nTool:\nFlashlight\n\nTool Size:\n-",

        "Instruction:\nReassemble Oil Pump\n\nTool:\nSocket Wrench\n\nTool Size:\n13 mm"
    };

    void Start()
    {
        startPanel.SetActive(true);
        instructionPanel.SetActive(false);
    }

    public void NextStep() {
        if (currentStep < steps.Length - 1) {
            currentStep++;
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
        socketWrench.RemoveHighlight();
        screwdriver.RemoveHighlight();
        gearPuller.RemoveHighlight();
        flashlight.RemoveHighlight();
    }

    void UpdateUI()
    {
        stepText.text = "Step " + (currentStep + 1) + " / " + steps.Length;
        instructionText.text = steps[currentStep];

        ResetHighlights();

        switch (currentStep)
        {
            case 0:
                socketWrench.Highlight();
                break;

            case 1:
                screwdriver.Highlight();
                break;

            case 2:
                gearPuller.Highlight();
                break;

            case 3:
                flashlight.Highlight();
                break;

            case 4:
                socketWrench.Highlight();
                break;
        }
    }
}