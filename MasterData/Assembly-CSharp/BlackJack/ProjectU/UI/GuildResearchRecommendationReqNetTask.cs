using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

internal class GuildResearchRecommendationReqNetTask : NetWorkTaskBase
{
	private int m_nodeId;

	public GuildResearchRecommendationReqNetTask(int p1)
	{
		m_nodeId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnGuildTalentSetRecommendationAck += OnGuildResearchRecommendationAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnGuildTalentSetRecommendationAck -= OnGuildResearchRecommendationAck;
		}
	}

	private void OnGuildResearchRecommendationAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().SendGuildTalentSetRecommendationReq(m_nodeId);
	}
}
