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

public sealed class FestivalSpLevelUITask(string _1) : UITask(typeof(FestivalSpLevelUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FestivalSpLevelUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/LingSheWuFengNianUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalSpLevelUI",
			m_attachPath = "/",
			m_ctrlName = "FestivalEnvelopeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalSpLevelUIController")
		}
	};

	private FestivalSpLevelUIController m_mainCtrl;

	private ConfigDataUnrealSeaSetting m_cfg;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public ConfigDataUnrealSeaSetting ConfSeaSetting => m_cfg;

	public static FestivalSpLevelUITask StartUITask(int _1, UIIntent _1, Action _1 = null)
	{
		if (!FestivalSpUtils.CheckFestivalFunOpen(GameFunctionType.GameFunctionType_SpringFestivallevel, _1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FestivalSpLevelUITask).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FestivalSpLevelUITask result))
		{
			Debug.LogError("start FestivalSpLevelUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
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
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FestivalSpLevelUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_sendButton", OnReceiveCb);
			m_mainCtrl.SetBelongUITask(this);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (IsFirstEnter())
			{
				if (m_cfg != null)
				{
					ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_cfg.Video);
					if (configDataCutInVideo != null)
					{
						CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
						{
							AudioPlayUtility.PlaySoundIndependently("UnmuteUI_ENV");
							ShowProcess();
						});
					}
					else
					{
						ShowProcess();
					}
				}
			}
			else
			{
				ShowProcess();
			}
		}
		ShowUI();
	}

	private void ShowProcess()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess());
	}

	public bool IsFirstEnter()
	{
		ILBOperationalActivityBase festivalLevelInfo = FestivalUtility.GetFestivalLevelInfo();
		if (festivalLevelInfo != null && !m_playerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_SpringFestivallevel, festivalLevelInfo._0024pIe()))
		{
			m_playerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_SpringFestivallevel, festivalLevelInfo._0024pIe());
			return true;
		}
		return false;
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase _1)
	{
		Stop();
	}

	private void OnReceiveCb(UIControllerBase _1)
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = 1;
		if (_1 != null && _1.TryGetParam("ActivityID", out var _2))
		{
			num = (int)_2;
		}
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == num)
			{
				m_cfg = item.Value;
				break;
			}
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanHaiMiCheng");
	}

	public void ShowUI()
	{
		m_mainCtrl.ShowView();
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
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
}
