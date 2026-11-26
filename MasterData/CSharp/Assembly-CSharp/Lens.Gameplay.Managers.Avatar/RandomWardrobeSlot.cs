using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class RandomWardrobeSlot
{
	public WardrobeRecipe WardrobeSlot;

	[Range(1f, 100f)]
	public int Chance = 1;

	public List<RandomColors> Colors;

	public string _slotName;

	public string SlotName
	{
		get
		{
			if (WardrobeSlot != null)
			{
				return WardrobeSlot.wardrobeSlot;
			}
			return _slotName;
		}
	}

	public RandomWardrobeSlot(WardrobeRecipe slot, string slotName)
	{
		Colors = new List<RandomColors>();
		WardrobeSlot = slot;
	}
}
