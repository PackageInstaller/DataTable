using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildAssistSharedDelegateMissionNetWork : NetWorkTaskBase
{
	private ulong m_seq;

	public int AddReputation { get; private set; }

	public GuildAssistSharedDelegateMissionNetWork(ulong p1)
	{
		m_seq = p1;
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

	private void OnGuildAssistSharedDelegateMissionAck(int p1, int p2)
	{
		Result = p1;
		AddReputation = p2;
		OnTransactionComplete();
	}
}
