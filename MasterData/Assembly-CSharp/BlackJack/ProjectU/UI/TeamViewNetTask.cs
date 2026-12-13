using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TeamViewNetTask : ProjectUNetWorkTansactionTask
{
	private List<ISectionTeam> m_teamList;

	private GameFunctionType m_functionType;

	private int m_chapterId;

	private int m_sectionId;

	public List<ISectionTeam> teamList => m_teamList;

	public TeamViewNetTask(GameFunctionType _1, int _1, int _1)
	{
		m_functionType = _1;
		m_chapterId = _1;
		m_sectionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamViewAck += OnTeamViewAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnTeamViewAck -= OnTeamViewAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendTeamViewReq(m_functionType, m_chapterId, m_sectionId);
		}
		return result;
	}

	private void OnTeamViewAck(int _1, List<ISectionTeam> _1)
	{
		m_result = _1;
		m_teamList = _1;
		OnTransactionComplete();
	}
}
