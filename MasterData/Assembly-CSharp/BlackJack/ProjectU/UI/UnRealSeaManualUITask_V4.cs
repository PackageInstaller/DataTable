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

public class UnRealSeaManualUITask_V4(string p1) : UITask(p1)
{
	private const string s_keyActivityID = "ActivityID";

	private const string s_keySeaInfoID = "SeaInfoID";

	public ConfigDataUnrealSeaSetting m_Cfg;

	private UnRealSeaUIController_V4 m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanHaiMiChengUILayer_V4",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/MidAutumnUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanHaiMiChengUILayer_V4",
			m_attachPath = "./",
			m_ctrlName = "UnRealSeaUIController_V4",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaUIController_V4")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnRealSeaManualUITask_V4 StartUITask(UIIntent p1, int p2, int p3 = 0, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(UnRealSeaManualUITask_V4).Name);
		uIIntentReturnable.SetParam("ActivityID", p2);
		uIIntentReturnable.SetParam("SeaInfoID", p3);
		UnRealSeaManualUITask_V4 unRealSeaManualUITask_V = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as UnRealSeaManualUITask_V4;
		if (unRealSeaManualUITask_V == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(UnRealSeaManualUITask_V4).Name);
		}
		return unRealSeaManualUITask_V;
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Silent_3");
	}

	private void AnalyseIntent(UIIntent p1)
	{
		int num = 1;
		if (p1 is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam("ActivityID", out var p2))
		{
			num = (int)p2;
		}
		m_Cfg = MidAutumnActivityUtils.GetSettingConfig(num);
		if (m_Cfg == null)
		{
			Debug.LogError($"[UnRealSeaManualUITask_V4] Not find UnrealSeaSetting! activityID {num}");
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
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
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
		m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaUIController_V4;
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
	}

	private void OnUnrealSeaBattleSweepAck(int p1, int p2, List<BagItem> p3)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.UpdateSweepTicket();
		}
	}

	private void OnClose(UIControllerBase p1)
	{
		Pause();
		ReturnPrevUITask();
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

	public void ShowUI()
	{
		UIIntentCustom uIIntentCustom = CurrentIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam("SeaInfoID", out var p))
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
			m_mainCtrl.Show((int)p);
		}
		else
		{
			m_mainCtrl.Show();
		}
		int dayOfYear = UnnaturalTimeCalculator._0024bNb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
		DelayPlayProcess(m_mainCtrl.CreateUIProcess(p1: true), 0uL);
	}
}
