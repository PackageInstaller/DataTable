using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakArenaExpressionReqNetTask : NetWorkTaskBase
{
	private string m_targetUserId;

	private int m_expressionId;

	public PeakArenaExpressionReqNetTask(string _1, int _1)
	{
		m_targetUserId = _1;
		m_expressionId = _1;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendPeakArenaExpressionReq(m_targetUserId, m_expressionId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaExpressionAck += OnMessageAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaExpressionAck -= OnMessageAck;
	}

	protected void OnMessageAck(string _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
