using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSimulationStartNetTask : NetWorkTaskBase
{
	private int m_attackIndex;

	public GuildBattleSimulationStartNetTask(int p1)
	{
		m_attackIndex = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSimulateAttackFormationStartAck += OnNetTaskAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSimulateAttackFormationStartAck -= OnNetTaskAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleSimulateAttackFormationStartReq(m_attackIndex);
		}
		return true;
	}

	private void OnNetTaskAck(int p1, int p2)
	{
		Result = p1;
		Stop();
	}
}
