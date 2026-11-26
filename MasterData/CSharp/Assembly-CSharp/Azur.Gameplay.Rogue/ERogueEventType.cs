using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueEventType
{
	[Description("普通事件")]
	Normal = 1,
	[Description("惊喜事件")]
	Surprise
}
