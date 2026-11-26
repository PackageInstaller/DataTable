using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHeroGradeTable : TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>
{
	private static readonly Dictionary<int, TDHeroGrade> HeroGradeTable = new Dictionary<int, TDHeroGrade>();

	private static readonly Dictionary<int, List<TDHeroGrade>> HeroGradeTables = new Dictionary<int, List<TDHeroGrade>>();

	private static bool _initDone = false;

	protected override string tableName => "hero_grade";

	protected override string fingerprint => "39dd0d586f810c57caaea5a9ec2d7eb2";

	public static TDHeroGrade GetDataByHero(int heroId, int gradeId)
	{
		TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().EnsureDataParsed();
		if (!_initDone)
		{
			InitTable();
		}
		int key = HashCode.Combine(heroId, gradeId);
		return HeroGradeTable.GetValueOrDefault(key);
	}

	public static List<TDHeroGrade> GetDataByHero(int heroId)
	{
		TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance().EnsureDataParsed();
		if (!_initDone)
		{
			InitTable();
		}
		return HeroGradeTables.get_Item(heroId);
	}

	private static void InitTable()
	{
		foreach (KeyValuePair<int, TDHeroGrade> item in TDBaseTable<TDHeroGradeTable, TDHeroGrade, int>.GetInstance())
		{
			int key = HashCode.Combine(item.Value.heroId, item.Value.grade);
			HeroGradeTable.TryAdd(key, item.Value);
			if (!HeroGradeTables.ContainsKey(item.Value.heroId))
			{
				HeroGradeTables.Add(item.Value.heroId, new List<TDHeroGrade>());
			}
			HeroGradeTables.get_Item(item.Value.heroId).Add(item.Value);
		}
		_initDone = true;
	}

	protected override TDHeroGrade OnGenData(TDHeroGrade data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "heroId", 1 },
			{ "grade", 2 },
			{ "title", 3 },
			{ "text", 4 },
			{ "mainAttr", 5 },
			{ "mainSkill", 6 },
			{ "reward", 7 },
			{ "picText1", 8 },
			{ "picText2", 9 },
			{ "picText3", 10 },
			{ "picText4", 11 }
		};
	}
}
