using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenSelectCardNetTask : NetWorkTaskBase<SouShenSelectCardNetTask>
{
	private readonly int m_cardPoolId;

	private readonly int m_drawCount;

	public SouShenCardPoolInfo PoolInfo { get; private set; }

	public int CardNum { get; private set; }

	public List<int> CardIds { get; private set; }

	public List<int> DecomposeCardIds { get; private set; }

	public int DecomposeItemNum { get; private set; }

	public SouShenSelectCardNetTask(int p1, int p2 = 1)
	{
		m_cardPoolId = p1;
		m_drawCount = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenSelectCardReq(m_cardPoolId, m_drawCount);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenSouShenSelectCardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenSouShenSelectCardAck -= OnAck;
	}

	private void OnAck(int p1, SouShenCardPoolInfo p2, int p3, List<int> p4, List<int> p5, int p6)
	{
		Result = p1;
		PoolInfo = p2;
		CardNum = p3;
		CardIds = p4;
		DecomposeCardIds = p5;
		DecomposeItemNum = p6;
		OnTransactionComplete();
	}
}
