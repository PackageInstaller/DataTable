using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueHandBook
{
	[Description("")]
	None,
	[Description("圣器图鉴")]
	DragonHandBook,
	[Description("剧情图鉴")]
	EventHandBook,
	[Description("积分奖励")]
	PointsRewards
}
