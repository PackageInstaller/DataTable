using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESpecialElementType
{
	Endure = 1,
	Banish,
	Vitals,
	Hensin,
	LockHp,
	LockBreak,
	LockSp,
	[Description("最近调谐变化")]
	Resonance,
	[Description("随机属性调谐")]
	RandomStackElement,
	[Description("切换状态参数")]
	ChangeStateParameter,
	[Description("打击力修正")]
	ModifyInterruptPriority
}
