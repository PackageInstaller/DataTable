namespace BlackJack.ProjectU.UI;

public class PeakArenaBloodTitleUnlockReqNetTask : PeakArenaNetTaskBase<PeakArenaBloodTitleUnlockReqNetTask>
{
	public int CharId { get; private set; }

	public int TitleId { get; private set; }

	public PeakArenaBloodTitleUnlockReqNetTask(int p1, int p2)
	{
		CharId = p1;
		TitleId = p2;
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

	private void PeakArenaBloodTitleUnlockAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
