using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FarmBatchCompleteNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public Dictionary<int, List<BagItem>> m_rewards;

	public FarmBatchCompleteNetTask(int p1)
	{
		m_buildingId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnHomePlantBatchCompleteAck += OnConfirmBatchComplete;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnHomePlantBatchCompleteAck -= OnConfirmBatchComplete;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendHomePlantBatchCompleteReq(m_buildingId);
	}

	private void OnConfirmBatchComplete(int p1, Dictionary<int, List<BagItem>> p2)
	{
		Result = p1;
		m_rewards = p2;
		OnTransactionComplete();
	}
}
