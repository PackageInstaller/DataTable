using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESummonCountType
{
	[Description("按相同技能或元素统计")]
	SkillOrElement,
	[Description("按召唤物Id统计")]
	SummonId,
	[Description("根据召唤临时数据")]
	SummonTempData
}
