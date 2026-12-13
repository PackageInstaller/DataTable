using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SendChatReportReqNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_reportItemId;

	private string m_reportReason;

	public string UserId => m_userId;

	public SendChatReportReqNetTask(string _1, int _1, string _1)
	{
		m_userId = _1;
		m_reportItemId = _1;
		m_reportReason = _1;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendChatReportReq(m_userId, m_reportItemId, m_reportReason);
		}
		return false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatReportAck += OnChatMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnChatReportAck -= OnChatMessageAck;
		}
	}

	protected void OnChatMessageAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
