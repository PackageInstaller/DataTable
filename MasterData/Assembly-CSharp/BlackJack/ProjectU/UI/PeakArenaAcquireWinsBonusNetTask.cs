using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakArenaAcquireWinsBonusNetTask : NetWorkTaskBase
{
	public List<BagItem> Reward;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventPeakArenaWeekFirstWinAck += OnPeakArenaAcquireWinsBonusAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaWeekFirstWinAck -= OnPeakArenaAcquireWinsBonusAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaWeekFirstWinReq();
	}

	protected void OnPeakArenaAcquireWinsBonusAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		Reward = _1;
		OnTransactionComplete();
	}
}
