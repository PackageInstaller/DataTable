using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchDonateReqNetTask : NetWorkTaskBase
{
	private int m_researchNodeId;

	private bool m_isItem;

	public GuildResearchDonateReqNetTask(int _1, bool _1)
	{
		m_researchNodeId = _1;
		m_isItem = _1;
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

	private void OnGuildResearchDonateAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
