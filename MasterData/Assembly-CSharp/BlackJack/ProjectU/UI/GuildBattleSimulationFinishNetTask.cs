using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSimulationFinishNetTask : NetWorkTaskBase
{
	private int m_attackIndex;

	private BattleRecord m_record;

	public GuildBattleSimulationFinishNetTask(int _1, BattleRecord _1)
	{
		m_attackIndex = _1;
		m_record = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSimulateAttackFormationFinishAck += OnNetTaskAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSimulateAttackFormationFinishAck -= OnNetTaskAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleSimulateAttackFormationFinishReq(m_attackIndex, m_record);
		}
		return true;
	}

	private void OnNetTaskAck(int _1, int _1, bool _1)
	{
		Result = _1;
		Stop();
	}
}
