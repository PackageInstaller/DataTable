using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EEffectElementType
{
	[Description("击飞")]
	KnockUp = 1,
	[Description("击退")]
	KnockBack,
	[Description("改变动画")]
	RedirectAnimiation,
	[Description("切换技能")]
	SwitchSkill
}
