using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDSoulessenceLevelTable : TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>
{
	private static Dictionary<int, List<TDSoulessenceLevel>> m_TableByRarity;

	private const int QualityN = 1;

	private const int QualityR = 2;

	private const int QualitySR = 3;

	private const int QualitySSR = 4;

	protected override string tableName => "soulessence_level";

	protected override string fingerprint => "889d1f61c7a6d5cf76308b928350d541";

	private static void EnsureDataSplit()
	{
		if (m_TableByRarity != null)
		{
			return;
		}
		TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance().EnsureDataParsed();
		m_TableByRarity = new Dictionary<int, List<TDSoulessenceLevel>>();
		foreach (KeyValuePair<int, TDSoulessenceLevel> item in TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance())
		{
			TDSoulessenceLevel value = item.Value;
			int rarity = value.rarity;
			if (!m_TableByRarity.ContainsKey(rarity))
			{
				m_TableByRarity.set_Item(rarity, new List<TDSoulessenceLevel>());
			}
			m_TableByRarity.get_Item(rarity).Add(value);
		}
		foreach (List<TDSoulessenceLevel> value2 in m_TableByRarity.Values)
		{
			value2.Sort((TDSoulessenceLevel a, TDSoulessenceLevel b) => a.lv.CompareTo(b.lv));
		}
	}

	protected override void ClearExtend()
	{
		m_TableByRarity = null;
	}

	public static TDSoulessenceLevel GetTplById(int lv, int rarity)
	{
		EnsureDataSplit();
		if (m_TableByRarity != null && m_TableByRarity.TryGetValue(rarity, out var value))
		{
			foreach (TDSoulessenceLevel item in value)
			{
				if (item.lv == lv)
				{
					return item;
				}
			}
		}
		return default;
	}

	public static int GetExp(TDSoulessenceLevel tpl)
	{
		int maxLevel = GetMaxLevel(tpl);
		if (tpl.lv == maxLevel)
		{
			TDSoulessenceLevel tplById = GetTplById(tpl.lv - 1, tpl.rarity);
			if (tplById.id != 0)
			{
				return tplById.exp;
			}
		}
		return tpl.exp;
	}

	public static int GetExpAll(TDSoulessenceLevel tpl)
	{
		return tpl.exp_all;
	}

	public static int GetLv(TDSoulessenceLevel tpl)
	{
		return tpl.lv;
	}

	public static int GetMaxLevel(TDSoulessenceLevel tpl)
	{
		if (tpl.id == 0)
		{
			return 0;
		}
		EnsureDataSplit();
		if (m_TableByRarity != null && m_TableByRarity.TryGetValue(tpl.rarity, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public static TDSoulessenceLevel GetTplByExp(int exp, int quality)
	{
		EnsureDataSplit();
		return quality switch
		{
			1 => GetTplByExpN(exp), 
			2 => GetTplByExpR(exp), 
			3 => GetTplByExpSR(exp), 
			_ => GetTplByExpSSR(exp), 
		};
	}

	private static TDSoulessenceLevel GetTplByExpN(int exp)
	{
		EnsureDataSplit();
		TDSoulessenceLevel result = default;
		if (m_TableByRarity != null && m_TableByRarity.TryGetValue(1, out var value) && value.Count > 0)
		{
			result = value.get_Item(0);
			foreach (TDSoulessenceLevel item in value)
			{
				if (exp >= item.exp_all)
				{
					result = item;
					continue;
				}
				break;
			}
		}
		return result;
	}

	private static TDSoulessenceLevel GetTplByExpR(int exp)
	{
		EnsureDataSplit();
		TDSoulessenceLevel result = default;
		if (m_TableByRarity != null && m_TableByRarity.TryGetValue(2, out var value) && value.Count > 0)
		{
			result = value.get_Item(0);
			foreach (TDSoulessenceLevel item in value)
			{
				if (exp >= item.exp_all)
				{
					result = item;
					continue;
				}
				break;
			}
		}
		return result;
	}

	private static TDSoulessenceLevel GetTplByExpSR(int exp)
	{
		EnsureDataSplit();
		TDSoulessenceLevel result = default;
		if (m_TableByRarity != null && m_TableByRarity.TryGetValue(3, out var value) && value.Count > 0)
		{
			result = value.get_Item(0);
			foreach (TDSoulessenceLevel item in value)
			{
				if (exp >= item.exp_all)
				{
					result = item;
					continue;
				}
				break;
			}
		}
		return result;
	}

	private static TDSoulessenceLevel GetTplByExpSSR(int exp)
	{
		EnsureDataSplit();
		TDSoulessenceLevel result = default;
		if (m_TableByRarity != null && m_TableByRarity.TryGetValue(4, out var value) && value.Count > 0)
		{
			result = value.get_Item(0);
			foreach (TDSoulessenceLevel item in value)
			{
				if (exp >= item.exp_all)
				{
					result = item;
					continue;
				}
				break;
			}
		}
		return result;
	}

	protected override TDSoulessenceLevel OnGenData(TDSoulessenceLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "Id", 0 },
			{ "lv", 1 },
			{ "rarity", 2 },
			{ "exp", 3 },
			{ "exp_all", 4 }
		};
	}
}
