using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDRogueActivityDifficultyTable : TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>
{
	private Dictionary<int, Dictionary<int, TDRogueActivityDifficulty>> m_DiffDataDict;

	protected override string tableName => "rogue_activity_difficulty";

	protected override string fingerprint => "5711cf2e0a67f94ce8a13391e4e4ffed";

	protected override void ClearExtend()
	{
		m_DiffDataDict?.Clear();
	}

	public static TDRogueActivityDifficulty GetDataByDiffAndFloor(int diff, int floor)
	{
		if (TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().m_DiffDataDict == null)
		{
			TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().EnsureDataParsed();
			TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().m_DiffDataDict = new Dictionary<int, Dictionary<int, TDRogueActivityDifficulty>>();
			foreach (KeyValuePair<int, TDRogueActivityDifficulty> item in TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance())
			{
				TDRogueActivityDifficulty value = item.Value;
				if (!TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().m_DiffDataDict.ContainsKey(value.difficultygather))
				{
					TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().m_DiffDataDict.Add(value.difficultygather, new Dictionary<int, TDRogueActivityDifficulty>());
				}
				TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().m_DiffDataDict.get_Item(value.difficultygather).Add(value.levelnum, value);
			}
		}
		if (!TDBaseTable<TDRogueActivityDifficultyTable, TDRogueActivityDifficulty, int>.GetInstance().m_DiffDataDict.TryGetValue(diff, out var value2))
		{
			return default;
		}
		return value2?.GetValueOrDefault(floor) ?? default(TDRogueActivityDifficulty);
	}

	protected override TDRogueActivityDifficulty OnGenData(TDRogueActivityDifficulty data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(12)
		{
			{ "id", 0 },
			{ "difficultygather", 1 },
			{ "levelnum", 2 },
			{ "enemylevel", 3 },
			{ "difficultIndex", 4 },
			{ "difficultIndexAlly", 5 },
			{ "integral", 6 },
			{ "commoncarpweight", 7 },
			{ "rarecarpweight", 8 },
			{ "epiccarpweight", 9 },
			{ "skillPoint", 10 },
			{ "levelDrop", 11 }
		};
	}
}
