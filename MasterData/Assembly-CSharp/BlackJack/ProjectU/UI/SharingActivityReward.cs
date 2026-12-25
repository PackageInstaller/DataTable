using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class SharingActivityReward : NetWorkTaskBase
{
	private ulong m_instanceId;

	public SharingActivityReward(ulong p1)
		: base(10f, p2: false, p3: false)
	{
		m_instanceId = p1;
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

	private void OnSharingActivityAck(int p1, ulong p2)
	{
		if (p2 == m_instanceId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
