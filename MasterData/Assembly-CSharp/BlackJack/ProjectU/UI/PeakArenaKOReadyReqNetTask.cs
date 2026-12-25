namespace BlackJack.ProjectU.UI;

public class PeakArenaKOReadyReqNetTask : PeakArenaNetTaskBase<PeakArenaKOReadyReqNetTask>
{
	public bool mbReady;

	public PeakArenaKOReadyReqNetTask(bool p1 = true)
	{
		mbReady = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaPlayOffBattleReadyReq(mbReady);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaPlayOffBattleSetReadyAck += OnReadyAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaPlayOffBattleSetReadyAck -= OnReadyAck;
	}

	private void OnReadyAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
