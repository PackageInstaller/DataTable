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

	private void OnPeakArenaAllSeasonChampionsAck(int p1, List<PeakArenaChampionInfo> p2)
	{
		Result = p1;
		Champions = p2;
		OnTransactionComplete();
	}
}
