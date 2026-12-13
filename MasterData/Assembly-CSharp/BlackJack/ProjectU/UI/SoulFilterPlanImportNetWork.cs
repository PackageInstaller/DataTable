using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SoulFilterPlanImportNetWork : NetWorkTaskBase
{
	private IEnumerable<SoulFilterPlanInfo> m_plans;

	public List<SoulFilterPlanInfo> ImportPlans { get; private set; }

	public SoulFilterPlanImportNetWork(IEnumerable<SoulFilterPlanInfo> _1)
	{
		m_plans = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSoulFilterPlanImportReq(m_plans);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanImportAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanImportAck -= OnAck;
		}
	}

	private void OnAck(int _1, List<SoulFilterPlanInfo> _1)
	{
		Result = _1;
		ImportPlans = _1;
		OnTransactionComplete();
	}
}
