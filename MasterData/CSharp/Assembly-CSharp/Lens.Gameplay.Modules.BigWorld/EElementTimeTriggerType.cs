using System.ComponentModel;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EElementTimeTriggerType
{
	[Description("倒计时触发")]
	TimerEvent = 0,
	[Description("循环倒计时触发")]
	LoopEvent = 1,
	None = 1000
}
