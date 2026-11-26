using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDEscBackgroundTable : TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>
{
	protected override string tableName => "esc_background";

	protected override string fingerprint => "d9e1c550f9a556cd61093cfe4256cd35";

	public static List<TDEscBackground> GetAllDataByType(int type)
	{
		List<TDEscBackground> list = new List<TDEscBackground>();
		foreach (KeyValuePair<int, TDEscBackground> item in TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetInstance())
		{
			TDEscBackground value = item.Value;
			if (value.resType == type)
			{
				list.Add(value);
			}
		}
		return list;
	}

	protected override TDEscBackground OnGenData(TDEscBackground data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(18)
		{
			{ "id", 0 },
			{ "resType", 1 },
			{ "name", 2 },
			{ "showType", 3 },
			{ "heroId", 4 },
			{ "soulEssenceId", 5 },
			{ "skinId", 6 },
			{ "backgroundHeroId", 7 },
			{ "quality", 8 },
			{ "storyUsm", 9 },
			{ "kiboId", 10 },
			{ "illustName", 11 },
			{ "spineCount", 12 },
			{ "resourceType", 13 },
			{ "icon", 14 },
			{ "unlockCondi", 15 },
			{ "timelimit", 16 },
			{ "backgroundType", 17 }
		};
	}
}
