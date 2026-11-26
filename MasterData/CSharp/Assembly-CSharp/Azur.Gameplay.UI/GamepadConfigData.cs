using System.Collections.Generic;

namespace Azur.Gameplay.UI;

public struct GamepadConfigData
{
	public Dictionary<string, GamepadPageConfig> virtualCursorPages { get; set; }

	public List<string> ignorePages { get; set; }
}
