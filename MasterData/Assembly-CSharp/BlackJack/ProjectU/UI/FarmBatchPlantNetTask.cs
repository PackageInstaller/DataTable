namespace BlackJack.ProjectU.UI;

public class FarmBatchPlantNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public int m_seedId;

	public FarmBatchPlantNetTask(int _1, int _1)
	{
		m_buildingId = _1;
		m_seedId = _1;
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

	private void OnBatchPlantComplete(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
