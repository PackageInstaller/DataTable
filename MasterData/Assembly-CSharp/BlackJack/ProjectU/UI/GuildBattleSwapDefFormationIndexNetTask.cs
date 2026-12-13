using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleSwapDefFormationIndexNetTask : NetWorkTaskBase
{
	private int m_fromIndex;

	private int m_toIndex;

	public GuildBattleSwapDefFormationIndexNetTask(int _1, int _1)
	{
		m_fromIndex = _1;
		m_toIndex = _1;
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

	private void OnNetTaskAck(int _1, int _1, int _1)
	{
		Result = _1;
		Stop();
	}
}
