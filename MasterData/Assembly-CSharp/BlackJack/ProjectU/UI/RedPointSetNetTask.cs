using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class RedPointSetNetTask : NetWorkTaskBase
{
	private List<int> m_redPoints;

	public RedPointSetNetTask(List<int> p1)
	{
		m_redPoints = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRedPointSetAck += OnRedPointSetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRedPointSetAck -= OnRedPointSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendRedPointSetReq(m_redPoints);
		}
		return flag;
	}

	protected void OnRedPointSetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
