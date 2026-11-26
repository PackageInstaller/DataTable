using System.Collections.Generic;
using Azur.Gameplay.Core.Table;

namespace Azur.Gameplay.Table;

public class TDTalentRankTable : TDBaseTable<TDTalentRankTable, TDTalentRank, int>
{
	private Dictionary<int, Dictionary<int, TDTalentRank>> m_HeroRankIndex;

	private Dictionary<int, TDTalentRank> m_HeroMaxRankIndex;

	protected override string tableName => "talent_rank";

	protected override string fingerprint => "7099353d1bdd67cc868c93345eaf09d0";

	protected override void ClearExtend()
	{
		m_HeroRankIndex?.Clear();
		m_HeroMaxRankIndex?.Clear();
	}

	private void BuildHeroRankIndex()
	{
		Dictionary<int, Dictionary<int, TDTalentRank>> heroRankIndex = m_HeroRankIndex;
		if (heroRankIndex != null && heroRankIndex.Count > 0)
		{
			return;
		}
		m_HeroRankIndex = new Dictionary<int, Dictionary<int, TDTalentRank>>();
		m_HeroMaxRankIndex = new Dictionary<int, TDTalentRank>();
		using TableEnumerator tableEnumerator = GetEnumerator();
		while (tableEnumerator.MoveNext())
		{
			TDTalentRank value = tableEnumerator.Current.Value;
			if (!m_HeroRankIndex.TryGetValue(value.heroId, out var value2))
			{
				value2 = new Dictionary<int, TDTalentRank>();
				m_HeroRankIndex.set_Item(value.heroId, value2);
			}
			if (!value2.ContainsKey(value.rank))
			{
				value2.set_Item(value.rank, value);
			}
			if (!m_HeroMaxRankIndex.TryGetValue(value.heroId, out var value3) || value.rank > value3.rank)
			{
				m_HeroMaxRankIndex.set_Item(value.heroId, value);
			}
		}
	}

	public static TDTalentRank GetTalentRankMaxTpl(int heroConfigId)
	{
		TDTalentRankTable instance = TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance();
		instance.BuildHeroRankIndex();
		if (!instance.m_HeroMaxRankIndex.TryGetValue(heroConfigId, out var value))
		{
			return default;
		}
		return value;
	}

	public static TDTalentRank GetTalentRankByHeroAndRank(int heroConfigId, int rank)
	{
		TDTalentRankTable instance = TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance();
		instance.BuildHeroRankIndex();
		if (instance.m_HeroRankIndex.TryGetValue(heroConfigId, out var value) && value.TryGetValue(rank, out var value2))
		{
			return value2;
		}
		return default;
	}

	public static Dictionary<int, TDTalentRank> GetTalentRankTplsByHeroId(int heroConfigId)
	{
		Dictionary<int, TDTalentRank> dictionary = new Dictionary<int, TDTalentRank>();
		foreach (KeyValuePair<int, TDTalentRank> item in TDBaseTable<TDTalentRankTable, TDTalentRank, int>.GetInstance())
		{
			if (item.Value.heroId == heroConfigId)
			{
				dictionary.set_Item(item.Value.rank, item.Value);
			}
		}
		return dictionary;
	}

	public static Dictionary<int, float> ParseTalentRankAttribute(TDTalentRank tpl)
	{
		Dictionary<int, float> dict = new Dictionary<int, float>();
		tpl.attributeVStr.ToDict(ref dict);
		return dict;
	}

	public static Dictionary<int, float> ParseTalentRuneAttribute(TDTalentRune tpl)
	{
		Dictionary<int, float> dict = new Dictionary<int, float>();
		tpl.runeAttributeVStr.ToDict(ref dict);
		return dict;
	}

	protected override TDTalentRank OnGenData(TDTalentRank data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(9)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "rank", 2 },
			{ "rankBreakthroughItem", 3 },
			{ "rankBreakthroughCoin", 4 },
			{ "rankLevelLimit", 5 },
			{ "attribute", 6 },
			{ "condition", 7 },
			{ "isVisible", 8 }
		};
	}
}
