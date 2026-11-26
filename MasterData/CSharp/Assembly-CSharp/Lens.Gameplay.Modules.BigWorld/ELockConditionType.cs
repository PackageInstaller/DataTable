using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum ELockConditionType
{
	[Description("默认锁定逻辑")]
	Default = -1,
	PreBreak,
	[Description("检测拥有指定元素的目标")]
	HasElement,
	[Description("角度优先锁定")]
	AnglePriority,
	[Description("范围内选取目标")]
	EntityInRange
}
