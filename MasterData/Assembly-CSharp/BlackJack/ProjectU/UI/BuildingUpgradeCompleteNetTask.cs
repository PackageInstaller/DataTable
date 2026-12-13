namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeCompleteNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public BuildingUpgradeCompleteNetTask(int _1)
	{
		m_buildingId = _1;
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

	private void OnUpgradeCompleteAck(int _1, int _1)
	{
		Result = _1;
		m_buildingId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomeBuildingUpgradeCompleteReq(m_buildingId);
	}
}
