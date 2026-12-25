namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public BuildingUpgradeNetTask(int p1)
	{
		m_buildingId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomeBuildingUpgradeAck += OnReqUpgradeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomeBuildingUpgradeAck -= OnReqUpgradeAck;
	}

	private void OnReqUpgradeAck(int p1, int p2)
	{
		Result = p1;
		m_buildingId = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomeBuildingUpgradeReq(m_buildingId);
	}
}
