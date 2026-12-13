using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTCreditBossBattleCreditGetNetTask : NetWorkTaskBase<GDTCreditBossBattleCreditGetNetTask>
{
	private int m_entryId;

	private int m_stageIndex;

	public List<BagItem> Reward { get; private set; }

	public GDTCreditBossBattleCreditGetNetTask(int _1, int _1)
	{
		m_entryId = _1;
		m_stageIndex = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Reward = _1;
		OnTransactionComplete();
	}
}
