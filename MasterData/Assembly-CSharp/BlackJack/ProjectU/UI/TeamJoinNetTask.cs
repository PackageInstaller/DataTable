using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamJoinNetTask : ProjectUNetWorkTansactionTask
{
	private ISectionTeam m_team;

	private int m_teamId;

	private GameFunctionType m_functionType;

	private int m_sectionId;

	protected override bool needHandleErrorCode => false;

	public ISectionTeam team => m_team;

	public TeamJoinNetTask(int p1, GameFunctionType p2, int p3)
	{
		m_teamId = p1;
		m_functionType = p2;
		m_sectionId = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamJoinAck += OnTeamJoinAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamJoinAck -= OnTeamJoinAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamJoinReq(m_teamId, m_functionType, m_sectionId);
		}
		return result;
	}

	private void OnTeamJoinAck(int p1, ISectionTeam p2)
	{
		m_result = p1;
		m_team = p2;
		OnTransactionComplete();
	}
}
