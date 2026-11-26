using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueSettleType
{
	[Description("无")]
	None = -1,
	[Description("房间")]
	Room,
	[Description("肉鸽全局")]
	Rogue
}
