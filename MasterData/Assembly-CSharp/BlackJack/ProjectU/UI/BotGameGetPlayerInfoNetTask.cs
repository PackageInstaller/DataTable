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

	public BotGameGetPlayerInfoNetTask(List<string> p1)
	{
		m_userIds = p1;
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

	private void OnNetAck(int p1, List<string> p2, List<BotGameDisplayInfo> p3, Dictionary<string, ulong> p4)
	{
		Result = p1;
		UserIds = p2;
		DisplayInfos = p3;
		UserReportIds = p4;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
