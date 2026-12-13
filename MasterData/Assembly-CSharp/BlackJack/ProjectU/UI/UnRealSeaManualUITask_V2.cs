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

public sealed class UnRealSeaManualUITask_V2(string _1) : UITask(typeof(UnRealSeaManualUITask_V2).Name)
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

	public static UnRealSeaManualUITask_V2 StartUITask(int _1, UIIntent _1, Action _1 = null)
	{
		if (GameStaticVar.gamePlayer._0024VYD(_1) == null)
		{
			return null;
		}
		if (UIManager.Instance.FindUITaskWithName(typeof(UnRealSeaManualUITask_V2).Name) is UnRealSeaManualUITask_V2 unRealSeaManualUITask_V && unRealSeaManualUITask_V.m_Cfg.ActivityID != _1)
		{
			unRealSeaManualUITask_V.Stop();
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSeaManualUITask_V2).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is UnRealSeaManualUITask_V2 result))
		{
			Debug.LogError("start UnRealSeaManualUITask_V2 error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		InitIntent(_1);
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		InitIntent(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		InitIntent(_1);
		return base.OnNewIntent(_1, _1);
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

	private void InitIntent(UIIntent _1)
	{
		int num = 1;
		if (_1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("ActivityID", out var _2))
		{
			num = (int)_2;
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
		if (_1 is UIIntentReturnable uIIntentReturnable)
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
		if (m_Cfg != null && !projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID))
		{
			projectUPlayerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID);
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
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
		m_mainCtrl.Show();
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
		DelayPlayProcess(uIProcess, 0uL);
	}

	protected override void PostUpdateView()
	{
	}

	public static bool HasCanStartLevel(int _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			return false;
		}
		if (!activityInfo._0024VIe(currServerTime) || activityInfo._0024uIe(currServerTime))
		{
			return false;
		}
		Dictionary<int, ConfigDataUnrealSeaInfo> allConfigDataUnrealSeaInfo = ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaInfo();
		int _2 = 0;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaInfo> item in allConfigDataUnrealSeaInfo)
		{
			if (!playerContext.GamePlayer._0024PzD(_1, item.Key, out _2))
			{
				continue;
			}
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(item.Value.BattleSectionId);
			if (configDataUnrealSeaBattleSectionInfo != null)
			{
				ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
				if (configDataUnrealSeaLevelInfo != null && !playerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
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

	private void OnClose(UIControllerBase _1)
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
