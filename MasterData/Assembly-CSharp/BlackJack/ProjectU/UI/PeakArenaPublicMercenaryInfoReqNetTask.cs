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

	private void OnReqMercenaryInfoAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
