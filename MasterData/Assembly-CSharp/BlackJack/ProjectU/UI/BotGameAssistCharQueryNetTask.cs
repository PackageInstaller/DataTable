using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistCharQueryNetTask : NetWorkTaskBase<BotGameAssistCharQueryNetTask>
{
	private string m_userId;

	private int m_charId;

	public CharInstanceInfo CharInstanceInfo { get; private set; }

	public BotGameAssistCharQueryNetTask(string _1, int _1)
	{
		m_userId = _1;
		m_charId = _1;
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

	protected void OnNetWorkAck(int _1, CharInstanceInfo _1)
	{
		Result = _1;
		CharInstanceInfo = _1;
		OnTransactionComplete();
	}
}
