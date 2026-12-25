using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGamePreviewBotNetTask : NetWorkTaskBase<BotGamePreviewBotNetTask>
{
	protected override bool IsAutoShowErrorCode => Result != 15405;

	public List<BotGamePreviewBotItemInfo> PreviewInfos { get; private set; }

	public Dictionary<string, UserSummary> UsersSummary { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBotGamePreviewBotReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBotGamePreviewBotAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBotGamePreviewBotAck -= OnAck;
	}

	private void OnAck(int p1, List<BotGamePreviewBotItemInfo> p2, Dictionary<string, UserSummary> p3)
	{
		Result = p1;
		PreviewInfos = p2 ?? new List<BotGamePreviewBotItemInfo>();
		UsersSummary = p3;
		OnTransactionComplete();
	}
}
