using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuBattleFinishNetTask : NetWorkTaskBase<SixXuanXuBattleFinishNetTask>
{
	private readonly int m_entryId;

	private readonly int m_levelId;

	private readonly int m_unlockedSlotCountBeforeFinish;

	private readonly BattleRecord m_battleRecord;

	public SixXuanXuBattleFinishResult FinishResult { get; private set; }

	public List<BagItem> Rewards { get; } = new List<BagItem>();

	public List<int> UnlockedTalismanIds { get; } = new List<int>();

	public int UnlockedSlotCount { get; private set; }

	public bool IsFirstComplete { get; private set; }

	public bool IsRecordUpdated { get; private set; }

	public int RankScore { get; private set; }

	public SixXuanXuBattleFinishNetTask(int p1, int p2, BattleRecord p3)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_battleRecord = p3;
		m_unlockedSlotCountBeforeFinish = SixXuanXuUtil.GetUnlockedSlotCount(m_entryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuBattleFinishAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSixXuanXuBattleFinishAck -= OnAck;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSixXuanXuBattleFinishReq(m_entryId, m_levelId, m_battleRecord);
	}

	private void OnAck(int p1, SixXuanXuBattleFinishResult p2)
	{
		Result = p1;
		FinishResult = p2;
		Rewards.Clear();
		UnlockedTalismanIds.Clear();
		UnlockedSlotCount = 0;
		if (p2 != null)
		{
			if (p2.Rewards != null)
			{
				Rewards.AddRange(p2.Rewards);
			}
			if (p2.UnlockedTalismanIds != null)
			{
				UnlockedTalismanIds.AddRange(p2.UnlockedTalismanIds);
			}
			IsFirstComplete = p2.IsFirstComplete;
			IsRecordUpdated = p2.IsRecordUpdated;
			RankScore = p2.RankScore;
		}
		if (p1 == 0 && p2 != null)
		{
			UnlockedSlotCount = Math.Max(0, SixXuanXuUtil.GetUnlockedSlotCount(m_entryId) - m_unlockedSlotCountBeforeFinish);
		}
		OnTransactionComplete();
	}
}
