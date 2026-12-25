using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharQueryNetTask : NetWorkTaskBase<BotGameAssistCharQueryNetTask>
{
	private string m_userId;

	private int m_charId;

	public CharInstanceInfo CharInstanceInfo { get; private set; }

	public BotGameAssistCharQueryNetTask(string p1, int p2)
	{
		m_userId = p1;
		m_charId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistCharQueryAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistCharQueryAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendBotGameAssistCharQueryReq($"{m_userId}_{m_charId}");
	}

	protected void OnNetWorkAck(int p1, CharInstanceInfo p2)
	{
		Result = p1;
		CharInstanceInfo = p2;
		OnTransactionComplete();
	}
}
