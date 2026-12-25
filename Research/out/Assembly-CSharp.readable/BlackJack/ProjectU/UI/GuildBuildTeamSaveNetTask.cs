using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBuildTeamSaveNetTask : NetWorkTaskBase
{
	private int m_index = -1;

	private List<int> m_charList;

	public GuildBuildTeamSaveNetTask(int p1, List<int> p2)
	{
		m_index = p1;
		m_charList = p2;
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

	private void OnGuildBuildTeamSaveAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
