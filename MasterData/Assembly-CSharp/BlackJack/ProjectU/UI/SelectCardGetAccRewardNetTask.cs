using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SelectCardGetAccRewardNetTask : NetWorkTaskBase
{
	public Action<int, List<BagItem>> onGetRwd;

	private int m_exchangeId;

	private bool m_isNewConf;

	private int m_fromId;

	private int m_toId;

	public SelectCardGetAccRewardNetTask(int p1, bool p2 = false, int p3 = 0, int p4 = 0)
	{
		m_exchangeId = p1;
		m_isNewConf = p2;
		m_fromId = p3;
		m_toId = p4;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnCardPoolExchange += OnCardPoolExchangeAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCardPoolExchange -= OnCardPoolExchangeAck;
		}
	}

	private void OnCardPoolExchangeAck(int p1, int p2, List<BagItem> p3)
	{
		Stop();
		if (onGetRwd != null)
		{
			onGetRwd(p1, p3);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCardPoolExchangeReq(m_exchangeId, m_isNewConf, m_fromId, m_toId);
	}
}
