namespace BlackJack.ProjectU.UI;

public class FarmStartPlantNetTask : NetWorkTaskBase
{
	private int m_buildingId;

	private int m_landIndex;

	private int m_seedId;

	public FarmStartPlantNetTask(int _1, int _1, int _1)
	{
		m_buildingId = _1;
		m_landIndex = _1;
		m_seedId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomePlantSeedAck += OnPlantSeedAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomePlantSeedAck -= OnPlantSeedAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomePlantSeedReq(m_buildingId, m_landIndex, m_seedId);
	}

	private void OnPlantSeedAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
