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

	public GuildAssistOneClickNetWork(IEnumerable<UTuple<ulong, int, int>> _1, IEnumerable<ulong> _1)
		: base(10f, true, false)
	{
		m_assistCooperateMissions = _1;
		m_shareMissions = _1;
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

	private void OnGuildAssistOneClickAck(int _1, List<BagItem> _1, List<ulong> _1, int _1)
	{
		Result = _1;
		m_rewards = _1;
		m_addReputation = _1;
		OnTransactionComplete();
	}
}
