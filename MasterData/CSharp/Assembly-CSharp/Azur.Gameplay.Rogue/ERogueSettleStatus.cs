using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueSettleStatus
{
	[Description("无")]
	None = -1,
	[Description("失败")]
	Fail,
	[Description("成功")]
	Victory
}
