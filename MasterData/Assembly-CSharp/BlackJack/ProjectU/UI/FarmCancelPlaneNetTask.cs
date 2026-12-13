using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FarmCancelPlaneNetTask : NetWorkTaskBase
{
	private int m_landIndex;

	private int m_buildingId;

	public List<BagItem> m_returnItems;

	public FarmCancelPlaneNetTask(int _1, int _1)
	{
		m_buildingId = _1;
		m_landIndex = _1;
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

	private void OnHomePlantCancelAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_returnItems = _1;
		OnTransactionComplete();
	}
}
