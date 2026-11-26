using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public class RandomAvatar
{
	public string RaceName;

	[Range(1f, 100f)]
	public int Chance = 1;

	public List<RandomColors> SharedColors;

	public List<RandomWardrobeSlot> RandomWardrobeSlots;

	public List<RandomDNA> RandomDna;

	public RaceData raceData;

	public PredefinedDNA GetRandomDNA()
	{
		PredefinedDNA predefinedDNA = new PredefinedDNA();
		foreach (RandomDNA item in RandomDna)
		{
			predefinedDNA.AddDNA(item.DnaName, UnityEngine.Random.Range(item.MinValue, item.MaxValue));
		}
		return predefinedDNA;
	}

	public Dictionary<string, List<RandomWardrobeSlot>> GetRandomSlots()
	{
		Dictionary<string, List<RandomWardrobeSlot>> dictionary = new Dictionary<string, List<RandomWardrobeSlot>>();
		foreach (RandomWardrobeSlot randomWardrobeSlot in RandomWardrobeSlots)
		{
			string slotName = randomWardrobeSlot.SlotName;
			if (!dictionary.ContainsKey(slotName))
			{
				dictionary.Add(slotName, new List<RandomWardrobeSlot>());
			}
			dictionary.get_Item(slotName).Add(randomWardrobeSlot);
		}
		return dictionary;
	}

	private List<RandomColors> GetColorListForRace(RaceData rc)
	{
		PackedRecipeBase.PackRecipe packRecipe = (rc.baseRaceRecipe as TextRecipe).PackedLoad(null);
		List<string> list = new List<string>();
		PackedRecipeBase.PackedOverlayColorDataV3[] fColors = packRecipe.fColors;
		foreach (PackedRecipeBase.PackedOverlayColorDataV3 packedOverlayColorDataV in fColors)
		{
			if (packedOverlayColorDataV.name.Trim() != "-")
			{
				list.Add(packedOverlayColorDataV.name);
			}
		}
		List<RandomColors> list2 = new List<RandomColors>();
		foreach (string item2 in list)
		{
			RandomColors item = new RandomColors(item2, null);
			list2.Add(item);
		}
		return list2;
	}

	public RandomAvatar(RaceData race)
	{
		raceData = race;
		RaceName = race.raceName;
		SharedColors = new List<RandomColors>();
		RandomWardrobeSlots = new List<RandomWardrobeSlot>();
		RandomDna = new List<RandomDNA>();
		SharedColors = GetColorListForRace(race);
	}
}
