using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESummonPointType
{
	[Description("施法者位置")]
	SelfPoint,
	[Description("技能目标位置")]
	SelectedPoint,
	[Description("技能目标位置点")]
	SkillTargetPoint,
	[Description("怪物组出生点")]
	MonsterGroupPoint,
	[Description("坐标变量")]
	RecordPosition
}
