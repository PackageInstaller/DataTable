using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroClothingTable : TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>
{
	private Dictionary<int, List<int>> m_heroIdToClothingList;

	protected override string tableName => "hero_clothing";

	protected override string fingerprint => "6ab14050daac4af9cac41d2d9267f32f";

	protected override void ClearExtend()
	{
		m_heroIdToClothingList = null;
	}

	public static List<int> GetClothingIdsByHeroId(int heroId)
	{
		TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().TryInit();
		return TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance().m_heroIdToClothingList.GetValueOrDefault(heroId);
	}

	private void TryInit()
	{
		if (m_heroIdToClothingList != null)
		{
			return;
		}
		EnsureDataParsed();
		m_heroIdToClothingList = new Dictionary<int, List<int>>();
		foreach (KeyValuePair<int, TDHeroClothing> item in TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetInstance())
		{
			TDHeroClothing value = item.Value;
			int hero = value.hero;
			if (!m_heroIdToClothingList.TryGetValue(hero, out var value2))
			{
				value2 = new List<int>();
				m_heroIdToClothingList.set_Item(hero, value2);
			}
			if (value.isUnlock > 0)
			{
				value2.Add(item.Key);
			}
		}
	}

	public static TDHeroClothing GetHeroClothingData(int heroId)
	{
		List<int> clothingIdsByHeroId = GetClothingIdsByHeroId(heroId);
		if (clothingIdsByHeroId == null)
		{
			return default;
		}
		for (int i = 0; i < clothingIdsByHeroId.Count; i++)
		{
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingIdsByHeroId.get_Item(i));
			if (data.clothingid == data.hero)
			{
				return data;
			}
		}
		return default;
	}

	protected override TDHeroClothing OnGenData(TDHeroClothing data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(52)
		{
			{ "clothingid", 0 },
			{ "hero", 1 },
			{ "order", 2 },
			{ "battleInfo", 3 },
			{ "rank", 4 },
			{ "isUnlock", 5 },
			{ "name", 6 },
			{ "funcDesc", 7 },
			{ "Desc", 8 },
			{ "icon", 9 },
			{ "voice", 10 },
			{ "rarity", 11 },
			{ "way", 12 },
			{ "wayDesc", 13 },
			{ "preview", 14 },
			{ "illustration", 15 },
			{ "illustrationSpine", 16 },
			{ "recommendST", 17 },
			{ "recommendET", 18 },
			{ "unitId", 19 },
			{ "avatarTexture", 20 },
			{ "weaponDefault", 21 },
			{ "weaponSlots", 22 },
			{ "uiperform", 23 },
			{ "uibackground", 24 },
			{ "uibackgroundColor", 25 },
			{ "uibackgroundGift", 26 },
			{ "levelUpParam", 27 },
			{ "StarlinkParam", 28 },
			{ "unitPositionGet", 29 },
			{ "unitRotationGet", 30 },
			{ "unitScale", 31 },
			{ "shopGradeDesc", 32 },
			{ "shopGradeTitle", 33 },
			{ "shopGradeIcon", 34 },
			{ "shopGradeScenebgPic", 35 },
			{ "shopGradeotherDesc", 36 },
			{ "clothingGetBg", 37 },
			{ "videoCover", 38 },
			{ "clothingVideo", 39 },
			{ "gachaVideo", 40 },
			{ "gachaVideolength", 41 },
			{ "gachaSpine", 42 },
			{ "gachatext", 43 },
			{ "gachavoiceevent", 44 },
			{ "resourceoffset", 45 },
			{ "comboPicPos1", 46 },
			{ "comboPicPos2", 47 },
			{ "camPre", 48 },
			{ "gamepad_light_id", 49 },
			{ "blend_weight", 50 },
			{ "local_inertia", 51 }
		};
	}
}
