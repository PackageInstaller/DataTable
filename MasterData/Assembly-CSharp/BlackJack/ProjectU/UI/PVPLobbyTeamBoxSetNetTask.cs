using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyTeamBoxSetNetTask : NetWorkTaskBase<PVPLobbyTeamBoxSetNetTask>
{
	private readonly int m_teamId;

	private List<int> m_charIds;

	private List<int> m_reinforceIds;

	public PVPLobbyTeamBoxSetNetTask(int p1, List<int> p2, List<int> p3)
	{
		m_autoRetry = false;
		m_teamId = p1;
		m_charIds = p2;
		m_reinforceIds = p3;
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

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
