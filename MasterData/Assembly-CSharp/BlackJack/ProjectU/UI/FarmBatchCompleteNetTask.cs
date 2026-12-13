using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FarmBatchCompleteNetTask : NetWorkTaskBase
{
	public int m_buildingId;

	public Dictionary<int, List<BagItem>> m_rewards;

	public FarmBatchCompleteNetTask(int _1)
	{
		m_buildingId = _1;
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

	private void OnConfirmBatchComplete(int _1, Dictionary<int, List<BagItem>> _1)
	{
		Result = _1;
		m_rewards = _1;
		OnTransactionComplete();
	}
}
