using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementCountChangedEvent
{
	None,
	[Description("造成伤害次数")]
	CauseDmgCount,
	[Description("攻击次数")]
	AttackCount,
	[Description("受到伤害次数")]
	ReceiveDmgCount,
	[Description("技能使用次数")]
	SkillUseCount
}
