using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldPerformanceRewardClaimReqNetTask : NetWorkTaskBase<MajorBattleFieldPerformanceRewardClaimReqNetTask>
{
	private readonly int m_entryId;

	private readonly int m_rewardId;

	public List<BagItem> Rewards { get; private set; }

	public MajorBattleFieldPerformanceRewardClaimReqNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_rewardId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnMajorBattleFieldPerformanceRewardClaimAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnMajorBattleFieldPerformanceRewardClaimAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendMajorBattleFieldPerformanceRewardClaimReq(m_entryId, m_rewardId);
	}

	private void OnAck(int p1, int p2, List<BagItem> p3)
	{
		if (p2 == m_rewardId || (p1 != 0 && p2 == 0))
		{
			Result = p1;
			Rewards = ((p1 == 0) ? p3 : null);
			OnTransactionComplete();
		}
	}
}
