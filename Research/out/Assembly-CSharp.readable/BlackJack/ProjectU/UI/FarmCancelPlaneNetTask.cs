using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FarmCancelPlaneNetTask : NetWorkTaskBase
{
	private int m_landIndex;

	private int m_buildingId;

	public List<BagItem> m_returnItems;

	public FarmCancelPlaneNetTask(int p1, int p2)
	{
		m_buildingId = p1;
		m_landIndex = p2;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomePlantCancelAck -= OnHomePlantCancelAck;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomePlantCancelAck += OnHomePlantCancelAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomePlantCancelReq(m_buildingId, m_landIndex);
	}

	private void OnHomePlantCancelAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_returnItems = p2;
		OnTransactionComplete();
	}
}
