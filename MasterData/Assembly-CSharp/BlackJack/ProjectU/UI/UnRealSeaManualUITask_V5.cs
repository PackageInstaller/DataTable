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

public class UnRealSeaManualUITask_V5(string _1) : UITask(typeof(UnRealSeaManualUITask_V5).Name)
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

	public static UnRealSeaManualUITask_V5 StartUITask(int _1, int _1, UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSeaManualUITask_V5).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		uIIntentReturnable.SetParam("SeaInfoID", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is UnRealSeaManualUITask_V5 result))
		{
			Debug.LogError("start UnRealSeaManualUITask_V5 error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		InitIntent(_1);
		RegisterEvent();
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		InitIntent(_1);
		RegisterEvent();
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
		if (m_Cfg != null && !projectUPlayerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID))
		{
			projectUPlayerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSea, m_Cfg.ActivityID);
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
		UIProcess uIProcess = m_mainCtrl.CreateUIProcess(_1: true);
		UIIntentCustom uIIntentCustom = CurrentIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam("SeaInfoID", out var ))
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
			m_mainCtrl.Show(m_Cfg.ID, (int));
		}
		else
		{
			m_mainCtrl.Show(m_Cfg.ID);
		}
		int dayOfYear = UnnaturalTimeCalculator._0024RMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024mUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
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
		if (!activityInfo._0024JCe(currServerTime) || activityInfo._0024iCe(currServerTime))
		{
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = null;
		foreach (KeyValuePair<int, ConfigDataUnrealSeaSetting> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaSetting())
		{
			if (item.Value.ActivityID == _1)
			{
				configDataUnrealSeaSetting = item.Value;
				break;
			}
		}
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		int num = playerContext.GamePlayer._0024duD(_1);
		int num2 = 0;
		for (int i = configDataUnrealSeaSetting.RewardStartID; i <= configDataUnrealSeaSetting.RewardEndID; i++)
		{
			ConfigDataUnrealSeaStarRewardInfo configDataUnrealSeaStarRewardInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaStarRewardInfo(i);
			if (configDataUnrealSeaStarRewardInfo != null && num >= configDataUnrealSeaStarRewardInfo.StarCount && !playerContext.GamePlayer._0024cuD(i))
			{
				return true;
			}
			if (configDataUnrealSeaStarRewardInfo != null && configDataUnrealSeaStarRewardInfo.StarCount > num2)
			{
				num2 = configDataUnrealSeaStarRewardInfo.StarCount;
			}
		}
		bool flag = !playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, UnnaturalTimeCalculator._0024RMb(playerContext.GetCurrServerTime()).DayOfYear);
		bool flag2 = num < num2;
		if ((flag & flag2) && !OperateActivityUIUtil.IsPastActivity(_1))
		{
			return true;
		}
		return false;
	}

	private void OnClose(UIControllerBase _1)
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
