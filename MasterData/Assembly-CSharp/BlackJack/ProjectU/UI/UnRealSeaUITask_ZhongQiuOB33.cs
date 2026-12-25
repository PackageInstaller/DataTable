using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaUITask_ZhongQiuOB33(string p1) : UITask(typeof(UnRealSeaUITask_ZhongQiuOB33).Name)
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

	public static UnRealSeaUITask_ZhongQiuOB33 StartUITask(UIIntent p1, int p2, int p3 = 0, Action p4 = null)
	{
		string name = typeof(UnRealSeaUITask_ZhongQiuOB33).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, name);
		uIIntentReturnable.SetParam("ActivityID", p2);
		uIIntentReturnable.SetParam("SeaInfoID", p3);
		UnRealSeaUITask_ZhongQiuOB33 obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as UnRealSeaUITask_ZhongQiuOB33;
		Log($"StartUITask: {p2}, {p3}");
		if (obj == null)
		{
			LogError("StartUITask failed!");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanShenPiano");
	}

	private void AnalyseIntent(UIIntent p1)
	{
		int p2 = 1;
		if (p1 is UIIntentReturnable uIIntentReturnable)
		{
			if (uIIntentReturnable.TryGetParam("ActivityID", out var p3))
			{
				p2 = (int)p3;
			}
			PrevIntent = uIIntentReturnable.PrevTaskIntent;
		}
		m_SettingCfg = MidAutumnActivityUtils.GetSettingConfig(p2);
		if (m_SettingCfg == null)
		{
			LogError("Not find ConfigDataUnrealSeaSetting! activityID " + p2);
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

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
	}

	private void OnEventUnrealSeaBattleSweepAck(int p1, int p2, List<BagItem> p3)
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
		UIProcess p = m_uiCtrl.CreateUIProcess(p1: false);
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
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
			if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSea, activityID))
			{
				m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSea, activityID);
				return true;
			}
		}
		return false;
	}

	public void ShowUI()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam("SeaInfoID", out var p))
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
			m_uiCtrl.Show((int)p);
		}
		else
		{
			m_uiCtrl.Show();
		}
		int dayOfYear = UnnaturalTimeCalculator._0024bNb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
		PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[UnRealSeaUITask_ZhongQiuOB33] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[UnRealSeaUITask_ZhongQiuOB33] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[UnRealSeaUITask_ZhongQiuOB33] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[UnRealSeaUITask_ZhongQiuOB33] {p1}");
	}
}
