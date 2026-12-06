using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UI_Message : UIBase
{
	private static readonly float SHOW_ANIM_DELAY = 0.2f;

	public DEffect_Toggle deToggle_page;

	public UILayoutTable uiLayout_private;

	public UILayoutTable uiLayout_group;

	private List<UIComponent_message> _listPrivate = new List<UIComponent_message>();

	private List<UIComponent_message> _listGroup = new List<UIComponent_message>();

	private Ctrl_Message _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_RefreshHistory>(CallBack_RefreshHistory);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Message_UnfoldHistory>(CallBack_UnfoldHistory);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Message>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestFinishMessage();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_RefreshHistory>(CallBack_RefreshHistory);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Message_UnfoldHistory>(CallBack_UnfoldHistory);
		ClearComponent();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Message_Title", PrefabName);
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		deToggle_page.SwitchTo(0, null, noSlideAnim: true);
		GLMisc.SetActive(uiLayout_private.gameObject, in_enable: true);
		GLMisc.SetActive(uiLayout_group.gameObject, in_enable: false);
		PlayShowAnim(_listPrivate);
	}

	public void CB_SwitchPrivateChat()
	{
		deToggle_page.SwitchTo(0);
		GLMisc.SetActive(uiLayout_private.gameObject, in_enable: true);
		GLMisc.SetActive(uiLayout_group.gameObject, in_enable: false);
		for (int i = 0; i < _listPrivate.Count; i++)
		{
			_listPrivate.get_Item(i).Hide();
		}
		uiLayout_private.Reposition();
		PlayShowAnim(_listPrivate);
	}

	public void CB_SwitchGroupChat()
	{
		deToggle_page.SwitchTo(1);
		GLMisc.SetActive(uiLayout_private.gameObject, in_enable: false);
		GLMisc.SetActive(uiLayout_group.gameObject, in_enable: true);
		for (int i = 0; i < _listGroup.Count; i++)
		{
			_listGroup.get_Item(i).Hide();
		}
		uiLayout_group.Reposition();
		PlayShowAnim(_listGroup);
	}

	private void CallBack_RefreshHistory(Dictionary<int, List<GameData_CharacterSMS>> dictHistory)
	{
		ClearComponent();
		UpdateUI(dictHistory);
	}

	private void CallBack_UnfoldHistory(GameData_CharacterSMSSender senderData)
	{
		if (senderData != null)
		{
			if (senderData.type == 0)
			{
				uiLayout_private.Reposition();
			}
			else
			{
				uiLayout_group.Reposition();
			}
		}
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listPrivate.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listPrivate.get_Item(i));
		}
		_listPrivate.Clear();
		for (int j = 0; j < _listGroup.Count; j++)
		{
			GLMisc.ReleaseUIComponent(_listGroup.get_Item(j));
		}
		_listGroup.Clear();
	}

	private void UpdateUI(Dictionary<int, List<GameData_CharacterSMS>> dictHistory)
	{
		if (dictHistory == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<GameData_CharacterSMS>> item in dictHistory)
		{
			GameData_CharacterSMSSender data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMSSender>(item.Key);
			CreateComponent(data, item.Value);
		}
		uiLayout_private.Reposition();
		uiLayout_group.Reposition();
	}

	private void CreateComponent(GameData_CharacterSMSSender senderData, List<GameData_CharacterSMS> listMessage)
	{
		if (senderData == null || listMessage == null || listMessage.Count == 0)
		{
			return;
		}
		if (senderData.type == 0)
		{
			UIComponent_message uIComponent = GLMisc.GetUIComponent<UIComponent_message>(Name_UIComponent.UIComponent_message, uiLayout_private.transform);
			if (!(uIComponent == null))
			{
				uIComponent.RefreshData(senderData, listMessage);
				_listPrivate.Add(uIComponent);
			}
		}
		else
		{
			UIComponent_message uIComponent2 = GLMisc.GetUIComponent<UIComponent_message>(Name_UIComponent.UIComponent_message, uiLayout_group.transform);
			if (!(uIComponent2 == null))
			{
				uIComponent2.RefreshData(senderData, listMessage);
				_listGroup.Add(uIComponent2);
			}
		}
	}

	private void PlayShowAnim(List<UIComponent_message> listMessage)
	{
		if (listMessage != null)
		{
			for (int i = 0; i < listMessage.Count; i++)
			{
				listMessage.get_Item(i).Show((float)i * SHOW_ANIM_DELAY);
			}
		}
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		PlayAnim("UI_Message_Bg_Loop", 1);
	}
}
