namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeCompleteNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public BuildingUpgradeCompleteNetTask(int p1)
	{
		m_buildingId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomeBuildingUpgradeCompleteAck += OnUpgradeCompleteAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomeBuildingUpgradeCompleteAck -= OnUpgradeCompleteAck;
	}

	private void OnUpgradeCompleteAck(int p1, int p2)
	{
		Result = p1;
		m_buildingId = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomeBuildingUpgradeCompleteReq(m_buildingId);
	}
}
