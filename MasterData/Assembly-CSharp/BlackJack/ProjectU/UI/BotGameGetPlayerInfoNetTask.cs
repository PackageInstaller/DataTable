using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BotGameGetPlayerInfoNetTask : NetWorkTaskBase<BotGameGetPlayerInfoNetTask>
{
	private List<string> m_userIds;

	public List<string> UserIds { get; private set; }

	public List<BotGameDisplayInfo> DisplayInfos { get; private set; }

	public Dictionary<string, ulong> UserReportIds { get; private set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BotGameGetPlayerInfoNetTask(List<string> _1)
	{
		m_userIds = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGamePlayerInfoGetReq(m_userIds);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGamePlayerInfoGetAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGamePlayerInfoGetAck -= OnNetAck;
	}

	private void OnNetAck(int _1, List<string> _1, List<BotGameDisplayInfo> _1, Dictionary<string, ulong> _1)
	{
		Result = _1;
		UserIds = _1;
		DisplayInfos = _1;
		UserReportIds = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
