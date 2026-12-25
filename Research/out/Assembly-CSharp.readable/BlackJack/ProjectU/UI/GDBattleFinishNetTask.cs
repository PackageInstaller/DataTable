using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GDBattleFinishNetTask : NetWorkTaskBase<GDBattleFinishNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private BattleRecord m_battleRecord;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private List<BagItem> m_achievementRewardRewards = new List<BagItem>();

	private List<int> m_achievementIds = new List<int>();

	public List<BagItem> CompletedRewards => m_completedRewards;

	public List<BagItem> AchievementRewardRewards => m_achievementRewardRewards;

	public List<int> AchievementIds => m_achievementIds;

	public GDBattleFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_battleRecord = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationBattleFinishReq(m_entryId, m_levelId, m_battleRecord);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBattleFinishAck -= OnAck;
	}

	private void OnAck(int p1, List<int> p2, List<BagItem> p3)
	{
		Result = p1;
		m_completedRewards.Clear();
		if (p3 != null)
		{
			m_completedRewards.AddRange(p3);
		}
		m_achievementIds.Clear();
		m_achievementRewardRewards.Clear();
		if (p2 != null)
		{
			m_achievementIds.AddRange(p2);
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
					bagItem = m_completedRewards.Find((BagItem bagItem2) => bagItem2.m_itemId == itemInfo.ItemId);
					if (bagItem != null)
					{
						bagItem.m_count -= itemInfo.Count;
					}
				}
			}
		}
		for (int num = m_completedRewards.Count - 1; num >= 0; num--)
		{
			if (m_completedRewards.get_Item(num).m_count <= 0)
			{
				m_completedRewards.RemoveAt(num);
			}
		}
		OnTransactionComplete();
	}
}
