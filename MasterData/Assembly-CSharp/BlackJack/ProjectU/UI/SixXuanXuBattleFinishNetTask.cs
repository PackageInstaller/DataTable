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

	public SixXuanXuBattleFinishNetTask(int _1, int _1, BattleRecord _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_battleRecord = _1;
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

	private void OnAck(int _1, SixXuanXuBattleFinishResult _1)
	{
		Result = _1;
		FinishResult = _1;
		Rewards.Clear();
		UnlockedTalismanIds.Clear();
		UnlockedSlotCount = 0;
		if (_1 != null)
		{
			if (_1.Rewards != null)
			{
				Rewards.AddRange(_1.Rewards);
			}
			if (_1.UnlockedTalismanIds != null)
			{
				UnlockedTalismanIds.AddRange(_1.UnlockedTalismanIds);
			}
			IsFirstComplete = _1.IsFirstComplete;
			IsRecordUpdated = _1.IsRecordUpdated;
			RankScore = _1.RankScore;
		}
		if (_1 == 0 && _1 != null)
		{
			UnlockedSlotCount = Math.Max(0, SixXuanXuUtil.GetUnlockedSlotCount(m_entryId) - m_unlockedSlotCountBeforeFinish);
		}
		OnTransactionComplete();
	}
}
