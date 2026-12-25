using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomeTravelCancelAllTask : NetWorkTaskBase
{
	public List<BagItem> m_items = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeTravelCancelAllAck += OnHomeTravelCancelAllAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeTravelCancelAllAck -= OnHomeTravelCancelAllAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeTravelCancelAllReq();
	}

	private void OnHomeTravelCancelAllAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_items = p2;
		OnTransactionComplete();
	}
}
