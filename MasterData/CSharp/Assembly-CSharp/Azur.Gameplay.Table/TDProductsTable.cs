using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public class TDProductsTable : TDBaseTable<TDProductsTable, TDProducts, int>
{
	private Dictionary<long, List<int>> m_rewardToProductsIdDict;

	private Dictionary<int, Dictionary<int, int>> m_groupToProductsIdDict;

	private Dictionary<int, List<TDProducts>> m_productGroupData;

	private Dictionary<int, List<int>> m_productGroupIds;

	private Dictionary<int, List<TDProducts>> m_rewardTypeMap;

	private Dictionary<int, Dictionary<int, int>> m_rewardProductMap;

	private Dictionary<int, int> m_productRewardMap;

	private bool m_productsCacheInited;

	protected override string tableName => "products";

	protected override string fingerprint => "17e70675381b145d62c7ed7997147c32";

	protected override void ClearExtend()
	{
		if (m_rewardToProductsIdDict != null)
		{
			foreach (List<int> value in m_rewardToProductsIdDict.Values)
			{
				value.Clear();
			}
			m_rewardToProductsIdDict.Clear();
			m_rewardToProductsIdDict = null;
		}
		if (m_groupToProductsIdDict != null)
		{
			foreach (Dictionary<int, int> value2 in m_groupToProductsIdDict.Values)
			{
				value2.Clear();
			}
			m_groupToProductsIdDict.Clear();
			m_groupToProductsIdDict = null;
		}
		if (m_productsCacheInited)
		{
			m_productGroupData.Clear();
			m_productGroupIds.Clear();
			m_rewardTypeMap.Clear();
			m_rewardProductMap.Clear();
			m_productRewardMap.Clear();
			m_productsCacheInited = false;
		}
	}

	private void InitRewardTypeId()
	{
		if (m_rewardToProductsIdDict != null)
		{
			return;
		}
		m_rewardToProductsIdDict = new Dictionary<long, List<int>>(20);
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			KeyValuePair<int, TDProducts> current = tableEnumerator.Current;
			if (string.IsNullOrEmpty(current.Value.rewardId))
			{
				MJLog.LogError("products {0} has no data!!", current.Value.id);
				continue;
			}
			foreach (RewardData item in DataUtil.ParseRewardConfig(current.Value.rewardId))
			{
				long rewardKey = GetRewardKey(item.itemType, item.itemId);
				if (!m_rewardToProductsIdDict.TryGetValue(rewardKey, out var value))
				{
					value = new List<int>();
					m_rewardToProductsIdDict.Add(rewardKey, value);
				}
				value.Add(current.Value.id);
			}
		}
	}

	private void InitGroupToProducts()
	{
		if (m_groupToProductsIdDict != null)
		{
			return;
		}
		m_groupToProductsIdDict = new Dictionary<int, Dictionary<int, int>>(20);
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			KeyValuePair<int, TDProducts> current = tableEnumerator.Current;
			string rewardId = current.Value.rewardId;
			if (string.IsNullOrEmpty(rewardId))
			{
				MJLog.LogError("products {0} has no data!!", current.Value.id);
				continue;
			}
			RewardData rewardData = DataUtil.ParseRewardConfig(rewardId).get_Item(0);
			foreach (int item in current.Value.group)
			{
				if (!m_groupToProductsIdDict.TryGetValue(item, out var value))
				{
					value = new Dictionary<int, int>();
					m_groupToProductsIdDict.Add(item, value);
				}
				value.TryAdd(rewardData.itemId, current.Value.id);
			}
		}
	}

	private long GetRewardKey(int rewardType, int rewardId)
	{
		return ((long)rewardType << 32) | (uint)rewardId;
	}

	public List<int> GetDatasByReward(int rewardType, int rewardId)
	{
		InitRewardTypeId();
		long rewardKey = GetRewardKey(rewardType, rewardId);
		if (!m_rewardToProductsIdDict.TryGetValue(rewardKey, out var value))
		{
			MJLog.LogError("products no find rewardType {0}", rewardType);
		}
		return value;
	}

	public int GetIdByGroupAndReward(int group, int rewardId)
	{
		InitGroupToProducts();
		if (m_groupToProductsIdDict.TryGetValue(group, out var value) && value.TryGetValue(rewardId, out var value2))
		{
			return value2;
		}
		MJLog.LogError("products no find group and reward {0}, {1}", group, rewardId);
		return 0;
	}

	private void EnsureProductsCache()
	{
		if (m_productsCacheInited)
		{
			return;
		}
		m_productsCacheInited = true;
		m_productGroupData = new Dictionary<int, List<TDProducts>>();
		m_productGroupIds = new Dictionary<int, List<int>>();
		m_rewardTypeMap = new Dictionary<int, List<TDProducts>>();
		m_rewardProductMap = new Dictionary<int, Dictionary<int, int>>();
		m_productRewardMap = new Dictionary<int, int>();
		foreach (KeyValuePair<int, TDProducts> item in TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance())
		{
			TDProducts value = item.Value;
			int id = value.id;
			List<int> list = value.group;
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					int key = list.get_Item(i);
					if (!m_productGroupData.TryGetValue(key, out var value2))
					{
						value2 = new List<TDProducts>();
						m_productGroupData.set_Item(key, value2);
					}
					value2.Add(value);
					if (!m_productGroupIds.TryGetValue(key, out var value3))
					{
						value3 = new List<int>();
						m_productGroupIds.set_Item(key, value3);
					}
					value3.Add(id);
				}
			}
			List<RewardData> list2 = DataUtil.ParseRewardConfig(value.rewardId);
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			int itemType = list2.get_Item(0).itemType;
			int itemId = list2.get_Item(0).itemId;
			if (!m_rewardTypeMap.TryGetValue(itemType, out var value4))
			{
				value4 = new List<TDProducts>();
				m_rewardTypeMap.set_Item(itemType, value4);
			}
			value4.Add(value);
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					int key2 = list.get_Item(j);
					if (!m_rewardProductMap.TryGetValue(key2, out var value5))
					{
						value5 = new Dictionary<int, int>();
						m_rewardProductMap.set_Item(key2, value5);
					}
					value5.set_Item(itemId, id);
				}
			}
			m_productRewardMap.set_Item(id, itemId);
		}
		foreach (KeyValuePair<int, List<TDProducts>> item2 in m_rewardTypeMap)
		{
			item2.Value.Sort((TDProducts a, TDProducts b) => a.id.CompareTo(b.id));
		}
	}

	public static List<TDProducts> GetProductsByGroup(int groupId)
	{
		TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().EnsureProductsCache();
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().m_productGroupData.GetValueOrDefault(groupId);
	}

	public static List<int> GetProductIdsByGroup(int groupId)
	{
		TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().EnsureProductsCache();
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().m_productGroupIds.GetValueOrDefault(groupId);
	}

	public static int GetProductRewardItemId(int productId)
	{
		TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().EnsureProductsCache();
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().m_productRewardMap.GetValueOrDefault(productId);
	}

	public static int GetProductIdByGroupAndReward(int groupId, int rewardItemId)
	{
		TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().EnsureProductsCache();
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().m_rewardProductMap.GetValueOrDefault(groupId)?.GetValueOrDefault(rewardItemId) ?? 0;
	}

	public static List<TDProducts> GetProductsByRewardType(int rewardType)
	{
		TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().EnsureProductsCache();
		return TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().m_rewardTypeMap.GetValueOrDefault(rewardType);
	}

	public static string GetUnlockCondition(TDProducts product)
	{
		if (!VersionCheckHelper.IsInLineReviewState())
		{
			return product.unlockCondition;
		}
		return product.unlockCondition_01__tishen;
	}

	protected override TDProducts OnGenData(TDProducts data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "id", 0 },
			{ "rewardDesc", 1 },
			{ "rewardId", 2 },
			{ "type", 3 },
			{ "group", 4 },
			{ "isQuickProduct", 5 },
			{ "maxLimit", 6 },
			{ "unlockCondition", 7 },
			{ "material", 8 },
			{ "materialSelect", 9 },
			{ "tabId", 10 },
			{ "technologyExp", 11 },
			{ "numberLimit", 12 },
			{ "time", 13 },
			{ "satietyScore", 14 },
			{ "reduceSatietyScoreBefore", 15 },
			{ "isNeedPet", 16 },
			{ "elementTypeId", 17 },
			{ "wishlistLimit", 18 },
			{ "unlockCondition_01__tishen", 19 }
		};
	}
}
