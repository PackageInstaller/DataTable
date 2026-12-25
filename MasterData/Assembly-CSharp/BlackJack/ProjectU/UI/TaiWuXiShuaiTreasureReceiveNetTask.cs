using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiTreasureReceiveNetTask : NetWorkTaskBase<TaiWuXiShuaiTreasureReceiveNetTask>
{
	private readonly int m_entryId;

	private readonly int m_mapId;

	private readonly int m_treasureNodeId;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiTreasureReceiveNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_mapId = p2;
		m_treasureNodeId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendTaiWuXiShuaiTreasureReceiveReq(m_entryId, m_mapId, m_treasureNodeId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnTaiWuXiShuaiTreasureReceiveAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnTaiWuXiShuaiTreasureReceiveAck -= OnAck;
		base.UnregisterNetworkEvent();
	}

	private void OnAck(int p1, int p2, int p3, int p4, List<BagItem> p5)
	{
		if (p2 == m_entryId && p3 == m_mapId && p4 == m_treasureNodeId)
		{
			Result = p1;
			Rewards = p5;
			OnTransactionComplete();
		}
	}
}
