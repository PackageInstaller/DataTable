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

public class UIPop_Menu : UIBase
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
	public GameObject uiObj_morePanel_full;

	public GameObject uiObj_morePanel_noPromoCode;

	public UI2DSprite sprite_panelBg;

	public UI2DSprite sprite_panelBg2;

	[Header("Banner")]
	public UIPopMenuTouch uiTouch;

	private int _MM = 1;

	private int _DD = 1;

	private DayOfWeek _WW;

	private int _hh;

	private int _mm;

	private GameObject morePanel
	{
		get
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.PromoCode))
			{
				return uiObj_morePanel_full;
			}
			return uiObj_morePanel_noPromoCode;
		}
	}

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
		GLMisc.SetActive(uiObj_GM, in_enable: false);
		GLMisc.SetActive(uiObj_morePanel_full, in_enable: false);
		GLMisc.SetActive(uiObj_morePanel_noPromoCode, in_enable: false);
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
		if (morePanel.activeSelf)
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

	public void CB_Service()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Service });
	}

	public void CB_ClickCloseMorePanel()
	{
		ShowMorePanel(isShow: false);
	}

	private void CallBack_OnClick(Touch touch)
	{
	}

	private void ShowMorePanel(bool isShow)
	{
		GLMisc.SetActive(morePanel, isShow);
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
		bool active = Singleton<RedManager>.Get().IsGuideBookAnyRewardCanGet();
		GLMisc.SetRedPoint(trans_guideBook_redPoint, active);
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
			int num2 = sprite.height / 2;
			if (!(position.x < screenPositionFromWorldPosition.x - (float)num) && !(position.x > screenPositionFromWorldPosition.x + (float)num) && !(position.y < screenPositionFromWorldPosition.y - (float)num2))
			{
				return position.y > screenPositionFromWorldPosition.y + (float)num2;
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
