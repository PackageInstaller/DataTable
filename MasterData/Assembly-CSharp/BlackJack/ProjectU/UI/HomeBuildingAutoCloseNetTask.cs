using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomeBuildingAutoCloseNetTask : NetWorkTaskBase
{
	public List<BagItem> m_items = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoCloseAck += OnHomeAutoCloseAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoCloseAck -= OnHomeAutoCloseAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeAutoCloseReq();
	}

	private void OnHomeAutoCloseAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_items.AddRange(_1);
		OnTransactionComplete();
	}
}
