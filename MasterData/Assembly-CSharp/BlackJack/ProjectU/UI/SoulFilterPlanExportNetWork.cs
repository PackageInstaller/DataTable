using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SoulFilterPlanExportNetWork : NetWorkTaskBase
{
	private IEnumerable<int> m_indexs;

	public string ExportKeys { get; private set; }

	public SoulFilterPlanExportNetWork(IEnumerable<int> _1)
	{
		m_indexs = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSoulFilterPlanExportReq(m_indexs);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanExportAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanExportAck -= OnAck;
		}
	}

	private void OnAck(int _1, string _1)
	{
		Result = _1;
		ExportKeys = _1;
		OnTransactionComplete();
	}
}
