using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CrosswordBattleFinishNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private BattleRecord m_record;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private List<BagItem> m_achievementRewardRewards = new List<BagItem>();

	private List<int> m_achievementIds = new List<int>();

	public List<BagItem> AchievementRewardRewards => m_achievementRewardRewards;

	public List<int> AchievementIds => m_achievementIds;

	public CrosswordBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCrosswordBattleFinishReq(m_levelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCrosswordBattleFinishAck += OnBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCrosswordBattleFinishAck -= OnBattleFinishAck;
	}

	private void OnBattleFinishAck(int p1, int p2, List<int> p3)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		m_achievementIds.AddRange(p3);
		m_achievementRewardRewards.Clear();
		foreach (int achievementId in m_achievementIds)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(achievementId);
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(configDataBattleAchievementInfo.Reward, list);
			foreach (ItemInfo itemInfo in list)
			{
				BagItem bagItem = m_achievementRewardRewards.Find((BagItem bagItem2) => bagItem2.m_itemId == itemInfo.ItemId);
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
		OnTransactionComplete();
	}
}
