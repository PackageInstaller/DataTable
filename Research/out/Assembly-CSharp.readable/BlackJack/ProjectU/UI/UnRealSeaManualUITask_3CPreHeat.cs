using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaManualUITask_3CPreHeat(string p1) : UITask(typeof(UnRealSeaManualUITask_3CPreHeat).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanHaiMiChengUI_3CPreHeat",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PreHeatPrefab_ABS/3CPreHeatPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanHaiMiChengUI_3CPreHeat",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaUIController_3CPreHeat"),
			m_ctrlName = "UnRealSeaUIController_3CPreHeat"
		}
	};

	private UnRealSeaUIController_3CPreHeat m_mainCtrl;

	public ConfigDataUnrealSeaSetting m_Cfg;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaManualUITask_3CPreHeat StartUITask(int p1, UIIntent p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(UnRealSeaManualUITask_3CPreHeat).Name);
		uIIntentReturnable.SetParam("ActivityID", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3) is UnRealSeaManualUITask_3CPreHeat result))
		{
			Debug.LogError("start UnRealSeaManualUITask_3CPreHeat error! ");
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
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaUIController_3CPreHeat;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_btnBack", OnClose);
				m_mainCtrl.SetBelongUITask(this);
			}
		}
	}

	public bool IsFirstEnter()
	{
		if (m_Cfg != null && !PlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID))
		{
			PlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID);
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanHaiMiCheng");
	}
}
