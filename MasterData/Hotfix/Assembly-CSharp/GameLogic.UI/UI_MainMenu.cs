using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UI_MainMenu : UIBase
{
	private static readonly int _PHONE_PAGE_COUNT = 1;

	[Header("电量")]
	public UI2DSprite uiSprite_battery;

	public UILabel uiLabel_battery;

	[Header("日期时间")]
	public UI2DSprite uiSprite_weather;

	public UILabel uiLabel_time;

	public UILabel uiLabel_week;

	public UILabel uiLabel_date;

	public UI2DSprite[] arrSprite_pageTip = new UI2DSprite[_PHONE_PAGE_COUNT];

	[Header("手机弹窗动效")]
	public GameObject uiObj_phoneTip;

	private Ctrl_MainMenu _ctrl_mainMenu;

	public Transform trans_friend;

	public Transform trans_package;

	public Transform trans_showGirl;

	public Transform trans_achieve;

	public GameObject uiObj_btnGM;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetBattery>(CallBack_SetBattery);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetWeather>(CallBack_SetWeather);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetTime>(CallBack_SetTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetDate>(CallBack_SetDate);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Chat_NewChat>(RefreshNewChatFriendRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_ShowGril>(CallBack_RefreshShowGrilRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshAchieveRed);
		base.Init();
		_ctrl_mainMenu = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_MainMenu>();
		_ctrl_mainMenu.RP_RefreshUIData();
		RefreshApplyFriendRed();
		RefreshNewChatFriendRed();
		RefreshShowGrilRed();
		RefreshAchieveRed();
		GLMisc.SetActive(uiObj_btnGM, in_enable: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetBattery>(CallBack_SetBattery);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetWeather>(CallBack_SetWeather);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetTime>(CallBack_SetTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetDate>(CallBack_SetDate);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Chat_NewChat>(RefreshNewChatFriendRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_ShowGril>(CallBack_RefreshShowGrilRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshAchieveRed);
	}

	public void CB_Close()
	{
		closeMe();
	}

	public void CB_Achieve()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Achieve });
	}

	public void CB_Package()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BackPack });
	}

	public void CB_Friend()
	{
		Singleton<FriendManager>.Get().Proto_Friend_getFriendList(in_fromLogin: false, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Friend });
		});
	}

	public void CB_ShowGirl()
	{
		Singleton<DataModelManager>.Get().GetModel<ShowGirlModel>().UpdateShowGirlsList();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ShowGirl });
	}

	public void CB_AC1()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TaskSevenDays });
		Singleton<SignalManager>.Get().Find<Signal_DaysTask_SetMainId>()?.Invoke(1);
	}

	public void CB_AC2()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TaskSevenDays });
		Singleton<SignalManager>.Get().Find<Signal_DaysTask_SetMainId>()?.Invoke(102);
	}

	public void CB_AC3()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailySign });
	}

	public void CB_Account()
	{
		SystemNotOpenTip();
	}

	public void CB_Chat()
	{
		Singleton<ChatManager>.Get().OpenChatMainPanel();
	}

	public void CB_Notice()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Notice });
	}

	public void CB_Mail()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Mail });
	}

	public void CB_Setting()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Set });
	}

	public void CB_Logout()
	{
		SystemNotOpenTip();
	}

	public void CB_Boss()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyBoss });
	}

	public void CB_GM()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GM });
	}

	private void CallBack_SetBattery(float ratio)
	{
		GLMisc.SetText(uiLabel_battery, GLMisc.GetPercentText(ratio));
	}

	private void CallBack_SetWeather(EWeather weather)
	{
		GLMisc.SetUI2DSprite(uiSprite_weather, MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite(weather.ToString()));
	}

	private void CallBack_SetTime(string time)
	{
		uiLabel_time.text = time;
	}

	private void CallBack_SetDate(DayOfWeek week, EMonth month, int day)
	{
		uiLabel_week.text = GLMisc.GetWeekText(week);
		UILabel uILabel = uiLabel_date;
		int num = (int)month;
		uILabel.text = num + "/" + day;
	}

	private void CallBack_RefreshApplyFriendRed()
	{
		RefreshApplyFriendRed();
	}

	private void RefreshApplyFriendRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowApplyFriendRed();
		GLMisc.SetRedPoint(trans_friend, active, 115, 120);
	}

	private void CallBack_RefreshNewChatFriendRed()
	{
		RefreshNewChatFriendRed();
	}

	private void RefreshNewChatFriendRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowApplyFriendRed();
		GLMisc.SetRedPoint(trans_friend, active, 115, 120);
	}

	private void CallBack_RefreshShowGrilRed()
	{
		RefreshShowGrilRed();
	}

	private void RefreshShowGrilRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowGetNewGrilRed();
		GLMisc.SetRedPoint(trans_showGirl, active, 122, 138);
	}

	private void CallBack_RefreshAchieveRed()
	{
		RefreshAchieveRed();
	}

	private void RefreshAchieveRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAnyAchieveRewardCanGet();
		GLMisc.SetRedPoint(trans_achieve, active, 160, 160);
	}
}
