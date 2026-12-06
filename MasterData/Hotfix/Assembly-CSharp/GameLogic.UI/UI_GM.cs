using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UI_GM : UIBase
{
	public GameObject uiObj_mainMenu;

	public GameObject uiObj_subMenu;

	public UILabel uiLabel_btnBack;

	public UICtrl_gmItemList uiCtrl_gmItemList;

	public UICtrl_gmEntryList uiCtrl_gmEntryList;

	public UICtrl_gmPop uiCtrl_gmPop;

	private Ctrl_GM _ctrl_gm;

	private GMPage _current;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_UpdateGMItemList>(CallBack_UpdateGMItemList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_UpdateGMEntryList>(CallBack_UpdateGMEntryList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExecGMEntry>(CallBack_ExecGMEntry);
		_ctrl_gm = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_GM>();
		_ctrl_gm.RP_RequestData();
		RefreshGMPage(GMPage.Main);
		GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>("HotUpdate/Prefab/HotUpdateTest");
		if (gameObject != null)
		{
			Object.Instantiate(gameObject);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_UpdateGMItemList>(CallBack_UpdateGMItemList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_UpdateGMEntryList>(CallBack_UpdateGMEntryList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExecGMEntry>(CallBack_ExecGMEntry);
	}

	public void CB_Back()
	{
		if (_current != GMPage.Main)
		{
			RefreshGMPage(GMPage.Main);
		}
		else
		{
			_ctrl_gm.RP_CloseGM();
		}
	}

	public void CB_ClosePop()
	{
		GLMisc.SetActive(uiCtrl_gmPop.gameObject, in_enable: false);
	}

	private void RefreshGMPage(GMPage page)
	{
		_current = page;
		GLMisc.SetActive(uiObj_mainMenu, _current == GMPage.Main);
		GLMisc.SetActive(uiObj_subMenu, _current == GMPage.Sub);
		uiLabel_btnBack.text = ((_current == GMPage.Main) ? "关闭" : "返回");
		GLMisc.SetActive(uiCtrl_gmPop.gameObject, in_enable: false);
	}

	private void CallBack_UpdateGMItemList(List<GMType> typeList)
	{
		uiCtrl_gmItemList.RefreshData(typeList);
	}

	private void CallBack_UpdateGMEntryList(GMEntry[] arrEntry)
	{
		RefreshGMPage(GMPage.Sub);
		uiCtrl_gmEntryList.RefreshData(arrEntry);
	}

	private void CallBack_ExecGMEntry(GMEntry entry)
	{
		GLMisc.SetActive(uiCtrl_gmPop.gameObject, in_enable: true);
		uiCtrl_gmPop.Init(entry);
	}
}
