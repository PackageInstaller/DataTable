using Lens.Gameplay.Tools;

namespace Lens.Gameplay.Managers;

[CsvTable("battletemp/entity_sample_info", CsvType.Normal)]
public class EntitySampleInfoCSV
{
	[CsvColumn(1, "configId", "int", "C", "")]
	public int configId;

	[CsvColumn(2, "是否战斗中", "boolean", "C", "")]
	public int inBattle;

	[CsvColumn(3, "动画状态机名称", "string", "C", "")]
	public string animatorControllerName;

	[CsvColumn(4, "state名称", "string", "C", "")]
	public string stateName;

	[CsvColumn(5, "技能Id", "int", "C", "")]
	public int skillId;

	[CsvColumn(6, "entityType", "string", "C", "")]
	public string entityType;

	[CsvColumn(7, "overrideTypeId", "int", "C", "")]
	public int overrideTypeId;
}
