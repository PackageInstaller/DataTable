using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuBattleFinishNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private BattleRecord m_record;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private List<BagItem> m_achievementRewardRewards = new List<BagItem>();

	private List<int> m_achievementIds = new List<int>();

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> CompletedRewards => m_completedRewards;

	public List<BagItem> AchievementRewardRewards => m_achievementRewardRewards;

	public List<int> AchievementIds => m_achievementIds;

	public JianghuBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeBattleFinishReq(m_levelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, CliqueChallengeBattleFinishInterfaceInfo p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		if (p2 != null)
		{
			m_completedRewards.Clear();
			m_achievementIds.AddRange(p2.GainAchievements);
			m_achievementRewardRewards.Clear();
			foreach (int achievementId in m_achievementIds)
			{
				ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(achievementId);
				List<ItemInfo> list = new List<ItemInfo>();
				UIUtility.AddItemInfoToListByDropGroup(configDataBattleAchievementInfo.Reward, list);
				foreach (ItemInfo itemInfo in list)
				{
					BagItem bagItem = m_achievementRewardRewards.Find((BagItem bagItem3) => bagItem3.m_itemId == itemInfo.ItemId);
					if (bagItem != null)
					{
						bagItem.m_count += itemInfo.Count;
					}
					else
					{
						m_achievementRewardRewards.Add(new BagItem(itemInfo.ItemType, itemInfo.ItemId, itemInfo.Count));
					}
				}
			}
			foreach (BagItem reward in p2.CompletedRewards)
			{
				BagItem bagItem2 = m_achievementRewardRewards.Find((BagItem bagItem3) => bagItem3.m_itemId == reward.m_itemId);
				if (bagItem2 == null)
				{
					m_completedRewards.Add(reward);
				}
				else if (bagItem2.m_count < reward.m_count)
				{
					m_completedRewards.Add(new BagItem(reward.m_type, reward.m_itemId, reward.m_count - bagItem2.m_count));
				}
			}
		}
		OnTransactionComplete();
	}
}
