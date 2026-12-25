using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaManualUITask_V2(string p1) : UITask(typeof(UnRealSeaManualUITask_V2).Name)
{
	public static UIIntent s_preUITaskIntent;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanHaiMiChengUI_V2",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanHaiMiChengUI_V2",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaUIController_V2"),
			m_ctrlName = "UnRealSeaUIController_V2"
		}
	};

	private UnRealSeaUIController_V2 m_mainCtrl;

	public ConfigDataUnrealSeaSetting m_Cfg;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaManualUITask_V2 StartUITask(int p1, UIIntent p2, Action p3 = null)
	{
		if (GameStaticVar.gamePlayer._0024XZD(p1) == null)
		{
			return null;
		}
		if (UIManager.Instance.FindUITaskWithName(typeof(UnRealSeaManualUITask_V2).Name) is UnRealSeaManualUITask_V2 unRealSeaManualUITask_V && unRealSeaManualUITask_V.m_Cfg.ActivityID != p1)
		{
			unRealSeaManualUITask_V.Stop();
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(UnRealSeaManualUITask_V2).Name);
		uIIntentReturnable.SetParam("ActivityID", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is UnRealSeaManualUITask_V2 result))
		{
			Debug.LogError("start UnRealSeaManualUITask_V2 error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		InitIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		_ = PlayerContext;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_btnBack", null);
			m_mainCtrl.SetBelongUITask(null);
			m_mainCtrl.EventOnBossChallengeButtonClick -= OnBossChallengeButtonClick;
		}
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		InitIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		InitIntent(p1);
		return base.OnNewIntent(p1, p2);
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
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void InitIntent(UIIntent p1)
	{
		int num = 1;
		if (p1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("ActivityID", out var p2))
		{
			num = (int)p2;
		}
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == num)
			{
				m_Cfg = item.Value;
				break;
			}
		}
		m_layerDescArray[0].m_layerResPath = GetResPath();
		if (p1 is UIIntentReturnable uIIntentReturnable)
		{
			s_preUITaskIntent = uIIntentReturnable.PrevTaskIntent;
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaUIController_V2;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_btnBack", OnClose);
				m_mainCtrl.SetBelongUITask(this);
				m_mainCtrl.EventOnBossChallengeButtonClick += OnBossChallengeButtonClick;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		_ = (bool)m_mainCtrl;
		base.ClearAllContextAndRes();
	}

	public bool IsFirstEnter()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (m_Cfg != null && !projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID))
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID);
			return true;
		}
		return false;
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isTaskResume && !m_currPipeLineCtx.m_isInitPipeLine)
		{
			return;
		}
		_ = GameManager.Instance.PlayerContext;
		if (IsFirstEnter())
		{
			if (m_Cfg == null)
			{
				return;
			}
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_Cfg.Video);
			if (configDataCutInVideo != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
				{
					ShowUI();
				});
			}
			else
			{
				ShowUI();
			}
		}
		else
		{
			ShowUI();
		}
	}

	public void ShowUI()
	{
		UIProcess p = m_mainCtrl.CreateUIProcess(p1: true);
		m_mainCtrl.Show();
		int dayOfYear = UnnaturalTimeCalculator._0024bNb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
		DelayPlayProcess(p, 0uL);
	}

	protected override void PostUpdateView()
	{
	}

	public static bool HasCanStartLevel(int p1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024Kke(currServerTime) || activityInfo._0024jke(currServerTime))
		{
			return false;
		}
		Dictionary<int, ConfigDataUnrealSeaInfo> allConfigDataUnrealSeaInfo = ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaInfo();
		int p2 = 0;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaInfo> item in allConfigDataUnrealSeaInfo)
		{
			if (!playerContext.GamePlayer._0024Rae(p1, item.Key, out p2))
			{
				continue;
			}
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(item.Value.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
				if (configDataUnrealSeaLevelInfo != null && !playerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnBossChallengeButtonClick()
	{
		if (XianJianChallengeUtils.StartXianJianChallenge(m_currIntent, m_Cfg.BossChallengeID) != null)
		{
			Pause();
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		Pause();
		if (ReturnPrevUITask() == null)
		{
			if (m_Cfg.Quit == 1)
			{
				CommonUITask.Instance.EnterCamp();
			}
			else
			{
				CommonUITask.Instance.EnterWorldMap();
			}
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TianLuNaCai");
	}

	private string GetResPath()
	{
		if (m_Cfg != null && !m_Cfg.PrefabResPath.IsNullOrWhitespace())
		{
			return m_Cfg.PrefabResPath;
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PreHeatPrefab_ABS/DoujiangPreHeatPrefab.prefab";
	}
}
