using System.ComponentModel;

namespace Azur.Gameplay.Rogue;

public enum ERogueModeType
{
	None,
	[Description("常驻")]
	Common,
	[Description("轮替")]
	Rotate
}
