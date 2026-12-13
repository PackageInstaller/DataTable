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

	public JianghuRankResultInfoNetTask(string _1, int _1, bool _1)
	{
		m_userId = _1;
		m_storyId = _1;
		m_energy = _1;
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

	private void OnNetAck(int _1, string _1, int _1, CliqueChallengeScoreInfoFacade _1)
	{
		Result = _1;
		ResultInfo = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
