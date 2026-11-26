using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueRewardsData : BaseRogueData
{
	private List<int> m_rogueRewards = new List<int>();

	private Dictionary<int, int> m_rogueLikeScoreDic = new Dictionary<int, int>();

	private Dictionary<int, long> m_rogueLikeScoreNtfDic = new Dictionary<int, long>();

	private Dictionary<int, List<int>> m_typeRogueRewards = new Dictionary<int, List<int>>();

	private Dictionary<ERogueHandBook, List<RogueRewardData>> m_rewardDataList = new Dictionary<ERogueHandBook, List<RogueRewardData>>();

	public List<int> rogueRewards => m_rogueRewards;

	public Dictionary<ERogueHandBook, List<RogueRewardData>> RewardDataList => m_rewardDataList;

	private void InitRewardDataList()
	{
		m_rewardDataList.Clear();
		foreach (KeyValuePair<int, TDRogueHandbookReward> item in TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance())
		{
			TDRogueHandbookReward value = item.Value;
			ERogueHandBook type = (ERogueHandBook)value.type;
			if (!m_rewardDataList.ContainsKey(type))
			{
				m_rewardDataList.set_Item(type, new List<RogueRewardData>());
			}
			m_rewardDataList.get_Item(type).Add(new RogueRewardData
			{
				id = value.id,
				needNum = value.numrequire,
				rewards = DataUtil.ParseRewardConfig(value.reward)
			});
		}
		foreach (ERogueHandBook item2 in new List<ERogueHandBook>(m_rewardDataList.Keys))
		{
			List<RogueRewardData> list = m_rewardDataList.get_Item(item2);
			list.Sort((RogueRewardData a, RogueRewardData b) => a.needNum.CompareTo(b.needNum));
			m_rewardDataList.set_Item(item2, list);
		}
	}

	public List<RogueRewardData> GetRewardDataByType(ERogueHandBook type)
	{
		if (m_rewardDataList.ContainsKey(type))
		{
			return m_rewardDataList.get_Item(type);
		}
		return null;
	}

	public RogueRewardData GetNextCanReceiveReward(ERogueHandBook type)
	{
		List<RogueRewardData> rewardDataByType = GetRewardDataByType(type);
		if (rewardDataByType == null || rewardDataByType.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < rewardDataByType.Count; i++)
		{
			RogueRewardData rogueRewardData = rewardDataByType.get_Item(i);
			if (!rogueRewardData.hasRewarded)
			{
				return rogueRewardData;
			}
		}
		return rewardDataByType.get_Item(rewardDataByType.Count - 1);
	}

	public int GetReceivedRewardNum(ERogueHandBook type)
	{
		List<RogueRewardData> rewardDataByType = GetRewardDataByType(type);
		if (rewardDataByType == null || rewardDataByType.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < rewardDataByType.Count; i++)
		{
			if (rewardDataByType.get_Item(i).hasRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public bool GetCanReceived(ERogueHandBook type, int point)
	{
		List<RogueRewardData> rewardDataByType = GetRewardDataByType(type);
		if (rewardDataByType == null || rewardDataByType.Count == 0)
		{
			return false;
		}
		foreach (RogueRewardData item in rewardDataByType)
		{
			if (!item.hasRewarded && point >= item.needNum)
			{
				return true;
			}
		}
		return false;
	}

	public override void OnReset()
	{
		m_rogueRewards.Clear();
		m_typeRogueRewards.Clear();
	}

	public void Populate(uint[] rewards)
	{
		for (int i = 0; i < rewards.Length; i++)
		{
			int num = (int)rewards[i];
			TDRogueHandbookReward data = TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetData(num);
			if (data != null)
			{
				if (!m_typeRogueRewards.ContainsKey(data.type))
				{
					m_typeRogueRewards.Add(data.type, new List<int>());
				}
				if (!m_rogueRewards.Contains(num))
				{
					m_typeRogueRewards.get_Item(data.type).Add(num);
					m_rogueRewards.Add(num);
				}
			}
		}
		RefreshRewardData();
		RefreshRedDotData();
		AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RogueRewardRefresh);
	}

	private void RefreshRewardData()
	{
		foreach (ERogueHandBook key in m_rewardDataList.Keys)
		{
			foreach (RogueRewardData item in m_rewardDataList.get_Item(key))
			{
				item.hasRewarded = WhetherToClaimById(item.id);
			}
		}
	}

	private void RefreshRedDotData()
	{
		AzurWorld.RedDotMgr.RefreshRedDot("RogueEntry_RogueIllustrated_RogueIllustratedReward");
		AzurWorld.RedDotMgr.RefreshRedDot("RogueEntry_RogueStoryIllustrated_RogueStoryIllustratedReward");
	}

	public void PopulateScore(List<RogueLikeScore> data)
	{
		foreach (RogueLikeScore datum in data)
		{
			int scoreType = (int)datum.scoreType;
			if (!m_rogueLikeScoreDic.ContainsKey(scoreType))
			{
				m_rogueLikeScoreDic.Add(scoreType, (int)datum.scoreValue);
			}
			else
			{
				m_rogueLikeScoreDic.set_Item(scoreType, (int)datum.scoreValue);
			}
		}
	}

	public void RefreshScoreNtf(RogueLikeScoreRewardRefreshNtf info)
	{
		int scoreType = (int)info.scoreType;
		long timeStamp = (long)info.timeStamp;
		if (!m_rogueLikeScoreNtfDic.ContainsKey(scoreType))
		{
			m_rogueLikeScoreNtfDic.Add(scoreType, timeStamp);
		}
		else
		{
			m_rogueLikeScoreNtfDic.set_Item(scoreType, timeStamp);
		}
	}

	public List<int> GetByTypeRewards(int type)
	{
		if (!m_typeRogueRewards.ContainsKey(type))
		{
			return null;
		}
		return m_typeRogueRewards.get_Item(type);
	}

	public bool WhetherToClaimById(int id)
	{
		if (m_rogueRewards == null || m_rogueRewards.Count <= 0)
		{
			return false;
		}
		return m_rogueRewards.Contains(id);
	}

	public int GetByTypeScore(int type)
	{
		if (!m_rogueLikeScoreDic.ContainsKey(type))
		{
			return 0;
		}
		return m_rogueLikeScoreDic.get_Item(type);
	}
}
