using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDJiyiPavillionLevelTable : TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>
{
	protected override string tableName => "jiyi_pavillion_level";

	protected override string fingerprint => "9e52a919e6833456b29d0d55dba36fc9";

	protected override void ClearExtend()
	{
	}

	public static int GetIdleRewardByLevel(int level)
	{
		return TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>.GetData(level).idle_reward;
	}

	public static long GetIdleRewardPerHourByLevel(int level)
	{
		return (long)TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>.GetData(level).idle_reward * 60L;
	}

	protected override TDJiyiPavillionLevel OnGenData(TDJiyiPavillionLevel data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "open_time", 1 },
			{ "upgrade_cost_gold", 2 },
			{ "idle_reward", 3 }
		};
	}
}
