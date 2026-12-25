namespace BlackJack.ProjectU.UI;

public class FarmBatchPlantNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public int m_seedId;

	public FarmBatchPlantNetTask(int p1, int p2)
	{
		m_buildingId = p1;
		m_seedId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomePlantBatchSeedAck += OnBatchPlantComplete;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomePlantBatchSeedAck -= OnBatchPlantComplete;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomePlantBatchSeedReq(m_buildingId, m_seedId);
	}

	private void OnBatchPlantComplete(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
