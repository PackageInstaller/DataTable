using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Table;

public class TDAccessoryProductTable : TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>
{
	private static Dictionary<int, Dictionary<int, TDAccessoryProduct>> m_dungeonDifficultyDict = new Dictionary<int, Dictionary<int, TDAccessoryProduct>>();

	protected override string tableName => "accessory_product";

	protected override string fingerprint => "04607e7990f9d61e3d27cb22fa1a567e";

	protected override void ClearExtend()
	{
		m_dungeonDifficultyDict.Clear();
	}

	public static List<int> GetDungeonOptionIdList()
	{
		TryInit();
		return new List<int>(m_dungeonDifficultyDict.Keys);
	}

	public static Dictionary<int, TDAccessoryProduct> GetDungeonDifficultyDict(int dungeonOptionId)
	{
		TryInit();
		if (m_dungeonDifficultyDict.ContainsKey(dungeonOptionId))
		{
			return m_dungeonDifficultyDict.get_Item(dungeonOptionId);
		}
		return null;
	}

	public static TDAccessoryProduct GetTDAccessoryProduct(int dungeonOptionId, int difficulty)
	{
		Dictionary<int, TDAccessoryProduct> dungeonDifficultyDict = GetDungeonDifficultyDict(dungeonOptionId);
		if (dungeonDifficultyDict != null && dungeonDifficultyDict.TryGetValue(difficulty, out var value))
		{
			return value;
		}
		return default;
	}

	private static void TryInit()
	{
		if (m_dungeonDifficultyDict.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TDAccessoryProduct> item in TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance())
		{
			TDAccessoryProduct value = item.Value;
			int dungeonOptionId = value.dungeonOptionId;
			if (!m_dungeonDifficultyDict.ContainsKey(dungeonOptionId))
			{
				m_dungeonDifficultyDict.Add(dungeonOptionId, new Dictionary<int, TDAccessoryProduct>());
			}
			m_dungeonDifficultyDict.get_Item(dungeonOptionId).Add(value.difficulty, value);
		}
	}

	public static bool CheckUnlockDungeonDifficulty(int dungeonOptionId, int difficulty)
	{
		TDAccessoryProduct tDAccessoryProduct = GetTDAccessoryProduct(dungeonOptionId, difficulty);
		if (tDAccessoryProduct != null)
		{
			_ = tDAccessoryProduct.unlockConditionVStr;
			List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(tDAccessoryProduct.unlockConditionVStr);
			return AzurWorld.ConditionMgr.CheckCond(listListInt);
		}
		return false;
	}

	public static bool CheckHeroAccessoryRecommend(int heroId, int accessoryId)
	{
		if (heroId <= 0 || accessoryId <= 0)
		{
			return false;
		}
		List<TDAccessoryRecommend> datasByHeroId = TDAccessoryRecommendTable.GetDatasByHeroId(heroId);
		if (datasByHeroId == null || datasByHeroId.Count == 0)
		{
			return false;
		}
		foreach (TDAccessoryRecommend item in datasByHeroId)
		{
			if (item.CheckAccessoryRecommend(accessoryId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CheckHeroRecommendDungeonOption(int dungeonOptionId, int heroId)
	{
		foreach (KeyValuePair<int, TDAccessoryProduct> item in GetDungeonDifficultyDict(dungeonOptionId))
		{
			if (item.Value.IsHeroAccessoryRecommend(heroId))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> GetDungeonOptionDifficultyList(int dungeonOptionId)
	{
		Dictionary<int, TDAccessoryProduct> dungeonDifficultyDict = GetDungeonDifficultyDict(dungeonOptionId);
		if (dungeonDifficultyDict != null && dungeonDifficultyDict.Count > 0)
		{
			List<int> list = dungeonDifficultyDict.Keys.ToList();
			list.Sort();
			return list;
		}
		return null;
	}

	public static int GetDefaultDungeonDifficulty(int dungeonOptionId)
	{
		List<int> dungeonOptionDifficultyList = GetDungeonOptionDifficultyList(dungeonOptionId);
		if (dungeonOptionDifficultyList != null && dungeonOptionDifficultyList.Count > 0)
		{
			return dungeonOptionDifficultyList.get_Item(0);
		}
		return 0;
	}

	public static int TryGetProductIdByAccessoryId(int accessoryId)
	{
		int num = 0;
		foreach (KeyValuePair<int, TDAccessoryProduct> item in TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetInstance())
		{
			if (item.Value.CheckDropAccessory(accessoryId))
			{
				if (AzurWorld.ConditionMgr.CheckCond(item.Value.UnlockConditionList))
				{
					return item.Value.id;
				}
				if (num == 0)
				{
					num = item.Value.id;
				}
			}
		}
		return num;
	}

	protected override TDAccessoryProduct OnGenData(TDAccessoryProduct data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(16)
		{
			{ "id", 0 },
			{ "dungeonOptionId", 1 },
			{ "difficulty", 2 },
			{ "name", 3 },
			{ "dungeonId", 4 },
			{ "unlockCondition", 5 },
			{ "dropId", 6 },
			{ "time", 7 },
			{ "technologyExp", 8 },
			{ "numberLimit", 9 },
			{ "satietyScore", 10 },
			{ "locateCost", 11 },
			{ "material", 12 },
			{ "materialSelect", 13 },
			{ "group", 14 },
			{ "pic", 15 }
		};
	}
}
