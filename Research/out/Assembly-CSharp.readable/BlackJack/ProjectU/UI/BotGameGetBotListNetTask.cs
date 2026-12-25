using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameGetBotListNetTask : NetWorkTaskBase
{
	public List<string> BotTopUsers { get; private set; }

	public Dictionary<string, int> MyBotUsers { get; private set; }

	public Dictionary<string, BotGameDisplayInfo> BotUserInfos { get; private set; }

	public Dictionary<string, UserSummary> UsersSummarys { get; private set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGameGetBotListReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGameGetBotListAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGameGetBotListAck -= OnNetAck;
	}

	private void OnNetAck(int p1, List<string> p2, Dictionary<string, int> p3, Dictionary<string, BotGameDisplayInfo> p4, Dictionary<string, UserSummary> p5)
	{
		Result = p1;
		BotTopUsers = p2;
		MyBotUsers = p3;
		BotUserInfos = p4;
		UsersSummarys = p5;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
