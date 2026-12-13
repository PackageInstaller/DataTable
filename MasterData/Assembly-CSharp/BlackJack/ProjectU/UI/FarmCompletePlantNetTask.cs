using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FarmCompletePlantNetTask : NetWorkTaskBase
{
	public int m_landIndex;

	private int m_buildingId;

	public List<BagItem> m_reward = new List<BagItem>();

	public FarmCompletePlantNetTask(int _1, int _1)
	{
		m_buildingId = _1;
		m_landIndex = _1;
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

	private void OnHomePlantCompleteAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_reward = _1;
		OnTransactionComplete();
	}
}
