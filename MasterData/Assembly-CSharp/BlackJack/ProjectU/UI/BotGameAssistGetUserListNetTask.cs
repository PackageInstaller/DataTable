using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameAssistGetUserListNetTask : NetWorkTaskBase<BotGameAssistGetUserListNetTask>
{
	public List<BotGameAssistUserInfo> UserList { get; private set; }

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistAllUsersGetAck += OnNetWorkAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnBotGameAssistAllUsersGetAck -= OnNetWorkAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendBotGameAssistAllUsersGetReq();
	}

	protected void OnNetWorkAck(int _1, List<BotGameAssistUserInfo> _1)
	{
		Result = _1;
		UserList = _1;
		OnTransactionComplete();
	}
}
