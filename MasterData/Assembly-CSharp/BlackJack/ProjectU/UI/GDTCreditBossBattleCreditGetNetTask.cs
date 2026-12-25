using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTCreditBossBattleCreditGetNetTask : NetWorkTaskBase<GDTCreditBossBattleCreditGetNetTask>
{
	private int m_entryId;

	private int m_stageIndex;

	public List<BagItem> Reward { get; private set; }

	public GDTCreditBossBattleCreditGetNetTask(int p1, int p2)
	{
		m_entryId = p1;
		m_stageIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationBossBattleCreditGetReq(m_entryId, m_stageIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBossBattleCreditGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationBossBattleCreditGetAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		Reward = p2;
		OnTransactionComplete();
	}
}
