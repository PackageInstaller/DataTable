using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharacterRemoveNetTask : NetWorkTaskBase<BotGameAssistCharacterRemoveNetTask>
{
	private readonly List<string> m_keys;

	public BotGameAssistCharacterRemoveNetTask(List<string> p1)
	{
		m_keys = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistRemoveCharAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistRemoveCharAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendBotGameAssistRemoveCharReq(m_keys);
	}

	protected void OnNetWorkAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
