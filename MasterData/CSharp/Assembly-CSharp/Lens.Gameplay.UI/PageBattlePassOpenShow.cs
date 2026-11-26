using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using CriWare;
using CriWare.CriMana;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassOpenShow")]
public class PageBattlePassOpenShow : Page, IEscSystem, IUISystem
{
	protected const string TXT_NAME = "txtName";

	protected const string TXT_TIME = "txtTime";

	protected const string TXT_REWARD_TITLE = "txtRewardTitle";

	protected const string TXT_OPEN = "txtOpen";

	protected const string ON_CLICK_OPEN = "onClickOpen";

	protected const string TXT_TIPS = "txtTips";

	protected const string ACTIVE_MAIN_INFO = "activeMainInfo";

	protected const string ACTIVE_SOUL_ESSENCE_INFO = "activeSoulEssenceInfo";

	protected const string ACTIVE_IN_VIDEO = "activeInVideo";

	protected const string ACTIVE_LOOP_VIDEO = "activeLoopVideo";

	protected const string ACTIVE_IMG_BG2 = "activeImgBg2";

	protected const string ACTIVE_TXT_TIPS = "activeTxtTips";

	protected const string RECT_TXT_TIPS = "rectTxtTips";

	protected const string ACTIVE_CLOUD_GAME_DAY_REWARD = "activeCloudGameDayReward";

	protected const string TXT_CLOUD_GAME_DAY_REWARD = "txtCloudGameDayReward";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtOpen;

	protected LButtonBinderWrap<UnityAction> m_onClickOpen;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected GameObjectBinderWrapBool m_activeMainInfo;

	protected GameObjectBinderWrapBool m_activeSoulEssenceInfo;

	protected GameObjectBinderWrapBool m_activeInVideo;

	protected GameObjectBinderWrapBool m_activeLoopVideo;

	protected GameObjectBinderWrapBool m_activeImgBg2;

	protected GameObjectBinderWrapBool m_activeTxtTips;

	protected RectTransformBinderWrapVector2 m_rectTxtTips;

	protected GameObjectBinderWrapBool m_activeCloudGameDayReward;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCloudGameDayReward;

	protected const string NAV_MGR = "navMgr";

	protected const string INPUT_ACTION_MGR = "inputActionMgr";

	protected const string ANIM_TITLE = "animTitle";

	protected const string ANIM_BOARD = "animBoard";

	protected const string ANIM_LOOP_VIDEO = "animLoopVideo";

	protected const string RECT_VIDEO_SCALER_REF = "rectVideoScalerRef";

	protected const string RECT_VIDEO_SCALER = "rectVideoScaler";

	protected const string LOOP_CRI_VIDEO = "LoopCriVideo";

	protected const string L_LIST_BTNS = "LListBtns";

	protected const string IN_CRI_VIDEO = "InCriVideo";

	protected const string GRID_VIEW_REWARD_PREVIEW = "GridViewRewardPreview";

	protected UINavigationBinding m_navMgr;

	protected UIInputActionBinding m_inputActionMgr;

	protected Animation m_animTitle;

	protected Animation m_animBoard;

	protected Animation m_animLoopVideo;

	protected RectTransform m_rectVideoScalerRef;

	protected RectTransform m_rectVideoScaler;

	protected CriManaMovieControllerForUI m_loopCriVideo;

	protected LList m_llistBtns;

	protected CriManaMovieControllerForUI m_inCriVideo;

	protected LGridView m_gridViewRewardPreview;

	private TableComponent<CellBattlePassIconBag> m_rewardPreviewComp;

	private List<RewardData> m_cacheRewardPreview = new List<RewardData>();

	private TableComponent<CellBattlePassOpenShowSoulEssence> m_TableSoulEssence;

	private List<int> m_cacheSoulEssenceIdList = new List<int>();

	private TimerComponent timer;

	private int graduallyInTimerId = -1;

	private bool m_videoLoadFailed;

	private int delayShowSoulEssenceTimerId = -1;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_navMgr = bind.GetComponent<UINavigationBinding>("navMgr");
		m_inputActionMgr = bind.GetComponent<UIInputActionBinding>("inputActionMgr");
		m_animTitle = bind.GetComponent<Animation>("animTitle");
		m_animBoard = bind.GetComponent<Animation>("animBoard");
		m_animLoopVideo = bind.GetComponent<Animation>("animLoopVideo");
		m_rectVideoScalerRef = bind.GetComponent<RectTransform>("rectVideoScalerRef");
		m_rectVideoScaler = bind.GetComponent<RectTransform>("rectVideoScaler");
		m_loopCriVideo = bind.GetComponent<CriManaMovieControllerForUI>("LoopCriVideo");
		m_llistBtns = bind.GetComponent<LList>("LListBtns");
		m_inCriVideo = bind.GetComponent<CriManaMovieControllerForUI>("InCriVideo");
		m_gridViewRewardPreview = bind.GetComponent<LGridView>("GridViewRewardPreview");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txtTime", bind);
		m_txtRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txtRewardTitle", bind);
		m_txtOpen = new LTextMeshProUGUIBinderWrap<string>("txtOpen", bind);
		m_onClickOpen = new LButtonBinderWrap<UnityAction>("onClickOpen", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txtTips", bind);
		m_activeMainInfo = new GameObjectBinderWrapBool("activeMainInfo", bind);
		m_activeSoulEssenceInfo = new GameObjectBinderWrapBool("activeSoulEssenceInfo", bind);
		m_activeInVideo = new GameObjectBinderWrapBool("activeInVideo", bind);
		m_activeLoopVideo = new GameObjectBinderWrapBool("activeLoopVideo", bind);
		m_activeImgBg2 = new GameObjectBinderWrapBool("activeImgBg2", bind);
		m_activeTxtTips = new GameObjectBinderWrapBool("activeTxtTips", bind);
		m_rectTxtTips = new RectTransformBinderWrapVector2("rectTxtTips", bind);
		m_activeCloudGameDayReward = new GameObjectBinderWrapBool("activeCloudGameDayReward", bind);
		m_txtCloudGameDayReward = new LTextMeshProUGUIBinderWrap<string>("txtCloudGameDayReward", bind);
	}

	public override void Created()
	{
		m_rewardPreviewComp = AddComponent<TableComponent<CellBattlePassIconBag>>();
		LGridView gridViewRewardPreview = m_gridViewRewardPreview;
		gridViewRewardPreview.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(gridViewRewardPreview.cellOnUseDelegate, new CellOnUseDelegate(OnListView_GenerateRewardPreview));
		LGridView gridViewRewardPreview2 = m_gridViewRewardPreview;
		gridViewRewardPreview2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(gridViewRewardPreview2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_ReleaseRewardPreview));
		m_TableSoulEssence = AddComponent<TableComponent<CellBattlePassOpenShowSoulEssence>>();
		LList llistBtns = m_llistBtns;
		llistBtns.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(llistBtns.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssence));
		timer = AddComponent<TimerComponent>();
		m_onClickOpen.Add = OnClickOpen;
		m_txtName.Value = TDWordsTable.GetValue("ui_battlepass_title");
		m_txtRewardTitle.Value = TDWordsTable.GetValue("ui_battlepass_purchase_reward_1");
		m_txtTips.Value = TDWordsTable.GetValue("ui_battlepass_choose_soulessence_tip");
		m_txtOpen.Value = TDWordsTable.GetValue("ui_battlepass_unlock_2");
		m_activeCloudGameDayReward.Value = MJSDKManager.GetChannelCode() != "C001";
		m_txtCloudGameDayReward.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_02");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		AdjustResolution();
		PrepareVideo();
		InitViewData();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		PlayInVideo();
		timer.AddTimer("OpenShowTimer", UpdateTimer, 1f);
	}

	private void InitViewData()
	{
		RefreshRewardPreviewList();
		RefreshSoulEssenceList();
		InitDefaultState();
		UpdateTimer(0f);
	}

	private void RefreshRewardPreviewList()
	{
		m_cacheRewardPreview.Clear();
		string importantReward = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId()).importantReward;
		m_cacheRewardPreview = DataUtil.ParseRewardConfig(importantReward);
		m_gridViewRewardPreview.totalCount = m_cacheRewardPreview.Count;
		m_gridViewRewardPreview.ReloadData();
	}

	public override void OnClose()
	{
		StopGraduallyInTimer();
		timer.ClearTimer();
		StopAllVideo();
		m_videoLoadFailed = false;
		UnRegisterEvents();
		LList llistBtns = m_llistBtns;
		llistBtns.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(llistBtns.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssence));
		if (delayShowSoulEssenceTimerId != -1)
		{
			TimerMgr.instance.Stop(delayShowSoulEssenceTimerId);
			delayShowSoulEssenceTimerId = -1;
		}
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
	}

	public void OnEsc()
	{
	}

	private void OnClickOpen()
	{
		AudioManager.Play("Play_SFX_System_UI_SeasonPass_StartSeason");
		EnterBattlePassMain();
	}

	private void EnterBattlePassMain()
	{
		UIManager.Close(name);
		BattlePassMainOptions battlePassMainOptions = ClassManager.Get<BattlePassMainOptions>();
		battlePassMainOptions.jumpFromPlayAnim = true;
		UIManager.OpenCutin(1);
		UIManager.Open("pageBattlePassMain", battlePassMainOptions);
	}

	private void OnListView_GenerateRewardPreview(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassIconBag cellBattlePassIconBag = m_rewardPreviewComp.Spawn(cell.gameObject);
		if (m_cacheRewardPreview.Count > cell.id)
		{
			RewardData rewardData = m_cacheRewardPreview.get_Item(cell.id);
			cellBattlePassIconBag.SetData(rewardData.itemType, rewardData.itemId, rewardData.itemNum, showAccess: false);
		}
		m_gridViewRewardPreview.SetTableComponent(bAdd: true, cell.id, cellBattlePassIconBag);
	}

	private void OnListView_ReleaseRewardPreview(LTableViewCell cell)
	{
	}

	private void OnList_AddSoulEssence(GameObject go, int index, bool isAnim)
	{
		CellBattlePassOpenShowSoulEssence cellBattlePassOpenShowSoulEssence = m_TableSoulEssence.Spawn(go, index);
		m_llistBtns.SetTableComponent(bAdd: true, index, cellBattlePassOpenShowSoulEssence);
		int soulEssenceId = m_cacheSoulEssenceIdList.get_Item(index);
		cellBattlePassOpenShowSoulEssence.SetData(soulEssenceId, OnClickShowSoulEssence, CheckAbleToPlaySfx);
	}

	private void RefreshSoulEssenceList()
	{
		m_cacheSoulEssenceIdList = store.GetSoulEssenceIdList();
		m_llistBtns.totalCount = m_cacheSoulEssenceIdList.Count;
		m_llistBtns.ReloadData();
	}

	private void PrepareVideo()
	{
		m_activeInVideo.Value = true;
		m_activeLoopVideo.Value = true;
		StopAllVideo();
		int curBattlePassId = store.GetCurBattlePassId();
		List<List<string>> video = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(curBattlePassId).video;
		List<string> list = video?.get_Item(0);
		List<string> list2 = video?.get_Item(1);
		if (list == null || list2 == null)
		{
			MJLog.LogError("BattlePass Id:{0} 没有对应的视频资源", curBattlePassId, ELogModule.BattlePass);
		}
		string moviePath = ((list != null) ? list.get_Item(0) : "");
		string moviePath2 = ((list2 != null) ? list2.get_Item(0) : "");
		m_inCriVideo.player.SetFile(null, moviePath);
		m_loopCriVideo.player.SetFile(null, moviePath2);
		m_loopCriVideo.player.Loop(sw: true);
		m_inCriVideo.player.Prepare();
		m_loopCriVideo.player.Prepare();
		m_inCriVideo.player.statusChangeCallback = OnInVideoPlayerStatusChanged;
		m_loopCriVideo.player.statusChangeCallback = OnLoopVideoPlayerStatusChanged;
	}

	private void PlayInVideo()
	{
		m_inCriVideo.Play();
		AudioManager.Play("Play_SFX_System_UI_SeasonPass_Intro_02");
	}

	private void StopAllVideo()
	{
		m_inCriVideo.Stop();
		m_loopCriVideo.Stop();
	}

	private void OnInVideoPlayerStatusChanged(Player.Status status)
	{
		switch (status)
		{
		case Player.Status.Error:
			MJLog.LogError("通行证入场动画播放错误 请检查资源", ELogModule.BattlePass);
			OnVideoLoadFailed();
			break;
		case Player.Status.Playing:
			PlayLoopVideoGraduallyIn();
			break;
		case Player.Status.PlayEnd:
			OnInVideoEnd();
			break;
		}
	}

	private void OnLoopVideoPlayerStatusChanged(Player.Status status)
	{
		if (status == Player.Status.Error)
		{
			MJLog.LogError("通行证循环动画播放错误 请检查资源", ELogModule.BattlePass);
			OnVideoLoadFailed();
		}
	}

	private void OnVideoLoadFailed()
	{
		if (!m_videoLoadFailed)
		{
			m_videoLoadFailed = true;
			MJLog.LogError("通行证视频资源加载失败，跳过视频直接进入主界面", ELogModule.BattlePass);
			StopGraduallyInTimer();
			store.SetPlayFirstInAnim();
			EnterBattlePassMain();
		}
	}

	private void PlayLoopVideoGraduallyIn()
	{
		MovieInfo movieInfo = m_inCriVideo.player?.movieInfo;
		if (movieInfo != null)
		{
			uint totalFrames = movieInfo.totalFrames;
			if (movieInfo.framerateD != 0 && movieInfo.framerateN != 0)
			{
				float num = (float)movieInfo.framerateN / (float)movieInfo.framerateD;
				float num2 = (float)totalFrames / num;
				float num3 = 0.333f;
				StopGraduallyInTimer();
				graduallyInTimerId = TimerMgr.instance.Once(OnGraduallyIn, num2 - num3);
			}
		}
	}

	private void StopGraduallyInTimer()
	{
		if (graduallyInTimerId != -1)
		{
			TimerMgr.instance.Stop(graduallyInTimerId);
			graduallyInTimerId = -1;
		}
	}

	private void OnGraduallyIn(float delta)
	{
		if (graduallyInTimerId != -1)
		{
			graduallyInTimerId = -1;
			PlayInAnim();
		}
	}

	private void OnInVideoEnd()
	{
		if (graduallyInTimerId != -1)
		{
			StopGraduallyInTimer();
			PlayInAnim();
		}
	}

	private void PlayInAnim()
	{
		m_activeLoopVideo.Value = true;
		m_loopCriVideo.Play();
		m_animLoopVideo.Play("anim_battlepass_openshow_loopvideo_in");
		store.SetPlayFirstInAnim();
		AfterFirstVideoStage();
	}

	private void InitDefaultState()
	{
		m_activeMainInfo.Value = false;
		m_activeSoulEssenceInfo.Value = false;
	}

	private void AfterFirstVideoStage()
	{
		m_activeMainInfo.Value = true;
		m_activeSoulEssenceInfo.Value = true;
		m_animBoard.Play("anim_battlepass_openshow_board_in");
		m_animTitle.playAutomatically = true;
		timer.AddTimerOnce("ResetTitleAnimAutoPlay", (float delta) =>
		{
			m_animTitle.playAutomatically = false;
		}, 1f);
	}

	private bool CheckAbleToPlaySfx()
	{
		return delayShowSoulEssenceTimerId == -1;
	}

	private void OnClickShowSoulEssence(double ptrDownTime, int soulEssenceId)
	{
		if (delayShowSoulEssenceTimerId == -1)
		{
			double num = TimeUtility.NowMS - ptrDownTime;
			float num2 = (float)((500.0 - num) / 1000.0);
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			delayShowSoulEssenceTimerId = TimerMgr.instance.Once((float delta) =>
			{
				delayShowSoulEssenceTimerId = -1;
				BattlePassSoulEssencelPreviewOptions battlePassSoulEssencelPreviewOptions = ClassManager.Get<BattlePassSoulEssencelPreviewOptions>();
				battlePassSoulEssencelPreviewOptions.soulEssenceId = soulEssenceId;
				UIManager.Open("pageBattlePassSoulEssencelPreview", battlePassSoulEssencelPreviewOptions);
			}, num2);
		}
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	private void UpdateTimer(float delta)
	{
		double nowServer = TimeUtility.NowServer;
		int remainTime = (int)math.floor(store.GetCurBattlePassTaskEndTimeStamp() - nowServer);
		string value = store.FormatTimeStr(remainTime);
		m_txtTime.Value = value;
	}

	private void AdjustResolution()
	{
		bool isMobilePlatformForUI = AppConfigManager.IsMobilePlatformForUI;
		float num = 1.3f;
		float num2 = 0.01f;
		float x = 0f;
		float y = 0f;
		float num3 = num;
		float width = m_rectVideoScaler.rect.width;
		float width2 = m_rectVideoScalerRef.rect.width;
		float num4 = width * num3;
		if (width2 > num4)
		{
			num3 = width2 / width + num2;
			float num5 = num;
			float num6 = 1.5f;
			float b = (isMobilePlatformForUI ? 50f : 100f);
			float t = (Mathf.Clamp(num3, num5, num6) - num5) / (num6 - num5);
			y = Mathf.Lerp(0f, b, t);
		}
		float height = m_rectVideoScaler.rect.height;
		float height2 = m_rectVideoScalerRef.rect.height;
		float num7 = height * num3;
		if (height2 > num7)
		{
			if (isMobilePlatformForUI)
			{
				float y2 = 161.5f;
				m_rectTxtTips.Value = new Vector2(m_rectTxtTips.Value.x, y2);
			}
			num3 = height2 / height + num2;
			float num8 = num;
			float num9 = 1.8f;
			float b2 = (isMobilePlatformForUI ? 80f : 160f);
			float t2 = (Mathf.Clamp(num3, num8, num9) - num8) / (num9 - num8);
			x = Mathf.Lerp(0f, b2, t2);
		}
		m_rectVideoScaler.localScale = new Vector3(num3, num3, num3);
		m_rectVideoScaler.SetAnchoredPosition(x, y);
	}
}
