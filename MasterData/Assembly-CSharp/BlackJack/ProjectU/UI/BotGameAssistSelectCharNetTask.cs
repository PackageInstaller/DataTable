using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistSelectCharNetTask : NetWorkTaskBase<BotGameAssistSelectCharNetTask>
{
	private string m_userId;

	private int m_charId;

	public BotGameAssistSelectCharNetTask(int _1, string _1)
	{
		m_userId = _1;
		m_charId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistSelectCharAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistSelectCharAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendBotGameAssistSelectCharReq($"{m_userId}_{m_charId}");
	}

	protected void OnNetWorkAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
