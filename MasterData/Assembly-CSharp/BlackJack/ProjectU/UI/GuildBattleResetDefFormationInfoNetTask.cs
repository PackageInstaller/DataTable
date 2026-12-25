using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleResetDefFormationInfoNetTask : NetWorkTaskBase
{
	private int m_index;

	private bool m_isManage;

	public GuildBattleResetDefFormationInfoNetTask(int p1, bool p2)
	{
		m_index = p1;
		m_isManage = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleResetDefFormationInfoAck += OnRestAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleResetDefFormationInfoAck -= OnRestAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGuildBattleResetDefFormationInfoReq(m_index, m_isManage);
		}
		return true;
	}

	private void OnRestAck(int p1, int p2)
	{
		Result = p1;
		Stop();
	}
}
