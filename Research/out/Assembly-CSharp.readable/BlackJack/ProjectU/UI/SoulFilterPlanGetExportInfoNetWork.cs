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

	public SoulFilterPlanGetExportInfoNetWork(string p1)
	{
		m_key = p1;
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

	private void OnAck(int p1, PlayerSimpleInfo p2, List<SoulFilterPlanInfo> p3)
	{
		Result = p1;
		PlayerInfo = p2;
		SharePlans = p3;
		OnTransactionComplete();
	}
}
