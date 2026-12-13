using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerSettingUITask(string _1) : UITask(typeof(PlayerSettingUITask).Name)
{
	private int miGmCount;

	private const int miGmCountMax = 10;

	private float mfGmTick;

	private const float mfGmMaxTimer = 10f;

	private PlayerSettingUIController m_mainCtrl;

	private PlayerSettingUIController.SettingPanelType m_toggleType;

	public PlayerBasicRedPointInfo m_playerRedPointInfo;

	private bool m_isRedPointSet;

	public static HashSet<int> m_allRedPointList = new HashSet<int>
	{
		1, 3, 4, 5, 6, 7, 8, 9, 10, 11,
		12, 13, 14, 15, 16, 17, 18, 19, 20, 21,
		22, 23, 24, 25, 26, 28, 29
	};

	public static HashSet<int> m_onlyRewardRedPointList = new HashSet<int> { 2, 3, 4, 5, 6, 8, 10, 14, 27 };

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PlayerSettingUILayer",
			m_layerResPath = ConstDefine.m_playerSettingUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerSettingUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerSettingUIController"),
			m_ctrlName = "PlayerSettingUIController"
		}
	};

	private const float MQualityConstTime = 2.4f;

	private float m_qualityTime = 2.4f;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PlayerSettingUITask StartTask(PlayerSettingUIController.SettingPanelType _1 = PlayerSettingUIController.SettingPanelType.Basic)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PlayerSettingUITask");
		uIIntentCustom.SetParam("SettingPanelType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is PlayerSettingUITask result))
		{
			Debug.LogError("start PlayerSettingUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PlayerSettingUITask).Name, _1: false) is PlayerSettingUITask playerSettingUITask)
		{
			playerSettingUITask.Stop();
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_toggleType = uIIntentCustom.GetStructParam<PlayerSettingUIController.SettingPanelType>("SettingPanelType");
		}
		if (GameStaticVar.gamePlayer != null && GameStaticVar.gamePlayer._0024UjD() != null && GameStaticVar.gamePlayer._0024UjD().Inited)
		{
			m_playerRedPointInfo = new PlayerBasicRedPointInfo(GameStaticVar.gamePlayer._0024UjD());
		}
		m_isRedPointSet = false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		Singleton<QualityManager>.Instance._0024vOb();
		Singleton<QualityManager>.Instance._0024VOb();
		Singleton<QualityManager>.Instance._0024wOb();
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnTick()
	{
		base.OnTick();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PlayerSettingUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.m_ownerTask = this;
			m_mainCtrl.m_musicSlider.onValueChanged.AddListener(OnMusicValueChg);
			m_mainCtrl.m_soundSlider.onValueChanged.AddListener(OnSoundValueChg);
			m_mainCtrl.m_voiceSlider.onValueChanged.AddListener(OnVoiceValueChg);
			m_mainCtrl.m_battleOpenBUtton.onClick.AddListener(OnBattleOpenToggle);
			m_mainCtrl.m_battleCloseButton.onClick.AddListener(OnBattleCloseToggle);
			m_mainCtrl.m_battleMineButton.onClick.AddListener(OnBattleMineToggle);
			m_mainCtrl.m_specialAniOpenButton.onClick.AddListener(OnSpecialAniOpenToggle);
			m_mainCtrl.m_specialAniCloseButton.onClick.AddListener(OnSpecialAniCloseToggle);
			m_mainCtrl.m_specialAniMineButton.onClick.AddListener(OnSpecialAniMineToggle);
			m_mainCtrl.m_qualityToggleHigh.onClick.AddListener(OnQualitySettingHigh);
			m_mainCtrl.m_qualityToggleMiddle.onClick.AddListener(OnQualitySettingMiddle);
			m_mainCtrl.m_qualityToggleLow.onClick.AddListener(OnQualitySettingLow);
			m_mainCtrl.m_fpsClose.onClick.AddListener(OnFpsNormal);
			m_mainCtrl.m_fpsOpen.onClick.AddListener(OnFpsHigh);
			m_mainCtrl.m_fpsBattleOpen.onClick.AddListener(OnFpsBattleHigh);
			m_mainCtrl.m_resolutionNormal.onClick.AddListener(OnResolutionNormal);
			m_mainCtrl.m_resolutionHigh.onClick.AddListener(OnResolutionHigh);
			m_mainCtrl.m_speed1ToggleEx.onClick.AddListener(OnOneSpeed);
			m_mainCtrl.m_speed2ToggleEx.onClick.AddListener(OnTwoSpeed);
			m_mainCtrl.m_speed3ToggleEx.onClick.AddListener(OnThreeSpeed);
			m_mainCtrl.SetButtonClickListener("m_quitButton", OnQuitCb);
			m_mainCtrl.SetButtonClickListener("m_bgButton", OnQuitCb);
			m_mainCtrl.SetButtonClickListener("m_uploadLogButton", LogButtonClick);
			m_mainCtrl.SetButtonClickListener("m_gmOpenButton", OnGMOpenClick);
			m_mainCtrl.SetButtonClickListener("m_completeOpenToggle", OnCompleteOpenCb);
			m_mainCtrl.SetButtonClickListener("m_completeCloseToggle", OnCompleteCloseCb);
			m_mainCtrl.SetButtonClickListener("m_guideOpenToggle", OnGuideOpenCb);
			m_mainCtrl.SetButtonClickListener("m_guideCloseToggle", OnGuideCloseCb);
			m_mainCtrl.SetButtonClickListener("m_roastFisOpenToggle", OnRoastFisOpenCb);
			m_mainCtrl.SetButtonClickListener("m_roastFisCloseToggle", OnRoastCloseCb);
			m_mainCtrl.SetButtonClickListener("m_powerOpenToggle", OnPowerOpenCb);
			m_mainCtrl.SetButtonClickListener("m_powerCloseToggle", OnPowerCloseCb);
			m_mainCtrl.SetButtonClickListener("m_pvpOpenToggle", OnPvpOpenCb);
			m_mainCtrl.SetButtonClickListener("m_pvpCloseToggle", OnPvpCloeCb);
			m_mainCtrl.SetButtonClickListener("m_predictOpenToggle", OnPredictOpenCb);
			m_mainCtrl.SetButtonClickListener("m_predictCloseToggle", OnPredictCloseCb);
			m_mainCtrl.SetButtonClickListener("m_keZhiOpenToggle", OnKeZhiOpenCb);
			m_mainCtrl.SetButtonClickListener("m_keZhiCloseToggle", OnKeZhiCloseCb);
			m_mainCtrl.SetButtonClickListener("m_pushButton", OnPushBtnCb);
			m_mainCtrl.SetButtonClickListener("m_colorWeakOpenToggle", OnColorWeakOpenCb);
			m_mainCtrl.SetButtonClickListener("m_colorWeakCloseToggle", OnColorWeakCloseCb);
			m_mainCtrl.SetButtonClickListener("m_beginOpenToggle", OnPeakArenaPlayOffOpenCb);
			m_mainCtrl.SetButtonClickListener("m_beginCloseToggle", OnPeakArenaPlayOffCloseCb);
			m_mainCtrl.SetButtonClickListener("m_times1Toggle", OnSpeed1Cb);
			m_mainCtrl.SetButtonClickListener("m_times2Toggle", OnSpeed2Cb);
			m_mainCtrl.SetButtonClickListener("m_dailyOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Mission);
			});
			m_mainCtrl.SetButtonClickListener("m_dailyCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Mission);
			});
			m_mainCtrl.SetButtonClickListener("m_mailOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Mail);
			});
			m_mainCtrl.SetButtonClickListener("m_mailCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Mail);
			});
			m_mainCtrl.SetButtonClickListener("m_guildOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Guild);
			});
			m_mainCtrl.SetButtonClickListener("m_guildCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Guild);
			});
			m_mainCtrl.SetButtonClickListener("m_shanHeZhiOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Travel);
			});
			m_mainCtrl.SetButtonClickListener("m_shanHeZhiCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Travel);
			});
			m_mainCtrl.SetButtonClickListener("m_wangDingOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Mix);
			});
			m_mainCtrl.SetButtonClickListener("m_wangDingCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Mix);
			});
			m_mainCtrl.SetButtonClickListener("m_lieXingOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Star);
			});
			m_mainCtrl.SetButtonClickListener("m_lieXingCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Star);
			});
			m_mainCtrl.SetButtonClickListener("m_storeOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Trend);
			});
			m_mainCtrl.SetButtonClickListener("m_storeCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Trend);
			});
			m_mainCtrl.SetButtonClickListener("m_zhaoHuanOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Gacha);
			});
			m_mainCtrl.SetButtonClickListener("m_zhaoHuanCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Gacha);
			});
			m_mainCtrl.SetButtonClickListener("m_bagOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Bag);
			});
			m_mainCtrl.SetButtonClickListener("m_bagCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Bag);
			});
			m_mainCtrl.SetButtonClickListener("m_characterOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Character);
			});
			m_mainCtrl.SetButtonClickListener("m_characterCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Character);
			});
			m_mainCtrl.SetButtonClickListener("m_activityOpenToggle", delegate
			{
				OnOpenRedPointSettingForActivity(RedPointType.RedPointType_Activity);
			});
			m_mainCtrl.SetButtonClickListener("m_activityRewardToggle", delegate
			{
				OnOpenRedPointSettingForActivity(RedPointType.RedPointType_ActivityReward);
			});
			m_mainCtrl.SetButtonClickListener("m_activityCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_ActivityReward);
				OnCloseRedPointSetting(RedPointType.RedPointType_Activity);
			});
			m_mainCtrl.SetButtonClickListener("m_shiZhiXiOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_ShiStory);
			});
			m_mainCtrl.SetButtonClickListener("m_shiZhiXiCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_ShiStory);
			});
			m_mainCtrl.SetButtonClickListener("m_yiWenOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_UnnormalStory);
			});
			m_mainCtrl.SetButtonClickListener("m_yiWenCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_UnnormalStory);
			});
			m_mainCtrl.SetButtonClickListener("m_jiangHuOpenToggle", delegate
			{
				OnOpenRedPointSettingForJiangHu(RedPointType.RedPointType_Society);
			});
			m_mainCtrl.SetButtonClickListener("m_jiangHuRewardToggle", delegate
			{
				OnOpenRedPointSettingForJiangHu(RedPointType.RedPointType_SocietyReward);
			});
			m_mainCtrl.SetButtonClickListener("m_jiangHuCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Society);
				OnCloseRedPointSetting(RedPointType.RedPointType_SocietyReward);
			});
			m_mainCtrl.SetButtonClickListener("m_zhuLuOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_PVP);
			});
			m_mainCtrl.SetButtonClickListener("m_zhuLuCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_PVP);
			});
			m_mainCtrl.SetButtonClickListener("m_boXunOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_FakePVP);
			});
			m_mainCtrl.SetButtonClickListener("m_boXunCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_FakePVP);
			});
			m_mainCtrl.SetButtonClickListener("m_souShenOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Card);
			});
			m_mainCtrl.SetButtonClickListener("m_souShenCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Card);
			});
			m_mainCtrl.SetButtonClickListener("m_ziXunOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Info);
			});
			m_mainCtrl.SetButtonClickListener("m_ziXunCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Info);
			});
			m_mainCtrl.SetButtonClickListener("m_duoChangOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_PVPbutton);
			});
			m_mainCtrl.SetButtonClickListener("m_duoChangCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_PVPbutton);
			});
			m_mainCtrl.SetButtonClickListener("m_qiYuOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Speical);
			});
			m_mainCtrl.SetButtonClickListener("m_qiYuCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Speical);
			});
			m_mainCtrl.SetButtonClickListener("m_banBenOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Versionpage);
			});
			m_mainCtrl.SetButtonClickListener("m_banBenCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Versionpage);
			});
			m_mainCtrl.SetButtonClickListener("m_homeOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Home);
			});
			m_mainCtrl.SetButtonClickListener("m_homeCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Home);
			});
			m_mainCtrl.SetButtonClickListener("m_friendOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Friend);
			});
			m_mainCtrl.SetButtonClickListener("m_friendCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Friend);
			});
			m_mainCtrl.SetButtonClickListener("m_chatOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Talk);
			});
			m_mainCtrl.SetButtonClickListener("m_chatCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Talk);
			});
			m_mainCtrl.SetButtonClickListener("m_zhanBaoOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Report);
			});
			m_mainCtrl.SetButtonClickListener("m_zhanBaoCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Report);
			});
			m_mainCtrl.SetButtonClickListener("m_bookOpenToggle", delegate
			{
				OnOpenRedPointSetting(RedPointType.RedPointType_Book);
			});
			m_mainCtrl.SetButtonClickListener("m_bookCloseToggle", delegate
			{
				OnCloseRedPointSetting(RedPointType.RedPointType_Book);
			});
			m_mainCtrl.SetButtonClickListener("m_allOpenToggle", OnAllRedPointSetting);
			m_mainCtrl.SetButtonClickListener("m_onlyRewardToggle", OnOnlyRewardRedPointSetting);
			m_mainCtrl.SetRedPointSettingTip();
		}
	}

	private void OnPvpOpenCb(UIControllerBase _1)
	{
		SetPvpActive(_1: true);
	}

	private void OnPvpCloeCb(UIControllerBase _1)
	{
		SetPvpActive(_1: false);
	}

	private void SetPvpActive(bool _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			BattlePracticeInviteFlagNetTask battlePracticeInviteFlagNetTask = new BattlePracticeInviteFlagNetTask(_1);
			battlePracticeInviteFlagNetTask.EventOnStop += delegate
			{
				UpdateView();
			};
			battlePracticeInviteFlagNetTask.Start();
		}
	}

	private void OnPredictOpenCb(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			LocalUserConfig.Instance.Data.CombatPredict = 1;
			LocalUserConfig.Instance.Save();
			UpdateView();
		}
	}

	private void OnPredictCloseCb(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			LocalUserConfig.Instance.Data.CombatPredict = 0;
			LocalUserConfig.Instance.Save();
			UpdateView();
		}
	}

	private void OnKeZhiOpenCb(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			LocalUserConfig.Instance.Data.CombatKeZhi = 1;
			LocalUserConfig.Instance.Save();
			UpdateView();
		}
	}

	private void OnKeZhiCloseCb(UIControllerBase _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			LocalUserConfig.Instance.Data.CombatKeZhi = 0;
			LocalUserConfig.Instance.Save();
			UpdateView();
		}
	}

	private void OnPushBtnCb(UIControllerBase _1)
	{
		PlayerPushSettingUITask.StartTask();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_Push, 1);
		}
	}

	private void OnColorWeakOpenCb(UIControllerBase _1)
	{
		LocalConfig.Instance.Data.SetColorWeakness(_1: true);
		LocalConfig.Instance.Save();
		UpdateView();
	}

	private void OnColorWeakCloseCb(UIControllerBase _1)
	{
		LocalConfig.Instance.Data.SetColorWeakness(_1: false);
		LocalConfig.Instance.Save();
		UpdateView();
	}

	private void OnCompleteOpenCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_DelegateMissionCompleted, _1: true);
	}

	private void OnCompleteCloseCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_DelegateMissionCompleted, _1: false);
	}

	private void OnGuideOpenCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_GuildOptionalMission, _1: true);
	}

	private void OnGuideCloseCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_GuildOptionalMission, _1: false);
	}

	private void OnRoastFisOpenCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_FoodEnergy, _1: true);
	}

	private void OnRoastCloseCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_FoodEnergy, _1: false);
	}

	private void OnPowerOpenCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_EnergyFull, _1: true);
	}

	private void OnPowerCloseCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_EnergyFull, _1: false);
	}

	private void OnPeakArenaPlayOffOpenCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_PeakArenaPlayOff, _1: true);
	}

	private void OnPeakArenaPlayOffCloseCb(UIControllerBase _1)
	{
		PushSettingCb(SystemPushType.SystemPushType_PeakArenaPlayOff, _1: false);
	}

	private void OnSpeed1Cb(UIControllerBase _1)
	{
		SetSpeedUp(0);
	}

	private void OnSpeed2Cb(UIControllerBase _1)
	{
		SetSpeedUp(1);
	}

	private void SetSpeedUp(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SettingQualityChangeErrorTip));
		}
		else if (!BattleStaticVar.isOnlineBattle && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_PlayerSettingGlobalSpeedUp))
		{
			SetSpeed(_1);
			StartUpdatePipeLine();
		}
	}

	public static void SetSpeed(int _1)
	{
		LocalUserConfig.Instance.Data.SpeedUp = _1;
		LocalUserConfig.Instance.Save();
		if (LocalUserConfig.Instance.Data.SpeedUp == 0)
		{
			Singleton<TimeScaleManager>.Instance.ResetStaticTimeScale(ETimeScaleId.Global);
		}
		else
		{
			Singleton<TimeScaleManager>.Instance.SetStaticTimeScale(ETimeScaleId.Global, (float)ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_PlayerSettingGlobalSpeedUp) / 1000f);
		}
	}

	private void OnAdvertiseClose(UIControllerBase _1)
	{
		OnAdvertiseSetting(_1: true);
	}

	private void OnAdvertiseOpen(UIControllerBase _1)
	{
		OnAdvertiseSetting(_1: false);
	}

	private void OnAdvertiseSetting(bool _1)
	{
		if (LocalConfig.Instance != null && LocalConfig.Instance.Data != null)
		{
			LocalConfig.Instance.Data.AdvertiseMode = (_1 ? 1 : 0);
			LocalConfig.Instance.Save();
			UpdateView();
		}
	}

	private void PushSettingCb(SystemPushType _1, bool _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext))
		{
			return;
		}
		if (_1)
		{
			StartOperatePushTypeNetTask(_1: true, (int)_1, () =>
			{
				PushSettingEnd(_1, _1: true);
			});
		}
		else
		{
			StartOperatePushTypeNetTask(_1: false, (int)_1, () =>
			{
				PushSettingEnd(_1, _1: false);
			});
		}
	}

	private void PushSettingEnd(SystemPushType _1, bool _1)
	{
		switch (_1)
		{
		case SystemPushType.SystemPushType_DelegateMissionCompleted:
			LocalUserConfig.Instance.Data.DelegateMission = (_1 ? 1 : 0);
			break;
		case SystemPushType.SystemPushType_GuildOptionalMission:
			LocalUserConfig.Instance.Data.GuildExpedition = (_1 ? 1 : 0);
			break;
		case SystemPushType.SystemPushType_FoodEnergy:
			LocalUserConfig.Instance.Data.GrilledFish = (_1 ? 1 : 0);
			break;
		case SystemPushType.SystemPushType_EnergyFull:
			LocalUserConfig.Instance.Data.DailyEnergy = (_1 ? 1 : 0);
			break;
		}
		LocalUserConfig.Instance.Save();
		UpdateView();
	}

	private void OnOpenRedPointSetting(RedPointType _1)
	{
		m_isRedPointSet = true;
		m_playerRedPointInfo.RedPoints.Add((int)_1);
		UpdateView();
	}

	private void OnCloseRedPointSetting(RedPointType _1)
	{
		m_isRedPointSet = true;
		m_playerRedPointInfo.RedPoints.Remove((int)_1);
		UpdateView();
	}

	private void OnOpenRedPointSettingForActivity(RedPointType _1)
	{
		m_isRedPointSet = true;
		switch (_1)
		{
		case RedPointType.RedPointType_ActivityReward:
			m_playerRedPointInfo.RedPoints.Add(2);
			m_playerRedPointInfo.RedPoints.Remove(1);
			break;
		case RedPointType.RedPointType_Activity:
			m_playerRedPointInfo.RedPoints.Add(1);
			m_playerRedPointInfo.RedPoints.Remove(2);
			break;
		}
		UpdateView();
	}

	private void OnOpenRedPointSettingForJiangHu(RedPointType _1)
	{
		m_isRedPointSet = true;
		switch (_1)
		{
		case RedPointType.RedPointType_Society:
			m_playerRedPointInfo.RedPoints.Add(20);
			m_playerRedPointInfo.RedPoints.Remove(27);
			break;
		case RedPointType.RedPointType_SocietyReward:
			m_playerRedPointInfo.RedPoints.Add(27);
			m_playerRedPointInfo.RedPoints.Remove(20);
			break;
		}
		UpdateView();
	}

	private void OnAllRedPointSetting(UIControllerBase _1)
	{
		m_isRedPointSet = true;
		m_playerRedPointInfo.RedPoints = new HashSet<int>(m_allRedPointList);
		UpdateView();
	}

	private void OnOnlyRewardRedPointSetting(UIControllerBase _1)
	{
		m_isRedPointSet = true;
		m_playerRedPointInfo.RedPoints = new HashSet<int>(m_onlyRewardRedPointList);
		UpdateView();
	}

	private void OnBattleOpenToggle()
	{
		PlayerSettingUIController_OnSetBattleAnimationMode(CombatAniMode.Open);
	}

	private void OnBattleCloseToggle()
	{
		PlayerSettingUIController_OnSetBattleAnimationMode(CombatAniMode.Close);
	}

	private void OnBattleMineToggle()
	{
		PlayerSettingUIController_OnSetBattleAnimationMode(CombatAniMode.Mine);
	}

	private void OnSpecialAniOpenToggle()
	{
		PlayerSettingUIController_OnSetSpecialAniAnimationMode(CombatAniMode.Open);
	}

	private void OnSpecialAniCloseToggle()
	{
		PlayerSettingUIController_OnSetSpecialAniAnimationMode(CombatAniMode.Close);
	}

	private void OnSpecialAniMineToggle()
	{
		PlayerSettingUIController_OnSetSpecialAniAnimationMode(CombatAniMode.Mine);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (m_toggleType == PlayerSettingUIController.SettingPanelType.Basic)
			{
				m_mainCtrl.ResetToTop();
				PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: true));
				m_mainCtrl.UpdateView();
			}
			else
			{
				m_mainCtrl.SetPanelChg(m_toggleType);
			}
		}
		else
		{
			m_mainCtrl.UpdateView();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnMusicValueChg(float _1)
	{
		LocalConfig.Instance.Data.MusicVolume = _1;
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.BGMusic);
		LocalConfig.Instance.Save();
		m_mainCtrl.UpdateView();
	}

	private void OnSoundValueChg(float _1)
	{
		LocalConfig.Instance.Data.SoundVolumn = _1;
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.Sound);
		LocalConfig.Instance.Save();
		m_mainCtrl.UpdateView();
	}

	private void OnVoiceValueChg(float _1)
	{
		LocalConfig.Instance.Data.VoiceVolume = _1;
		LocalConfig.Instance.ApplyVolume(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		LocalConfig.Instance.Save();
	}

	private void OnQuitCb(UIControllerBase _1)
	{
		if (m_isRedPointSet)
		{
			new RedPointSetNetTask(m_playerRedPointInfo.RedPoints.ToList()).Start();
		}
		m_mainCtrl.CleanCahce();
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void SetQuality(QualityManager.EQuality _1)
	{
		if (Time.realtimeSinceStartup - m_qualityTime < 0f)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SettingQualityTip1);
			return;
		}
		m_qualityTime = Time.realtimeSinceStartup + 2.4f;
		Singleton<QualityManager>.Instance.CurrentQuality = _1;
		m_mainCtrl.UpdateView();
	}

	private void OnQualitySettingHigh()
	{
		SetQuality(QualityManager.EQuality.EHigh);
	}

	private void OnQualitySettingMiddle()
	{
		SetQuality(QualityManager.EQuality.EMiddle);
	}

	private void OnQualitySettingLow()
	{
		SetQuality(QualityManager.EQuality.ELow);
	}

	private void OnFpsHigh()
	{
		if (DeviceInfoRatingHelper._0024LNb() != DeviceRatingLevel.DeviceRatingLevel_Perfect)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SettingQualityTip2), () =>
			{
				SetFps(QualityManager.EFps.EHigh);
			}, null);
		}
		else
		{
			SetFps(QualityManager.EFps.EHigh);
		}
	}

	private void OnFpsBattleHigh()
	{
		if (DeviceInfoRatingHelper._0024LNb() != DeviceRatingLevel.DeviceRatingLevel_Perfect)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SettingQualityTip2), () =>
			{
				SetFps(QualityManager.EFps.EBattleHigh);
			}, null);
		}
		else
		{
			SetFps(QualityManager.EFps.EBattleHigh);
		}
	}

	private void OnFpsNormal()
	{
		SetFps(QualityManager.EFps.ENormal);
	}

	private void SetFps(QualityManager.EFps _1)
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DefaultIsMaxAndCannotModify));
		Singleton<QualityManager>.Instance.CurrentFps = _1;
		m_mainCtrl.UpdateView();
	}

	private void OnResolutionHigh()
	{
		SetResolutionN(QualityManager.EResolution.EHigh);
	}

	private void OnResolutionNormal()
	{
		SetResolutionN(QualityManager.EResolution.ENormal);
	}

	private void SetResolutionN(QualityManager.EResolution _1)
	{
		Singleton<QualityManager>.Instance.CurrentResolution = _1;
		m_mainCtrl.UpdateView();
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DefaultIsMaxAndCannotModify));
	}

	private void OnOneSpeed()
	{
		PlayerSettingUIController_OnSetBattleSpeed(1);
	}

	private void OnTwoSpeed()
	{
		PlayerSettingUIController_OnSetBattleSpeed(2);
	}

	private void OnThreeSpeed()
	{
		PlayerSettingUIController_OnSetBattleSpeed(3);
	}

	private void LogButtonClick(UIControllerBase _1)
	{
		if (Time.realtimeSinceStartup - LoginUIController.m_fDebugReportTime > LoginUIController.MAX_DEBUG_REPORT_TIME)
		{
			UploadLogSelectUITask.StartUITask(OnUploadLogDaysSelected);
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_PushLogSuccess), null);
		}
	}

	private void OnUploadLogDaysSelected(int _1)
	{
		if (!(GameManager.Instance is ProjectUGameManager projectUGameManager))
		{
			Debug.LogError("PlayerSettingUITask.OnUploadLogDaysSelected ProjectUGameManager is null");
			CommonUtility.ShowErrorCodeStringInfo(-31);
			return;
		}
		float value = float.MaxValue;
		LockUITask.ShowLockUI(LockUIType.NetLock, 0f, value);
		GameManager.Instance.StartCorutine(projectUGameManager.UploadClientLogFileByDays((bool flag) =>
		{
			LockUITask.HideLockUI();
			CommonUtility.ShowErrorCodeStringInfo(flag ? (-30) : (-31));
			if (flag)
			{
				LoginUIController.m_fDebugReportTime = Time.realtimeSinceStartup;
			}
		}, _1));
	}

	public void OnGMOpenClick(UIControllerBase _1)
	{
		if (mfGmTick < Time.realtimeSinceStartup)
		{
			miGmCount = 1;
			mfGmTick = Time.realtimeSinceStartup + 10f;
			return;
		}
		miGmCount++;
		if (miGmCount == 10)
		{
			GMManager.Instance._0024eob();
			mfGmTick = 0f;
			miGmCount = 0;
		}
	}

	public static void StartOperatePushTypeNetTask(bool _1, int _1, Action _1)
	{
		OperatePushTypeNetTask operatePushTypeNetTask = new OperatePushTypeNetTask(_1, _1);
		operatePushTypeNetTask.EventOnStop += (Task task) =>
		{
			if (task is OperatePushTypeNetTask operatePushTypeNetTask2)
			{
				if (operatePushTypeNetTask2.Result != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(operatePushTypeNetTask2.Result);
				}
				else if (_1 != null)
				{
					_1();
				}
			}
		};
		operatePushTypeNetTask.Start();
	}

	private void PlayerSettingUIController_OnSetBattleAnimationMode(CombatAniMode _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SkipAnimation))
		{
			LocalUserConfig.Instance.Data.CombatAniMode = (int)_1;
			LocalUserConfig.Instance.Save();
			Singleton<EventManager>.Instance._0024vNb(EventID.SET_BATTLE_CHANGE);
			m_mainCtrl.UpdateView();
		}
	}

	private void PlayerSettingUIController_OnSetSpecialAniAnimationMode(CombatAniMode _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SkipAnimation))
		{
			LocalUserConfig.Instance.Data.CombatSpecialAniMode = (int)_1;
			LocalUserConfig.Instance.Save();
			Singleton<EventManager>.Instance._0024vNb(EventID.SET_BATTLE_CHANGE);
			m_mainCtrl.UpdateView();
		}
	}

	private void PlayerSettingUIController_OnSetBattleSpeed(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext && UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TwoTimesSpeed))
		{
			LocalUserConfig.Instance.Data.CombatSpeed = _1;
			LocalUserConfig.Instance.Save();
			Singleton<EventManager>.Instance._0024vNb(EventID.SET_BATTLE_CHANGE);
			m_mainCtrl.UpdateView();
		}
	}
}
