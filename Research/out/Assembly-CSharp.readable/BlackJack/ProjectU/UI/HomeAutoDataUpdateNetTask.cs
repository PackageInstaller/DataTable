using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomeAutoDataUpdateNetTask : NetWorkTaskBase
{
	private int m_foodId;

	private List<HomeAutoTravelData> m_travelDatas;

	private List<BagItem> m_items = new List<BagItem>();

	public HomeAutoDataUpdateNetTask(int p1, List<HomeAutoTravelData> p2)
	{
		m_foodId = p1;
		m_travelDatas = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoDataUpdateAck += OnHomeAutoDataUpdateAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoDataUpdateAck -= OnHomeAutoDataUpdateAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeAutoDataUpdateReq(m_foodId, m_travelDatas);
	}

	private void OnHomeAutoDataUpdateAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_items.AddRange(p2);
		OnTransactionComplete();
	}
}
