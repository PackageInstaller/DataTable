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

	public CatBlindBoxDrawPrizeNetTask(int _1, int _1, int _1)
	{
		m_machineId = _1;
		m_prizePoolId = _1;
		m_count = _1;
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

	private void OnPinBallSlotMachineAck(int _1, IDictionary<int, int> _1, IList<BagItem> _1)
	{
		Result = _1;
		PrizeInfos = _1;
		RewardItems = _1.ToList();
		OnTransactionComplete();
	}
}
