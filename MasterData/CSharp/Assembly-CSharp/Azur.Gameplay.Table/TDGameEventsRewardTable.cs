using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDGameEventsRewardTable : TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>
{
	private Dictionary<int, List<TDGameEventsReward>> _groupConfigs = new Dictionary<int, List<TDGameEventsReward>>();

	protected override string tableName => "game_events_reward";

	protected override string fingerprint => "b734d414d16f017485ae4e62cf23a56a";

	protected override void ClearExtend()
	{
		_groupConfigs.Clear();
	}

	public static List<TDGameEventsReward> GetTplConfigsByEventId(int eventId)
	{
		Dictionary<int, List<TDGameEventsReward>> groupConfigs = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance()._groupConfigs;
		if (groupConfigs.Count <= 0)
		{
			foreach (KeyValuePair<int, TDGameEventsReward> item in TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetInstance())
			{
				TDGameEventsReward value = item.Value;
				if (!groupConfigs.TryGetValue(value.groupId, out var value2))
				{
					value2 = new List<TDGameEventsReward>();
					groupConfigs.Add(value.groupId, value2);
				}
				value2.Add(value);
			}
		}
		groupConfigs.TryGetValue(eventId, out var value3);
		return value3;
	}

	protected override TDGameEventsReward OnGenData(TDGameEventsReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(11)
		{
			{ "id", 0 },
			{ "groupIdGather", 1 },
			{ "groupId", 2 },
			{ "showType", 3 },
			{ "description", 4 },
			{ "dropId", 5 },
			{ "reward", 6 },
			{ "rewardShow", 7 },
			{ "finishCondition", 8 },
			{ "para", 9 },
			{ "commonJump", 10 }
		};
	}
}
