using UnityEngine;

public class FuelPumpAssemblyManager : AssemblyProcedureManager
{
    public ToolHighlighter screwdriver;
    public ToolHighlighter spanner;
    public ToolHighlighter wrench;
    public ToolHighlighter paperTowel;
    public ToolHighlighter pliers;
    public ToolHighlighter vernierCalliper;
    public ToolHighlighter magnifyingGlass;
    public ToolHighlighter greaseCan;

    private static readonly string[] steps =
    {
        "Instruction:\nClean the exterior of the fuel feed pump.\n\nTool:\nPaper Towel\n\nTool Size:\n-",

        "Instruction:\nDisconnect the fuel inlet and outlet pipe fittings.\n\nTool:\nSpanner\n\nTool Size:\n14 mm",

        "Instruction:\nRemove the pump mounting bolts and detach the pump.\n\nTool:\nWrench\n\nTool Size:\n14 mm",

        "Instruction:\nOpen the pump housing carefully.\n\nTool:\nFlat Screwdriver\n\nTool Size:\nMedium",

        "Instruction:\nRemove the delivery valve spring and retaining clip.\n\nTool:\nNeedle Nose Pliers\n\nTool Size:\nStandard",

        "Instruction:\nInspect the plunger and delivery valve for scratches or wear.\n\nTool:\nMagnifying Glass\n\nTool Size:\n-",

        "Instruction:\nMeasure the plunger diameter.\n\nTool:\nVernier Caliper\n\nTool Size:\n0–150 mm",

        "Instruction:\nApply a thin layer of grease to the moving components before assembly.\n\nTool:\nGrease Can\n\nTool Size:\n-",

        "Instruction:\nReassemble the fuel feed pump and tighten all mounting bolts.\n\nTool:\nWrench\n\nTool Size:\n14 mm",

        "Fuel Feed Pump Overhaul Completed Successfully!\n\nThe pump has been dismantled, inspected, measured, lubricated, and reassembled successfully."
    };

    protected override string[] Steps => steps;

    protected override ToolHighlighter[] ProcedureTools => new[]
    {
        screwdriver, spanner, wrench, paperTowel, pliers, vernierCalliper, magnifyingGlass, greaseCan
    };

    protected override void HighlightToolForStep(int stepIndex)
    {
        switch(stepIndex)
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
                magnifyingGlass.Highlight();
                break;

            case 6:
                vernierCalliper.Highlight();
                break;

            case 7:
                greaseCan.Highlight();
                break;

            case 8:
                wrench.Highlight();
                break;
        }
    }
}
