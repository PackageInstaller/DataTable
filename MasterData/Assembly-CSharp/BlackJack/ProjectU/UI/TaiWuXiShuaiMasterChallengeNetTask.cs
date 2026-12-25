using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiMasterChallengeNetTask : NetWorkTaskBase<TaiWuXiShuaiMasterChallengeNetTask>
{
	private readonly int m_entryId;

	private readonly int m_mapId;

	private readonly int m_masterNodeId;

	private readonly TaiWuXiShuaiBattleCalcResult m_battleCalcResult;

	public bool IsFirstPass { get; private set; }

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiMasterChallengeNetTask(int p1, int p2, int p3, TaiWuXiShuaiBattleCalcResult p4)
	{
		m_entryId = p1;
		m_mapId = p2;
		m_masterNodeId = p3;
		m_battleCalcResult = p4;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiMasterChallengeReq(m_entryId, m_mapId, m_masterNodeId, m_battleCalcResult);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiMasterChallengeAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiMasterChallengeAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, int p3, int p4, bool p5, List<BagItem> p6)
	{
		if (p2 == m_entryId && p3 == m_mapId && p4 == m_masterNodeId)
		{
			Result = p1;
			IsFirstPass = p5;
			Rewards = p6;
			OnTransactionComplete();
		}
	}
}
