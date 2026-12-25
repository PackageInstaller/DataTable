using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRankResultInfoNetTask : NetWorkTaskBase
{
	private string m_userId;

	private int m_entryId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BossChallengeExResultInfo ResultInfo { get; set; }

	public NewBossChallengeRankResultInfoNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_entryId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBossChallengeExRankResultInfoReq(m_userId, m_entryId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBossChallengeExRankResultInfoAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBossChallengeExRankResultInfoAck -= OnNetAck;
	}

	private void OnNetAck(int p1, string p2, int p3, BossChallengeExResultInfo p4)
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
