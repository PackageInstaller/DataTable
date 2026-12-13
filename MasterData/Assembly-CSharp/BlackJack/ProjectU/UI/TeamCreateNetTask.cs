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

	public TeamCreateNetTask(GameFunctionType _1, int _1, TeamSetting _1)
	{
		m_functionType = _1;
		m_sectionId = _1;
		m_setting = _1;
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

	private void OnTeamCreateAck(int _1, ISectionTeam _1)
	{
		m_result = _1;
		m_sectionTeam = _1;
		OnTransactionComplete();
	}
}
