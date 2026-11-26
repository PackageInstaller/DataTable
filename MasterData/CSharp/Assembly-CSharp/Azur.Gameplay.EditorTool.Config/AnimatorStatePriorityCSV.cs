using Lens.Gameplay.Tools;

namespace Azur.Gameplay.EditorTool.Config;

[CsvTable("animator_state_priority", CsvType.Designer)]
public class AnimatorStatePriorityCSV
{
	[CsvColumn(1, "SN", "int", "c", "")]
	public int id;

	[CsvColumn(2, "Animator名", "string", "c", "")]
	public string animatorName;

	[CsvColumn(3, "状态名", "string", "c", "")]
	public string stateName;

	[CsvColumn(4, "优先级", "float", "c", "")]
	public int priority;
}
