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

	public SelectCardGetAccRewardNetTask(int _1, bool _1 = false, int _1 = 0, int _1 = 0)
	{
		m_exchangeId = _1;
		m_isNewConf = _1;
		m_fromId = _1;
		m_toId = _1;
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

	private void OnCardPoolExchangeAck(int _1, int _1, List<BagItem> _1)
	{
		Stop();
		if (onGetRwd != null)
		{
			onGetRwd(_1, _1);
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCardPoolExchangeReq(m_exchangeId, m_isNewConf, m_fromId, m_toId);
	}
}
