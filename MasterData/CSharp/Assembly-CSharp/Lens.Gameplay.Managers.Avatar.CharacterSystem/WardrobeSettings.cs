using System;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[Serializable]
public class WardrobeSettings
{
	public string slot;

	public string recipe;

	public WardrobeSettings()
	{
	}

	public WardrobeSettings(string _slot, string _recipe)
	{
		slot = _slot;
		recipe = _recipe;
	}
}
