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

	public TaiWuXiShuaiMasterChallengeNetTask(int _1, int _1, int _1, TaiWuXiShuaiBattleCalcResult _1)
	{
		m_entryId = _1;
		m_mapId = _1;
		m_masterNodeId = _1;
		m_battleCalcResult = _1;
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

	private void OnAck(int _1, int _1, int _1, int _1, bool _1, List<BagItem> _1)
	{
		if (_1 == m_entryId && _1 == m_mapId && _1 == m_masterNodeId)
		{
			Result = _1;
			IsFirstPass = _1;
			Rewards = _1;
			OnTransactionComplete();
		}
	}
}
