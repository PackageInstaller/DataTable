using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[Serializable]
public class WardrobeRecipeThumb
{
	public string race = "";

	public string filename = "";

	public Sprite thumb;

	public WardrobeRecipeThumb()
	{
	}

	public WardrobeRecipeThumb(string n_race)
	{
		race = n_race;
	}

	public WardrobeRecipeThumb(string n_race, Sprite n_thumb)
	{
		race = n_race;
		filename = n_thumb.name;
		thumb = n_thumb;
	}
}
