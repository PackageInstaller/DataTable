using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneMergeMakeResNetTask : NetWorkTaskBase
{
	public List<BagItem> m_resItems = new List<BagItem>(3);

	public long m_selinstanceId;

	public SoulStoneMergeMakeResNetTask(long _1)
	{
		m_selinstanceId = _1;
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

	private void OnSoulRemakeSelAck(int _1, long _1, List<BagItem> _1)
	{
		Result = _1;
		m_selinstanceId = _1;
		m_resItems.Clear();
		m_resItems.AddRange(_1);
		SoulItemInfo soulItemInfo = GameStaticVar.gamePlayer._0024lcD<SoulItemInfo>(_1);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.OnSoulItemChangeCb_AutoMark(soulItemInfo);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRemakeSelectedReq(m_selinstanceId);
	}
}
