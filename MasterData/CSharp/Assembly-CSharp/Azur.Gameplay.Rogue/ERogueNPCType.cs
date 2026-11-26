using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueNPCType
{
	None,
	[Description("NPC事件")]
	NpcEvent,
	[Description("圣纹商店")]
	Carp,
	[Description("圣器商店")]
	Dragon
}
