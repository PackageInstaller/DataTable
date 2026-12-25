using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class ProcessRewardReceiveNetTask : NetWorkTaskBase
{
	private int m_id;

	private int m_progress;

	public List<BagItem> RewardItems { get; set; }

	public ProcessRewardReceiveNetTask(int p1, int p2)
	{
		m_id = p1;
		m_progress = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnProgressRewardReceiveAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnProgressRewardReceiveAck -= OnAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendProgressRewardReceiveReq(m_id, m_progress);
	}

	protected void OnAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		RewardItems = p4;
		Result = p1;
		OnTransactionComplete();
	}
}
