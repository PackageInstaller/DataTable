using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

public class UIPop_Menu_CN : UIBase
{
	[Header("标题栏")]
	public UILabel uiLabel_date;

	public UILabel uiLabel_time;

	[Header("红点")]
	public Transform trans_mail_redPoint;

	public Transform trans_notice_redPoint;

	public Transform trans_guideBook_redPoint;

	public Transform trans_achieve;

	public Transform trans_friend;

	[Header("GM按钮")]
	public GameObject uiObj_GM;

	[Header("更多界面")]
	public GameObject uiObj_morePanel;

	public UIGrid grid_morePanel;

	public GameObject uiObj_exchangeCode;

	public GameObject uiObj_useAgreement;

	public GameObject uiObj_usePrivacy;

	public GameObject uiObj_service;

	public UI2DSprite sprite_panelBg;

	[Header("Banner")]
	public UIPopMenuTouch uiTouch;

	[Header("底部按钮")]
	public UIGrid grid_bottom;

	public SystemOpenControl[] SysCtrls;

	private int _MM = 1;

	private int _DD = 1;

	private DayOfWeek _WW;

	private int _hh;

	private int _mm;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Notice_ReadNewNotice>(CallBack_SetNoticeRedPoint);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_GuideBook_RewardGet>(CallBack_SeteGuideBookRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshAchieveRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityStatusChanged>(CallBack_RefreshBanner);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Mail>(CallBack_RefreshMailRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Friend>(CallBack_RefreshFriendRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(CallBack_OnClick);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__NewSystemOpened>(CallBack_NewSystemOpened);
		GLMisc.SetActive(uiObj_GM, in_enable: false);
		GLMisc.SetActive(uiObj_morePanel, in_enable: false);
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		uiTouch.RestartBanner();
	}

	public override void HideUIContent()
	{
		base.HideUIContent();
		uiTouch.PauseBanner();
	}

	protected override void UIUpdate()
	{
		DateTime dateTime = Misc.LocalDateTime();
		if (dateTime.Day != _DD || dateTime.Month != _mm || dateTime.DayOfWeek != _WW)
		{
			_DD = dateTime.Day;
			_MM = dateTime.Month;
			_WW = dateTime.DayOfWeek;
			uiLabel_date.text = string.Format(Localization.Get("UI_Menu_Date"), _MM.ToString(), _DD.ToString(), GLMisc.GetWeekString(_WW));
		}
		if (dateTime.Hour != _hh || dateTime.Minute != _mm)
		{
			_hh = dateTime.Hour;
			_mm = dateTime.Minute;
			uiLabel_time.text = string.Format(Localization.Get("UI_Menu_Time"), _hh.ToString("00"), _mm.ToString("00"));
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Notice_ReadNewNotice>(CallBack_SetNoticeRedPoint);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_GuideBook_RewardGet>(CallBack_SeteGuideBookRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshAchieveRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityStatusChanged>(CallBack_RefreshBanner);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Mail>(CallBack_RefreshMailRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Friend>(CallBack_RefreshFriendRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(CallBack_OnClick);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__NewSystemOpened>(CallBack_NewSystemOpened);
	}

	public override void RequestData()
	{
		base.RequestData();
		CallBack_RefreshMailRed();
		CallBack_SetNoticeRedPoint();
		CallBack_SeteGuideBookRed();
		CallBack_RefreshAchieveRed();
		CallBack_RefreshFriendRed();
		ShowMorePanel(isShow: false);
		BottomGridReposition();
	}

	public void CB_GM()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GM });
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

	public void CB_DailySign()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailySign });
	}

	public void CB_GuideBook()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_GuideBook });
	}

	public void CB_CareerDungeon()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CareerDungeon });
	}

	public void CB_GotoDispatch()
	{
	}

	public void CB_Message()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Message });
	}

	public void CallBack_Notice()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Notice });
	}

	public void CallBack_Setting()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Set });
	}

	public void CB_Achieve()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Achieve });
	}

	public void CB_Catalog()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogMenu });
	}

	public void CallBack_Account()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_BindAccount });
	}

	public void CallBack_ShowGirl()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ShowGirl });
	}

	public void CallBack_Synthetic()
	{
		CommonUI.ShowSynthetic(CombineType.Item);
	}

	public void CallBack_MessageTest()
	{
	}

	public void CB_Mail()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Mail });
	}

	public void CB_Package()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BackPack });
	}

	public void CB_Friend()
	{
		Singleton<DataModelManager>.Get().GetModel<FriendModel>().Option = 0;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Friend });
	}

	public void CB_More()
	{
		if (uiObj_morePanel.activeSelf)
		{
			ShowMorePanel(isShow: false);
		}
		else
		{
			ShowMorePanel(isShow: true);
		}
	}

	public void CB_Exchange()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ExchangeCode });
	}

	public void CB_UserAgreement()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CheckProto });
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().Env != null && !MonoSingleton<VGMain>.Get().Env.urlAgreement.IsNullOrEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CheckProto_SetUrl>()?.Invoke(MonoSingleton<VGMain>.Get().Env.urlAgreement);
		}
	}

	public void CB_UserPrivacy()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CheckProto });
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().Env != null && !MonoSingleton<VGMain>.Get().Env.urlPrivacy.IsNullOrEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CheckProto_SetUrl>()?.Invoke(MonoSingleton<VGMain>.Get().Env.urlPrivacy);
		}
	}

	public void CB_Service()
	{
		ChannelSDKBridge.OpenURL(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_CN_SERVICE));
	}

	public void CB_ClickCloseMorePanel()
	{
		ShowMorePanel(isShow: false);
	}

	private void CallBack_NewSystemOpened(int sysTypeId)
	{
		BottomGridReposition();
	}

	private void BottomGridReposition()
	{
		for (int i = 0; i < SysCtrls.Length; i++)
		{
			SystemOpenControl systemOpenControl = SysCtrls[i];
			bool in_enable = Singleton<SystemOpenManager>.Get().IsSystemOpen(systemOpenControl.SystemOpen);
			GLMisc.SetActive(systemOpenControl.gameObject, in_enable);
		}
		grid_bottom.Reposition();
	}

	private void CallBack_OnClick(Touch touch)
	{
	}

	private void ShowMorePanel(bool isShow)
	{
		if (isShow)
		{
			GLMisc.SetActive(uiObj_morePanel, in_enable: true);
			int num = UpdateMorePanelCount();
			sprite_panelBg.height = 20 + 80 * num;
			grid_morePanel.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_morePanel, in_enable: false);
		}
	}

	private int UpdateMorePanelCount()
	{
		int num = 0;
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.PromoCode))
		{
			GLMisc.SetActive(uiObj_exchangeCode, in_enable: true);
			num++;
		}
		else
		{
			GLMisc.SetActive(uiObj_exchangeCode, in_enable: false);
		}
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Service))
		{
			GLMisc.SetActive(uiObj_service, in_enable: true);
			num++;
		}
		else
		{
			GLMisc.SetActive(uiObj_service, in_enable: false);
		}
		return num;
	}

	private void CallBack_RefreshMailRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowMailRed();
		GLMisc.SetRedPoint(trans_mail_redPoint.transform, active);
	}

	private void CallBack_SetNoticeRedPoint()
	{
		bool active = Singleton<RedManager>.Get().CheckAnyNoticeNotReadRed();
		GLMisc.SetRedPoint(trans_notice_redPoint, active);
	}

	private void CallBack_SeteGuideBookRed()
	{
	}

	private void CallBack_RefreshAchieveRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAnyAchieveRewardCanGet();
		GLMisc.SetRedPoint(trans_achieve, active);
	}

	private void CallBack_RefreshFriendRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowApplyFriendRed() || Singleton<RedManager>.Get().CheckShowReceiveFriendGiftRed();
		GLMisc.SetRedPoint(trans_friend, active);
	}

	private void CallBack_RefreshBanner()
	{
		uiTouch.RefreshBanner();
	}

	private bool CheckIsTouchOutArea(Touch touch, UI2DSprite sprite)
	{
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (uICamera != null)
		{
			Vector2 position = touch.position;
			Vector3 screenPositionFromWorldPosition = GLMisc.GetScreenPositionFromWorldPosition(uICamera, sprite.transform.position);
			int num = sprite.width / 2;
			int height = sprite.height;
			if (!(position.x < screenPositionFromWorldPosition.x - (float)num) && !(position.x > screenPositionFromWorldPosition.x + (float)num) && !(position.y < screenPositionFromWorldPosition.y))
			{
				return position.y > screenPositionFromWorldPosition.y + (float)height;
			}
			return true;
		}
		return false;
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
