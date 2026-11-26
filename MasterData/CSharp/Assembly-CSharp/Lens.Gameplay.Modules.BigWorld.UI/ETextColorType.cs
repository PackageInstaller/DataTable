using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public enum ETextColorType
{
	[Description("攻击")]
	Attack = 0,
	[Description("被克制")]
	BeRestraint = 2,
	[Description("Break")]
	Break = 3,
	[Description("受伤")]
	Hit = 4,
	[Description("治疗")]
	Heath = 5,
	[Description("闪避")]
	Dodge = 6,
	[Description("免疫")]
	Immune = 7,
	[Description("增益")]
	Gain = 8,
	[Description("减益")]
	Reducebenefits = 9
}
