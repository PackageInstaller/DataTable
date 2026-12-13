using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyTeamBoxSetNetTask : NetWorkTaskBase<PVPLobbyTeamBoxSetNetTask>
{
	private readonly int m_teamId;

	private List<int> m_charIds;

	private List<int> m_reinforceIds;

	public PVPLobbyTeamBoxSetNetTask(int _1, List<int> _1, List<int> _1)
	{
		m_autoRetry = false;
		m_teamId = _1;
		m_charIds = _1;
		m_reinforceIds = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPVPLobbyTeamBoxSetReq(m_teamId, m_charIds, m_reinforceIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyTeamBoxSetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPVPLobbyTeamBoxSetAck -= OnAck;
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
