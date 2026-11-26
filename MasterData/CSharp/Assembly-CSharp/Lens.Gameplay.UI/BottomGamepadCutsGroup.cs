using System;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutsGroup
{
	public string groupName;

	public BottomGamepadCutsConfig leftConfig;

	public BottomGamepadCutsConfig centerConfig;

	public BottomGamepadCutsConfig rightConfig;
}
