using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneMergeMakeResNetTask : NetWorkTaskBase
{
	public List<BagItem> m_resItems = new List<BagItem>(3);

	public long m_selinstanceId;

	public SoulStoneMergeMakeResNetTask(long p1)
	{
		m_selinstanceId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRemakeSelectedAck += OnSoulRemakeSelAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRemakeSelectedAck -= OnSoulRemakeSelAck;
		}
	}

	private void OnSoulRemakeSelAck(int p1, long p2, List<BagItem> p3)
	{
		Result = p1;
		m_selinstanceId = p2;
		m_resItems.Clear();
		m_resItems.AddRange(p3);
		SoulItemInfo p4 = GameStaticVar.gamePlayer._0024LiD<SoulItemInfo>(p2);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.OnSoulItemChangeCb_AutoMark(p4);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRemakeSelectedReq(m_selinstanceId);
	}
}
