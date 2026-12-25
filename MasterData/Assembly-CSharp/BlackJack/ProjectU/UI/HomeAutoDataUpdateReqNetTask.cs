using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class HomeAutoDataUpdateReqNetTask : NetWorkTaskBase
{
	private int m_foodId;

	private List<HomeAutoTravelData> m_autoTravelDatas;

	public List<BagItem> RewardItems { get; private set; }

	public HomeAutoDataUpdateReqNetTask(int p1, List<HomeAutoTravelData> p2)
	{
		m_foodId = p1;
		m_autoTravelDatas = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoDataUpdateAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoDataUpdateAck -= OnAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeAutoDataUpdateReq(m_foodId, m_autoTravelDatas);
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		if (p1 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
		Result = p1;
		RewardItems = p2;
		OnTransactionComplete();
	}
}
