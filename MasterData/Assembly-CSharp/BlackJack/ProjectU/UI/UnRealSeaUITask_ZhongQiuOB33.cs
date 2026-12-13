using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaUITask_ZhongQiuOB33(string _1) : UITask(typeof(UnRealSeaUITask_ZhongQiuOB33).Name)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaUITaskZhongQiuOB33UILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/Mid2023AutumnUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSeaUITaskZhongQiuOB33UILayer",
			m_attachPath = "./",
			m_ctrlName = "UnRealSeaUICtrl_ZhongQiuOB33",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaUICtrl_ZhongQiuOB33")
		}
	};

	private const string KeyActivityID = "ActivityID";

	private const string KeySeaInfoID = "SeaInfoID";

	public static UIIntent PrevIntent;

	public ConfigDataUnrealSeaSetting m_SettingCfg;

	public UnRealSeaUICtrl_ZhongQiuOB33 m_uiCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaUITask_ZhongQiuOB33 StartUITask(UIIntent _1, int _1, int _1 = 0, Action _1 = null)
	{
		string name = typeof(UnRealSeaUITask_ZhongQiuOB33).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		uIIntentReturnable.SetParam("SeaInfoID", _1);
		UnRealSeaUITask_ZhongQiuOB33 obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as UnRealSeaUITask_ZhongQiuOB33;
		Log($"StartUITask: {_1}, {_1}");
		if (obj == null)
		{
			LogError("StartUITask failed!");
		}
		return obj;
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanShenPiano");
	}

	private void AnalyseIntent(UIIntent _1)
	{
		int num = 1;
		if (_1 is UIIntentReturnable uIIntentReturnable)
		{
			if (uIIntentReturnable.TryGetParam("ActivityID", out var _2))
			{
				num = (int)_2;
			}
			PrevIntent = uIIntentReturnable.PrevTaskIntent;
		}
		m_SettingCfg = MidAutumnActivityUtils.GetSettingConfig(num);
		if (m_SettingCfg == null)
		{
			LogError("Not find ConfigDataUnrealSeaSetting! activityID " + num);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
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
		m_uiCtrl = m_uiCtrlArray[0] as UnRealSeaUICtrl_ZhongQiuOB33;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetBelongUITask(this);
			m_uiCtrl.SetButtonClickListener("m_btnBack", OnCloseBtnClick);
			m_uiCtrl.SetButtonClickListener("m_btnExplain", OnExplainBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
	}

	private void AddLogicEventListener()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnUnrealSeaBattleSectionSweepAck += OnEventUnrealSeaBattleSweepAck;
		}
	}

	private void RemoveLogicEventListener()
	{
		if (m_playerContext != null)
		{
			m_playerContext.EventOnUnrealSeaBattleSectionSweepAck -= OnEventUnrealSeaBattleSweepAck;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (IsFirstEnter())
			{
				ConfigDataCutInVideo configDataCutInVideo = ((m_SettingCfg != null) ? ConfigDataLoader.Instance.GetConfigDataCutInVideo(m_SettingCfg.Video) : null);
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
			m_uiCtrl.Refresh();
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
	}

	private void OnEventUnrealSeaBattleSweepAck(int _1, int _1, List<BagItem> _1)
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.RefreshSweepTicket();
		}
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
	}

	public void Quit()
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public bool IsFirstEnter()
	{
		if (m_SettingCfg != null)
		{
			int activityID = m_SettingCfg.ActivityID;
			if (!m_playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSea, activityID))
			{
				m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSea, activityID);
				return true;
			}
		}
		return false;
	}

	public void ShowUI()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam("SeaInfoID", out var ))
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
			m_uiCtrl.Show((int));
		}
		else
		{
			m_uiCtrl.Show();
		}
		int dayOfYear = UnnaturalTimeCalculator._0024RMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024mUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[UnRealSeaUITask_ZhongQiuOB33] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[UnRealSeaUITask_ZhongQiuOB33] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[UnRealSeaUITask_ZhongQiuOB33] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[UnRealSeaUITask_ZhongQiuOB33] {_1}");
	}
}
