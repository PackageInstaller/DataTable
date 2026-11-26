using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetCustomizedTable : TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>
{
	protected override string tableName => "pet_customized";

	protected override string fingerprint => "a4bc629bba7818eca4dc4522f9b4fbfe";

	public static (int specialColor, int starColor, int isFlash) ResolvePetCustomizedVariant(int id)
	{
		TDPetCustomized data = TDBaseTable<TDPetCustomizedTable, TDPetCustomized, int>.GetData(id);
		int petId = data.petId;
		int item = 0;
		int item2 = 0;
		int item3 = 0;
		List<List<int>> colorParam = data.colorParam;
		List<int> petSpecial = TDBaseTable<TDPetTable, TDPet, int>.GetData(petId).petSpecial;
		if (colorParam != null && colorParam.Count == 1)
		{
			for (int i = 0; i < colorParam.get_Item(0).Count; i++)
			{
				if (colorParam.get_Item(0).Count == 2 && colorParam.get_Item(0).get_Item(0) != 0 && colorParam.get_Item(0).get_Item(1) == 100 && petSpecial.Contains(colorParam.get_Item(0).get_Item(0)))
				{
					item = colorParam.get_Item(0).get_Item(0);
				}
			}
		}
		List<List<int>> starColorParam = data.starColorParam;
		if (starColorParam != null && starColorParam.Count == 1)
		{
			for (int j = 0; j < starColorParam.get_Item(0).Count; j++)
			{
				if (starColorParam.get_Item(0).Count == 2 && starColorParam.get_Item(0).get_Item(0) != 0 && starColorParam.get_Item(0).get_Item(1) == 100)
				{
					item2 = starColorParam.get_Item(0).get_Item(0);
				}
			}
		}
		List<int> dna = data.dna;
		if (dna != null)
		{
			foreach (int item4 in dna)
			{
				TDPetDna data2 = TDBaseTable<TDPetDnaTable, TDPetDna, int>.GetData(item4);
				if (data2.rowOffset != 0 && data2.rarity == 6)
				{
					item3 = data2.rarity;
					break;
				}
			}
		}
		return (specialColor: item, starColor: item2, isFlash: item3);
	}

	protected override TDPetCustomized OnGenData(TDPetCustomized data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(28)
		{
			{ "id", 0 },
			{ "level", 1 },
			{ "petId", 2 },
			{ "builderRule", 3 },
			{ "petAttr", 4 },
			{ "isRelease", 5 },
			{ "starColorParam", 6 },
			{ "colorParam", 7 },
			{ "petskin", 8 },
			{ "lightParam", 9 },
			{ "skillCountType", 10 },
			{ "skillCount", 11 },
			{ "starsoul_group", 12 },
			{ "starsoul_node", 13 },
			{ "talentDnaType", 14 },
			{ "talentDna", 15 },
			{ "dnaType", 16 },
			{ "dna", 17 },
			{ "skillType", 18 },
			{ "breakSkillList", 19 },
			{ "signatureSkillList", 20 },
			{ "skillList", 21 },
			{ "laborScoreType", 22 },
			{ "laborScore", 23 },
			{ "homeTalent", 24 },
			{ "mountType", 25 },
			{ "mountSpeed", 26 },
			{ "starlinkCard", 27 }
		};
	}
}
