using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaManualUITask_OB39 : UITask
{
	private const string s_keyActivityID = "ActivityID";

	private const string s_keySeaInfoID = "SeaInfoID";

	public ConfigDataUnrealSeaSetting m_Cfg;

	private UnRealSeaUIController_OB39 m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanHaiMiChengOB39UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanHaiMiChengNewPrefab_ABS/HHMCUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanHaiMiChengOB39UILayer",
			m_attachPath = "./",
			m_ctrlName = "UnRealSeaUIController_OB39",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaUIController_OB39")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaManualUITask_OB39 StartUITask(UIIntent _1, int _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSeaManualUITask_OB39).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		uIIntentReturnable.SetParam("SeaInfoID", _1);
		UnRealSeaManualUITask_OB39 unRealSeaManualUITask_OB = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as UnRealSeaManualUITask_OB39;
		if (unRealSeaManualUITask_OB == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(UnRealSeaManualUITask_OB39).Name);
		}
		return unRealSeaManualUITask_OB;
	}

	public UnRealSeaManualUITask_OB39(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_LuShaoYi");
	}

	private void AnalyseIntent(UIIntent _1)
	{
		int num = 1;
		if (_1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("ActivityID", out var _2))
		{
			num = (int)_2;
		}
		m_Cfg = MidAutumnActivityUtils.GetSettingConfig(num);
		if (m_Cfg == null)
		{
			Debug.LogError($"[UnRealSeaManualUITask_OB39] Not find UnrealSeaSetting! activityID {num}");
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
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
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaUIController_OB39;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_btnBack", OnClose);
			m_mainCtrl.SetBelongUITask(this);
		}
	}

	private void RemoveUIEventListener()
	{
	}

	private void AddLogicEventListener()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnUnrealSeaBattleSectionSweepAck += OnUnrealSeaBattleSweepAck;
		}
	}

	private void RemoveLogicEventListener()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnUnrealSeaBattleSectionSweepAck -= OnUnrealSeaBattleSweepAck;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (IsFirstEnter())
			{
				ConfigDataCutInVideo configDataCutInVideo = ((m_Cfg != null) ? ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_Cfg.Video) : null);
				if (configDataCutInVideo != null)
				{
					CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, ShowUI);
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
		else
		{
			m_mainCtrl.Refresh();
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		UnRealSeaUtil.SetSectionRead(m_Cfg.ActivityID);
	}

	private void OnUnrealSeaBattleSweepAck(int _1, int _1, List<BagItem> _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.UpdateSweepTicket();
		}
	}

	private void OnClose(UIControllerBase _1)
	{
		Pause();
		ReturnPrevUITask();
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

	public void ShowUI()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			m_mainCtrl.Show(uIIntentCustom.GetStructParam<int>("SeaInfoID"));
		}
		else
		{
			m_mainCtrl.Show();
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		int dayOfYear = UnnaturalTimeCalculator._0024RMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024mUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
	}
}
