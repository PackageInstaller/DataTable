namespace BlackJack.ProjectU.UI;

public class FarmStartPlantNetTask : NetWorkTaskBase
{
	private int m_buildingId;

	private int m_landIndex;

	private int m_seedId;

	public FarmStartPlantNetTask(int p1, int p2, int p3)
	{
		m_buildingId = p1;
		m_landIndex = p2;
		m_seedId = p3;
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

	private void OnPlantSeedAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
