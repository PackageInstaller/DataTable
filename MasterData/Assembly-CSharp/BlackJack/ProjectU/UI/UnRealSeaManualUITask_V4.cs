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

public class UnRealSeaManualUITask_V4(string _1) : UITask(_1)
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

	public static UnRealSeaManualUITask_V4 StartUITask(UIIntent _1, int _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSeaManualUITask_V4).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		uIIntentReturnable.SetParam("SeaInfoID", _1);
		UnRealSeaManualUITask_V4 unRealSeaManualUITask_V = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as UnRealSeaManualUITask_V4;
		if (unRealSeaManualUITask_V == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(UnRealSeaManualUITask_V4).Name);
		}
		return unRealSeaManualUITask_V;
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Silent_3");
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
		UIIntentCustom uIIntentCustom = CurrentIntent as UIIntentCustom;
		if (uIIntentCustom.TryGetParam("SeaInfoID", out var ))
		{
			uIIntentCustom.RemoveParam("SeaInfoID");
			m_mainCtrl.Show((int));
		}
		else
		{
			m_mainCtrl.Show();
		}
		int dayOfYear = UnnaturalTimeCalculator._0024RMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024mUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
		DelayPlayProcess(m_mainCtrl.CreateUIProcess(_1: true), 0uL);
	}
}
