using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Fate : UIController<FateModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Fate_RefreshFilter>(CallBack_RefreshFilter);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Fate_RefreshFilter>(CallBack_RefreshFilter);
	}

	public void RP_RequestData()
	{
		Model.Init();
		FlushData_InitFilter();
		FlushData_RefreshFateData();
		FlushData_RefreshTotal();
		Proto_GetFateInfo();
	}

	public void RP_OpenFilter()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PopFilter });
		Singleton<SignalManager>.Get().Find<Signal_Flush_PopFilter_InitData>()?.Invoke(Model.FilterData);
	}

	public void Proto_GetFateInfo()
	{
		Singleton<PlayerManager>.Get().Master.FateSystem.Proto_GetFateInfo((ProtoData_Fate_detail[] unlocked) =>
		{
			FlushData_RefreshUnlockedState();
			FlushData_RefreshTotal();
		});
	}

	public void Proto_UnlockFate(int id)
	{
		Singleton<PlayerManager>.Get().Master.FateSystem.Proto_UnlockFate(id, () =>
		{
			FlushData_RefreshUnlockedState();
			FlushData_RefreshTotal();
		});
	}

	private void CallBack_RefreshFilter()
	{
		FlushData_RefreshFateData();
		FlushData_RefreshUnlockedState();
	}

	private void FlushData_InitFilter()
	{
		List<CompFate> fateDataList = Singleton<PlayerManager>.Get().Master.FateSystem.FateDataList;
		List<int> list = new List<int>();
		for (int i = 0; i < fateDataList.Count; i++)
		{
			if (!list.Contains(fateDataList.get_Item(i).attrType))
			{
				list.Add(fateDataList.get_Item(i).attrType);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Fate_InitData>()?.Invoke(list);
	}

	private void FlushData_RefreshFateData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Fate_RefreshData>()?.Invoke();
	}

	private void FlushData_RefreshTotal()
	{
		List<CompFate> fateDataList = Singleton<PlayerManager>.Get().Master.FateSystem.FateDataList;
		int num = 0;
		for (int i = 0; i < fateDataList.Count; i++)
		{
			if (fateDataList.get_Item(i).stage > 0)
			{
				num++;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Fate_RefreshTotal>()?.Invoke(num, fateDataList.Count);
	}

	private void FlushData_RefreshUnlockedState()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Fate_RefreshUnlockedState>()?.Invoke();
	}
}
