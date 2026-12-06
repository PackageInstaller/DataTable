using System;
using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Main : UIBase
{
	public enum PageLabel
	{
		Growup,
		Activity,
		Club,
		Play,
		Gacha
	}

	private static readonly string _updateDailyRechargeReddot = "updateDailyRechargeReddot";

	private static readonly string UI_MAIN_CHAT = "UI_Main_Chat";

	private static readonly string CHARACTER_ACTIVITY_PATH = "UI_Main";

	private static readonly string CHARACTER_ACTIVITY_BANNER = "CharacterActivity";

	private static readonly int _FIVE_DAY_ID = 1001;

	private static readonly string _VISIBLE = "Visible";

	private static readonly string _SHOW_VISIBLE = "ShowVisible";

	private static readonly string _SHOW_CHAT = "ShowChat";

	private static readonly string _CURRENT_PAGE = "CurrentPage";

	private static readonly Vector3 _DIALOG_POS_SHOWSCENE2 = new Vector3(20f, -150f, 0f);

	private static readonly Vector3 _DIALOG_POS_SHOWSCENE3 = new Vector3(0f, 155f, 0f);

	private static readonly Vector3 _DIALOG_POS_SHOWMAIN = new Vector3(0f, -96f, 0f);

	private static readonly Vector3 _DIALOG_POS_SHOWSCENE5 = new Vector3(-478f, -254f, 0f);

	private static readonly int[] DAILY_DUNGEON_TYPE = new int[4] { 1, 2, 3, 5 };

	private static readonly int[] DAILY_BOSS_TYPE = new int[4] { 6, 7, 8, 9 };

	[Header("功能栏")]
	public GameObject uiObj_functionBarOpen;

	public GameObject uiObj_functionBarClose;

	public GameObject uiObj_functionBar;

	[Header("截屏贴图")]
	public UITexture uiTexture_screenShot;

	[Header("玩家信息")]
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_box;

	public UILabel uiLabel_level;

	[Header("体力")]
	public UIInst_TRStamia uiInst_stamia;

	[Header("显示/隐藏UI")]
	public GameObject uiObj_visible;

	public GameObject uiObj_invisible;

	[Header("关卡")]
	public GameObject btn_dungeon;

	public UILabel uiLabel_number;

	public UITexture uiTexture_chapter;

	public GameObject uiObj_dungeonActive;

	public GameObject uiObj_dungeonInactive;

	public UILabel uiLabel_dungeonLock;

	public GameObject uiObj_holdUp;

	[Header("切页")]
	public DEffect_ButtonGroup de_select;

	public GameObject uiObj_listPage;

	[Header("对话")]
	public UIWidget uiWidegt_dialog1;

	public UIWidget uiWidegt_dialog2;

	public UILabel uiLabel_content1;

	public UILabel uiLabel_content2;

	[Header("聊天")]
	public UILabel uiLabel_chat;

	[Header("主界面遮罩")]
	public TweenAlpha uiTween_mask;

	public BoxCollider boxCollider_Bg;

	[Header("抽卡")]
	public UI_Gacha uiGacha;

	[Header("Top Grid")]
	public UIGrid uiGrid_top;

	[Header("Left Grid")]
	public UIGrid uiGrid_left;

	public GameObject uiObj_timeGift;

	public UI2DSprite uiSprite_timeGift;

	[Header("角色活动")]
	public GameObject uiObj_characterActivity;

	public UITexture uiTexture_actPic;

	public UILabel uiLabel_actRest;

	public GameObject uiObj_actRest;

	public GameObject uiObj_switch;

	[Header("深渊")]
	public UILabel label_abyssOpenTime;

	public UILabel label_abyssOpenTitle;

	public GameObject uiObj_abyssRank;

	public UINode_MainRank[] arrNode_abyssRank = new UINode_MainRank[3];

	[Header("首充")]
	public GameObject uiObj_firstCharge;

	[Header("轮换玩法")]
	public GameObject uiObj_rotationActivity;

	[Header("新人签到")]
	public GameObject uiObj_characterSign;

	public UILabel uiLabel_characterSignRest;

	[Header("多倍掉落")]
	public GameObject uiObj_dailyDungeonDrop;

	public UILabel label_dailyDungeonDropTimes;

	public GameObject uiObj_suitDungeonDrop;

	public UILabel label_suitDungeonDropTimes;

	public GameObject uiObj_careerDungeonDrop;

	public UILabel label_careerDungeonDropTimes;

	public GameObject uiObj_rogueDungeonDrop;

	public UILabel label_rogueDungeonDropTimes;

	[Header("额外掉落")]
	public GameObject uiObj_dailyDungeonExtraDrop;

	public GameObject uiObj_suitDungeonExtraDrop;

	public GameObject uiObj_careerDungeonExtraDrop;

	public GameObject uiObj_rogueDungeonExtraDrop;

	public UILayoutTable uiLayoutTable_extraDrop;

	[Header("底部按钮小红点节点")]
	public Transform trans_CharacterSelect;

	public Transform trans_CharacterUnselect;

	public Transform trans_ActivitySelect;

	public Transform trans_ActivityUnselect;

	public Transform trans_PlaySelect;

	public Transform trans_PlayUnselect;

	public Transform trans_GachaSelect;

	public Transform trans_GachaUnselect;

	[Header("任务Banner")]
	public GameObject uiObj_taskBanner;

	public UILabel uiLabel_taskBannerTitle;

	public GameObject uiObj_taskBannerInactive;

	public GameObject uiObj_taskBannerActive;

	public UILabel uiLabel_taskBannerInactiveDesc;

	public UILabel uiLabel_taskBannerActiveDesc;

	[Header("连锁礼包")]
	public GameObject uiObj_weeklyRecharge;

	[Header("小红点节点")]
	public Transform uiTrans_player;

	public Transform uiTrans_growup;

	public Transform uiTrans_fate;

	public Transform uiTrans_task;

	public Transform uiTrans_mail;

	public Transform uiTrans_shop;

	public Transform uiTrans_shopMall;

	public Transform trans_set_redPoint;

	public Transform trans_gacha_menu_redPoint;

	public Transform trans_activity;

	public Transform trans_chapter;

	public Transform trans_tower_redPoint;

	public Transform trans_sevenDays_redPoint;

	public Transform trans_rogueRed;

	public Transform trans_abyssRed;

	public Transform trans_dailyDungeon;

	public Transform trans_dailyBoss;

	public Transform trans_careerDungeon;

	public Transform trans_dispatch;

	public Transform trans_bountyEvent;

	public Transform trans_activityCharacterRed;

	[Header("Banner")]
	public UIPopMenuTouch uiTouch;

	[Header("看板娘")]
	public UIWidget uiWidget_showGirl;

	[Header("调查")]
	public GameObject uiObj_surveyActive;

	public GameObject uiObj_surveyInactive;

	public UILabel uiLabel_surveyTips;

	[Header("每日补给")]
	public GameObject uiObj_supplyActive;

	public GameObject uiObj_supplyInactive;

	public GameObject uiObj_redDailyRecharge;

	private Ctrl_Main _ctrl_main;

	private Ctrl_PlayerInfo _ctrl_playerInfo;

	private Ctrl_Task _ctrl_task;

	private Ctrl_Shop _ctrl_shop;

	private PageLabel _page = PageLabel.Club;

	private bool _visible = true;

	private bool _cameraEnabled = true;

	private StringBuilder _sb = new StringBuilder(20);

	private string _gotoPath;

	private int _taskReward;

	private bool _isSurvey;

	private bool _isSupply;

	public GameObject uiObj_passport;

	public PageLabel Page => _page;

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
		base.Init();
		uiInst_stamia.Init();
		uiGacha.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetPlayerLevel>(CallBack_SetPlayerLevel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetPlayerHead>(CallBack_SetPlayerPortrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_SetDialog>(CallBack_SetDialog);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainMenu_UpdateFriendShip>(CallBack_SetFriendShip);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_UpdateChat>(CallBack_RefreshChatMessage);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__FocusOnSchema>(CallBack_FocusOnSchema);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__SwitchSchema>(CallBack_SwipeSchema);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_GrowUp>(CallBack_RefreshCharacterRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Fate>(CallBack_RefreshFateRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Shop>(CallBack_RefreshShopRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_PlayerInfo>(CallBack_RefreshPlayerInfoRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Task>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Gacha>(CallBack_RefreshGachaPoolOpenRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Challenge>(CallBack_RefreshChallengeRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Mail>(CallBack_RefreshMailRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_SevenDays_RewardGet>(CallBack_RefreshSevenDaysRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Activity_RewardGet>(CallBack_RefreshActivityRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Activity_New>(CallBack_RefreshActivityRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_RefreshPortrait>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_ActiveTouch>(CallBack_EnableVisible);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Notice_ReadNewNotice>(CallBack_RefreshNoticeRedPoint);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshNoticeRedPoint);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_Main_Friend>(CallBack_RefreshNoticeRedPoint);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_DailyDungeon_New>(CallBack_RefreshDailyDungeonNewRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_DailyBoss_New>(CallBack_RefreshDailyBossNewRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_CareerDungeon_New>(CallBack_RefreshCareerDungeonNewRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Rogue_BonusRewardRed>(CallBack_RefreshRogueRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Rogue_TalentActiveRed>(CallBack_RefreshRogueRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_ShowContent>(CallBack_ShowContent);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Dungeon_RewardRed>(CallBack_RefreshDungeonRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshAbyssRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Dispatch_RewardRed>(CallBack_RefreshDispatchRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_BountyEvent_TimesRed>(CallBack_RefreshBountyEvent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_AbyssOpenTime>(CallBack_RefreshAbyssTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_Passport>(CallBack_RefreshPassport);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_SetPage>(CallBack_SetPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_HoldUpEnable>(CallBack_RefreshHoldUp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_RefreshDungeonExtraDrop>(CallBack_RefreshDungeonExtraDrop);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_CharacterActivityTime>(CallBack_RefreshCharacterActRest);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_CharacterActivityInfo>(CallBack_RefreshCharacterActInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_FirstRecharge>(CallBack_RefreshFirstRecharge);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_RotationActivity>(CallBack_RefreshRotationActivity);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_CharacterActivity>(CallBack_RefreshActivityCharacterRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_CharacterSign>(CallBack_RefreshCharacterSign);
		Singleton<SignalManager>.Get().Subscribe<Signal_ActivityStatusChanged>(CallBack_RefreshBanner);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_RefreshFirstTask>(CallBack_RefreshTaskBanner);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_OpenFunctionBar>(CallBack_OpenFunctionBar);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_WeeklyRecharge>(CallBack_RefreshWeeklyRecharge);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_AbyssRank>(CallBack_RefreshAbyssRank);
		_ctrl_main = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Main>();
		_ctrl_playerInfo = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_PlayerInfo>();
		_ctrl_task = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>();
		_ctrl_shop = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
		uiWidegt_dialog1.alpha = 0f;
		uiWidegt_dialog2.alpha = 0f;
		updateDailyRechargeReddot();
		GLMisc.SetActive(uiObj_abyssRank, in_enable: false);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_playerInfo.RP_RequestData();
		_ctrl_task.RP_RefreshFirstTask();
		InitData();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		_ctrl_main.RP_RefreshUIData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Message))
		{
			Singleton<ShortMessageManager>.Get().PushUnreadDailyMessage();
		}
	}

	public override void Term()
	{
		base.Term();
		uiInst_stamia.Term();
		uiGacha.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetPlayerLevel>(CallBack_SetPlayerLevel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetPlayerHead>(CallBack_SetPlayerPortrait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_SetDialog>(CallBack_SetDialog);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainMenu_UpdateFriendShip>(CallBack_SetFriendShip);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_UpdateChat>(CallBack_RefreshChatMessage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__FocusOnSchema>(CallBack_FocusOnSchema);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__SwitchSchema>(CallBack_SwipeSchema);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_GrowUp>(CallBack_RefreshCharacterRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Fate>(CallBack_RefreshFateRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Shop>(CallBack_RefreshShopRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_PlayerInfo>(CallBack_RefreshPlayerInfoRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Task>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Gacha>(CallBack_RefreshGachaPoolOpenRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Challenge>(CallBack_RefreshChallengeRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Mail>(CallBack_RefreshMailRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_RefreshPortrait>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Notice_ReadNewNotice>(CallBack_RefreshNoticeRedPoint);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshNoticeRedPoint);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_Main_Friend>(CallBack_RefreshNoticeRedPoint);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_ActiveTouch>(CallBack_EnableVisible);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_SevenDays_RewardGet>(CallBack_RefreshSevenDaysRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Activity_RewardGet>(CallBack_RefreshActivityRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Activity_New>(CallBack_RefreshActivityRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_DailyDungeon_New>(CallBack_RefreshDailyDungeonNewRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_DailyBoss_New>(CallBack_RefreshDailyBossNewRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_CareerDungeon_New>(CallBack_RefreshCareerDungeonNewRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Rogue_BonusRewardRed>(CallBack_RefreshRogueRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Rogue_TalentActiveRed>(CallBack_RefreshRogueRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_ShowContent>(CallBack_ShowContent);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Dungeon_RewardRed>(CallBack_RefreshDungeonRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshAbyssRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Dispatch_RewardRed>(CallBack_RefreshDispatchRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_BountyEvent_TimesRed>(CallBack_RefreshBountyEvent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_AbyssOpenTime>(CallBack_RefreshAbyssTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_Passport>(CallBack_RefreshPassport);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_SetPage>(CallBack_SetPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_HoldUpEnable>(CallBack_RefreshHoldUp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_RefreshDungeonDrop>(CallBack_RefreshDungeonDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_RefreshDungeonExtraDrop>(CallBack_RefreshDungeonExtraDrop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_CharacterActivityTime>(CallBack_RefreshCharacterActRest);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_CharacterActivityInfo>(CallBack_RefreshCharacterActInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_FirstRecharge>(CallBack_RefreshFirstRecharge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_RotationActivity>(CallBack_RefreshRotationActivity);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_CharacterActivity>(CallBack_RefreshActivityCharacterRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_CharacterSign>(CallBack_RefreshCharacterSign);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActivityStatusChanged>(CallBack_RefreshBanner);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_RefreshFirstTask>(CallBack_RefreshTaskBanner);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_OpenFunctionBar>(CallBack_OpenFunctionBar);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_WeeklyRecharge>(CallBack_RefreshWeeklyRecharge);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_AbyssRank>(CallBack_RefreshAbyssRank);
		GameTimer.ClearOnce(UI_MAIN_CHAT, ignoreAction: false);
		_sb.Clear();
		_sb = null;
	}

	private void updateDailyRechargeReddot()
	{
		int num = PlayerPrefs.GetInt(_updateDailyRechargeReddot, 0);
		int num2 = GLMisc.Time_nowTotalDays();
		uiObj_redDailyRecharge.SetActive(num2 > num);
	}

	public override void HideUIContent()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_EnableUIContent>()?.Invoke(enable: false);
		GLMisc.SetActive(uiObj_UIContent, in_enable: false);
		uiTween_mask.value = 1f;
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().EnableSceneCamera(enabled: false);
		}
		GLMisc.StopSfxVoice();
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle = false;
		uiTouch.PauseBanner();
	}

	public override void ShowUIContent()
	{
		GLMisc.SetActive(uiObj_UIContent, in_enable: true);
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().EnableSceneCamera(enabled: true);
		}
		uiTween_mask.value = 0f;
		FocusOnPage((int)_page);
		Singleton<PlayerManager>.Get().Master.ShowGirlSystem.Toggle = true;
		uiTouch.RestartBanner();
		uiGrid_top.Reposition();
		uiGrid_left.Reposition();
	}

	private void ShowChat(bool show)
	{
		if (show)
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Message))
			{
				Singleton<ShortMessageManager>.Get().PushUnreadDailyMessage();
			}
		}
		else if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIOverlay_MessageDaily))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_MessageDaily });
		}
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		uiGacha.PlayLoopAnim();
	}

	public void CB_TimeGift()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TimeGift });
	}

	public void CB_GotoDailyRecharge()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyRecharge });
		int value = GLMisc.Time_nowTotalDays();
		PlayerPrefs.SetInt(_updateDailyRechargeReddot, value);
		updateDailyRechargeReddot();
	}

	public void CB_GotoWeeklyRecharge()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_WeeklyRecharge });
	}

	public void CB_ToggleFunctionBar()
	{
		if (GLMisc.GetActive(uiObj_functionBarOpen))
		{
			GLMisc.SetActive(uiObj_functionBarOpen, in_enable: false);
			GLMisc.SetActive(uiObj_functionBar, in_enable: false);
			GLMisc.SetActive(uiObj_functionBarClose, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_functionBarOpen, in_enable: true);
			GLMisc.SetActive(uiObj_functionBar, in_enable: true);
			GLMisc.SetActive(uiObj_functionBarClose, in_enable: false);
		}
	}

	public void CB_GotoLevelTask()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_LevelTask });
	}

	public void CB_GotoShowGirl()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ShowGirl });
	}

	public void CB_GotoGrowupPage()
	{
		if (_page != PageLabel.Growup)
		{
			_page = PageLabel.Growup;
			FocusOnPage((int)_page);
		}
	}

	public void CB_GotoStreetPage()
	{
		if (_page != PageLabel.Activity)
		{
			_page = PageLabel.Activity;
			FocusOnPage((int)_page);
		}
	}

	public void CB_GotoClubPage()
	{
		if (_page != PageLabel.Club)
		{
			_page = PageLabel.Club;
			FocusOnPage((int)_page);
		}
	}

	public void CB_GotoPlayPage()
	{
		if (_page != PageLabel.Play)
		{
			_page = PageLabel.Play;
			FocusOnPage((int)_page);
		}
	}

	public void CB_GotoGachaPage()
	{
		if (_page != PageLabel.Gacha)
		{
			_page = PageLabel.Gacha;
			uiGacha.RequestData();
			FocusOnPage((int)_page);
		}
	}

	public void CB_GotoSetPlayer()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_PlayerInfo });
	}

	public void CB_GotoSetShowGirl()
	{
	}

	public void CB_GotoFakeDailyDungeon()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Name_FloatText.SystemNotOpen,
			string.Empty
		});
	}

	public void CB_GotoTaskSevenDays()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_TaskSevenDays });
		Singleton<SignalManager>.Get().Find<Signal_DaysTask_SetMainId>()?.Invoke(_FIVE_DAY_ID);
	}

	public void CB_GotoActivityEntrance()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityEntrance });
	}

	public void CB_GotoMail()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Mail });
	}

	public void CB_GotoFriend()
	{
		Singleton<DataModelManager>.Get().GetModel<FriendModel>().Option = 0;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Friend });
	}

	public void CB_GotoNotice()
	{
		MonoSingleton<ChannelSDKBridge>.Get().openInGameNotice();
	}

	public void CB_GotoForum()
	{
		MonoSingleton<ChannelSDKBridge>.Get().openCommunity();
	}

	public void CB_GotoTapSign()
	{
		ChannelSDKBridge.OpenURL(GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_TAPTAP_SIGN));
	}

	public void CB_GotoQuestionare()
	{
		ChannelSDKBridge.OpenURL("https://h5-game.hnqc2021.com/#/fyhj/userSurvey");
	}

	public void CB_GotoFate()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Fate });
	}

	public void CB_GotoSurvey()
	{
	}

	public void CB_GotoSupply()
	{
	}

	public void CB_GotoDailySign()
	{
	}

	public void CB_GotoGuild()
	{
	}

	public void CB_GotoTask()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Task });
	}

	public void CB_GotoActivityCharacter()
	{
		_ctrl_main.RP_GotoCharacterActivity();
	}

	public void CB_GotoDungeonChapter()
	{
		Singleton<DataModelManager>.Get().GetModel<ChapterModel>().Reset();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ChapterChoose });
	}

	public void CB_GotoEclipseEntrance()
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EclipseEntrance>();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EclipseEntrance });
	}

	public void CB_GotoDungeonEntrance()
	{
		CompChapter mainLineNewestNormalChapter = Singleton<DungeonDataManager>.Get().GetMainLineNewestNormalChapter();
		if (!mainLineNewestNormalChapter.Valid())
		{
			return;
		}
		if (GLMisc.CheckChapterLock(mainLineNewestNormalChapter.Chapter, out var listLocked))
		{
			if (mainLineNewestNormalChapter.Chapter.playerLevel > Singleton<PlayerManager>.Get().Master.Level)
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_ChapterPlayerLimit"), mainLineNewestNormalChapter.Chapter.playerLevel));
			}
			else
			{
				if (listLocked.Count <= 0)
				{
					return;
				}
				Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
				string[] array = mainLineNewestNormalChapter.Chapter.preDungeon.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i], out var result) && result > 0 && !dungeonHistory.ContainsKey(result))
					{
						GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result);
						if (data != null)
						{
							CommonUI.ShowFloatText(string.Format(Localization.Get("Code_UI_FloatText__LevelPre"), data.name));
						}
						break;
					}
				}
			}
		}
		else
		{
			ChapterModel model = Singleton<DataModelManager>.Get().GetModel<ChapterModel>();
			model.Diff = 0;
			model.RefreshChapterList();
			model.SetDefaultCurrent();
			model.RefreshCurrent(mainLineNewestNormalChapter.Chapter);
			Singleton<DataModelManager>.Get().GetModel<DungeonEntranceModel>().RefreshChapterData(model.Current);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrance });
		}
	}

	public void CB_GotoShop()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Shop });
	}

	public void CB_GotoMall()
	{
		Singleton<PayManager>.Get().EnterMall();
	}

	public void CB_GotoSet()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Set });
	}

	public void CB_Goto_BackPack()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BackPack });
	}

	public void CB_GotoSetting()
	{
		_ctrl_main.RP_OpenMainMenu();
	}

	public void CB_EnableVisible()
	{
		_visible = !_visible;
		GLMisc.SetActive(uiObj_visible, _visible);
		GLMisc.SetActive(uiObj_invisible, !_visible);
		SetAnimState(_VISIBLE, _visible);
		SetAnimState(_SHOW_VISIBLE, _visible);
		ShowChat(_visible);
	}

	public void CB_GotoTimeLimitActivity()
	{
	}

	public void CB_GotoAdvertise()
	{
	}

	public void CB_GotoChat()
	{
		_ctrl_main.RP_OpenUIChat();
	}

	public void CB_GotoOpActivity()
	{
	}

	public void CB_GotoChallenge()
	{
	}

	public void CB_GotoSetTeam()
	{
		_ctrl_main.RP_OpenTeam();
	}

	public void CB_OpenCatalog()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogMenu });
	}

	public void CB_GotoGrowup()
	{
		_ctrl_main.RP_GotoCharacterMain();
	}

	public void CB_GotoAvg()
	{
	}

	public void CB_GotoRogue()
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().OpenMainPanel();
	}

	public void CB_GotoRandom()
	{
		Singleton<AbyssManager>.Get().EnterAbyss();
	}

	public void CB_GotoInifite()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Tower });
	}

	public void CB_GotoExplore()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyBoss });
	}

	public void CB_GotoPassport()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Passport });
	}

	public void CB_GotoFirstRecharge()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_FirstRecharge });
	}

	public void CB_GotoBountyEvent()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BountyEvent });
	}

	public void CB_GotoRotationActivity()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateActivity });
	}

	public void CB_SwitchNextActivity()
	{
		_ctrl_main.RP_SwitchNextActivity();
	}

	public void CB_GotoDoTask()
	{
		if (!string.IsNullOrEmpty(_gotoPath))
		{
			HelperGotoUI.Go(_gotoPath);
		}
	}

	public void CB_GotoCharacterSign()
	{
		HelperGotoUI.Go(59.ToString());
	}

	public void CB_GotoGetTaskReward()
	{
		if (_taskReward != 0)
		{
			_ctrl_task.RP_CompleteInMain(_taskReward);
		}
	}

	public void EnableShowGirl(bool enabled, float duration)
	{
		if ((uiWidget_showGirl.alpha == 0f) & enabled)
		{
			TweenAlpha.Begin(uiWidget_showGirl.gameObject, duration, 1f);
		}
		else if (uiWidget_showGirl.alpha == 1f && !enabled)
		{
			TweenAlpha.Begin(uiWidget_showGirl.gameObject, duration, 0f);
		}
	}

	public void CallBack_OpenFunctionBar()
	{
		if (!GLMisc.GetActive(uiObj_functionBarOpen))
		{
			GLMisc.SetActive(uiObj_functionBarOpen, in_enable: true);
			GLMisc.SetActive(uiObj_functionBar, in_enable: true);
			GLMisc.SetActive(uiObj_functionBarClose, in_enable: false);
		}
	}

	private void CallBack_RefreshBanner()
	{
		uiTouch.RefreshBanner();
	}

	private void CallBack_RefreshTaskBanner(TaskPageType pageType, TaskData taskData)
	{
		_gotoPath = string.Empty;
		_taskReward = 0;
		if (taskData == null)
		{
			GLMisc.SetActive(uiObj_taskBanner, in_enable: false);
			return;
		}
		if (pageType.Equals(TaskPageType.TaskNewPlayer))
		{
			uiLabel_taskBannerTitle.text = Localization.Get("UI_FunctionNameText16");
		}
		else if (pageType.Equals(TaskPageType.TaskActivity))
		{
			uiLabel_taskBannerTitle.text = Localization.Get("UI_Task_AutoExportText0");
		}
		else if (pageType.Equals(TaskPageType.TaskDay))
		{
			uiLabel_taskBannerTitle.text = Localization.Get("UI_FunctionNameText14");
		}
		else if (pageType.Equals(TaskPageType.TaskWeek))
		{
			uiLabel_taskBannerTitle.text = Localization.Get("UI_FunctionNameText15");
		}
		if (taskData.Status == 10)
		{
			GLMisc.SetActive(uiObj_taskBanner, in_enable: true);
			GLMisc.SetActive(uiObj_taskBannerActive, in_enable: true);
			GLMisc.SetActive(uiObj_taskBannerInactive, in_enable: false);
			uiLabel_taskBannerActiveDesc.text = taskData.name;
			_taskReward = taskData.TaskId;
		}
		else if (taskData.Status == 0)
		{
			GLMisc.SetActive(uiObj_taskBanner, in_enable: true);
			GLMisc.SetActive(uiObj_taskBannerInactive, in_enable: true);
			GLMisc.SetActive(uiObj_taskBannerActive, in_enable: false);
			uiLabel_taskBannerInactiveDesc.text = taskData.name;
			_gotoPath = taskData.gotoUI;
		}
		else
		{
			GLMisc.SetActive(uiObj_taskBanner, in_enable: false);
		}
	}

	private void CallBack_SetPlayerPortrait(int portraitIndex)
	{
	}

	private void CallBack_SetPlayerBox(string box)
	{
	}

	private void CallBack_SetPlayerLevel(int level, float exp, int max)
	{
		uiLabel_level.text = level.ToString();
	}

	private void CallBack_SetMainLineInfo()
	{
		CompChapter mainLineNewestNormalChapter = Singleton<DungeonDataManager>.Get().GetMainLineNewestNormalChapter();
		if (!mainLineNewestNormalChapter.Valid())
		{
			CompChapter mainLineCurrChapter = Singleton<DungeonDataManager>.Get().GetMainLineCurrChapter();
			uiTexture_chapter.mainTexture = GLMisc.LoadUITexture(mainLineCurrChapter.Chapter.pic, "UI_Main");
		}
		else
		{
			uiTexture_chapter.mainTexture = GLMisc.LoadUITexture(mainLineNewestNormalChapter.Chapter.pic, "UI_Main");
		}
		GameData_DungeonDrama mainLineCurrDungeon = Singleton<DungeonDataManager>.Get().GetMainLineCurrDungeon();
		if (mainLineCurrDungeon == null || !mainLineNewestNormalChapter.Valid())
		{
			GLMisc.SetActive(btn_dungeon, in_enable: false);
			return;
		}
		GLMisc.SetActive(btn_dungeon, in_enable: true);
		if (GLMisc.CheckChapterLock(mainLineNewestNormalChapter.Chapter, out var listLocked))
		{
			GLMisc.SetActive(uiObj_dungeonActive, in_enable: false);
			GLMisc.SetActive(uiObj_dungeonInactive, in_enable: true);
			if (mainLineNewestNormalChapter.Chapter.playerLevel > Singleton<PlayerManager>.Get().Master.Level)
			{
				uiLabel_dungeonLock.text = string.Format(Localization.Get("UI_ChapterPlayerLimit"), mainLineNewestNormalChapter.Chapter.playerLevel);
			}
			else if (listLocked.Count > 0)
			{
				int num = mainLineNewestNormalChapter.Chapter.chapterId - 1;
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_ChapterPreLimit"), num));
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_dungeonActive, in_enable: true);
			GLMisc.SetActive(uiObj_dungeonInactive, in_enable: false);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(mainLineCurrDungeon.ID);
			if (data == null)
			{
				uiLabel_number.text = "";
				return;
			}
			string[] array = data.name.Split('|');
			uiLabel_number.text = array[0];
		}
	}

	private void CallBack_RefreshHoldUp(bool in_enable)
	{
		GLMisc.SetActive(uiObj_holdUp, in_enable);
	}

	private void CallBack_SetDialog(bool enable, string name, string context, ShowScene scene)
	{
		GameTimer.ClearOnce("UI_Main_Dialog", ignoreAction: true);
		if (enable)
		{
			uiWidegt_dialog1.alpha = 0f;
			uiWidegt_dialog2.alpha = 0f;
			uiLabel_content1.text = string.Empty;
			uiLabel_content2.text = string.Empty;
			UIWidget current = null;
			switch (scene)
			{
			case ShowScene.ShowSide:
			case ShowScene.ShowScene2:
				uiLabel_content1.text = context;
				current = uiWidegt_dialog1;
				current.transform.localPosition = _DIALOG_POS_SHOWSCENE2;
				break;
			case ShowScene.ShowScene3:
				uiLabel_content2.text = context;
				current = uiWidegt_dialog2;
				current.transform.localPosition = _DIALOG_POS_SHOWSCENE3;
				break;
			case ShowScene.ShowScene5:
				uiLabel_content1.text = context;
				current = uiWidegt_dialog1;
				current.transform.localPosition = _DIALOG_POS_SHOWSCENE5;
				break;
			default:
				uiLabel_content1.text = context;
				current = uiWidegt_dialog1;
				current.transform.localPosition = _DIALOG_POS_SHOWMAIN;
				break;
			}
			GameTimer.CreateOnce("UI_Main_Dialog", 0.2f, null, () =>
			{
				if (current != null)
				{
					current.alpha = 1f;
				}
			});
		}
		else
		{
			uiWidegt_dialog1.alpha = 0f;
			uiWidegt_dialog2.alpha = 0f;
		}
	}

	private void CallBack_SetFriendShip(int friendShip)
	{
	}

	private void CallBack_FocusOnSchema(EasyCameraSchema schema)
	{
		FocusOnSchema(schema.ID);
	}

	private void CallBack_SwipeSchema(ESwipeDir dir)
	{
		PageLabel pageLabel = _page;
		switch (dir)
		{
		case ESwipeDir.Right:
			pageLabel++;
			break;
		case ESwipeDir.Left:
			pageLabel--;
			break;
		}
		if (pageLabel < PageLabel.Growup || pageLabel > PageLabel.Gacha)
		{
			Singleton<SignalManager>.Get()?.Find<Signal_Touch_SwipeEnd>()?.Invoke();
			return;
		}
		_page = pageLabel;
		if (MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().EnableSceneCamera(enabled: true);
		}
		FocusOnPage((int)_page);
	}

	private void SetMainTouchAble(bool isAble)
	{
		boxCollider_Bg.enabled = isAble;
	}

	private void RefreshTimeGift()
	{
		string str = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_NEW_GIFT_PACKS_AVAILABLE);
		if (string.IsNullOrEmpty(str))
		{
			GLMisc.SetActive(uiObj_timeGift, in_enable: false);
			return;
		}
		long serverTime_tsSec = Misc.GetServerTime_tsSec();
		bool in_enable = false;
		string[] array = str.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (string.IsNullOrEmpty(array[i]))
			{
				continue;
			}
			string[] array2 = array[i].Split('_');
			if (array2.Length < 4)
			{
				continue;
			}
			DateTime dateTime = GLMisc.ParseTimeFormStr(array2[0]);
			DateTime dateTime2 = GLMisc.ParseTimeFormStr(array2[1]);
			long num = (long)(dateTime - Misc.LocalDateTime197011()).TotalSeconds;
			long num2 = (long)(dateTime2 - Misc.LocalDateTime197011()).TotalSeconds;
			if (!int.TryParse(array2[2], out var result))
			{
				continue;
			}
			_ = array2[3];
			if (serverTime_tsSec < num || serverTime_tsSec >= num2)
			{
				continue;
			}
			in_enable = true;
			CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(result);
			if (cSV_shop == null || cSV_shop.ArrItems == null || cSV_shop.ArrItems.Length == 0)
			{
				break;
			}
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cSV_shop.ArrItems[0].cItemId);
			if (data != null)
			{
				if (data.itemType == 103)
				{
					GLMisc.SetUI2DSprite(uiSprite_timeGift, MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon));
				}
				else if (data.itemType == 101)
				{
					GLMisc.SetUI2DSprite(uiSprite_timeGift, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon));
				}
				else if (data.itemType == 701)
				{
					GLMisc.SetUI2DSprite(uiSprite_timeGift, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(data.icon));
				}
				else
				{
					GLMisc.SetUI2DSprite(uiSprite_timeGift, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon));
				}
			}
			break;
		}
		GLMisc.SetActive(uiObj_timeGift, in_enable);
	}

	private void InitData()
	{
		_visible = true;
		_page = PageLabel.Club;
		SetAnimState(_VISIBLE, val: true);
		SetAnimState(_CURRENT_PAGE, (int)_page);
		InitAllData();
		SwitchPageButton();
		CallBack_SetMainLineInfo();
		CallBack_RefreshCharacterRed();
		CallBack_RefreshFateRed();
		CallBack_RefreshShopRed();
		CallBack_RefreshPlayerInfoRed();
		CallBack_RefreshTaskRed();
		CallBack_RefreshGachaPoolOpenRed();
		CallBack_RefreshChallengeRed();
		CallBack_RefreshMailRed();
		CallBack_RefreshNoticeRedPoint();
		CallBack_RefreshSevenDaysRed();
		CallBack_RefreshActivityRed();
		CallBack_RefreshDailyDungeonNewRed();
		CallBack_RefreshDailyBossNewRed();
		CallBack_RefreshCareerDungeonNewRed();
		CallBack_RefreshRogueRed();
		CallBack_RefreshDungeonRed();
		CallBack_RefreshAbyssRed();
		CallBack_RefreshDispatchRed();
		CallBack_RefreshWeeklyRecharge();
		CallBack_RefreshBountyEvent();
		RefreshTimeGift();
		uiGrid_top.Reposition();
		uiGrid_left.Reposition();
	}

	private void InitAllData()
	{
		Singleton<AchieveManager>.Get().InitAchieveDataList();
		Singleton<SystemOpenManager>.Get().InitShowFunctionUnlock();
		Singleton<RedManager>.Get().InitAllRedPoint();
		Singleton<HoldUpManager>.Get().proto_HoldUp_getList(isOpenAppearPanel: false);
	}

	private void SwitchPageButton()
	{
		int page = (int)_page;
		de_select?.SwitchTo(page);
	}

	private void FocusOnPage(int page)
	{
		if (MonoSingleton<SceneImageMgr>.Valid())
		{
			MonoSingleton<SceneImageMgr>.Get().SwitchSchema(page);
		}
		else
		{
			FocusOnSchema(page);
		}
	}

	private void SetSystemTime()
	{
	}

	private void CallBack_RefreshActivityRed()
	{
		bool flag = Singleton<RedManager>.Get().HaveActivityRed();
		bool flag2 = Singleton<RedManager>.Get().CheckHasNewAcitityNewRed();
		bool flag3 = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.ActivityEntrance);
		GLMisc.SetRedPoint(trans_activity, (flag | flag2) & flag3);
		bool active = Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.Tower);
		GLMisc.SetRedPoint(trans_tower_redPoint, active);
	}

	private void CallBack_RefreshDungeonRed()
	{
		bool flag = false;
		List<GameData_DungeonChapter> mainChapterList = DataMisc.GetMainChapterList();
		if (mainChapterList != null)
		{
			for (int i = 0; i < mainChapterList.Count; i++)
			{
				if (mainChapterList.get_Item(i).diff == 0)
				{
					flag |= Singleton<RedManager>.Get().CheckDungeonRewardRed(mainChapterList.get_Item(i).ID);
				}
			}
		}
		GLMisc.SetRedPoint(trans_chapter, flag);
	}

	private void CallBack_RefreshShopRed()
	{
		bool active = Singleton<RedManager>.Get().CheckHasFreeShopItemCanBuy();
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Shop))
		{
			GLMisc.SetRedPoint(uiTrans_shop, active, newRed: false);
		}
		else
		{
			GLMisc.SetRedPoint(uiTrans_shop, active: false, newRed: false);
		}
		bool active2 = Singleton<RedManager>.Get().CheckHasFreeShopMallItemCanBuy() || Singleton<RedManager>.Get().CheckHasTotalRechargeRed() || Singleton<RedManager>.Get().CheckHasNewMallItem();
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Mall))
		{
			GLMisc.SetRedPoint(uiTrans_shopMall, active2, newRed: false);
		}
		else
		{
			GLMisc.SetRedPoint(uiTrans_shopMall, active: false, newRed: false);
		}
	}

	private void CallBack_RefreshPlayerInfoRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowGetNewPortraitRed();
		GLMisc.SetRedPoint(uiTrans_player, active, 27, 27);
	}

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckDailyTaskRed() || Singleton<RedManager>.Get().CheckWeekTaskRed() || Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.Guide) || (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskMainLine) && Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.MainLine));
		GLMisc.SetRedPoint(uiTrans_task, active);
	}

	private void CallBack_RefreshMailRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowMailRed();
		GLMisc.SetRedPoint(uiTrans_mail.transform, active);
	}

	private void CallBack_RefreshNoticeRedPoint()
	{
		RedManager redManager = Singleton<RedManager>.Get();
		bool flag = redManager.CheckShowApplyFriendRed();
		flag |= redManager.CheckShowReceiveFriendGiftRed();
		flag |= redManager.CheckAnyNoticeNotReadRed();
		flag |= redManager.CheckAnyAchieveRewardCanGet();
		GLMisc.SetRedPoint(trans_set_redPoint, flag);
		GLMisc.SetRedPoint(trans_gacha_menu_redPoint, flag, 56, 27);
	}

	private void CallBack_RefreshChatMessage(string message)
	{
		uiLabel_chat.text = message;
		SetAnimState(_SHOW_CHAT, val: true);
		GameTimer.CreateOnce(UI_MAIN_CHAT, 5f, null, () =>
		{
			SetAnimState(_SHOW_CHAT, val: false);
		});
	}

	private void CallBack_RefreshSevenDaysRed()
	{
		bool active = Singleton<RedManager>.Get().HaveSevenDaysRewardCompleted(_FIVE_DAY_ID);
		GLMisc.SetRedPoint(trans_sevenDays_redPoint, active);
	}

	private void CallBack_RefreshDailyDungeonNewRed()
	{
		bool active = false;
		for (int i = 0; i < DAILY_DUNGEON_TYPE.Length; i++)
		{
			if (Singleton<RedManager>.Get().CheckDailyDungeonHasNewRed(DAILY_DUNGEON_TYPE[i]))
			{
				active = true;
				break;
			}
		}
		GLMisc.SetNewRedPoint(trans_dailyDungeon, active, 167, 173);
	}

	private void CallBack_RefreshDailyBossNewRed()
	{
		bool active = false;
		for (int i = 0; i < DAILY_BOSS_TYPE.Length; i++)
		{
			if (Singleton<RedManager>.Get().CheckDailyDungeonHasNewRed(DAILY_BOSS_TYPE[i]))
			{
				active = true;
				break;
			}
		}
		GLMisc.SetNewRedPoint(trans_dailyBoss, active, 198, 152);
	}

	private void CallBack_RefreshCareerDungeonNewRed()
	{
		bool active = Singleton<RedManager>.Get().CheckDailyDungeonHasNewRed(4);
		GLMisc.SetNewRedPoint(trans_careerDungeon, active, 178, 163);
	}

	private void CallBack_RefreshRogueRed()
	{
		bool active = Singleton<RedManager>.Get().CheckRogueBonusRewardCanGet() || Singleton<RedManager>.Get().CheckRogueTalentActiveRed();
		GLMisc.SetRedPoint(trans_rogueRed, active);
	}

	private void CallBack_RefreshAbyssRed()
	{
		bool active = Singleton<RedManager>.Get().CheckHaveAbyssRewardCanGet();
		GLMisc.SetRedPoint(trans_abyssRed, active);
	}

	private void CallBack_RefreshDispatchRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAllDispatchRewardRed();
		GLMisc.SetRedPoint(trans_dispatch, active);
		CallBack_RefreshPlayRed();
	}

	private void CallBack_RefreshBountyEvent()
	{
		bool active = Singleton<RedManager>.Get().CheckBountyEventTimesRed();
		GLMisc.SetRedPoint(trans_bountyEvent, active);
		CallBack_RefreshPlayRed();
	}

	private void CallBack_RefreshWeeklyRecharge()
	{
		List<CSV_shopType> shopTypeList = _ctrl_shop.GetShopTypeList(ShopType.WeeklyRecharge);
		if (shopTypeList.Count > 0 && shopTypeList.get_Item(0) != null)
		{
			if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.ActivityEntrance))
			{
				GLMisc.SetActive(uiObj_weeklyRecharge, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_weeklyRecharge, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_weeklyRecharge, in_enable: false);
		}
	}

	private void CallBack_RefreshAbyssRank(List<ProtoData_Abyss_groupPlayerInfo> listAbyssRank)
	{
		if (listAbyssRank != null && listAbyssRank.Count > 0)
		{
			GLMisc.SetActive(uiObj_abyssRank, in_enable: true);
			for (int i = 0; i < arrNode_abyssRank.Length; i++)
			{
				if (i < listAbyssRank.Count)
				{
					GLMisc.SetActive(arrNode_abyssRank[i].gameObject, in_enable: true);
					ProtoData_Abyss_groupPlayerInfo protoData_Abyss_groupPlayerInfo = listAbyssRank.get_Item(i);
					arrNode_abyssRank[i].RefreshData(protoData_Abyss_groupPlayerInfo.user_code, protoData_Abyss_groupPlayerInfo.user_name, protoData_Abyss_groupPlayerInfo.portrait_0, protoData_Abyss_groupPlayerInfo.portrait_1);
				}
				else
				{
					GLMisc.SetActive(arrNode_abyssRank[i].gameObject, in_enable: false);
				}
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_abyssRank, in_enable: false);
		}
	}

	private void CallBack_RefreshPortrait(GameData_Portrait portraitData, GameData_Portrait boxData)
	{
		if (portraitData != null)
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(portraitData.res);
		}
		else
		{
			uiSprite_portrait.sprite2D = null;
		}
		if (boxData != null)
		{
			uiSprite_box.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(boxData.res);
		}
		else
		{
			uiSprite_box.sprite2D = null;
		}
	}

	private void CallBack_EnableVisible(bool enabled)
	{
		if (enabled)
		{
			if (_page != PageLabel.Gacha || !_visible)
			{
				SetAnimState(_SHOW_VISIBLE, val: true);
			}
		}
		else if (_page == PageLabel.Gacha || !_visible)
		{
			SetAnimState(_SHOW_VISIBLE, val: false);
		}
	}

	private void CallBack_ShowContent(bool enabled, bool home)
	{
		if (home)
		{
			_cameraEnabled = true;
		}
		if (enabled)
		{
			if (MonoSingleton<UIMgr>.Valid())
			{
				MonoSingleton<UIMgr>.Get().EnableSceneCamera(_cameraEnabled);
			}
		}
		else
		{
			_cameraEnabled = MonoSingleton<VGMain>.Get().MainCamera.enabled;
			if (MonoSingleton<UIMgr>.Valid())
			{
				MonoSingleton<UIMgr>.Get().EnableSceneCamera(enabled: true);
			}
		}
		GLMisc.SetActive(uiTween_mask.gameObject, enabled);
	}

	private void CallBack_SetPage(PageLabel page)
	{
		_page = page;
	}

	private void CallBack_RefreshCharacterRed()
	{
		bool active = (Singleton<RedManager>.Get().CheckAnyCharacterCanAwaken() || Singleton<RedManager>.Get().CheckAnyCharacterCanGetBreakReward() || Singleton<RedManager>.Get().CheckAnyCharacterCanGetLikeReward()) && Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Growup);
		GLMisc.SetRedPoint(uiTrans_growup, active);
		GLMisc.SetRedPoint(trans_CharacterSelect, active);
		GLMisc.SetRedPoint(trans_CharacterUnselect, active);
	}

	private void CallBack_RefreshFateRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAnyFateCanUnlock() && Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Growup);
		GLMisc.SetRedPoint(uiTrans_fate, active);
	}

	private void CallBack_RefreshChallengeRed()
	{
		bool active = Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.Tower) || Singleton<RedManager>.Get().CheckRogueBonusRewardCanGet() || Singleton<RedManager>.Get().CheckRogueTalentActiveRed() || Singleton<RedManager>.Get().CheckHaveAbyssRewardCanGet();
		GLMisc.SetRedPoint(trans_ActivitySelect, active);
		GLMisc.SetRedPoint(trans_ActivityUnselect, active);
	}

	private void CallBack_RefreshPlayRed()
	{
		bool active = Singleton<RedManager>.Get().CheckAllDispatchRewardRed() || Singleton<RedManager>.Get().CheckBountyEventTimesRed();
		GLMisc.SetRedPoint(trans_PlaySelect, active);
		GLMisc.SetRedPoint(trans_PlayUnselect, active);
	}

	private void CallBack_RefreshGachaPoolOpenRed()
	{
		if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Gacha))
		{
			bool active = Singleton<RedManager>.Get().CheckHaveNewGachaPoolOpen() || Singleton<RedManager>.Get().CheckGachaTenTimesRed() || Singleton<RedManager>.Get().CheckGachaPoolRed();
			GLMisc.SetRedPoint(trans_GachaSelect, active, 115, 150);
			GLMisc.SetRedPoint(trans_GachaUnselect, active, 75, 45);
		}
	}

	private void CallBack_RefreshAbyssTime(bool isOpen, TimeSpan timeSpan)
	{
		if (isOpen)
		{
			GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
			if (abyssSeasonData != null)
			{
				DateTime dateTime = GLMisc.ParseTimeFormStr(abyssSeasonData.StartTime);
				if (Misc.GetServerTime_dt() < dateTime)
				{
					GLMisc.SetText(label_abyssOpenTitle, GLMisc.StringText("CS_AutoExportText_1016"));
				}
				else
				{
					GLMisc.SetText(label_abyssOpenTitle, GLMisc.StringText("CS_AutoExportText_1015"));
				}
			}
		}
		else
		{
			GLMisc.SetText(label_abyssOpenTitle, GLMisc.StringText("CS_AutoExportText_1016"));
		}
		float y = (float)timeSpan.TotalSeconds + 1f;
		GameTimer.ClearOnce("UI_Main_RefreshAbyssTime", ignoreAction: true);
		GameTimer.CreateOnce("UI_Main_RefreshAbyssTime", math.max(1f, y), (float pass, float delta) =>
		{
			TimeSpan timeSpan2 = TimeSpan.FromSeconds(pass);
			TimeSpan timeSpan3 = timeSpan - timeSpan2;
			GLMisc.SetText(label_abyssOpenTime, GLMisc.ParseTimeStrDHM(timeSpan3));
		}, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Abysss_RefreshMainOpenTime>()?.Invoke();
		});
	}

	private void CallBack_RefreshPassport(bool isOpen, bool isShowRed)
	{
		GLMisc.SetActive(uiObj_passport, isOpen);
		GLMisc.SetRedPoint(uiObj_passport.transform, isShowRed);
	}

	public void CallBack_RefreshDungeonDrop()
	{
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		int dungeonDropExtraTimes = controller.GetDungeonDropExtraTimes(EnumActivitySubType.DailyDungeonDrop);
		if (dungeonDropExtraTimes > 0)
		{
			GLMisc.SetActive(uiObj_dailyDungeonDrop, in_enable: true);
			GLMisc.SetText(label_dailyDungeonDropTimes, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + dungeonDropExtraTimes));
		}
		else
		{
			GLMisc.SetActive(uiObj_dailyDungeonDrop, in_enable: false);
		}
		int dungeonDropExtraTimes2 = controller.GetDungeonDropExtraTimes(EnumActivitySubType.SuitDungeonDrop);
		if (dungeonDropExtraTimes2 > 0)
		{
			GLMisc.SetActive(uiObj_suitDungeonDrop, in_enable: true);
			GLMisc.SetText(label_suitDungeonDropTimes, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + dungeonDropExtraTimes2));
		}
		else
		{
			GLMisc.SetActive(uiObj_suitDungeonDrop, in_enable: false);
		}
		int dungeonDropExtraTimes3 = controller.GetDungeonDropExtraTimes(EnumActivitySubType.CareerDungeonDrop);
		if (dungeonDropExtraTimes3 > 0)
		{
			GLMisc.SetActive(uiObj_careerDungeonDrop, in_enable: true);
			GLMisc.SetText(label_careerDungeonDropTimes, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + dungeonDropExtraTimes3));
		}
		else
		{
			GLMisc.SetActive(uiObj_careerDungeonDrop, in_enable: false);
		}
		int dungeonDropExtraTimes4 = controller.GetDungeonDropExtraTimes(EnumActivitySubType.RougeDungeonDrop);
		if (dungeonDropExtraTimes4 > 0)
		{
			GLMisc.SetActive(uiObj_rogueDungeonDrop, in_enable: true);
			GLMisc.SetText(label_rogueDungeonDropTimes, GLMisc.StringText("UI_AcitityDungeonDropTimes_" + dungeonDropExtraTimes4));
		}
		else
		{
			GLMisc.SetActive(uiObj_rogueDungeonDrop, in_enable: false);
		}
		uiLayoutTable_extraDrop.Reposition();
	}

	public void CallBack_RefreshDungeonExtraDrop()
	{
		if (Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop)
		{
			GLMisc.SetActive(uiObj_dailyDungeonExtraDrop, in_enable: true);
			GLMisc.SetActive(uiObj_suitDungeonExtraDrop, in_enable: true);
			GLMisc.SetActive(uiObj_careerDungeonExtraDrop, in_enable: true);
			GLMisc.SetActive(uiObj_rogueDungeonExtraDrop, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_dailyDungeonExtraDrop, in_enable: false);
			GLMisc.SetActive(uiObj_suitDungeonExtraDrop, in_enable: false);
			GLMisc.SetActive(uiObj_careerDungeonExtraDrop, in_enable: false);
			GLMisc.SetActive(uiObj_rogueDungeonExtraDrop, in_enable: false);
		}
		uiLayoutTable_extraDrop.Reposition();
	}

	private void CallBack_RefreshCharacterActInfo(CommonActivityData activity, bool more)
	{
		if (activity == null)
		{
			GLMisc.SetActive(uiObj_characterActivity, in_enable: false);
			GLMisc.SetActive(uiObj_switch, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_switch, more);
		if (activity != null && activity.IsOpen)
		{
			GLMisc.SetActive(uiObj_characterActivity, in_enable: true);
			GLMisc.SetActive(uiObj_actRest, in_enable: false);
			uiTexture_actPic.mainTexture = GLMisc.LoadUITexture(CHARACTER_ACTIVITY_BANNER + activity.csvData.ID, CHARACTER_ACTIVITY_PATH);
		}
		else
		{
			GLMisc.SetActive(uiObj_characterActivity, in_enable: false);
		}
	}

	private void CallBack_RefreshCharacterActRest(bool limit, bool open, int day, int hour, int minute, int second)
	{
		if (limit)
		{
			_sb.Clear();
			if (!open)
			{
				_sb.Append(Localization.Get("UI_Main_ComeSoon"));
			}
			if (day > 0)
			{
				_sb.Append(day.ToString("00"));
				_sb.Append(Localization.Get("CS_AutoExportText12"));
			}
			_sb.Append(hour.ToString("00"));
			_sb.Append(":");
			_sb.Append(minute.ToString("00"));
			_sb.Append(":");
			_sb.Append(second.ToString("00"));
			uiLabel_actRest.text = _sb.ToString();
			GLMisc.SetActive(uiObj_actRest, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_actRest, in_enable: false);
		}
	}

	private void CallBack_RefreshActivityCharacterRed(bool red)
	{
		GLMisc.SetRedPoint(trans_activityCharacterRed, red);
	}

	private void CallBack_RefreshFirstRecharge(bool active)
	{
		GLMisc.SetActive(uiObj_firstCharge, active);
	}

	private void CallBack_RefreshRotationActivity(bool active, bool red)
	{
		if (active)
		{
			GLMisc.SetActive(uiObj_rotationActivity, in_enable: true);
			GLMisc.SetRedPoint(uiObj_rotationActivity.transform, red);
		}
		else
		{
			GLMisc.SetActive(uiObj_rotationActivity, in_enable: false);
		}
	}

	private void CallBack_RefreshCharacterSign(bool active, int rest, bool red)
	{
		if (active)
		{
			GLMisc.SetActive(uiObj_characterSign, in_enable: true);
			GLMisc.SetRedPoint(uiObj_characterSign.transform, red);
			uiLabel_characterSignRest.text = rest.ToString();
		}
		else
		{
			GLMisc.SetActive(uiObj_characterSign, in_enable: false);
		}
	}

	private void CallBack_RefreshSurveyState(bool isSurvey)
	{
		_isSurvey = isSurvey;
		int cROSS_DAY_HOUR = SignRewardManager.CROSS_DAY_HOUR;
		uiLabel_surveyTips.text = string.Format(Localization.Get("UI_Main_flush"), Misc.HoursFormattedHourString(cROSS_DAY_HOUR));
		GLMisc.SetActive(uiObj_surveyActive, _isSurvey);
		GLMisc.SetActive(uiObj_surveyInactive, !_isSurvey);
	}

	private void CallBack_RefreshSupplyState(bool isSupply)
	{
		_isSupply = isSupply;
		GLMisc.SetActive(uiObj_supplyActive, _isSupply);
		GLMisc.SetActive(uiObj_supplyInactive, !_isSupply);
	}

	private void FocusOnSchema(int page)
	{
		GLMisc.SetActive(uiObj_listPage, in_enable: true);
		switch (page)
		{
		case 0:
			_page = PageLabel.Growup;
			SetAnimState(_SHOW_VISIBLE, val: true);
			EnableShowGirl(enabled: false, 0f);
			break;
		case 1:
			_page = PageLabel.Activity;
			SetAnimState(_SHOW_VISIBLE, val: true);
			EnableShowGirl(enabled: false, 0f);
			break;
		case 2:
			_page = PageLabel.Club;
			if (_visible)
			{
				SetAnimState(_SHOW_VISIBLE, val: true);
			}
			break;
		case 3:
			_page = PageLabel.Play;
			SetAnimState(_SHOW_VISIBLE, val: true);
			EnableShowGirl(enabled: false, 0f);
			break;
		case 4:
			_page = PageLabel.Gacha;
			SetAnimState(_SHOW_VISIBLE, val: false);
			EnableShowGirl(enabled: false, 0f);
			GLMisc.StopSfxVoice();
			break;
		}
		SetAnimState(_CURRENT_PAGE, (int)_page);
		SwitchPageButton();
	}

	public void Test()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_FirstRecharge });
	}
}
