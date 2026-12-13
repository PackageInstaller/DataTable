namespace BlackJack.ProjectU.UI;

public class PeakArenaBloodTitleUnlockReqNetTask : PeakArenaNetTaskBase<PeakArenaBloodTitleUnlockReqNetTask>
{
	public int CharId { get; private set; }

	public int TitleId { get; private set; }

	public PeakArenaBloodTitleUnlockReqNetTask(int _1, int _1)
	{
		CharId = _1;
		TitleId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaBloodTitleUnlockReq(CharId, TitleId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBloodTitleUnlockAck += PeakArenaBloodTitleUnlockAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaBloodTitleUnlockAck -= PeakArenaBloodTitleUnlockAck;
	}

	private void PeakArenaBloodTitleUnlockAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
