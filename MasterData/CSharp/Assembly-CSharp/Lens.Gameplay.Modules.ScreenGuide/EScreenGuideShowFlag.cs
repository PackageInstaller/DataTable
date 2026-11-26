using System;

namespace Lens.Gameplay.Modules.ScreenGuide;

[Flags]
public enum EScreenGuideShowFlag
{
	None = 0,
	ShowDirection = 1,
	All = int.MaxValue
}
