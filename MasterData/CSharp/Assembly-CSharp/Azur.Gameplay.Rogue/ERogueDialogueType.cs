using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueDialogueType
{
	[Description("NPC")]
	NpcDialogue = 1,
	[Description("玩家本身")]
	PlayerDialogue,
	[Description("旁白")]
	NarrationDialogue,
	[Description("事件")]
	EventDialogue
}
