using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeCancelNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public List<BagItem> m_backMaterials;

	public BuildingUpgradeCancelNetTask(int p1)
	{
		m_buildingId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomeBuildingUpgradeCancelAck += OnUpgradeCancelAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomeBuildingUpgradeCancelAck -= OnUpgradeCancelAck;
	}

	private void OnUpgradeCancelAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		m_buildingId = p2;
		m_backMaterials = p3;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomeBuildingUpgradeCancelReq(m_buildingId);
	}
}
