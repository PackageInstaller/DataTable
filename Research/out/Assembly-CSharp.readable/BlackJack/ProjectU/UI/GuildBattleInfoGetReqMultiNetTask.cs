using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleInfoGetReqMultiNetTask : NetWorkTaskBase
{
	private GuildBattleEntityInfoType[] m_types;

	public GuildBattleInfoGetReqMultiNetTask(params GuildBattleEntityInfoType[] p1)
		: base(10f, p2: true, p3: false)
	{
		m_types = p1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleInfoGetReq(m_types);
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleInfoGetAck += OnGuildBattleInfoGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleInfoGetAck -= OnGuildBattleInfoGetAck;
		}
	}

	private void OnGuildBattleInfoGetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
