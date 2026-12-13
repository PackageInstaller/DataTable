using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BuildingUpgradeCancelNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public List<BagItem> m_backMaterials;

	public BuildingUpgradeCancelNetTask(int _1)
	{
		m_buildingId = _1;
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

	private void OnUpgradeCancelAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_buildingId = _1;
		m_backMaterials = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomeBuildingUpgradeCancelReq(m_buildingId);
	}
}
