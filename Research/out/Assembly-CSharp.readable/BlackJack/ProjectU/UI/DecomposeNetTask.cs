using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class DecomposeNetTask : NetWorkTaskBase
{
	private List<BagItem> m_items;

	private List<BagItem> m_rewardItems;

	public int m_gold;

	public List<BagItem> RewardItems => m_rewardItems;

	public DecomposeNetTask(List<BagItem> p1)
	{
		m_items = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnDecomposeAck += OnDecomposeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnDecomposeAck -= OnDecomposeAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return m_playerContext.SendDecomposeReq(m_items);
	}

	private void OnDecomposeAck(int p1, List<BagItem> p2, int p3)
	{
		Result = p1;
		m_rewardItems = p2;
		m_gold = p3;
		OnTransactionComplete();
	}
}
