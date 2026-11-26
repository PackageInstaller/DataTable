using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueDialogueEvent
{
	[Description("默认对话")]
	None = 0,
	[Description("选择对话")]
	Dialogue = 1,
	[Description("对话事件")]
	DialogueEvent = 99
}
