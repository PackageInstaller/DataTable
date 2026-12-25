using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamMemberPositionChangeNetTask : ProjectUNetWorkTansactionTask
{
	private List<TeamMemberPositionInfo> m_positionInfos;

	public TeamMemberPositionChangeNetTask(List<TeamMemberPositionInfo> p1)
	{
		m_positionInfos = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamMemberPositionChangeAck += OnTeamMemberPositionChangeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamMemberPositionChangeAck -= OnTeamMemberPositionChangeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamMemberPositionChangeReq(m_positionInfos);
		}
		return result;
	}

	private void OnTeamMemberPositionChangeAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
