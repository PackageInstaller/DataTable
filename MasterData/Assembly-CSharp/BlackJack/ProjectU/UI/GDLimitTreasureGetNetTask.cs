using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDLimitTreasureGetNetTask : NetWorkTaskBase<GDLimitTreasureGetNetTask>
{
	private int m_entryId;

	private int m_levelId;

	private int m_treasureId;

	public List<BagItem> Reward { get; private set; }

	public GDLimitTreasureGetNetTask(int _1, int _1, int _1)
	{
		m_entryId = _1;
		m_levelId = _1;
		m_treasureId = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Reward = _1;
		OnTransactionComplete();
	}
}
