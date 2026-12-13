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

	public SoulAbyssSweepNetTask(int _1, int _1)
	{
		m_levelId = _1;
		m_sweepCount = _1;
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

	private void OnAbyssChallengeSweepAck(int _1, List<BagItem> _1)
	{
		m_result = _1;
		SweepRewards = _1;
		OnTransactionComplete();
	}
}
