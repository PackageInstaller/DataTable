using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharacterFormationConfirmNetTask : NetWorkTaskBase<BotGameAssistCharacterFormationConfirmNetTask>
{
	private readonly List<string> m_keys;

	public BotGameAssistCharacterFormationConfirmNetTask(List<string> p1)
	{
		m_keys = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistCharConfirmAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistCharConfirmAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendBotGameAssistCharConfirmReq(m_keys);
	}

	protected void OnNetWorkAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
