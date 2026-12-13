namespace BlackJack.ProjectU.UI;

public class PeakArenaKOInfoReqNetTask : PeakArenaNetTaskBase<PeakArenaKOInfoReqNetTask>
{
	private int m_seasonId;

	public PeakArenaKOInfoReqNetTask(int _1 = 0)
	{
		m_seasonId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaPlayOffInfoGetReq(m_seasonId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaPlayOffInfoUpdate += OnKOReadyStateChange;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaPlayOffInfoUpdate -= OnKOReadyStateChange;
	}

	private void OnKOReadyStateChange()
	{
		Result = 0;
		OnTransactionComplete();
	}
}
