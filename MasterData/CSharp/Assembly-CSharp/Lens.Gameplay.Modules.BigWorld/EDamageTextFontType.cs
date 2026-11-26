using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EDamageTextFontType
{
	[Description("普攻")]
	Normal,
	[Description("暴击")]
	Crit,
	[Description("其他")]
	Other,
	[Description("加血")]
	Heal,
	[Description("免疫")]
	Immune,
	[Description("掉血")]
	Reduce,
	[Description("普攻Break")]
	BreakNormal,
	[Description("暴击Break")]
	BreakCrit,
	[Description("元素普攻")]
	NormalElement,
	[Description("元素Braak")]
	BreakElement,
	[Description("闪避")]
	Dodge,
	[Description("增益")]
	Gain,
	[Description("减益")]
	Reducebenefits,
	[Description("共鸣残响")]
	Reverberation,
	[Description("奇波普攻")]
	KiBoNormal,
	[Description("奇波暴击")]
	KiBoCrit,
	[Description("奇波普攻Break")]
	KiBoBreakNormal,
	[Description("奇波暴击Break")]
	KiBoBreakCrit
}
