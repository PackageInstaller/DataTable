using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamInvitationAcceptNetTask : ProjectUNetWorkTansactionTask
{
	private ISectionTeam m_team;

	private int m_teamId;

	private string m_inviterUserId;

	private GameFunctionType m_functionType;

	private int m_sectionId;

	protected override bool needHandleErrorCode => false;

	public ISectionTeam team => m_team;

	public TeamInvitationAcceptNetTask(int p1, string p2, GameFunctionType p3, int p4)
	{
		m_teamId = p1;
		m_inviterUserId = p2;
		m_functionType = p3;
		m_sectionId = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamInvitationAcceptAck += OnTeamInvitationAcceptAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamInvitationAcceptAck -= OnTeamInvitationAcceptAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamInvitationAcceptReq(m_teamId, m_inviterUserId, m_functionType, m_sectionId);
		}
		return result;
	}

	private void OnTeamInvitationAcceptAck(int p1, ISectionTeam p2)
	{
		m_result = p1;
		m_team = p2;
		OnTransactionComplete();
	}
}
