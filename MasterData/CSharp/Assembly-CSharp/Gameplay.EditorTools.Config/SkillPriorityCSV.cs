using Lens.Gameplay.Tools;

namespace Gameplay.EditorTools.Config;

[CsvTable("skill_priority", CsvType.Designer)]
public class SkillPriorityCSV
{
	[CsvColumn(1, "技能ID", "int", "c", "")]
	public int skillId;

	[CsvColumn(4, "优先级", "float", "c", "")]
	public int priority;
}
