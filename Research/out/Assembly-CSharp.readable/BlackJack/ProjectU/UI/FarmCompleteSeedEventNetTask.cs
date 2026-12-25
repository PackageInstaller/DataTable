namespace BlackJack.ProjectU.UI;

public class FarmCompleteSeedEventNetTask : NetWorkTaskBase
{
	private int m_landIndex;

	private int m_seedEventId;

	public FarmCompleteSeedEventNetTask(int p1, int p2)
	{
		m_landIndex = p1;
		m_seedEventId = p2;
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

	private void OnConfirmFertilizeAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
