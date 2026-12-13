using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class PeakArenaAllSeasonChampionsReqNetTask : PeakArenaNetTaskBase<PeakArenaAllSeasonChampionsReqNetTask>
{
	public List<PeakArenaChampionInfo> Champions { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventPeakArenaAllSeasonChampionsAck += OnPeakArenaAllSeasonChampionsAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventPeakArenaAllSeasonChampionsAck -= OnPeakArenaAllSeasonChampionsAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendPeakArenaAllSeasonChampionsReq();
		}
		return false;
	}

	private void OnPeakArenaAllSeasonChampionsAck(int _1, List<PeakArenaChampionInfo> _1)
	{
		Result = _1;
		Champions = _1;
		OnTransactionComplete();
	}
}
