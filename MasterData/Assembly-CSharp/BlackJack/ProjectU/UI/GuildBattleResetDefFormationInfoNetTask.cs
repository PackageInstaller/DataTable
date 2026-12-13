using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleResetDefFormationInfoNetTask : NetWorkTaskBase
{
	private int m_index;

	private bool m_isManage;

	public GuildBattleResetDefFormationInfoNetTask(int _1, bool _1)
	{
		m_index = _1;
		m_isManage = _1;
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

	private void OnRestAck(int _1, int _1)
	{
		Result = _1;
		Stop();
	}
}
