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

	public static FlopGameTreasureHandbookUITask StartTask(UIIntent _1, int _1 = 0, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameTreasureHandbookUITask).Name);
		uIIntentReturnable.SetParam("ActivityID", _1);
		uIIntentReturnable.SetParam("Tab", _1);
		FlopGameTreasureHandbookUITask flopGameTreasureHandbookUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as FlopGameTreasureHandbookUITask;
		if (flopGameTreasureHandbookUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FlopGameTreasureHandbookUITask).Name);
		}
		return flopGameTreasureHandbookUITask;
	}

	public FlopGameTreasureHandbookUITask(string _1)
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
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(_1: true));
			m_mainCtrl.RefreshView(m_handbookData, m_initTab);
		}
		else
		{
			m_mainCtrl.RefreshView(m_handbookData, m_mainCtrl.currTab, m_mainCtrl.currItemId, _1: false);
		}
		FlopGameUtils.UpdateHandbookRedPoint();
	}

	private void OnReturnBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEventReadBtnClick(FlopGameTreasureHandbookItemData _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.rewardState == FlopGameRewardState.HasGot)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
		}
		else
		{
			if (_1.rewardState != FlopGameRewardState.CanGet)
			{
				return;
			}
			Debug.Log($"[FlopGameTreasureHandbookUITask]领取单品奖励：{_1.id}");
			new TearlessGateHandbookGetItemRewardReqNetTask(_1.id).Send((TearlessGateHandbookGetItemRewardReqNetTask tearlessGateHandbookGetItemRewardReqNetTask) =>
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

	private void OnEventSeriesBoxClick(FlopGameTreasureHandbookSeriesData _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.rewardState == FlopGameRewardState.HasGot)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_RewardHasGot);
		}
		else if (_1.rewardState == FlopGameRewardState.CanGet)
		{
			Debug.Log($"[FlopGameTreasureHandbookUITask]领取系列奖励：{_1.id}");
			new TearlessGateHandbookGetSeriesRewardReqNetTask(_1.id).Send((TearlessGateHandbookGetSeriesRewardReqNetTask tearlessGateHandbookGetSeriesRewardReqNetTask) =>
			{
				if (tearlessGateHandbookGetSeriesRewardReqNetTask.Result == 0)
				{
					ShowRewardUITask.StartUITask(tearlessGateHandbookGetSeriesRewardReqNetTask.reward);
					UpdateData();
					UpdateView();
				}
			});
		}
		else if (_1.seriesCfg != null)
		{
			OnEventPreviewRewards(_1.seriesCfg.Reward);
		}
	}

	private void OnEventTabProgressBoxClick(FlopGameTreasureHandbookTabData _1, int _1)
	{
		if (_1 == null)
		{
			return;
		}
		FlopGameTreasureHandbookTabData.ProgressSlotData slotData = _1.GetSlotData(_1);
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
			new TearlessGateHandbookGetChapterProgressRewardReqNetTask(_1.id, slotData.key).Send((TearlessGateHandbookGetChapterProgressRewardReqNetTask tearlessGateHandbookGetChapterProgressRewardReqNetTask) =>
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

	private void OnEventPreviewRewards(int _1)
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out var _2);
		PreviewRewardUITask.StartUITask(null, _2);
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
