using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchDonateReqNetTask : NetWorkTaskBase
{
	private int m_researchNodeId;

	private bool m_isItem;

	public GuildResearchDonateReqNetTask(int p1, bool p2)
	{
		m_researchNodeId = p1;
		m_isItem = p2;
	}

	protected override bool StartNetWorking()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().SendGuildTalentDonateReq(m_researchNodeId, m_isItem);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnGuildTalentDonateAck += OnGuildResearchDonateAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnGuildTalentDonateAck -= OnGuildResearchDonateAck;
		}
	}

	private void OnGuildResearchDonateAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
