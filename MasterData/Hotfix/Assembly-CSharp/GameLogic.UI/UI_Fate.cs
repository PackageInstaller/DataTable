using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Fate : UIBase
{
	public UILabel uiLabel_total;

	public DList_Fate dList_fate;

	private Ctrl_Fate _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Fate_InitData>(CallBack_InitFilter);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Fate_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Fate_RefreshTotal>(CallBack_RefreshTotal);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Fate_RefreshUnlockedState>(CallBack_RefreshUnlockedState);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Fate>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Fate_InitData>(CallBack_InitFilter);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Fate_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Fate_RefreshTotal>(CallBack_RefreshTotal);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Fate_RefreshUnlockedState>(CallBack_RefreshUnlockedState);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_AutoExportText577", PrefabName);
	}

	public void CB_OpenFilter()
	{
		_ctrl.RP_OpenFilter();
	}

	private void CallBack_InitFilter(List<int> listFilter)
	{
		dList_fate.InitList();
	}

	private void CallBack_RefreshData()
	{
		dList_fate.ResetDList();
	}

	private void CallBack_RefreshTotal(int current, int max)
	{
		uiLabel_total.text = $"{Mathf.Min(current, max)}/{max}";
	}

	private void CallBack_RefreshUnlockedState()
	{
		dList_fate.RefreshUnlockedState();
	}
}
