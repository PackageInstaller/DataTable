using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookUITask : UITask
{
	private const string s_keyActivityId = "ActivityID";

	private const string s_keyTab = "Tab";

	private int m_activityID;

	private int m_initTab;

	private FlopGameTreasureHandbookData m_handbookData;

	private FlopGameTreasureHandbookUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameTreasureHandbookUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/SecretTreasureBookPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameTreasureHandbookUILayer",
			m_attachPath = "./",
			m_ctrlName = "FlopGameTreasureHandbookUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameTreasureHandbookUIController")
		}
	};

	public int activityID => m_activityID;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameTreasureHandbookUITask StartTask(UIIntent p1, int p2 = 0, int p3 = 0, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameTreasureHandbookUITask).Name);
		uIIntentReturnable.SetParam("ActivityID", p2);
		uIIntentReturnable.SetParam("Tab", p3);
		FlopGameTreasureHandbookUITask flopGameTreasureHandbookUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as FlopGameTreasureHandbookUITask;
		if (flopGameTreasureHandbookUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FlopGameTreasureHandbookUITask).Name);
		}
		return flopGameTreasureHandbookUITask;
	}

	public FlopGameTreasureHandbookUITask(string p1)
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
		}
		else
		{
			m_activityID = 0;
			m_initTab = 0;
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
		m_handbookData = null;
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FlopGameTreasureHandbookUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_returnBtn", OnReturnBtnClick);
			FlopGameTreasureHandbookUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnReadBtnClick = (Action<FlopGameTreasureHandbookItemData>)Delegate.Combine(mainCtrl.EventOnReadBtnClick, new Action<FlopGameTreasureHandbookItemData>(OnEventReadBtnClick));
			FlopGameTreasureHandbookUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnSeriesBoxClick = (Action<FlopGameTreasureHandbookSeriesData>)Delegate.Combine(mainCtrl2.EventOnSeriesBoxClick, new Action<FlopGameTreasureHandbookSeriesData>(OnEventSeriesBoxClick));
			FlopGameTreasureHandbookUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnProgressBoxClick = (Action<FlopGameTreasureHandbookTabData, int>)Delegate.Combine(mainCtrl3.EventOnProgressBoxClick, new Action<FlopGameTreasureHandbookTabData, int>(OnEventTabProgressBoxClick));
		}
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			FlopGameTreasureHandbookUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnReadBtnClick = (Action<FlopGameTreasureHandbookItemData>)Delegate.Remove(mainCtrl.EventOnReadBtnClick, new Action<FlopGameTreasureHandbookItemData>(OnEventReadBtnClick));
			FlopGameTreasureHandbookUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnSeriesBoxClick = (Action<FlopGameTreasureHandbookSeriesData>)Delegate.Remove(mainCtrl2.EventOnSeriesBoxClick, new Action<FlopGameTreasureHandbookSeriesData>(OnEventSeriesBoxClick));
			FlopGameTreasureHandbookUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnProgressBoxClick = (Action<FlopGameTreasureHandbookTabData, int>)Delegate.Remove(mainCtrl3.EventOnProgressBoxClick, new Action<FlopGameTreasureHandbookTabData, int>(OnEventTabProgressBoxClick));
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
			m_mainCtrl.RefreshView(m_handbookData, m_initTab);
		}
		else
		{
			m_mainCtrl.RefreshView(m_handbookData, m_mainCtrl.currTab, m_mainCtrl.currItemId, p4: false);
		}
		FlopGameUtils.UpdateHandbookRedPoint();
	}

	private void OnReturnBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEventReadBtnClick(FlopGameTreasureHandbookItemData p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.rewardState == FlopGameRewardState.HasGot)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
		}
		else
		{
			if (p1.rewardState != FlopGameRewardState.CanGet)
			{
				return;
			}
			Debug.Log($"[FlopGameTreasureHandbookUITask]领取单品奖励：{p1.id}");
			new TearlessGateHandbookGetItemRewardReqNetTask(p1.id).Send((TearlessGateHandbookGetItemRewardReqNetTask tearlessGateHandbookGetItemRewardReqNetTask) =>
			{
				if (tearlessGateHandbookGetItemRewardReqNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(tearlessGateHandbookGetItemRewardReqNetTask.rewards);
					UpdateData();
					UpdateView();
				}
			});
		}
	}

	private void OnEventSeriesBoxClick(FlopGameTreasureHandbookSeriesData p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.rewardState == FlopGameRewardState.HasGot)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
		}
		else if (p1.rewardState == FlopGameRewardState.CanGet)
		{
			Debug.Log($"[FlopGameTreasureHandbookUITask]领取系列奖励：{p1.id}");
			new TearlessGateHandbookGetSeriesRewardReqNetTask(p1.id).Send((TearlessGateHandbookGetSeriesRewardReqNetTask tearlessGateHandbookGetSeriesRewardReqNetTask) =>
			{
				if (tearlessGateHandbookGetSeriesRewardReqNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(tearlessGateHandbookGetSeriesRewardReqNetTask.reward);
					UpdateData();
					UpdateView();
				}
			});
		}
		else if (p1.seriesCfg != null)
		{
			OnEventPreviewRewards(p1.seriesCfg.Reward);
		}
	}

	private void OnEventTabProgressBoxClick(FlopGameTreasureHandbookTabData p1, int p2)
	{
		if (p1 == null)
		{
			return;
		}
		FlopGameTreasureHandbookTabData.ProgressSlotData slotData = p1.GetSlotData(p2);
		if (slotData == null)
		{
			return;
		}
		if (slotData.rewardState == FlopGameRewardState.HasGot)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
		}
		else if (slotData.rewardState == FlopGameRewardState.CanGet)
		{
			Debug.Log($"[FlopGameTreasureHandbookUITask]领取进度条奖励：{slotData.key}");
			new TearlessGateHandbookGetChapterProgressRewardReqNetTask(p1.id, slotData.key).Send((TearlessGateHandbookGetChapterProgressRewardReqNetTask tearlessGateHandbookGetChapterProgressRewardReqNetTask) =>
			{
				if (tearlessGateHandbookGetChapterProgressRewardReqNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(tearlessGateHandbookGetChapterProgressRewardReqNetTask.reward);
					UpdateData();
					UpdateView();
				}
			});
		}
		else
		{
			OnEventPreviewRewards(slotData.value);
		}
	}

	private void OnEventPreviewRewards(int p1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
		PreviewRewardUITask.StartUITask(null, p2);
	}

	private void UpdateData()
	{
		if (m_handbookData == null || m_handbookData.activityId != m_activityID || m_handbookData.version != FlopGameUtils.GetUnlockFlopGameVersion())
		{
			m_handbookData = FlopGameUtils.GetHandbookData(m_activityID, FlopGameUtils.GetUnlockFlopGameVersion());
		}
		else
		{
			FlopGameUtils.UpdateHandbookData(m_handbookData);
		}
	}
}
