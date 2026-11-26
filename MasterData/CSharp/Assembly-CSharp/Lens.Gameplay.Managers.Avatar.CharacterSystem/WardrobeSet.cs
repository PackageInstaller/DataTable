using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[Serializable]
public class WardrobeSet
{
	public string targetRace = "";

	public List<WardrobeSettings> wardrobeSet = new List<WardrobeSettings>();

	public WardrobeSet()
	{
	}

	public WardrobeSet(string race)
	{
		targetRace = race;
		wardrobeSet = new List<WardrobeSettings>();
	}

	public WardrobeSet(string race, List<WardrobeSettings> settings)
	{
		targetRace = race;
		wardrobeSet = settings;
	}
}
