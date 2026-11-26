using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ESummonPositionType
{
	[Description("可重复随机")]
	RepeatableRandom,
	[Description("不可重复随机")]
	NonRepeatableRandom,
	[Description("线性")]
	Linear
}
