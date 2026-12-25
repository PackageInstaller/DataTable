using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamCreateNetTask : ProjectUNetWorkTansactionTask
{
	private ISectionTeam m_sectionTeam;

	private GameFunctionType m_functionType;

	private int m_sectionId;

	private TeamSetting m_setting;

	protected override bool needHandleErrorCode => false;

	public ISectionTeam sectionTeam => m_sectionTeam;

	public TeamCreateNetTask(GameFunctionType p1, int p2, TeamSetting p3)
	{
		m_functionType = p1;
		m_sectionId = p2;
		m_setting = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamCreateAck += OnTeamCreateAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamCreateAck -= OnTeamCreateAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamCreateReq(m_functionType, m_sectionId, m_setting);
		}
		return result;
	}

	private void OnTeamCreateAck(int p1, ISectionTeam p2)
	{
		m_result = p1;
		m_sectionTeam = p2;
		OnTransactionComplete();
	}
}
