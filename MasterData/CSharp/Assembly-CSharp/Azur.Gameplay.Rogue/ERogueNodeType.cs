using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueNodeType
{
	[Description("商店")]
	Shop,
	[Description("战斗")]
	Battle,
	[Description("休憩")]
	Rest,
	[Description("事件")]
	Event,
	[Description("随机")]
	Random,
	[Description("节点组")]
	Graph
}
