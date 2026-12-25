using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSwapDefFormationIndexNetTask : NetWorkTaskBase
{
	private int m_fromIndex;

	private int m_toIndex;

	public GuildBattleSwapDefFormationIndexNetTask(int p1, int p2)
	{
		m_fromIndex = p1;
		m_toIndex = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSwapDefFormationIndexAck += OnNetTaskAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleSwapDefFormationIndexAck -= OnNetTaskAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleSwapDefFormationIndexReq(m_fromIndex, m_toIndex);
		}
		return true;
	}

	private void OnNetTaskAck(int p1, int p2, int p3)
	{
		Result = p1;
		Stop();
	}
}
