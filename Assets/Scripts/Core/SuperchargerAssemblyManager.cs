using UnityEngine;

public class SuperchargerAssemblyManager : AssemblyProcedureManager
{
    public ToolHighlighter screwdriver;
    public ToolHighlighter spanner;
    public ToolHighlighter mallet;
    public ToolHighlighter paperTowel;
    public ToolHighlighter pliers;
    public ToolHighlighter vernierCalliper;
    public ToolHighlighter feelerGauge;
    public ToolHighlighter magnifyingGlass;
    public ToolHighlighter greaseCan;

    private static readonly string[] steps =
    {
        "Instruction:\nClean the exterior of the supercharger before dismantling.\n\nTool:\nPaper Towel\n\nTool Size:\n-",

        "Instruction:\nRemove the mounting bolts securing the supercharger.\n\nTool:\nSpanner\n\nTool Size:\n14 mm",

        "Instruction:\nSeparate the housing carefully without damaging the mating surfaces.\n\nTool:\nSoft Mallet\n\nTool Size:\nSmall",

        "Instruction:\nRemove the rotor retaining clips.\n\nTool:\nNeedle Nose Pliers\n\nTool Size:\nStandard",

        "Instruction:\nInspect the rotor blades for cracks, chips, or wear.\n\nTool:\nMagnifying Glass\n\nTool Size:\n-",

        "Instruction:\nMeasure the rotor shaft diameter.\n\nTool:\nVernier Caliper\n\nTool Size:\n0–150 mm",

        "Instruction:\nMeasure the rotor-to-housing clearance.\n\nTool:\nFeeler Gauge\n\nTool Size:\n0.05–1.00 mm",

        "Instruction:\nApply fresh grease to the rotor bearings before assembly.\n\nTool:\nGrease Can\n\nTool Size:\n-",

        "Instruction:\nReinstall the inspection cover and complete assembly.\n\nTool:\nFlat Screwdriver\n\nTool Size:\nMedium",

        "Supercharger Overhaul Completed Successfully!\n\nThe housing, rotor, bearings, and clearances have been inspected and the supercharger has been reassembled successfully."
    };

    protected override string[] Steps => steps;

    protected override ToolHighlighter[] ProcedureTools => new[]
    {
        screwdriver, spanner, mallet, paperTowel, pliers, vernierCalliper, feelerGauge, magnifyingGlass, greaseCan
    };

    protected override void HighlightToolForStep(int stepIndex)
    {
        switch (stepIndex)
        {
            case 0:
                paperTowel.Highlight();
                break;

            case 1:
                spanner.Highlight();
                break;

            case 2:
                mallet.Highlight();
                break;

            case 3:
                pliers.Highlight();
                break;

            case 4:
                magnifyingGlass.Highlight();
                break;

            case 5:
                vernierCalliper.Highlight();
                break;

            case 6:
                feelerGauge.Highlight();
                break;

            case 7:
                greaseCan.Highlight();
                break;

            case 8:
                screwdriver.Highlight();
                break;
        }
    }
}
