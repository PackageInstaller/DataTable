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

public class UnRealSeaManualUITask_V5(string p1) : UITask(typeof(UnRealSeaManualUITask_V5).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaManualUILayer_V5",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/FeiNiaoHunDuUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSeaManualUILayer_V5",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaUIController_V5"),
			m_ctrlName = "UnRealSeaUIController_V5"
		}
	};

	private UnRealSeaUIController_V5 m_mainCtrl;

	public ConfigDataUnrealSeaSetting m_Cfg;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaManualUITask_V5 StartUITask(int p1, int p2, UIIntent p3, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(UnRealSeaManualUITask_V5).Name);
		uIIntentReturnable.SetParam("ActivityID", p1);
		uIIntentReturnable.SetParam("SeaInfoID", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) is UnRealSeaManualUITask_V5 result))
		{
			Debug.LogError("start UnRealSeaManualUITask_V5 error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		InitIntent(p1);
		RegisterEvent();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		UnRegisterEvent();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		InitIntent(p1);
		RegisterEvent();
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
	}

	private string GetResPath()
	{
		return "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XunTianJi_ABS/XunTianJiSimpleUIPrefab.prefab";
	}

	public void RegisterEvent()
	{
	}

	public void UnRegisterEvent()
	{
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaUIController_V5;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_btnBack", OnClose);
				m_mainCtrl.SetBelongUITask(this);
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
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = GameManager.Instance.PlayerContext;
			if (IsFirstEnter() && m_Cfg != null && ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_Cfg.Video) != null)
			{
				ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_Cfg.Video);
				if (configDataCutInVideo != null)
				{
					CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
					{
						ShowUI();
					});
				}
			}
			else
			{
				ShowUI();
			}
		}
		else
		{
			m_mainCtrl.Refresh();
		}
	}

	public void ShowUI()
	{
		UIProcess p = m_mainCtrl.CreateUIProcess(p1: true);
		UIIntentCustom uIIntentCustom = CurrentIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam("SeaInfoID", out var p2))
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
			m_mainCtrl.Show(m_Cfg.ID, (int)p2);
		}
		else
		{
			m_mainCtrl.Show(m_Cfg.ID);
		}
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
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == p1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		int num = playerContext.GamePlayer._0024Wae(p1);
		int num2 = 0;
		for (int i = configDataUnrealSeaSetting.RewardStartID; i <= configDataUnrealSeaSetting.RewardEndID; i++)
		{
			ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(i);
			if (configDataUnrealSeaStarRewardInfo != null && num >= configDataUnrealSeaStarRewardInfo.StarCount && !playerContext.GamePlayer._0024Vae(i))
			{
				return true;
			}
			if (configDataUnrealSeaStarRewardInfo != null && configDataUnrealSeaStarRewardInfo.StarCount > num2)
			{
				num2 = configDataUnrealSeaStarRewardInfo.StarCount;
			}
		}
		bool flag = !playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, UnnaturalTimeCalculator._0024bNb(playerContext.GetCurrServerTime()).DayOfYear);
		bool flag2 = num < num2;
		if ((flag & flag2) && !OperateActivityUIUtil.IsPastActivity(p1))
		{
			return true;
		}
		return false;
	}

	private void OnClose(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BaWangBieJi");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
