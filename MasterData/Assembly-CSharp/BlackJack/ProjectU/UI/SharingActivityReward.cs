using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SharingActivityReward : NetWorkTaskBase
{
	private ulong m_instanceId;

	public SharingActivityReward(ulong _1)
		: base(10f, false, false)
	{
		m_instanceId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSharingActivityAck += OnSharingActivityAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSharingActivityAck -= OnSharingActivityAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendSharingActivityReq(m_instanceId);
		}
		return flag;
	}

	private void OnSharingActivityAck(int _1, ulong _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
