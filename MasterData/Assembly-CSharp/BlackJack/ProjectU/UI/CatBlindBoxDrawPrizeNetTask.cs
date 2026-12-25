using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CatBlindBoxDrawPrizeNetTask : ProjectUNetWorkTansactionTask
{
	private int m_machineId;

	private int m_prizePoolId;

	private int m_count;

	protected override bool needHandleErrorCode => false;

	public IDictionary<int, int> PrizeInfos { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public CatBlindBoxDrawPrizeNetTask(int p1, int p2, int p3)
	{
		m_machineId = p1;
		m_prizePoolId = p2;
		m_count = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnDrawFromPinBallSlotMachineAck += OnPinBallSlotMachineAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnDrawFromPinBallSlotMachineAck -= OnPinBallSlotMachineAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendDrawFromPinBallSlotMachineReq(m_machineId, m_count, m_prizePoolId);
		}
		return result;
	}

	private void OnPinBallSlotMachineAck(int p1, IDictionary<int, int> p2, IList<BagItem> p3)
	{
		Result = p1;
		PrizeInfos = p2;
		RewardItems = p3.ToList();
		OnTransactionComplete();
	}
}
