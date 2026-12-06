using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Notice : UIBase
{
	[Header("切页按钮")]
	public DEffect_Toggle de_toggleSwitch;

	[Header("通知列表")]
	public UICtrl_NoticeList uiCtrl_noticeList;

	public Transform trans_Activity;

	public Transform trans_System;

	private Ctrl_Notice _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Notice_EnableToggle>(CallBack_EnableToggle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Notice_RefreshNoticeList>(CallBack_RefreshNoticeList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Notice_ShowSystemNotice>(CallBack_ShowSystemNotice);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Notice_ReadNewNotice>(CallBack_RefreshNewNoticeRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Notice_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_NoticeEditor_FlushData_Reposition>(CallBack_RepositionNoticeList);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Notice>();
		CallBack_RefreshNewNoticeRed();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestNoticeList();
	}

	public void InitEditor()
	{
	}

	public void RequestEditorData()
	{
	}

	public void TermEditor()
	{
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Notice_EnableToggle>(CallBack_EnableToggle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Notice_RefreshNoticeList>(CallBack_RefreshNoticeList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Notice_ShowSystemNotice>(CallBack_ShowSystemNotice);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Notice_ReadNewNotice>(CallBack_RefreshNewNoticeRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Notice_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_NoticeEditor_FlushData_Reposition>(CallBack_RepositionNoticeList);
	}

	public void CB_SwitchGameNotice()
	{
		SwitchGameNotice();
		_ctrl.RP_ClearAllSystemNoticeRed();
	}

	private void SwitchGameNotice()
	{
		de_toggleSwitch.SwitchTo(0);
		_ctrl.RP_SwitchGameNotice();
	}

	public void CB_SwitchSystemNotice()
	{
		SwitchSystemNotice();
		_ctrl.RP_ClearAllGameNoticeRed();
	}

	private void SwitchSystemNotice()
	{
		de_toggleSwitch.SwitchTo(1);
		_ctrl.RP_SwitchSystemNotice();
	}

	private void CallBack_EnableToggle(bool enabled)
	{
		GLMisc.SetActive(de_toggleSwitch.gameObject, enabled);
	}

	private void CallBack_RefreshNoticeList(List<ProtoData_NoticeData> listNotice)
	{
		uiCtrl_noticeList.RefreshData(listNotice);
	}

	private void CallBack_AddNotice(ProtoData_NoticeData noticeData)
	{
		uiCtrl_noticeList.AddData(noticeData);
	}

	private void CallBack_DeleteNotice(int noticeId)
	{
		uiCtrl_noticeList.DeleteData(noticeId);
	}

	private void CallBack_RepositionNoticeList()
	{
		uiCtrl_noticeList.RepositionComponent();
	}

	private void CallBack_CopyData(ProtoData_NoticeData copy, List<ProtoData_NoticeItemData> listItem)
	{
		uiCtrl_noticeList.CopyComponentData(copy, listItem);
	}

	private void CallBack_FixNotice(NoticeEditUnit unit, int noticeId)
	{
		uiCtrl_noticeList.FixComponentData(unit, noticeId);
	}

	private void CallBack_RefreshNewNoticeRed()
	{
		GLMisc.SetRedPoint(trans_Activity, Singleton<RedManager>.Get().CheckNoticeNotReadRedByType(NoticeClassify.Activity), 150, 70);
		GLMisc.SetRedPoint(trans_System, Singleton<RedManager>.Get().CheckNoticeNotReadRedByType(NoticeClassify.System), 150, 70);
	}

	private void CallBack_ShowSystemNotice()
	{
		_ctrl.RP_SwitchSystemNotice();
	}

	private void CallBack_SwitchPage(int page)
	{
		switch (page)
		{
		case 1:
			SwitchGameNotice();
			break;
		case 2:
			SwitchSystemNotice();
			break;
		}
	}
}
