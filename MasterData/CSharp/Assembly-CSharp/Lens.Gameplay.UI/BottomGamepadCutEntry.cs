using System;

namespace Lens.Gameplay.UI;

[Serializable]
public struct BottomGamepadCutEntry
{
	public string cutName;

	public BottomGamepadActionEntry[] inputActionEntries;

	public string key;

	public EBottomGamepadCutSeparator[] separators;
}
