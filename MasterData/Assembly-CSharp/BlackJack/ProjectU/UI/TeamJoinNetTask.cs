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

	public TeamJoinNetTask(int _1, GameFunctionType _1, int _1)
	{
		m_teamId = _1;
		m_functionType = _1;
		m_sectionId = _1;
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

	private void OnTeamJoinAck(int _1, ISectionTeam _1)
	{
		m_result = _1;
		m_team = _1;
		OnTransactionComplete();
	}
}
