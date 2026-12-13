namespace BlackJack.ProjectU.UI;

public class FarmCompleteSeedEventNetTask : NetWorkTaskBase
{
	private int m_landIndex;

	private int m_seedEventId;

	public FarmCompleteSeedEventNetTask(int _1, int _1)
	{
		m_landIndex = _1;
		m_seedEventId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomePlantSeedEventCompleteAck += OnConfirmFertilizeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomePlantSeedEventCompleteAck -= OnConfirmFertilizeAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomePlantSeedEventCompleteReq(m_landIndex, m_seedEventId);
	}

	private void OnConfirmFertilizeAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
