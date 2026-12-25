using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FarmCompletePlantNetTask : NetWorkTaskBase
{
	public int m_landIndex;

	private int m_buildingId;

	public List<BagItem> m_reward = new List<BagItem>();

	public FarmCompletePlantNetTask(int p1, int p2)
	{
		m_buildingId = p1;
		m_landIndex = p2;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomePlantCompleteAck -= OnHomePlantCompleteAck;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomePlantCompleteAck += OnHomePlantCompleteAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomePlantCompleteReq(m_buildingId, m_landIndex);
	}

	private void OnHomePlantCompleteAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_reward = p2;
		OnTransactionComplete();
	}
}
