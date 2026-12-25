using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDLimitTreasureGetNetTask : NetWorkTaskBase<GDLimitTreasureGetNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private int m_treasureId;

	public List<BagItem> Reward { get; private set; }

	public GDLimitTreasureGetNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_levelId = p2;
		m_treasureId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationLimitTreasureGetReq(m_entryId, m_levelId, m_treasureId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationLimitTreasureGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationLimitTreasureGetAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Reward = p2;
		OnTransactionComplete();
	}
}
