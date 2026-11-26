using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDGameEventsCulTrialTable : TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>
{
	private Dictionary<(int, int, int, int), TDGameEventsCulTrial> _difficultStageConfig;

	protected override string tableName => "game_events_cul_trial";

	protected override string fingerprint => "6231be1be9c82cba3365d71d2aeaabf6";

	public TDGameEventsCulTrial GetTrialByDifAndStage(int activity, int startID, int dif, int stage)
	{
		if (_difficultStageConfig == null)
		{
			TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().EnsureDataParsed();
			_difficultStageConfig = new Dictionary<(int, int, int, int), TDGameEventsCulTrial>(TDBaseTable<TDGameEventsCulTrialTable, TDGameEventsCulTrial, int>.GetInstance().count);
			using TableEnumerator tableEnumerator = GetEnumerator();
			while (tableEnumerator.MoveNext())
			{
				KeyValuePair<int, TDGameEventsCulTrial> current = tableEnumerator.Current;
				if (current.Value.staring != null && current.Value.staring.Count > 0)
				{
					foreach (int item in current.Value.staring)
					{
						(int, int, int, int) key = (current.Value.systemId, item, current.Value.difficult, current.Value.phase);
						_difficultStageConfig.set_Item(key, current.Value);
					}
				}
				else
				{
					(int, int, int, int) key2 = (current.Value.systemId, 0, current.Value.difficult, current.Value.phase);
					_difficultStageConfig.set_Item(key2, current.Value);
				}
			}
		}
		(int, int, int, int) key3 = (activity, startID, dif, stage);
		if (_difficultStageConfig.TryGetValue(key3, out var value))
		{
			return value;
		}
		(int, int, int, int) key4 = (activity, 0, dif, stage);
		if (_difficultStageConfig.TryGetValue(key4, out value))
		{
			return value;
		}
		MJLog.LogError("未获取到配置数据dif:{0},stage:{1}", dif, stage);
		return default;
	}

	protected override TDGameEventsCulTrial OnGenData(TDGameEventsCulTrial data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(20)
		{
			{ "trialId", 0 },
			{ "systemId", 1 },
			{ "staring", 2 },
			{ "difficult", 3 },
			{ "phase", 4 },
			{ "condition", 5 },
			{ "ending", 6 },
			{ "trialName", 7 },
			{ "trialPic", 8 },
			{ "rankLevel", 9 },
			{ "skipRank", 10 },
			{ "skipScore", 11 },
			{ "dungeonId", 12 },
			{ "goal", 13 },
			{ "goalDes", 14 },
			{ "effect1", 15 },
			{ "finalscore", 16 },
			{ "battleEndStory", 17 },
			{ "battleStartStory", 18 },
			{ "waveEndStory", 19 }
		};
	}
}
