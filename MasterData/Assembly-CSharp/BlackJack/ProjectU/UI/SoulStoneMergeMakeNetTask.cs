using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneMergeMakeNetTask : NetWorkTaskBase
{
	public List<long> m_instanceIds = new List<long>();

	public int m_lockPropertieID = -1;

	public SoulStoneMergeMakeNetTask(long _1, long _1, int _1)
	{
		m_instanceIds.Add(_1);
		m_instanceIds.Add(_1);
		m_lockPropertieID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRemakeAck += OnSoulRemakeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulRemakeAck -= OnSoulRemakeAck;
		}
	}

	private void OnSoulRemakeAck(int _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulRemakeReq(m_instanceIds, m_lockPropertieID);
	}
}
