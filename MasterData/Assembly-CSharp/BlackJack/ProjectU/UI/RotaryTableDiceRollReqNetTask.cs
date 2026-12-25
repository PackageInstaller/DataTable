using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RotaryTableDiceRollReqNetTask : RotaryTableNetTaskBase<RotaryTableDiceRollReqNetTask>
{
	private bool m_isAutoShowErrorCode = true;

	private int m_activityId;

	private bool m_isTen;

	public bool isTen { get; private set; }

	public bool isLucky { get; private set; }

	public int stopSlot { get; private set; }

	public int rollNum { get; private set; }

	public List<BagItem> rewardItems { get; private set; }

	protected override bool IsAutoShowErrorCode => m_isAutoShowErrorCode;

	public RotaryTableDiceRollReqNetTask(int p1, bool p2, bool p3 = true)
	{
		m_isAutoShowErrorCode = p3;
		m_autoRetry = false;
		m_activityId = p1;
		m_isTen = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendDiceRollReq(m_activityId, m_isTen);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnReceiveDiceRollAck += OnReceiveDiceRollAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnReceiveDiceRollAck -= OnReceiveDiceRollAck;
	}

	private void OnReceiveDiceRollAck(int p1, bool p2, bool p3, int p4, int p5, List<BagItem> p6)
	{
		Result = p1;
		isTen = p2;
		isLucky = p3;
		stopSlot = p4;
		rollNum = p5;
		rewardItems = p6;
		OnTransactionComplete();
	}
}
