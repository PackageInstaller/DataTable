using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.Table;

public class TDAbbysRewardTable : TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>
{
	private Dictionary<int, List<TDAbbysReward>> m_abbysRewardDic;

	protected override string tableName => "abbys_reward";

	protected override string fingerprint => "ec46f812b670d75134034db10d8109a7";

	private void OnSaveAbbysRewardData()
	{
		if (m_abbysRewardDic != null)
		{
			return;
		}
		m_abbysRewardDic = new Dictionary<int, List<TDAbbysReward>>();
		foreach (KeyValuePair<int, TDAbbysReward> item in TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance())
		{
			int groupId = item.Value.groupId;
			if (!m_abbysRewardDic.ContainsKey(groupId))
			{
				m_abbysRewardDic.Add(groupId, new List<TDAbbysReward>());
			}
			m_abbysRewardDic.get_Item(groupId).Add(item.Value);
		}
	}

	public static TDAbbysReward GetMaxStarByGroupID(int groupId)
	{
		TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().OnSaveAbbysRewardData();
		if (!TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().m_abbysRewardDic.ContainsKey(groupId))
		{
			MJLog.LogError("abbys_reward.xlsx 不存在GroupId：{0}", groupId);
			return default;
		}
		int num = TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().m_abbysRewardDic.get_Item(groupId).Count;
		return TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().m_abbysRewardDic.get_Item(groupId).get_Item(num - 1);
	}

	protected override TDAbbysReward OnGenData(TDAbbysReward data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(4)
		{
			{ "id", 0 },
			{ "groupId", 1 },
			{ "num", 2 },
			{ "reward", 3 }
		};
	}
}
