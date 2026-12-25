using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuRankResultInfoNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_storyId;

	private bool m_energy;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public CliqueChallengeScoreInfoFacade ResultInfo { get; set; }

	public JianghuRankResultInfoNetTask(string p1, int p2, bool p3)
	{
		m_userId = p1;
		m_storyId = p2;
		m_energy = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeRankResultInfoReq(m_userId, m_storyId, m_energy);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeRankResultInfoAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeRankResultInfoAck -= OnNetAck;
	}

	private void OnNetAck(int p1, string p2, int p3, CliqueChallengeScoreInfoFacade p4)
	{
		Result = p1;
		ResultInfo = p4;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
