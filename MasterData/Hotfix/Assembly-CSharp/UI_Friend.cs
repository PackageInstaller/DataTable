using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_Friend : UIBase
{
	public UIInst_TRStamia uIInst_TRStamia;

	public DEffect_Toggle dEffectToggle;

	public UIPage_FriendList page_FriendList;

	public UIPage_FriendApply page_FriendApply;

	public UIPage_FriendSearch page_FriendSearch;

	public UIPage_FriendBlack page_FriendBlack;

	public Transform trans_receiveGiftRed;

	public Transform trans_applyFriendRed;

	private Ctrl_Friend ctrl_Friend;

	public override void Init()
	{
		base.Init();
		uIInst_TRStamia.Init();
		ctrl_Friend = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Friend>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RefreshFriendListPanel>(CallBack_RefreshFriendListPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RefreshFriendApplyPanel>(CallBack_RefreshFriendApplyPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RefreshFriendSearchPanel>(CallBack_RefreshFriendSearchPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RefreshFriendBlackPanel>(CallBack_RefreshFriendBlackPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_UpdateFriendSort>(CallBack_UpdateFriendSort);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Friend_ApplyFriend>(CallBack_RefreshApplyFriendRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Friend_ReceiveGiftRed>(CallBack_RefreshReceiveGiftRed);
		page_FriendList.Hide();
		page_FriendApply.Hide();
		page_FriendSearch.Hide();
		page_FriendBlack.Hide();
	}

	public override void Term()
	{
		base.Term();
		uIInst_TRStamia.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RefreshFriendListPanel>(CallBack_RefreshFriendListPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RefreshFriendApplyPanel>(CallBack_RefreshFriendApplyPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RefreshFriendSearchPanel>(CallBack_RefreshFriendSearchPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RefreshFriendBlackPanel>(CallBack_RefreshFriendBlackPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_UpdateFriendSort>(CallBack_UpdateFriendSort);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Friend_ApplyFriend>(CallBack_RefreshApplyFriendRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Friend_ReceiveGiftRed>(CallBack_RefreshReceiveGiftRed);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_Friend.RP_RequestData((int option) =>
		{
			dEffectToggle.SwitchTo(option, null, noSlideAnim: true);
		});
		CallBack_RefreshApplyFriendRed();
		CallBack_RefreshReceiveGiftRed();
	}

	private void CallBack_RefreshFriendListPanel(List<ProtoData_Friend__brief> friendList)
	{
		page_FriendList.InitPanel(friendList);
		page_FriendApply.Hide();
		page_FriendSearch.Hide();
		page_FriendBlack.Hide();
	}

	private void CallBack_RefreshFriendApplyPanel(List<ProtoData_Friend__brief> friendList)
	{
		page_FriendList.Hide();
		page_FriendApply.InitPanel(friendList);
		page_FriendSearch.Hide();
		page_FriendBlack.Hide();
	}

	private void CallBack_RefreshFriendSearchPanel(List<ProtoData_Friend__brief> friendList, bool isSearch)
	{
		page_FriendList.Hide();
		page_FriendApply.Hide();
		page_FriendSearch.InitPanel(friendList, isSearch);
		page_FriendBlack.Hide();
	}

	private void CallBack_RefreshFriendBlackPanel(List<ProtoData_Friend__brief> friendList)
	{
		page_FriendList.Hide();
		page_FriendApply.Hide();
		page_FriendSearch.Hide();
		page_FriendBlack.InitPanel(friendList);
	}

	private void CallBack_UpdateFriendSort(int page, List<SortType> listSort, List<string> listText, SortOrder order, int index)
	{
		switch (page)
		{
		case 1:
			page_FriendApply.InitSortType(listSort, listText, CallBack_SelectSortType, order, index);
			break;
		case 0:
			page_FriendList.InitSortType(listSort, listText, CallBack_SelectSortType, order, index);
			break;
		case 3:
			page_FriendBlack.InitSortType(listSort, listText, CallBack_SelectSortType, order, index);
			break;
		}
	}

	private void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_FriendList_SetSortType>()?.Invoke(type, order);
	}

	private void CallBack_RefreshApplyFriendRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowApplyFriendRed();
		GLMisc.SetRedPoint(trans_applyFriendRed, active, 150, 55);
	}

	private void CallBack_RefreshReceiveGiftRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowReceiveFriendGiftRed();
		GLMisc.SetRedPoint(trans_receiveGiftRed, active, 150, 55);
	}

	public void CB_ClickFriendListBtn()
	{
		dEffectToggle.SwitchTo(0, () =>
		{
			ctrl_Friend.RP_SwitchPage(0);
		});
	}

	public void CB_ClickFriendApplyBtn()
	{
		dEffectToggle.SwitchTo(1, () =>
		{
			ctrl_Friend.RP_SwitchPage(1);
		});
	}

	public void CB_ClickFriendSearchBtn()
	{
		dEffectToggle.SwitchTo(2, () =>
		{
			ctrl_Friend.RP_SwitchPage(2);
		});
	}

	public void CB_ClickFriendBlackBtn()
	{
		dEffectToggle.SwitchTo(3, () =>
		{
			ctrl_Friend.RP_SwitchPage(3);
		});
	}

	public void CB_ClickOneKeyGiveAndGetBtn()
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
