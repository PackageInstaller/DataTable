using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistGetGetCharsNetTask : NetWorkTaskBase<BotGameAssistGetGetCharsNetTask>
{
	public List<BotGameAssistUserInfo> UserList { get; private set; }

	public List<BotGameAssistCharInfo> CharList { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistGetCharsAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistGetCharsAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendBotGameAssistGetCharsReq();
	}

	protected void OnNetWorkAck(int _1, List<BotGameAssistCharInfo> _1, List<BotGameAssistUserInfo> _1)
	{
		Result = _1;
		CharList = _1;
		UserList = _1;
		OnTransactionComplete();
	}
}
