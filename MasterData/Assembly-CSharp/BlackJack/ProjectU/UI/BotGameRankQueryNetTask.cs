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

	public BotGameRankQueryNetTask(int _1, List<string> _1)
	{
		m_entryId = _1;
		m_userIdList = _1;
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

	private void OnNetAck(int _1, Dictionary<string, int> _1, Dictionary<string, int> _1)
	{
		Result = _1;
		UserRanks = _1;
		UserScores = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
