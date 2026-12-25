namespace BlackJack.ProjectU.UI;

public class PeakArenaPublicMercenaryInfoReqNetTask : PeakArenaNetTaskBase<PeakArenaPublicMercenaryInfoReqNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaPublicBoxCharacterInfosReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaPublicBoxCharacterInfosNtf += OnReqMercenaryInfoAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaPublicBoxCharacterInfosNtf -= OnReqMercenaryInfoAck;
	}

	private void OnReqMercenaryInfoAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
