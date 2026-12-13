using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakPVPCancelWaitingForOpponentNetTask : NetWorkTaskBase
{
	private int m_mode;

	public PeakPVPCancelWaitingForOpponentNetTask(int _1)
	{
		m_mode = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventPeakArenaCancelMatchingAck += OnRealTimePVPCancelWaitingForOpponentAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaCancelMatchingAck -= OnRealTimePVPCancelWaitingForOpponentAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaCancelMatchingReq(m_mode);
	}

	protected void OnRealTimePVPCancelWaitingForOpponentAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
