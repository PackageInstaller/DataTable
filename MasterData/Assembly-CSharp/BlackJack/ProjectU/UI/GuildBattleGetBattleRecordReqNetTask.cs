using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGetBattleRecordReqNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	public BattleRecord battleRecord { get; private set; }

	public GuildBattleGetBattleRecordReqNetTask(ulong p1)
		: base(10f, p2: true, p3: false)
	{
		m_instanceId = p1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleGetBattleRecordReq(m_instanceId);
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleGetBattleRecordAck += OnGuildBattleInfoGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleGetBattleRecordAck -= OnGuildBattleInfoGetAck;
		}
	}

	private void OnGuildBattleInfoGetAck(int p1, ulong p2, BattleRecord p3)
	{
		Result = p1;
		battleRecord = p3;
		OnTransactionComplete();
	}
}
