using System;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class RandomColors
{
	public string ColorName;

	public SharedColorTable ColorTable;

	public RandomColors(string name, SharedColorTable sct)
	{
		ColorName = name;
		ColorTable = sct;
	}

	public RandomColors(RandomWardrobeSlot rws)
	{
	}
}
