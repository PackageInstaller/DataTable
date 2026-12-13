using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SoulFilterPlanAddReqNetWork : NetWorkTaskBase
{
	private SoulFilterPlanInfo m_planInfo;

	public SoulFilterPlanAddReqNetWork(SoulFilterPlanInfo _1)
	{
		m_planInfo = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSoulFilterPlanAddReq(m_planInfo);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanAddAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanAddAck -= OnAck;
		}
	}

	private void OnAck(int _1, SoulFilterPlanInfo _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
