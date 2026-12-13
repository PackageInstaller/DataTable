using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OperationalSurveyCommitNetTask : NetWorkTaskBase
{
	private int m_surveyIndex;

	public OperationalSurveyCommitNetTask(int _1)
	{
		m_surveyIndex = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSurveyCommitAck += OnSurveyCommitAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSurveyCommitAck -= OnSurveyCommitAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendSurveyCommitReq(m_surveyIndex);
		}
		return flag;
	}

	private void OnSurveyCommitAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
