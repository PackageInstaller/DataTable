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

	public TeamInvitationAcceptNetTask(int _1, string _1, GameFunctionType _1, int _1)
	{
		m_teamId = _1;
		m_inviterUserId = _1;
		m_functionType = _1;
		m_sectionId = _1;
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

	private void OnTeamInvitationAcceptAck(int _1, ISectionTeam _1)
	{
		m_result = _1;
		m_team = _1;
		OnTransactionComplete();
	}
}
