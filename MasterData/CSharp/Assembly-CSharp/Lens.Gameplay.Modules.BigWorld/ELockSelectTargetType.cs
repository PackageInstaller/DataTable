using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ELockSelectTargetType
{
	[Description("随机目标")]
	Random,
	[Description("当前血量百分比最少者")]
	CurrentMinHpPercent,
	[Description("当前血量绝对值最少者")]
	CurrentMinHp,
	[Description("当前血量百分比最大者")]
	CurrentMaxHpPercent,
	[Description("当前血量绝对值最大者")]
	CurrentMaxHp,
	[Description("最近的敌人")]
	NearestTarget
}
