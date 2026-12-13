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

	public ProcessRewardReceiveNetTask(int _1, int _1)
	{
		m_id = _1;
		m_progress = _1;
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

	protected void OnAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		RewardItems = _1;
		Result = _1;
		OnTransactionComplete();
	}
}
