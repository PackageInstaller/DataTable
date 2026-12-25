using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianQuestionCompleteNetTask : NetWorkTaskBase
{
	private int m_caseId = -1;

	private int m_questionId = -1;

	private List<int> m_clueIds;

	public BaoQingTianQuestionCompleteNetTask(int p1, int p2, List<int> p3)
	{
		m_caseId = p1;
		m_questionId = p2;
		m_clueIds = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnBaoQingTianQuestionCompleteAck += OnQuestionCompleteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnBaoQingTianQuestionCompleteAck -= OnQuestionCompleteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().SendBaoQingTianQuestionCompleteReq(m_caseId, m_questionId, m_clueIds);
	}

	protected void OnQuestionCompleteAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
