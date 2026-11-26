using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Azur.Gameplay.Table;

public class TDProductsMultiQualityTable : TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>
{
	private Dictionary<int, int> m_DefaultProductIds;

	private Dictionary<int, Dictionary<int, int>> m_GradeToProductIds;

	private Dictionary<int, int> m_ProductId2ConfigId;

	private Dictionary<int, List<int>> m_allProductIdsMap;

	protected override string tableName => "products_multi_quality";

	protected override string fingerprint => "6b6fbe8b54583b7488263f708d654bd9";

	protected override void ClearExtend()
	{
		m_DefaultProductIds = null;
		m_GradeToProductIds = null;
		m_ProductId2ConfigId = null;
	}

	private void EnsureProductIdCacheParsed()
	{
		EnsureDataParsed();
		if (m_DefaultProductIds != null)
		{
			return;
		}
		m_DefaultProductIds = new Dictionary<int, int>();
		m_GradeToProductIds = new Dictionary<int, Dictionary<int, int>>();
		m_ProductId2ConfigId = new Dictionary<int, int>();
		m_allProductIdsMap = new Dictionary<int, List<int>>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			KeyValuePair<int, TDProductsMultiQuality> current = tableEnumerator.Current;
			int key = current.Key;
			List<List<int>> productId = current.Value.productId;
			if (productId == null || productId.Count == 0)
			{
				continue;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			List<int> list = new List<int>();
			for (int i = 0; i < productId.Count; i++)
			{
				List<int> list2 = productId.get_Item(i);
				if (list2 != null && list2.Count >= 2)
				{
					int key2 = list2.get_Item(0);
					int num = list2.get_Item(1);
					dictionary.set_Item(key2, num);
					m_ProductId2ConfigId.set_Item(num, key);
					list.Add(num);
					if (i == 0)
					{
						m_DefaultProductIds.set_Item(key, num);
					}
				}
			}
			m_GradeToProductIds.set_Item(key, dictionary);
			m_allProductIdsMap.Add(key, list);
		}
	}

	public static int GetDefaultProductId(int configId)
	{
		TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().EnsureProductIdCacheParsed();
		if (!TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().m_DefaultProductIds.TryGetValue(configId, out var value))
		{
			return 0;
		}
		return value;
	}

	public static int GetProductIdByGrade(int configId, int grade)
	{
		TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().EnsureProductIdCacheParsed();
		if (TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().m_GradeToProductIds.TryGetValue(configId, out var value) && value.TryGetValue(grade, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public static List<List<int>> GetAllNeedMaterial(int configId)
	{
		TDProductsMultiQuality data = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(configId);
		if (data == null)
		{
			return null;
		}
		List<List<int>> list = new List<List<int>>();
		List<List<int>> calculateNeedMaterial = data.calculateNeedMaterial;
		if (calculateNeedMaterial != null)
		{
			for (int i = 0; i < calculateNeedMaterial.Count; i++)
			{
				list.Add(calculateNeedMaterial.get_Item(i));
			}
		}
		List<List<int>> uncalculateNeedMaterial = data.uncalculateNeedMaterial;
		if (uncalculateNeedMaterial != null)
		{
			for (int j = 0; j < uncalculateNeedMaterial.Count; j++)
			{
				list.Add(uncalculateNeedMaterial.get_Item(j));
			}
		}
		return list;
	}

	public static int GetCommonItemIdByProductId(int productId)
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId);
		if (data.id <= 0)
		{
			return 0;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(data.rewardId);
		if (list != null && list.Count > 0)
		{
			return list.get_Item(0).itemId;
		}
		return 0;
	}

	public static int GetConfigIdByProductId(int productId)
	{
		TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().EnsureProductIdCacheParsed();
		if (!TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().m_ProductId2ConfigId.TryGetValue(productId, out var value))
		{
			return 0;
		}
		return value;
	}

	public static int CalculateGradeFromSelects(int configId, uint[] selects)
	{
		TDProductsMultiQuality data = TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetData(configId);
		if (data == null)
		{
			return 0;
		}
		List<List<int>> calculateNeedMaterial = data.calculateNeedMaterial;
		if (calculateNeedMaterial == null || calculateNeedMaterial.Count == 0)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < calculateNeedMaterial.Count; i++)
		{
			int key = calculateNeedMaterial.get_Item(i).get_Item(0);
			int num3 = calculateNeedMaterial.get_Item(i).get_Item(1);
			int num4 = 0;
			if (selects != null && i < selects.Length && selects[i] != 0)
			{
				TDFoodMaterialGroup data2 = TDBaseTable<TDFoodMaterialGroupTable, TDFoodMaterialGroup, int>.GetData(key);
				if (data2 != null && data2.includeItems.TryGetValue((int)selects[i], out var value))
				{
					num4 = value;
				}
			}
			num += num4 * num3;
			num2 += num3;
		}
		if (num2 == 0)
		{
			return 0;
		}
		return num / num2;
	}

	public static int CalculateProductIdFromSelects(int configId, uint[] selects)
	{
		int grade = CalculateGradeFromSelects(configId, selects);
		return GetProductIdByGrade(configId, grade);
	}

	public static List<int> GetAllProductIds(int configId)
	{
		TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().EnsureProductIdCacheParsed();
		TDBaseTable<TDProductsMultiQualityTable, TDProductsMultiQuality, int>.GetInstance().m_allProductIdsMap.TryGetValue(configId, out var value);
		return value;
	}

	public static int GetCanDoMaxNum(int configId, int[] rarityList)
	{
		List<List<int>> allNeedMaterial = GetAllNeedMaterial(configId);
		if (allNeedMaterial == null || allNeedMaterial.Count == 0)
		{
			return 0;
		}
		int num = int.MaxValue;
		for (int i = 0; i < allNeedMaterial.Count; i++)
		{
			List<int> list = allNeedMaterial.get_Item(i);
			if (list != null && list.Count >= 2)
			{
				int groupId = list.get_Item(0);
				int num2 = list.get_Item(1);
				int num3 = ((rarityList == null || i >= rarityList.Length) ? 1 : rarityList[i]);
				if (num3 < 1)
				{
					num3 = 1;
				}
				int itemId = TDFoodMaterialGroupTable.GetItemId(groupId, num3);
				if (itemId > 0 && num2 > 0)
				{
					int itemNum = AzurWorld.ItemMgr.GetItemNum(3, itemId);
					num = Mathf.Min(num, Mathf.FloorToInt((float)itemNum / (float)num2));
				}
			}
		}
		return num;
	}

	protected override TDProductsMultiQuality OnGenData(TDProductsMultiQuality data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "name", 1 },
			{ "calculateNeedMaterial", 2 },
			{ "uncalculateNeedMaterial", 3 },
			{ "productId", 4 }
		};
	}
}
