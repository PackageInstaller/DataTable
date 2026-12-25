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

	public TeamViewNetTask(GameFunctionType p1, int p2, int p3)
	{
		m_functionType = p1;
		m_chapterId = p2;
		m_sectionId = p3;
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

	private void OnTeamViewAck(int p1, List<ISectionTeam> p2)
	{
		m_result = p1;
		m_teamList = p2;
		OnTransactionComplete();
	}
}
