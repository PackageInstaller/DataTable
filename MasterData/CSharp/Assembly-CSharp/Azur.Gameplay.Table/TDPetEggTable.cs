using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetEggTable : TDBaseTable<TDPetEggTable, TDPetEgg, int>
{
	public const int KiboEggRareMin = 4;

	private Dictionary<int, int> m_WorldItemIdToPetEggId;

	protected override string tableName => "pet_egg";

	protected override string fingerprint => "c65d9857bebae5dcb4d93e84f4b2e841";

	public static string GetEggImgIcon(in TDPetEgg tpl)
	{
		string[] eggImg = tpl.eggImg;
		if (eggImg == null || eggImg.Length < 1 || string.IsNullOrEmpty(eggImg[0]))
		{
			return "UI/Atlas/Item/tex_icon_petegg_default.png";
		}
		return eggImg[0];
	}

	public static TDPetEgg GetDataByWorldItemId(int worldItemId)
	{
		TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().EnsureWorldItemIdIndex();
		if (!TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance().m_WorldItemIdToPetEggId.TryGetValue(worldItemId, out var value))
		{
			return default;
		}
		return TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetData(value);
	}

	public static bool IsRareKiboEggByWorldItemId(int worldItemId)
	{
		TDPetEgg dataByWorldItemId = GetDataByWorldItemId(worldItemId);
		if (dataByWorldItemId.rowOffset != 0)
		{
			return dataByWorldItemId.rare >= 4;
		}
		return false;
	}

	private void EnsureWorldItemIdIndex()
	{
		if (m_WorldItemIdToPetEggId != null)
		{
			return;
		}
		EnsureDataParsed();
		m_WorldItemIdToPetEggId = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDPetEgg> item in TDBaseTable<TDPetEggTable, TDPetEgg, int>.GetInstance())
		{
			int worldItemId = item.Value.worldItemId;
			if (worldItemId > 0 && !m_WorldItemIdToPetEggId.ContainsKey(worldItemId))
			{
				m_WorldItemIdToPetEggId.Add(worldItemId, item.Value.id);
			}
		}
	}

	protected override void ClearExtend()
	{
		m_WorldItemIdToPetEggId = null;
	}

	protected override TDPetEgg OnGenData(TDPetEgg data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(32)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "rare", 2 },
			{ "affixweight", 3 },
			{ "affixquantityweight", 4 },
			{ "petBuilderRuleId", 5 },
			{ "eggse", 6 },
			{ "probList", 7 },
			{ "desc", 8 },
			{ "specialDesc", 9 },
			{ "element", 10 },
			{ "eggImg", 11 },
			{ "PetEggSpinePrefab", 12 },
			{ "unitId", 13 },
			{ "worldItemId", 14 },
			{ "incubateGroup", 15 },
			{ "eggScale", 16 },
			{ "exchange", 17 },
			{ "petProb", 18 },
			{ "incubatePerform", 19 },
			{ "product", 20 },
			{ "rarity", 21 },
			{ "tag", 22 },
			{ "maxNum", 23 },
			{ "stackNum", 24 },
			{ "existType", 25 },
			{ "existNum", 26 },
			{ "useType", 27 },
			{ "bagType", 28 },
			{ "eggTime", 29 },
			{ "technologyExp", 30 },
			{ "satietyScore", 31 }
		};
	}
}
