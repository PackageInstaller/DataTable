using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroFavorabilityExpTable : TDBaseTable<TDHeroFavorabilityExpTable, TDHeroFavorabilityExp, int>
{
	private static bool s_inited;

	private static int s_maxFavorabilityLevel;

	private static Dictionary<int, int> s_levelUpTotalExp;

	protected override string tableName => "hero_favorability_exp";

	protected override string fingerprint => "cb95d123462f33c0753b582b794ae414";

	private static void EnsureFavorabilityCache()
	{
		if (s_inited)
		{
			return;
		}
		s_inited = true;
		s_maxFavorabilityLevel = 0;
		s_levelUpTotalExp = new Dictionary<int, int> { { 0, 0 } };
		List<TDHeroFavorabilityExp> list = new List<TDHeroFavorabilityExp>();
		foreach (KeyValuePair<int, TDHeroFavorabilityExp> item in TDBaseTable<TDHeroFavorabilityExpTable, TDHeroFavorabilityExp, int>.GetInstance())
		{
			TDHeroFavorabilityExp value = item.Value;
			if (value.rowOffset != 0 || value.favorabilityLevel != 0 || value.favorabilityExp != 0)
			{
				if (value.favorabilityLevel > s_maxFavorabilityLevel)
				{
					s_maxFavorabilityLevel = value.favorabilityLevel;
				}
				list.Add(value);
			}
		}
		list.Sort((TDHeroFavorabilityExp a, TDHeroFavorabilityExp b) => a.favorabilityLevel.CompareTo(b.favorabilityLevel));
		for (int num = 0; num < list.Count; num++)
		{
			TDHeroFavorabilityExp tDHeroFavorabilityExp = list.get_Item(num);
			int favorabilityLevel = tDHeroFavorabilityExp.favorabilityLevel;
			int favorabilityExp = tDHeroFavorabilityExp.favorabilityExp;
			if (favorabilityLevel <= 0)
			{
				s_levelUpTotalExp.set_Item(favorabilityLevel, favorabilityExp);
				continue;
			}
			s_levelUpTotalExp.TryGetValue(favorabilityLevel - 1, out var value2);
			s_levelUpTotalExp.set_Item(favorabilityLevel, value2 + favorabilityExp);
		}
	}

	public static int getMaxFavorabilityLevel()
	{
		EnsureFavorabilityCache();
		return s_maxFavorabilityLevel;
	}

	public static int getFavorabilityTotalExp(int level)
	{
		EnsureFavorabilityCache();
		if (level > s_maxFavorabilityLevel)
		{
			level = s_maxFavorabilityLevel;
		}
		if (s_levelUpTotalExp == null || !s_levelUpTotalExp.TryGetValue(level, out var value))
		{
			return 0;
		}
		return value;
	}

	protected override TDHeroFavorabilityExp OnGenData(TDHeroFavorabilityExp data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "favorabilityLevel", 0 },
			{ "name", 1 },
			{ "favorabilityExp", 2 }
		};
	}
}
