using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiTreasureReceiveNetTask : NetWorkTaskBase<TaiWuXiShuaiTreasureReceiveNetTask>
{
	private readonly int m_entryId;

	private readonly int m_mapId;

	private readonly int m_treasureNodeId;

	public List<BagItem> Rewards { get; private set; }

	public TaiWuXiShuaiTreasureReceiveNetTask(int _1, int _1, int _1)
	{
		m_entryId = _1;
		m_mapId = _1;
		m_treasureNodeId = _1;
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

	private void OnAck(int _1, int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 == m_entryId && _1 == m_mapId && _1 == m_treasureNodeId)
		{
			Result = _1;
			Rewards = _1;
			OnTransactionComplete();
		}
	}
}
