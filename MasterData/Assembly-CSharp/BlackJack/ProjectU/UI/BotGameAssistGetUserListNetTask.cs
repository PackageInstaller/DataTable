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

	protected void OnNetWorkAck(int p1, List<BotGameAssistUserInfo> p2)
	{
		Result = p1;
		UserList = p2;
		OnTransactionComplete();
	}
}
