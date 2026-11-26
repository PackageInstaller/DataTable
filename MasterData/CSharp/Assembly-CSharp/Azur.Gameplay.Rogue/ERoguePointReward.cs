using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERoguePointReward
{
	[Description("未完成")]
	Uncompleted,
	[Description("未领取")]
	Unclaimed,
	[Description("已领取")]
	Received
}
