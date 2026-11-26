using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EDamageType
{
	None,
	MeleePhysical,
	RangePhysical,
	MeleeMagic,
	RangeMagic,
	Heal,
	Real,
	Dot,
	Weakness,
	All,
	[Description("失序爆发")]
	StackOverLimit,
	Shield,
	Zero,
	[Description("玩法伤害")]
	Dummy
}
