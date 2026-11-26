using System;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutsGroupEntry
{
	public string groupName;

	public EBottomGamepadCutsPosition position;

	public EBottomGamepadCutsPlatform platform;

	public BottomGamepadCutsEntry cutsEntry;

	public BottomGamepadCutsGroupOverride overrideFrom;
}
