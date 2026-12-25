using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionUITask : UITask
{
	private const string s_keyActivityId = "ActivityID";

	private const string s_keyTab = "Tab";

	private const string s_keySeries = "Series";

	private int m_activityID;

	private int m_initTab;

	private int m_initSeries;

	private FlopGameCollectionData m_collectionData;

	private FlopGameCollectionUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameCollectionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsTreasureHousePrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameCollectionUILayer",
			m_attachPath = "./",
			m_ctrlName = "FlopGameCollectionUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameCollectionUIController")
		}
	};

	public int activityID => m_activityID;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameCollectionUITask StartTask(UIIntent p1, int p2 = 0, int p3 = 0, int p4 = 0, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameCollectionUITask).Name);
		uIIntentReturnable.SetParam("ActivityID", p2);
		uIIntentReturnable.SetParam("Tab", p3);
		uIIntentReturnable.SetParam("Series", p4);
		FlopGameCollectionUITask flopGameCollectionUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p5) as FlopGameCollectionUITask;
		if (flopGameCollectionUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FlopGameCollectionUITask).Name);
		}
		return flopGameCollectionUITask;
	}

	public FlopGameCollectionUITask(string p1)
		: base(p1)
	{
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
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityID = uIIntentCustom.GetStructParam<int>("ActivityID");
			m_initTab = uIIntentCustom.GetStructParam<int>("Tab");
			m_initSeries = uIIntentCustom.GetStructParam<int>("Series");
		}
		else
		{
			m_activityID = 0;
			m_initTab = 0;
			m_initSeries = 0;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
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
		m_collectionData = null;
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.GamePlayer._0024zpd(OnEventMissionCompleteWait);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		m_playerContext.GamePlayer._0024Zpd(OnEventMissionCompleteWait);
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FlopGameCollectionUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_returnBtn", OnReturnBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
			FlopGameCollectionUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnGetSeriesReward = (Action<int>)Delegate.Combine(mainCtrl.EventOnGetSeriesReward, new Action<int>(OnEventGetCollectionSeriesReward));
			FlopGameCollectionUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnGetItemReward = (Action<int>)Delegate.Combine(mainCtrl2.EventOnGetItemReward, new Action<int>(OnEventGetCollectionItemReward));
			FlopGameCollectionUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnPreviewReward = (Action<int>)Delegate.Combine(mainCtrl3.EventOnPreviewReward, new Action<int>(OnEventPreviewRewards));
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnGetSeriesReward = null;
			m_mainCtrl.EventOnGetItemReward = null;
			m_mainCtrl.EventOnPreviewReward = null;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
			m_mainCtrl.RefreshView(m_collectionData, m_initTab, p3: true);
			m_mainCtrl.StartAtSeries(m_initSeries);
		}
		else
		{
			m_mainCtrl.RefreshView(m_collectionData, m_mainCtrl.currTab, p3: false);
		}
		FlopGameUtils.UpdateCollectionRedPoint();
	}

	private void OnReturnBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
	}

	private void OnEventGetCollectionSeriesReward(int p1)
	{
		SendMissionCompleteConfirmReq(p1, () =>
		{
			UpdateData();
			UpdateView();
		});
	}

	private void OnEventGetCollectionItemReward(int p1)
	{
		SendMissionCompleteConfirmReq(p1, () =>
		{
			UpdateData();
			UpdateView();
		});
	}

	private void SendMissionCompleteConfirmReq(int p1, Action p2)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, p1, p3: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		ILBGamePlayerProcessingMissionBase p3 = m_playerContext.GamePlayer._0024oyD(p1);
		if (GameStaticVar.gamePlayer._0024pYD(p3))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_BattlePassBagFullTip));
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task p4) =>
		{
			OnMissionCompletedConfirmAck(p4, p2);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnMissionCompletedConfirmAck(Task p1, Action p2)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("[FlopGameCollectionUITask]MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("[FlopGameCollectionUITask]MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			p2?.Invoke();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	private void OnEventPreviewRewards(int p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		PreviewRewardUITask.StartUITask(null, p2);
	}

	private void OnEventMissionCompleteWait(ILBGamePlayerProcessingMissionBase p1)
	{
		Debug.Log($"[FlopGameCollectionUITask]OnEventMissionCompleteWait");
		if ((bool)m_mainCtrl)
		{
			UpdateData();
			UpdateView();
		}
	}

	private void UpdateData()
	{
		if (m_collectionData == null || m_collectionData.activityId != m_activityID || m_collectionData.version != FlopGameUtils.GetUnlockFlopGameVersion())
		{
			m_collectionData = FlopGameUtils.GetCollectionData(m_activityID, FlopGameUtils.GetUnlockFlopGameVersion());
		}
		else
		{
			FlopGameUtils.UpdateCollectionData(m_collectionData);
		}
	}
}
