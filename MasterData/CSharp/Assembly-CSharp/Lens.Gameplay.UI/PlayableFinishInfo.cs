using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PlayableFinishInfo : IStoreData<PlayableFinish>, IClass
{
	public uint playId;

	public uint score;

	public uint rewardInfo;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		playId = 0u;
		score = 0u;
		rewardInfo = 0u;
	}

	public void Populate(PlayableFinish data)
	{
		if (data != null)
		{
			if (data.ShouldSerializePlayId())
			{
				playId = data.playId;
			}
			if (data.ShouldSerializeScore())
			{
				score = data.score;
			}
			if (data.ShouldSerializeRewardInfo())
			{
				rewardInfo = data.rewardInfo;
			}
		}
	}

	public bool IsRewardClaimed(int rewardIndex)
	{
		return (rewardInfo & (uint)(1 << rewardIndex + 1)) != 0;
	}

	public bool IsAllRewardClaimed()
	{
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)playId);
		if (data == null)
		{
			return false;
		}
		List<int> statusReward = data.statusReward;
		if (statusReward == null || statusReward.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < statusReward.Count; i++)
		{
			if ((rewardInfo & (uint)(1 << i + 1)) == 0)
			{
				return false;
			}
		}
		return true;
	}

	public void GetClaimedRewardIndices(List<int> result)
	{
		if (result == null)
		{
			return;
		}
		result.Clear();
		if (rewardInfo == 0)
		{
			return;
		}
		TDPlayable data = TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData((int)playId);
		if (data == null)
		{
			return;
		}
		List<int> statusReward = data.statusReward;
		if (statusReward == null || statusReward.Count == 0)
		{
			return;
		}
		for (int i = 0; i < statusReward.Count; i++)
		{
			if ((rewardInfo & (uint)(1 << i + 1)) != 0)
			{
				result.Add(i);
			}
		}
	}
}
