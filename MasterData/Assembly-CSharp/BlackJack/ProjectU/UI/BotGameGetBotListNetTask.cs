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

	private void OnNetAck(int _1, List<string> _1, Dictionary<string, int> _1, Dictionary<string, BotGameDisplayInfo> _1, Dictionary<string, UserSummary> _1)
	{
		Result = _1;
		BotTopUsers = _1;
		MyBotUsers = _1;
		BotUserInfos = _1;
		UsersSummarys = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
