using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameRankQueryNetTask : NetWorkTaskBase<BotGameRankQueryNetTask>
{
	private int m_entryId;

	private List<string> m_userIdList;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public Dictionary<string, int> UserRanks { get; private set; }

	public Dictionary<string, int> UserScores { get; private set; }

	public BotGameRankQueryNetTask(int p1, List<string> p2)
	{
		m_entryId = p1;
		m_userIdList = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameRankQueryReq(RankingListType.RankingListType_BotGameTotalScore, m_entryId, m_userIdList);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameRankQueryAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameRankQueryAck -= OnNetAck;
	}

	private void OnNetAck(int p1, Dictionary<string, int> p2, Dictionary<string, int> p3)
	{
		Result = p1;
		UserRanks = p2;
		UserScores = p3;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
