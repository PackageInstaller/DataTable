using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SweepSpiritLightNetTask : ProjectUNetWorkTansactionTask
{
	private readonly int m_spiritLightId;

	private readonly int m_num;

	protected override bool needHandleErrorCode => false;

	public List<BagItem> Rewards { get; private set; }

	public SweepSpiritLightNetTask(int p1, int p2)
	{
		m_spiritLightId = p1;
		m_num = p2;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnSecretsSpiritLightSweepAck += OnSecretsSpiritLightSweepAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnSecretsSpiritLightSweepAck -= OnSecretsSpiritLightSweepAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendSecretsSpiritLightSweepReq(m_spiritLightId, m_num);
		}
		return result;
	}

	private void OnSecretsSpiritLightSweepAck(int p1, List<BagItem> p2)
	{
		m_result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}
}
