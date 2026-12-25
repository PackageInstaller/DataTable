using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamAuthorityChangeNetTask : ProjectUNetWorkTansactionTask
{
	private TeamAuthority m_authority;

	public TeamAuthorityChangeNetTask(TeamAuthority p1)
	{
		m_authority = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamAuthorityChangeAck += OnTeamAuthorityChangeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamAuthorityChangeAck -= OnTeamAuthorityChangeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamAuthorityChangeReq(m_authority);
		}
		return result;
	}

	private void OnTeamAuthorityChangeAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
