using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

public static class WorldMapLvDifficultyContentUtil
{
	public static bool TryGetDifficultyRow(int mapId, int difficultLv, out TDWorldDifficultyCity row)
	{
		foreach (KeyValuePair<int, TDWorldDifficultyCity> item in TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance())
		{
			TDWorldDifficultyCity value = item.Value;
			if (value.mapid == mapId && value.difficultLv == difficultLv)
			{
				row = value;
				return true;
			}
		}
		row = default;
		return false;
	}

	public static int GetMinDifficultLv(int mapId)
	{
		int num = int.MaxValue;
		foreach (KeyValuePair<int, TDWorldDifficultyCity> item in TDBaseTable<TDWorldDifficultyCityTable, TDWorldDifficultyCity, int>.GetInstance())
		{
			TDWorldDifficultyCity value = item.Value;
			if (value.mapid == mapId && value.difficultLv < num)
			{
				num = value.difficultLv;
			}
		}
		if (num != int.MaxValue)
		{
			return num;
		}
		return -1;
	}

	public static HashSet<int> CollectGeneIdsFromDnaPoolList(List<int> dnaPoolList)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (dnaPoolList == null || dnaPoolList.Count == 0)
		{
			return hashSet;
		}
		TDPetDnapoolTable instance = TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetInstance();
		foreach (int dnaPool in dnaPoolList)
		{
			TDPetDnapool data = TDBaseTable<TDPetDnapoolTable, TDPetDnapool, int>.GetData(dnaPool, showErrorTips: false);
			if (data.id == dnaPool)
			{
				hashSet.Add(data.dna);
				continue;
			}
			foreach (KeyValuePair<int, TDPetDnapool> item in instance)
			{
				if (item.Value.dnaGroup == dnaPool)
				{
					hashSet.Add(item.Value.dna);
				}
			}
		}
		return hashSet;
	}

	public static List<int> ReadAddPetIds(TDWorldDifficultyCity tpl)
	{
		List<int> addPet = tpl.addPet;
		if (addPet == null || addPet.Count == 0)
		{
			return new List<int>();
		}
		return new List<int>(addPet);
	}

	public static bool TryGetPetDnaGene(int geneId, out TDPetDna dna)
	{
		dna = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData(geneId, showErrorTips: false);
		return dna.id == geneId;
	}

	public static string GetGeneDisplayName(int geneId)
	{
		if (TryGetPetDnaGene(geneId, out var dna))
		{
			return dna.name.value ?? string.Empty;
		}
		return geneId.ToString();
	}

	public static int GetGeneRarity(int geneId)
	{
		if (TryGetPetDnaGene(geneId, out var dna))
		{
			return dna.rarity;
		}
		return 0;
	}

	public static string GetPetSmallIconPath(int petId)
	{
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId, showErrorTips: false);
		if (data.id != petId)
		{
			return null;
		}
		string[] petIcon = data.petIcon;
		if (petIcon != null && petIcon.Length != 0 && !string.IsNullOrEmpty(petIcon[0]))
		{
			return petIcon[0];
		}
		petIcon = data.kiboCardIcon;
		if (petIcon != null && petIcon.Length != 0 && !string.IsNullOrEmpty(petIcon[0]))
		{
			return petIcon[0];
		}
		return null;
	}

	public static int PetAbilityRank(string langValue)
	{
		if (string.IsNullOrEmpty(langValue))
		{
			return 0;
		}
		return char.ToUpperInvariant(langValue.Trim().get_Chars(0)) switch
		{
			'C' => 1, 
			'B' => 2, 
			'A' => 3, 
			'S' => 4, 
			_ => 0, 
		};
	}
}
