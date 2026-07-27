using UnityEngine;
using TMPro;

public class AssemblyManager : MonoBehaviour
{
    public TMP_Text stepText;
    public TMP_Text instructionText;

    private int currentStep = 0;

    string[] steps =
    {
        "Instruction:\nRemove Cover Bolts\n\nTool:\nSocket Wrench\n\nTool Size:\n13 mm",

        "Instruction:\nRemove Front Cover\n\nTool:\nFlat Screwdriver\n\nTool Size:\nMedium",

        "Instruction:\nRemove Gear\n\nTool:\nGear Puller\n\nTool Size:\nSmall",

        "Instruction:\nInspect Bearings\n\nTool:\nFlashlight\n\nTool Size:\n-",

        "Instruction:\nReassemble Oil Pump\n\nTool:\nSocket Wrench\n\nTool Size:\n13 mm"
    };

    void Start()
    {
        UpdateUI();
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
        if(currentStep > 0)
        {
            currentStep--;
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        stepText.text = "Step " + (currentStep + 1) + " / " + steps.Length;
        instructionText.text = steps[currentStep];
    }
}