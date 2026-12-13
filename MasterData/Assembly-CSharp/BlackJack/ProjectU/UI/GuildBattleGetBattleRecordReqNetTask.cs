using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGetBattleRecordReqNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	public BattleRecord battleRecord { get; private set; }

	public GuildBattleGetBattleRecordReqNetTask(ulong _1)
		: base(10f, true, false)
	{
		m_instanceId = _1;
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

	private void OnGuildBattleInfoGetAck(int _1, ulong _1, BattleRecord _1)
	{
		Result = _1;
		battleRecord = _1;
		OnTransactionComplete();
	}
}
