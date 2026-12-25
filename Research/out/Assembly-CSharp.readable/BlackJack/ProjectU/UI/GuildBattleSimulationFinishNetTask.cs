using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSimulationFinishNetTask : NetWorkTaskBase
{
	private int m_attackIndex;

	private BattleRecord m_record;

	public GuildBattleSimulationFinishNetTask(int p1, BattleRecord p2)
	{
		m_attackIndex = p1;
		m_record = p2;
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

	private void OnNetTaskAck(int p1, int p2, bool p3)
	{
		Result = p1;
		Stop();
	}
}
