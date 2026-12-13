using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianQuestionCompleteNetTask : NetWorkTaskBase
{
	private int m_caseId = -1;

	private int m_questionId = -1;

	private List<int> m_clueIds;

	public BaoQingTianQuestionCompleteNetTask(int _1, int _1, List<int> _1)
	{
		m_caseId = _1;
		m_questionId = _1;
		m_clueIds = _1;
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

	protected void OnQuestionCompleteAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
