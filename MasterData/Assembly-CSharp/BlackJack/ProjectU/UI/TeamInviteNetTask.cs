using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class TeamInviteNetTask : ProjectUNetWorkTansactionTask
{
	private List<string> m_userIds;

	public TeamInviteNetTask(List<string> p1)
	{
		m_userIds = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamInviteAck += OnTeamInviteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamInviteAck -= OnTeamInviteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamInviteReq(m_userIds);
		}
		return result;
	}

	private void OnTeamInviteAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
