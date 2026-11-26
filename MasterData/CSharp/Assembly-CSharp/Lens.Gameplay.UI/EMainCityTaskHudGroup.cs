using System;

namespace Lens.Gameplay.UI;

[Flags]
public enum EMainCityTaskHudGroup
{
	None = 0,
	MiniMap = 0x10,
	SkillAndOperation = 0x20,
	TaskTracking = 0x40,
	OtherMainUI = 0x80,
	All = MiniMap | SkillAndOperation | TaskTracking | OtherMainUI
}
