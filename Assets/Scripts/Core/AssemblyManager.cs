using UnityEngine;
using TMPro;
using System.Collections;

public class AssemblyManager : AssemblyProcedureManager
{
    public GameObject inspectionPanel;

    public GameObject startScanButton;
    public GameObject continueButton;

    public TMP_Text inspectionStatusText;

    public GameObject gear;

    public ToolHighlighter socketWrench;
    public ToolHighlighter screwdriver;
    public ToolHighlighter pliers;
    public ToolHighlighter paperTowel;
    public ToolHighlighter feelerGauge;
    public ToolHighlighter vernierCalliper;
    public ToolHighlighter flashlight;
    public ToolHighlighter greaseCan;

    private static readonly string[] steps =
    {
        "Instruction:\nClean the exterior of the oil pump before dismantling.\n\nTool:\nPaper Towel\n\nTool Size:\n-",

        "Instruction:\nRemove the oil pump cover bolts.\n\nTool:\nSocket Wrench\n\nTool Size:\n13 mm",

        "Instruction:\nCarefully lift the oil pump cover without damaging the gasket.\n\nTool:\nFlat Screwdriver\n\nTool Size:\nMedium",

        "Instruction:\nRemove the pressure relief valve spring and plunger.\n\nTool:\nNeedle Nose Pliers\n\nTool Size:\nStandard",

        "Instruction:\nMeasure the gear end clearance.\n\nTool:\nFeeler Gauge\n\nTool Size:\n0.05–1.00 mm",

        "Instruction:\nMeasure the inner and outer gear thickness.\n\nTool:\nVernier Caliper\n\nTool Size:\n0–150 mm",

        "Instruction:\nInspect the gear teeth and pump housing for wear or scoring.\n\nTool:\nFlashlight\n\nTool Size:\n-",

        "Instruction:\nApply fresh grease to the gears before reassembly.\n\nTool:\nGrease Can\n\nTool Size:\n-",

        "Instruction:\nReassemble the oil pump and tighten the cover bolts.\n\nTool:\nSocket Wrench\n\nTool Size:\n13 mm",

        "Oil Pump Overhaul Completed Successfully!\n\nThe oil pump has been dismantled, inspected, measured, lubricated, and reassembled successfully."
    };

    protected override void Start()
    {
        base.Start();

        inspectionPanel.SetActive(false);
        gear.SetActive(false);
        continueButton.SetActive(false);
        startScanButton.SetActive(true);
        inspectionStatusText.text = "Status\n\nWaiting for scan...";
    }

    protected override string[] Steps => steps;

    protected override ToolHighlighter[] ProcedureTools => new[]
    {
        socketWrench, screwdriver, pliers, paperTowel, feelerGauge, vernierCalliper, flashlight, greaseCan
    };

    protected override void HighlightToolForStep(int stepIndex)
    {
        switch(stepIndex)
        {
            case 0:
                paperTowel.Highlight();
                break;

            case 1:
                socketWrench.Highlight();
                break;

            case 2:
                screwdriver.Highlight();
                break;

            case 3:
                pliers.Highlight();
                break;

            case 4:
                feelerGauge.Highlight();
                break;

            case 5:
                vernierCalliper.Highlight();
                break;

            case 6:
                flashlight.Highlight();
                break;

            case 7:
                greaseCan.Highlight();
                break;

            case 8:
                socketWrench.Highlight();
                break;
        }
    }

    protected override bool HandleStepEntered(int stepIndex)
    {
        if (stepIndex != 6)
        {
            return false;
        }

        ShowInspection();
        return true;
    }

    public void StartAIScan()
    {
        StartCoroutine(GearScanRoutine());
    }

    IEnumerator GearScanRoutine()
    {
        startScanButton.SetActive(false);

        inspectionStatusText.text =
            "Scanning Gear...\n\nAnalyzing wear pattern...";

        float timer = 0f;
        while (timer < 3f)
        {
            timer += Time.deltaTime;
            gear.transform.Rotate(0, 80f * Time.deltaTime, 0);
            yield return null;
        }

        inspectionStatusText.text =
            "AI INSPECTION REPORT\n\n" +
            "Component : Oil Pump Gear\n" +
            "Status : FAULT DETECTED\n" +
            "Fault : Gear Tooth Wear\n" +
            "Confidence : 98%\n" +
            "Recommendation : Replace Gear";

        continueButton.SetActive(true);
    }

    void ShowInspection()
    {
        instructionPanel.SetActive(false);
        inspectionPanel.SetActive(true);
        gear.SetActive(true);

        inspectionStatusText.text =
            "AI Inspection Required\n\nPress START AI SCAN to begin.";

        startScanButton.SetActive(true);
        continueButton.SetActive(false);
    }

    public void ContinueInspection()
    {
        inspectionPanel.SetActive(false);
        gear.SetActive(false);
        instructionPanel.SetActive(true);

        UpdateUI();
    }
}
