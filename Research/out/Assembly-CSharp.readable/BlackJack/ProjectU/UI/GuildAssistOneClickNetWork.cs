using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public class GuildAssistOneClickNetWork : NetWorkTaskBase
{
	private IEnumerable<UTuple<ulong, int, int>> m_assistCooperateMissions;

	private IEnumerable<ulong> m_shareMissions;

	public List<BagItem> m_rewards;

	public int m_addReputation;

	public GuildAssistOneClickNetWork(IEnumerable<UTuple<ulong, int, int>> p1, IEnumerable<ulong> p2)
		: base(10f, p2: true, p3: false)
	{
		m_assistCooperateMissions = p1;
		m_shareMissions = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAssistOneClickAck += OnGuildAssistOneClickAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAssistOneClickAck -= OnGuildAssistOneClickAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildAssistOneClickReq(m_assistCooperateMissions, m_shareMissions);
		}
		return flag;
	}

	private void OnGuildAssistOneClickAck(int p1, List<BagItem> p2, List<ulong> p3, int p4)
	{
		Result = p1;
		m_rewards = p2;
		m_addReputation = p4;
		OnTransactionComplete();
	}
}
