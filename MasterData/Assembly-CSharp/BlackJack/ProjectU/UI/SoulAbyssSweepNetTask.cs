using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssSweepNetTask : ProjectUNetWorkTansactionTask
{
	private int m_levelId;

	private int m_sweepCount;

	private int m_id;

	protected override bool needHandleErrorCode => false;

	public List<BagItem> SweepRewards { get; private set; }

	public SoulAbyssSweepNetTask(int p1, int p2)
	{
		m_levelId = p1;
		m_sweepCount = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnAbysslChallengeSweepAck += OnAbyssChallengeSweepAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnAbysslChallengeSweepAck -= OnAbyssChallengeSweepAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendAbysslChallengeSweepReq(m_levelId, m_sweepCount);
		}
		return result;
	}

	private void OnAbyssChallengeSweepAck(int p1, List<BagItem> p2)
	{
		m_result = p1;
		SweepRewards = p2;
		OnTransactionComplete();
	}
}
