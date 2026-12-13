using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiMainUITask(string _1) : UITask(_1)
{
	private const string ParamEntryId = "EntryId";

	private const string ParamLinkageMapClientId = "LinkageMapClientId";

	private const int MasterDialogPlayedRedPointId = 0;

	private int m_entryId;

	private int m_currentMapId;

	private int m_intentLinkageMapClientId;

	private int m_selectedMasterNodeId;

	private bool m_hasMapViewRecord;

	private bool m_isLeavingMainUITask;

	private int m_mapViewRecordMapId;

	private Vector2 m_mapViewRecordAnchoredPosition;

	private TaiWuXiShuaiMainMapLayer m_mapLayer;

	private List<TaiWuXiShuaiMainNodeViewData> m_currentMapNodeViewDatas = new List<TaiWuXiShuaiMainNodeViewData>();

	private readonly List<TaiWuXiShuaiMainNodeViewData> m_emptyNodeViewDatas = new List<TaiWuXiShuaiMainNodeViewData>();

	private readonly Dictionary<int, List<TaiWuXiShuaiMainNodeViewData>> m_nodeViewDatasByMapId = new Dictionary<int, List<TaiWuXiShuaiMainNodeViewData>>();

	private TaiWuXiShuaiMainUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuXiShuaiMainLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuGameUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuXiShuaiMainLayer",
			m_attachPath = "/",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuXiShuaiMainUIController"),
			m_ctrlName = "TaiWuXiShuaiMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TaiWuXiShuaiMainUITask StartUITask(int _1, UIIntent _1, Action<bool> _1 = null, Action _1 = null, int _1 = 0)
	{
		if (!GameStaticVar.gamePlayer._0024REe(_1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TaiWuXiShuaiMainUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		if (_1 > 0)
		{
			uIIntentReturnable.SetParam("LinkageMapClientId", _1);
		}
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as TaiWuXiShuaiMainUITask;
	}

	public static bool HaveRedMark(int _1)
	{
		if (_1 <= 0 || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024REe(_1, out var _))
		{
			return false;
		}
		if (!HasMissionRewardCanReceive(_1) && !HasTreasureRewardCanReceive(_1))
		{
			if (TaiWuXiShuaiViewDataUtility.IsHandbookUnlocked(_1))
			{
				return TaiWuXiShuaiViewDataUtility.HasHandbookRewardCanReceive(_1);
			}
			return false;
		}
		return true;
	}

	public static bool HaveRedMarkByActivityId(int _1)
	{
		if (_1 <= 0 || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024ZEe(_1);
		if (configDataTaiWuXiShuaiEntryInfo != null)
		{
			return HaveRedMark(configDataTaiWuXiShuaiEntryInfo.ID);
		}
		return false;
	}

	public static bool HasMissionRewardCanReceive(int _1)
	{
		return CommonActivityAchievementUITask.HasRedPoint(GetRelatedMissionIds(_1));
	}

	public static bool HasTreasureRewardCanReceive(int _1)
	{
		if (_1 <= 0 || GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return false;
		}
		foreach (int mapId in configDataTaiWuXiShuaiEntryInfo.MapIdList)
		{
			if (!GameStaticVar.gamePlayer._0024sEe(_1, mapId, out var _2))
			{
				continue;
			}
			ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(mapId);
			if (configDataTaiWuXiShuaiMapInfo == null)
			{
				continue;
			}
			foreach (int otherNodeId in configDataTaiWuXiShuaiMapInfo.OtherNodeIds)
			{
				ConfigDataTaiWuXiShuaiNodeInfo configDataTaiWuXiShuaiNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiNodeInfo(otherNodeId);
				if (configDataTaiWuXiShuaiNodeInfo != null && configDataTaiWuXiShuaiNodeInfo.NodeType == TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure && GameStaticVar.gamePlayer._0024zEe(_1, mapId, otherNodeId, out _2))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio(m_currentMapId);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio(m_currentMapId);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio(m_currentMapId);
		return base.OnNewIntent(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!(CurrentIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		int structParam = uIIntentCustom.GetStructParam<int>("EntryId");
		if (m_entryId != structParam)
		{
			m_entryId = structParam;
			m_currentMapId = 0;
			m_selectedMasterNodeId = 0;
			ClearMapViewRecord();
			m_nodeViewDatasByMapId.Clear();
		}
		int intentLinkageMapClientId = m_intentLinkageMapClientId;
		m_intentLinkageMapClientId = 0;
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_selectedMasterNodeId = 0;
			if (!TryUseLinkageMapClientId(intentLinkageMapClientId) && !TryUseMapViewRecord())
			{
				EnsureCurrentMap();
			}
		}
		EnsureCurrentMapNodeViewDatas();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = ((m_uiCtrlArray.Length != 0) ? (m_uiCtrlArray[0] as TaiWuXiShuaiMainUIController) : null);
		if (!(m_mainCtrl == null))
		{
			m_mapLayer = m_mainCtrl.GetComponent<TaiWuXiShuaiMainMapLayer>();
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storyButton", OnStoryButtonClick);
			m_mainCtrl.SetButtonClickListener("m_missionButton", OnMissionButtonClick);
			m_mainCtrl.SetButtonClickListener("m_handbookButton", OnHandbookButtonClick);
			m_mainCtrl.SetButtonClickListener("m_jarButton", OnJarButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cricketLuckButton", OnProgressButtonClick);
			m_mainCtrl.SetButtonClickListener("m_progressDescCloseButton", OnProgressDescCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_toolBuyButton", OnToolBuyButtonClick);
			m_mainCtrl.SetButtonClickListener("m_toolProgressDesc1CloseButton", OnToolProgressDesc1CloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_toolProgressDesc2CloseButton", OnToolProgressDesc2CloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_map1Button", OnMap1ButtonClick);
			m_mainCtrl.SetButtonClickListener("m_map2Button", OnMap2ButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battlePanelBgButton", OnBattlePanelBgClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.ActionOnNodeClick = OnNodeClick;
			m_mainCtrl.ActionOnToolSlotClick = OnToolSlotClick;
			m_mainCtrl.ActionOnMasterCricketClick = OnMasterCricketClick;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null)
		{
			return;
		}
		int num;
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			num = (m_currPipeLineCtx.m_isTaskResume ? 1 : 0);
			if (num == 0)
			{
				goto IL_0062;
			}
		}
		else
		{
			num = 1;
		}
		m_mainCtrl.EnterMap(m_currentMapId);
		HandleUIAudio(m_currentMapId);
		UIProcess showUIProcess = m_mainCtrl.GetShowUIProcess();
		if (showUIProcess != null)
		{
			PlayUIProcess(showUIProcess);
		}
		goto IL_0062;
		IL_0062:
		m_mainCtrl.RefreshView(m_entryId, m_currentMapId, m_currentMapNodeViewDatas, m_selectedMasterNodeId);
		if (num != 0)
		{
			RestoreMapViewOrFocusDefaultNode();
		}
	}

	protected override void OnPause()
	{
		if (!m_isLeavingMainUITask)
		{
			SaveMapViewRecord();
		}
		base.OnPause();
	}

	protected override void OnStop()
	{
		ClearMapViewRecord();
		m_isLeavingMainUITask = false;
		base.OnStop();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_explainButton", null);
			m_mainCtrl.SetButtonClickListener("m_storyButton", null);
			m_mainCtrl.SetButtonClickListener("m_missionButton", null);
			m_mainCtrl.SetButtonClickListener("m_handbookButton", null);
			m_mainCtrl.SetButtonClickListener("m_jarButton", null);
			m_mainCtrl.SetButtonClickListener("m_cricketLuckButton", null);
			m_mainCtrl.SetButtonClickListener("m_progressDescCloseButton", null);
			m_mainCtrl.SetButtonClickListener("m_toolBuyButton", null);
			m_mainCtrl.SetButtonClickListener("m_toolProgressDesc1CloseButton", null);
			m_mainCtrl.SetButtonClickListener("m_toolProgressDesc2CloseButton", null);
			m_mainCtrl.SetButtonClickListener("m_map1Button", null);
			m_mainCtrl.SetButtonClickListener("m_map2Button", null);
			m_mainCtrl.SetButtonClickListener("m_battlePanelBgButton", null);
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
			m_mainCtrl.ActionOnNodeClick = null;
			m_mainCtrl.ActionOnToolSlotClick = null;
			m_mainCtrl.ActionOnMasterCricketClick = null;
		}
		base.ClearAllContextAndRes();
		m_mapLayer = null;
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		MarkLeavingMainUITask();
		UIProcess uIProcess = ((m_mainCtrl == null) ? null : m_mainCtrl.GetCloseUIProcess());
		if (uIProcess == null)
		{
			ReturnPrevUITask();
			Pause();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TaiWuXiShuai);
	}

	private void OnStoryButtonClick(UIControllerBase _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo entryCfg = GetEntryConfig();
		if (entryCfg != null && entryCfg.ActivityId > 0)
		{
			SaveMapViewRecord();
			TaiWuLinkageTransitionUITask.StartTransitionPipeline(CurrentIntent, typeof(TaiWuUnrealSeaUITask), Pause, () =>
			{
				TaiWuUnrealSeaUITask.StartUITask(CurrentIntent, entryCfg.ActivityId, null, GetCurrentLinkageMapClientId());
			});
		}
	}

	private void OnMissionButtonClick(UIControllerBase _1)
	{
		List<int> relatedMissionIds = GetRelatedMissionIds(m_entryId);
		if (relatedMissionIds != null && relatedMissionIds.Count != 0)
		{
			SaveMapViewRecord();
			CommonActivityAchievementUITask.StartUITask(CurrentIntent, relatedMissionIds, () =>
			{
				StartUpdatePipeLine();
			}, () =>
			{
				StartUpdatePipeLine();
			}, StringTableId.StringTableId_ActivityMissionTabStr.GetString());
		}
	}

	private void OnHandbookButtonClick(UIControllerBase _1)
	{
		if (!TaiWuXiShuaiViewDataUtility.IsHandbookUnlocked(m_entryId))
		{
			ShowLockedDesc(GetEntryConfig()?.HandbookButtonUnlockConditionDesc);
			return;
		}
		SaveMapViewRecord();
		TaiWuXiShuaiHandbookUITask.StartUITask(m_entryId, CurrentIntent);
		Pause();
	}

	private void OnJarButtonClick(UIControllerBase _1)
	{
		if (!TaiWuXiShuaiViewDataUtility.IsJarUnlocked(m_entryId))
		{
			ShowLockedDesc(GetEntryConfig()?.CricketJarButtonUnlockConditionDesc);
			return;
		}
		SaveMapViewRecord();
		TaiWuXiShuaiJarUITask.StartUITask(m_entryId, CurrentIntent);
		Pause();
	}

	private void OnProgressButtonClick(UIControllerBase _1)
	{
		SetProgressDescVisible(_1: true);
	}

	private void OnProgressDescCloseButtonClick(UIControllerBase _1)
	{
		SetProgressDescVisible(_1: false);
	}

	private void OnToolBuyButtonClick(UIControllerBase _1)
	{
		OpenToolBuy(0);
	}

	private void OnToolProgressDesc1CloseButtonClick(UIControllerBase _1)
	{
		SetToolProgressDescVisible(0, _1: false);
	}

	private void OnToolProgressDesc2CloseButtonClick(UIControllerBase _1)
	{
		SetToolProgressDescVisible(1, _1: false);
	}

	private void OnMap1ButtonClick(UIControllerBase _1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_YZC");
		SwitchVisibleMapByIndex(0);
	}

	private void OnMap2ButtonClick(UIControllerBase _1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_GM");
		SwitchVisibleMapByIndex(1);
	}

	private void OnBattlePanelBgClick(UIControllerBase _1)
	{
		m_selectedMasterNodeId = 0;
		m_mainCtrl.RefreshMap(m_currentMapId, m_currentMapNodeViewDatas, m_selectedMasterNodeId);
		PlayBattlePanelLayoutChangeProcess(_1: false);
	}

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		if (m_selectedMasterNodeId <= 0)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024yEe(m_entryId, m_currentMapId, m_selectedMasterNodeId, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		SaveMapViewRecord();
		TaiWuXiShuaiBattleUITask.StartUITask(m_entryId, m_currentMapId, m_selectedMasterNodeId, CurrentIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (_1 != null && _1.MapId == m_currentMapId)
		{
			switch (_1.NodeType)
			{
			case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Catch:
				OnCatchNodeClick(_1);
				break;
			case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Master:
				OnMasterNodeClick(_1);
				break;
			case TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Treasure:
				OnTreasureNodeClick(_1);
				break;
			}
		}
	}

	private void OnToolSlotClick(int _1)
	{
		SetToolProgressDescVisible(_1, _1: true);
	}

	private void OnMasterCricketClick(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		if (_1 != null)
		{
			TaiWuXiShuaiDescUITask.StartUITask(_1, _1);
		}
	}

	private void OnCatchNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (!GameStaticVar.gamePlayer._0024SEe(m_entryId, m_currentMapId, _1.NodeId, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		if (TaiWuXiShuaiViewDataUtility.GetCatchNodeRemainCount(m_entryId, _1.NodeId) <= 0)
		{
			TipWindowUITask.ShowTipWindow(16159, TipWindowUITask.TipType.Normal);
			return;
		}
		SaveMapViewRecord();
		TaiWuXiShuaiCaptureUITask.StartUITask(m_entryId, m_currentMapId, _1.NodeId, CurrentIntent);
	}

	private void OnMasterNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (!GameStaticVar.gamePlayer._0024yEe(m_entryId, m_currentMapId, _1.NodeId, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		int dialogId = _1.GetMasterConfig()?.Dialog ?? 0;
		if (dialogId > 0 && !HasMasterDialogPlayed(dialogId))
		{
			UIProcess uIProcess = ProjectUUIProcessFactory.CreateDialogProcess(this, dialogId);
			PlayUIProcess(uIProcess, _1: false, (UIProcess uIProcess2, bool flag) =>
			{
				if (flag)
				{
					SaveMasterDialogPlayed(dialogId);
					ShowMasterNodeBattlePanel(_1);
				}
			});
		}
		else
		{
			ShowMasterNodeBattlePanel(_1);
		}
	}

	private static bool HasMasterDialogPlayed(int _1)
	{
		if (_1 > 0 && GameStaticVar.gamePlayer != null)
		{
			return GameStaticVar.gamePlayer._0024CZd(GameFunctionType.GameFunctionType_TaiWuXiShuai, 0, _1);
		}
		return false;
	}

	private static void SaveMasterDialogPlayed(int _1)
	{
		if (_1 > 0 && GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024cZd(GameFunctionType.GameFunctionType_TaiWuXiShuai, 0, _1);
		}
	}

	private void ShowMasterNodeBattlePanel(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (_1 != null && _1.MapId == m_currentMapId && !(m_mainCtrl == null))
		{
			m_selectedMasterNodeId = _1.NodeId;
			m_mainCtrl.RefreshMap(m_currentMapId, m_currentMapNodeViewDatas, m_selectedMasterNodeId);
			m_mainCtrl.RefreshBattlePanel(_1);
			PlayBattlePanelLayoutChangeProcess(_1: true);
		}
	}

	private void OnTreasureNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (!GameStaticVar.gamePlayer._0024zEe(m_entryId, m_currentMapId, _1.NodeId, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		ConfigDataTaiWuXiShuaiTreasureNodeInfo configDataTaiWuXiShuaiTreasureNodeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTreasureNodeInfo(_1.NodeId);
		if (configDataTaiWuXiShuaiTreasureNodeInfo != null && configDataTaiWuXiShuaiTreasureNodeInfo.DialogId > 0)
		{
			DialogUITask.StartDialogUITask(configDataTaiWuXiShuaiTreasureNodeInfo.DialogId, DialogCallType.Normal, delegate
			{
				SubmitTreasureReceive(_1.NodeId);
			});
		}
		else
		{
			SubmitTreasureReceive(_1.NodeId);
		}
	}

	private void SubmitTreasureReceive(int _1)
	{
		new TaiWuXiShuaiTreasureReceiveNetTask(m_entryId, m_currentMapId, _1).Send((TaiWuXiShuaiTreasureReceiveNetTask taiWuXiShuaiTreasureReceiveNetTask) =>
		{
			if (taiWuXiShuaiTreasureReceiveNetTask == null || taiWuXiShuaiTreasureReceiveNetTask.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(taiWuXiShuaiTreasureReceiveNetTask?.Result ?? (-99), TipWindowUITask.TipType.Normal);
			}
			else
			{
				ShowRewards(taiWuXiShuaiTreasureReceiveNetTask.Rewards);
				StartUpdatePipeLine();
			}
		});
	}

	private void OpenToolBuy(int _1)
	{
		SaveMapViewRecord();
		TaiWuXiShuaiBuyUITask.StartUITask(m_entryId, CurrentIntent, _1, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void SwitchVisibleMapByIndex(int _1)
	{
		if (m_mainCtrl == null)
		{
			return;
		}
		int visibleMapIdByIndex = m_mainCtrl.GetVisibleMapIdByIndex(_1);
		if (visibleMapIdByIndex <= 0 || visibleMapIdByIndex == m_currentMapId)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024sEe(m_entryId, visibleMapIdByIndex, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		m_currentMapId = visibleMapIdByIndex;
		m_selectedMasterNodeId = 0;
		ClearMapViewRecord();
		EnsureCurrentMapNodeViewDatas();
		m_mainCtrl.EnterMap(m_currentMapId);
		m_mainCtrl.RefreshView(m_entryId, m_currentMapId, m_currentMapNodeViewDatas, m_selectedMasterNodeId);
		PlayBattlePanelLayoutChangeProcess(_1: false);
		TaiWuXiShuaiMainMapLayer mainMapLayer = GetMainMapLayer();
		if (mainMapLayer != null)
		{
			mainMapLayer.FocusFirstUnlockedNode();
		}
	}

	private void EnsureCurrentMap()
	{
		ConfigDataTaiWuXiShuaiEntryInfo entryConfig = GetEntryConfig();
		if (entryConfig == null || entryConfig.MapIdList.Count == 0)
		{
			m_currentMapId = 0;
		}
		else
		{
			if (m_currentMapId > 0 && GameStaticVar.gamePlayer._0024sEe(m_entryId, m_currentMapId, out var ))
			{
				return;
			}
			foreach (int mapId in entryConfig.MapIdList)
			{
				if (GameStaticVar.gamePlayer._0024sEe(m_entryId, mapId, out ))
				{
					m_currentMapId = mapId;
					return;
				}
			}
			m_currentMapId = entryConfig.MapIdList.get_Item(0);
		}
	}

	private void EnsureCurrentMapNodeViewDatas()
	{
		if (m_currentMapId <= 0)
		{
			m_currentMapNodeViewDatas = m_emptyNodeViewDatas;
			return;
		}
		if (!m_nodeViewDatasByMapId.TryGetValue(m_currentMapId, out var value))
		{
			value = TaiWuXiShuaiViewDataUtility.BuildMainNodeViewData(m_entryId, m_currentMapId);
			m_nodeViewDatasByMapId.Add(m_currentMapId, value);
		}
		m_currentMapNodeViewDatas = value;
	}

	private bool TryUseMapViewRecord()
	{
		if (!m_hasMapViewRecord || m_mapViewRecordMapId <= 0)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024sEe(m_entryId, m_mapViewRecordMapId, out var _))
		{
			ClearMapViewRecord();
			return false;
		}
		m_currentMapId = m_mapViewRecordMapId;
		return true;
	}

	private bool TryUseLinkageMapClientId(int _1)
	{
		int xiShuaiMapIdByLinkageMapClientId = GetXiShuaiMapIdByLinkageMapClientId(_1);
		if (xiShuaiMapIdByLinkageMapClientId <= 0)
		{
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024sEe(m_entryId, xiShuaiMapIdByLinkageMapClientId, out var _))
		{
			return false;
		}
		m_currentMapId = xiShuaiMapIdByLinkageMapClientId;
		ClearMapViewRecord();
		return true;
	}

	private void RestoreMapViewOrFocusDefaultNode()
	{
		TaiWuXiShuaiMainMapLayer mainMapLayer = GetMainMapLayer();
		if (!(mainMapLayer == null) && (!m_hasMapViewRecord || m_mapViewRecordMapId != m_currentMapId || !mainMapLayer.RestoreMapAnchoredPosition(m_mapViewRecordAnchoredPosition)))
		{
			mainMapLayer.FocusFirstUnlockedNode();
		}
	}

	private void SaveMapViewRecord()
	{
		TaiWuXiShuaiMainMapLayer mainMapLayer = GetMainMapLayer();
		if (!(mainMapLayer == null) && m_currentMapId > 0 && mainMapLayer.TryGetMapAnchoredPosition(out var ))
		{
			m_mapViewRecordMapId = m_currentMapId;
			m_mapViewRecordAnchoredPosition = ;
			m_hasMapViewRecord = true;
			m_isLeavingMainUITask = false;
		}
	}

	private void MarkLeavingMainUITask()
	{
		m_isLeavingMainUITask = true;
		ClearMapViewRecord();
	}

	private void ClearMapViewRecord()
	{
		m_hasMapViewRecord = false;
		m_mapViewRecordMapId = 0;
		m_mapViewRecordAnchoredPosition = Vector2.zero;
	}

	private int GetCurrentLinkageMapClientId()
	{
		return TaiWuXiShuaiViewDataUtility.GetLinkageMapClientId(m_currentMapId);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		m_intentLinkageMapClientId = 0;
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_intentLinkageMapClientId = uIIntentCustom.GetStructParam<int>("LinkageMapClientId");
			uIIntentCustom.RemoveParam("LinkageMapClientId");
		}
	}

	private int GetXiShuaiMapIdByLinkageMapClientId(int _1)
	{
		if (_1 <= 0)
		{
			return 0;
		}
		ConfigDataTaiWuXiShuaiEntryInfo entryConfig = GetEntryConfig();
		if (entryConfig == null)
		{
			return 0;
		}
		foreach (int mapId in entryConfig.MapIdList)
		{
			ConfigDataTaiWuXiShuaiMapInfo configDataTaiWuXiShuaiMapInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiMapInfo(mapId);
			if (configDataTaiWuXiShuaiMapInfo != null && configDataTaiWuXiShuaiMapInfo.LinkageMapClientId == _1)
			{
				return mapId;
			}
		}
		return 0;
	}

	private TaiWuXiShuaiMainMapLayer GetMainMapLayer()
	{
		if (m_mapLayer == null && m_mainCtrl != null)
		{
			m_mapLayer = m_mainCtrl.GetComponent<TaiWuXiShuaiMainMapLayer>();
		}
		return m_mapLayer;
	}

	private ConfigDataTaiWuXiShuaiEntryInfo GetEntryConfig()
	{
		return ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(m_entryId);
	}

	private static List<int> GetRelatedMissionIds(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null || configDataTaiWuXiShuaiEntryInfo.ActivityId <= 0)
		{
			return null;
		}
		return GetRelatedMissionIdsByActivityId(configDataTaiWuXiShuaiEntryInfo.ActivityId);
	}

	private static List<int> GetRelatedMissionIdsByActivityId(int _1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		Dictionary<int, List<int>> allRelatedActivityMissions = ConfigDataLoader.Instance.GetAllRelatedActivityMissions();
		if (allRelatedActivityMissions == null || !allRelatedActivityMissions.TryGetValue(_1, out var value) || value == null || value.Count == 0)
		{
			return null;
		}
		return value;
	}

	private static void ShowLockedDesc(string _1)
	{
		if (!string.IsNullOrEmpty(_1))
		{
			TipWindowUITask.ShowTipWindow(_1);
		}
	}

	private static void ShowRewards(List<BagItem> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
	}

	private void PlayBattlePanelLayoutChangeProcess(bool _1)
	{
		if (!(m_mainCtrl == null))
		{
			UIProcess battlePanelLayoutChangeProcess = m_mainCtrl.GetBattlePanelLayoutChangeProcess(_1);
			if (battlePanelLayoutChangeProcess != null)
			{
				PlayUIProcess(battlePanelLayoutChangeProcess);
			}
		}
	}

	private void SetProgressDescVisible(bool _1)
	{
		if (!(m_mainCtrl == null))
		{
			UIProcess progressDescUIProcess = m_mainCtrl.GetProgressDescUIProcess(_1);
			if (progressDescUIProcess != null)
			{
				PlayUIProcess(progressDescUIProcess);
			}
		}
	}

	private void SetToolProgressDescVisible(int _1, bool _1)
	{
		if (!(m_mainCtrl == null))
		{
			UIProcess toolProgressDescUIProcess = m_mainCtrl.GetToolProgressDescUIProcess(_1, _1);
			if (toolProgressDescUIProcess != null)
			{
				PlayUIProcess(toolProgressDescUIProcess);
			}
		}
	}

	private void HandleUIAudio(int _1)
	{
		switch (_1)
		{
		case 1:
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_YZC");
			break;
		case 2:
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_GM");
			break;
		default:
			AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_YZC");
			break;
		}
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
