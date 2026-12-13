using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildAssistSharedDelegateMissionNetWork : NetWorkTaskBase
{
	private ulong m_seq;

	public int AddReputation { get; private set; }

	public GuildAssistSharedDelegateMissionNetWork(ulong _1)
	{
		m_seq = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAssistSharedDelegateMissionAck += OnGuildAssistSharedDelegateMissionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAssistSharedDelegateMissionAck -= OnGuildAssistSharedDelegateMissionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildAssistSharedDelegateMissionReq(m_seq);
		}
		return flag;
	}

	private void OnGuildAssistSharedDelegateMissionAck(int _1, int _1)
	{
		Result = _1;
		AddReputation = _1;
		OnTransactionComplete();
	}
}
