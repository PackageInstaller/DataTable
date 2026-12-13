using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class SoulFilterPlanGetExportInfoNetWork : NetWorkTaskBase
{
	private string m_key;

	public PlayerSimpleInfo PlayerInfo { get; private set; }

	public List<SoulFilterPlanInfo> SharePlans { get; private set; }

	public SoulFilterPlanGetExportInfoNetWork(string _1)
	{
		m_key = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return flag;
		}
		return flag & projectUPlayerContext.SendSoulFilterPlanGetExportedInfoReq(m_key);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanGetExportedInfoAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulFilterPlanGetExportedInfoAck -= OnAck;
		}
	}

	private void OnAck(int _1, PlayerSimpleInfo _1, List<SoulFilterPlanInfo> _1)
	{
		Result = _1;
		PlayerInfo = _1;
		SharePlans = _1;
		OnTransactionComplete();
	}
}
