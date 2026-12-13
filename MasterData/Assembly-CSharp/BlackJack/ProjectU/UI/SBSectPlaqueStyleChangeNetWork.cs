using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SBSectPlaqueStyleChangeNetWork : NetWorkTaskBase
{
	private int m_id;

	public SBSectPlaqueStyleChangeNetWork(int _1)
	{
		m_id = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSBSectPlaqueStyleChangeReq(m_id);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectPlaqueStyleChangeAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectPlaqueStyleChangeAck -= OnAck;
		}
	}

	private void OnAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
