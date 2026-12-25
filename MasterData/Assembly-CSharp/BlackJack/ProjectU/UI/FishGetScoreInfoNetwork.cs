using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FishGetScoreInfoNetwork : NetWorkTaskBase
{
	public FishGetScoreInfoNetwork()
		: base(10f, p2: true, p3: false)
	{
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventFishGetScoreInfoAck += OnFishGetScoreInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventFishGetScoreInfoAck -= OnFishGetScoreInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendFishGetScoreInfoReq();
		}
		return flag;
	}

	private void OnFishGetScoreInfoAck(int p1, List<FishScoreInfo> p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
