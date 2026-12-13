namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public BuildingUpgradeNetTask(int _1)
	{
		m_buildingId = _1;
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

	private void OnReqUpgradeAck(int _1, int _1)
	{
		Result = _1;
		m_buildingId = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomeBuildingUpgradeReq(m_buildingId);
	}
}
