using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildAssistCooperateDelegateMissionNetWork : NetWorkTaskBase
{
	private ulong m_seq;

	private int m_delegateMissionId;

	private int m_assistCharId;

	public List<BagItem> m_rewards { get; private set; }

	public GuildAssistCooperateDelegateMissionNetWork(ulong _1, int _1, int _1)
	{
		m_seq = _1;
		m_delegateMissionId = _1;
		m_assistCharId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAssistCooperateDelegateMissionAck += OnGuildAssistCooperateDelegateMissionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAssistCooperateDelegateMissionAck -= OnGuildAssistCooperateDelegateMissionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildAssistCooperateDelegateMissionReq(m_seq, m_delegateMissionId, m_assistCharId);
		}
		return flag;
	}

	private void OnGuildAssistCooperateDelegateMissionAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewards = _1;
		OnTransactionComplete();
	}
}
