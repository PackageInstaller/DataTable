using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBuildTeamSaveNetTask : NetWorkTaskBase
{
	private int m_index = -1;

	private List<int> m_charList;

	public GuildBuildTeamSaveNetTask(int _1, List<int> _1)
	{
		m_index = _1;
		m_charList = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnGuildExpeditionTeamSaveAck += OnGuildBuildTeamSaveAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnGuildExpeditionTeamSaveAck -= OnGuildBuildTeamSaveAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().SendGuildExpeditionTeamSaveReq(m_index, m_charList);
	}

	private void OnGuildBuildTeamSaveAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
