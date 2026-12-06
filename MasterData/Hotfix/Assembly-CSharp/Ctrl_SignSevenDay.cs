using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

public class Ctrl_SignSevenDay : UIController<EmptyModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		FlushData_RefreshBaseData();
		FlushData_RefreshSignState();
	}

	public void RP_Sign(int day)
	{
		Singleton<SignRewardManager>.Get().Proto_RequestSevenDaySign(day, (ProtoData_Item[] rewards) =>
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>(rewards));
			int sevenDaySignState = Singleton<SignRewardManager>.Get().GetSevenDaySignState(day);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SignSevenDay_RefreshState>()?.Invoke(day, sevenDaySignState);
		});
	}

	private void FlushData_RefreshBaseData()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_SignNewPlayer> dataList);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SignSevenDay_InitData>()?.Invoke(dataList);
	}

	private void FlushData_RefreshSignState()
	{
		for (int i = 0; i < SignRewardManager.NEW_PLAYER_SIGN_DAYS; i++)
		{
			int day = i + 1;
			SignRewardManager signRewardManager = Singleton<SignRewardManager>.Get();
			Singleton<SignalManager>.Get().Find<Signal_Flush_SignSevenDay_RefreshState>()?.Invoke(day, signRewardManager.GetSevenDaySignState(day));
		}
	}
}
