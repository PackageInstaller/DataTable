using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SendChatReportReqNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_reportItemId;

	private string m_reportReason;

	public string UserId => m_userId;

	public SendChatReportReqNetTask(string p1, int p2, string p3)
	{
		m_userId = p1;
		m_reportItemId = p2;
		m_reportReason = p3;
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

	protected void OnChatMessageAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
