using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class EverydaySignNetTask : NetWorkTaskBase
{
	public BagItem Rewards { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnEveryDaySignAck += OnEverydaySignAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnEveryDaySignAck -= OnEverydaySignAck;
		}
	}

	protected void OnEverydaySignAck(int p1, BagItem p2)
	{
		Result = p1;
		Rewards = p2;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendEveryDaySignReq();
	}
}
