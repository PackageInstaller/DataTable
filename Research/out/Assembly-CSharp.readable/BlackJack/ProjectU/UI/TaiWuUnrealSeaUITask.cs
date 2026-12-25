using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TaiWuUnrealSeaUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TaiWuUnrealSeaMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB72TaiWuPrefab_ABS/OB72TaiWuMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TaiWuUnrealSeaMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TaiWuUnrealSeaUIController"),
			m_ctrlName = "TaiWuUnrealSeaUIController"
		}
	};

	private TaiWuUnrealSeaUIController m_mainCtrl;

	private ConfigDataUnrealSeaSetting m_settingConfig;

	private ConfigDataTaiWuUnrealSeaClientInfo m_clientConfig;

	private TaiWuUnrealSeaViewData m_viewData;

	private int m_settingId;

	private int m_intentActivityId;

	private int m_intentBattleSeaInfoId;

	private int m_intentBattleLevelId;

	private int m_mapId;

	private bool m_isFromBattle;

	private bool m_isBattleSectionCompleteBefore;

	private const string SettingIntentKey = "id";

	private const string ActivityIntentKey = "activityId";

	private const string BattleLevelIntentKey = "levelId";

	private const string BattleSectionCompleteBeforeIntentKey = "isSectionCompleteBefore";

	private const string MapIdIntentKey = "mapId";

	private const int FirstDialogPlayedRedPointOffset = 2;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool HaveRedMark(int p1)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		if (!UnRealSeaUtil.HaveAchieveStarRedPoint(unrealSeaSettingIdByActivityId))
		{
			return TaiWuXiShuaiMainUITask.HaveRedMarkByActivityId(configDataUnrealSeaSetting.ActivityID);
		}
		return true;
	}

	public static UITaskBase StartUITask(UIIntent p1, int p2 = 0, Action p3 = null, int p4 = 0, Action p5 = null, Action<bool> p6 = null)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
		int num = ((p2 > 0) ? p2 : (configDataUnrealSeaSetting?.ActivityID ?? 0));
		if (num > 0 && !UnRealSeaUtil.IsUnrealSeaSettingOpen(num, p2: true))
		{
			return null;
		}
		UIIntentReturnable p7 = CreateStartIntent(p1, unrealSeaSettingIdByActivityId, num, 0, p4);
		return UIManager.Instance.StartUITask(p7, p2: true, p3: false, p5, (bool flag) =>
		{
			if (flag && p3 != null)
			{
				p3();
			}
			p6?.Invoke(flag);
		}) as TaiWuUnrealSeaUITask;
	}

	public static UITaskBase StartUITaskBySettingId(UIIntent p1, int p2, Action p3 = null, int p4 = 0)
	{
		int p5 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p2)?.ActivityID ?? 0;
		UIIntentReturnable p6 = CreateStartIntent(p1, p2, p5, 0, p4);
		return UIManager.Instance.StartUITask(p6, p2: true, p3: false, null, (bool flag) =>
		{
			if (flag && p3 != null)
			{
				p3();
			}
		}) as TaiWuUnrealSeaUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent p1, int p2, int p3, bool p4 = false)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaSetting == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("TaiWuUnrealSeaUITask StartUITaskFromBattle settingId invalid:" + unrealSeaSettingIdByActivityId);
			return null;
		}
		UIIntentReturnable p5 = CreateStartIntent(p1, unrealSeaSettingIdByActivityId, configDataUnrealSeaSetting.ActivityID, p3, 0, p4);
		return UIManager.Instance.StartUITask(p5, p2: true) as TaiWuUnrealSeaUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio(GetCurrentMapId());
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio(GetCurrentMapId());
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio(GetCurrentMapId());
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		LockInput(p1: false);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_toggleMap1", null);
			m_mainCtrl.SetButtonClickListener("m_toggleMap2", null);
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
			m_mainCtrl.SetButtonClickListener("m_shopButton", null);
			TaiWuUnrealSeaUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnBattleNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Remove(mainCtrl.EventOnBattleNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnBattleNodeClick));
			TaiWuUnrealSeaUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnDialogNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Remove(mainCtrl2.EventOnDialogNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnDialogNodeClick));
			TaiWuUnrealSeaUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnBattleButtonClick = (Action<TaiWuUnrealSeaNodeViewData, int>)Delegate.Remove(mainCtrl3.EventOnBattleButtonClick, new Action<TaiWuUnrealSeaNodeViewData, int>(OnBattleButtonClick));
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as TaiWuUnrealSeaUIController;
		}
		if (m_mainCtrl == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] UITask InitAllUIControllers missing main controller, uiCtrlCount:" + m_uiCtrlArray.Length);
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetBelongUITask(this);
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_toggleMap1", OnMap1ButtonClick);
			m_mainCtrl.SetButtonClickListener("m_toggleMap2", OnMap2ButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopButtonClick);
			TaiWuUnrealSeaUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnBattleNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Combine(mainCtrl.EventOnBattleNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnBattleNodeClick));
			TaiWuUnrealSeaUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.EventOnDialogNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Combine(mainCtrl2.EventOnDialogNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnDialogNodeClick));
			TaiWuUnrealSeaUIController mainCtrl3 = m_mainCtrl;
			mainCtrl3.EventOnBattleButtonClick = (Action<TaiWuUnrealSeaNodeViewData, int>)Delegate.Combine(mainCtrl3.EventOnBattleButtonClick, new Action<TaiWuUnrealSeaNodeViewData, int>(OnBattleButtonClick));
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		BuildViewDataCache();
	}

	protected override void UpdateView()
	{
		bool num = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		int p = ((m_viewData != null) ? m_viewData.CurrentMapId : 0);
		m_mainCtrl.UpdateInfo(m_viewData);
		if (num)
		{
			HandleUIAudio(p);
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
			PlayEnterPerformanceAndAutoFocus();
		}
	}

	private static UIIntentReturnable CreateStartIntent(UIIntent p1, int p2, int p3, int p4, int p5, bool p6 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(TaiWuUnrealSeaUITask).Name);
		uIIntentReturnable.SetParam("id", p2);
		uIIntentReturnable.SetParam("activityId", p3);
		uIIntentReturnable.SetParam("levelId", p4);
		uIIntentReturnable.SetParam("mapId", p5);
		uIIntentReturnable.SetParam("isSectionCompleteBefore", p6);
		return uIIntentReturnable;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		AnalyseIntent(p1);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		m_settingId = 0;
		m_intentActivityId = 0;
		m_intentBattleSeaInfoId = 0;
		m_intentBattleLevelId = 0;
		m_mapId = 0;
		m_isFromBattle = false;
		m_isBattleSectionCompleteBefore = false;
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("id");
			if (structParam > 0)
			{
				m_settingId = structParam;
			}
			m_intentActivityId = uIIntentCustom.GetStructParam<int>("activityId");
			m_intentBattleLevelId = uIIntentCustom.GetStructParam<int>("levelId");
			m_mapId = uIIntentCustom.GetStructParam<int>("mapId");
			m_isBattleSectionCompleteBefore = uIIntentCustom.GetStructParam<bool>("isSectionCompleteBefore");
			uIIntentCustom.RemoveParam("levelId");
			uIIntentCustom.RemoveParam("mapId");
			uIIntentCustom.RemoveParam("isSectionCompleteBefore");
		}
		if (m_intentActivityId > 0)
		{
			int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(m_intentActivityId);
			if (unrealSeaSettingIdByActivityId > 0)
			{
				m_settingId = unrealSeaSettingIdByActivityId;
			}
		}
		m_settingConfig = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (m_settingConfig != null && m_intentActivityId <= 0)
		{
			m_intentActivityId = m_settingConfig.ActivityID;
		}
		if (m_settingConfig != null && m_intentBattleLevelId > 0)
		{
			m_intentBattleSeaInfoId = UnRealSeaUtil.FindUnRealSeaInfoByBattleLvID(m_settingConfig, m_intentBattleLevelId);
		}
		m_isFromBattle = m_intentBattleLevelId > 0 && m_intentBattleSeaInfoId > 0;
	}

	private void HandleUIAudio(int p1)
	{
		switch (p1)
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

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (TaiWuUIExitUtility.WillReturnToTaiWuXiShuai(CurrentIntent))
		{
			ReturnPrevUITask((bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			});
			return;
		}
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				TaiWuUIExitUtility.StopAllTaiWuSubUIGroups();
				TaiWuUIExitUtility.CleanTaiWuCricketSpinePool();
			}
		});
	}

	private void LockInput(bool p1)
	{
		UIManager.Instance.GlobalUIInputEnable("TaiWuUnrealSeaUITask.Perform", !p1);
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		if (m_settingConfig == null)
		{
			return;
		}
		ConfigDataTaiWuXiShuaiEntryInfo entryConfig = GameStaticVar.gamePlayer._0024ige(m_settingConfig.ActivityID);
		if (entryConfig == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] missing TaiWuXiShuaiEntryInfo, activityId:" + m_settingConfig.ActivityID);
			return;
		}
		int linkageMapClientId = RecordCurrentMapIdToIntent();
		TaiWuLinkageTransitionUITask.StartTransitionPipeline(CurrentIntent, typeof(TaiWuXiShuaiMainUITask), Pause, () =>
		{
			TaiWuXiShuaiMainUITask.StartUITask(entryConfig.ID, CurrentIntent, null, null, linkageMapClientId);
		});
	}

	private void OnShopButtonClick(UIControllerBase p1)
	{
		if (m_settingConfig == null || !UnRealSeaUtil.IsActivityOpen(m_settingConfig.ActivityID, p2: true))
		{
			return;
		}
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(m_settingConfig.ActivityID);
		if (!storeId.HasValue)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] ActivityStoreExchangeUITask storeId is null, activityId:" + m_settingConfig.ActivityID);
			return;
		}
		RecordCurrentMapIdToIntent();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
		});
	}

	private void OnBattleNodeClick(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 != null && p1.IsBattle && !(m_mainCtrl == null))
		{
			m_mainCtrl.SelectBattleNode(p1);
			m_mainCtrl.FocusNode(p1);
			m_mainCtrl.ShowChapterInfo(p1);
		}
	}

	private void OnDialogNodeClick(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 != null && p1.IsDialog && !(m_mainCtrl == null))
		{
			m_mainCtrl.SelectDialogNode(p1);
			m_mainCtrl.CloseChapterInfo();
			StartDialogByNode(p1);
		}
	}

	private void OnBattleButtonClick(TaiWuUnrealSeaNodeViewData p1, int p2)
	{
		if (p1 == null || !p1.IsBattle || m_settingConfig == null || p2 <= 0 || !UnRealSeaUtil.IsActivityOpen(m_settingConfig.ActivityID, p2: true))
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024Rae(m_settingConfig.ActivityID, p1.UnrealSeaInfoId, out var p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(m_settingConfig.ActivityID, configDataUnrealSeaLevelInfo);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void StartDialogByNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (p1 == null || !p1.IsDialog || m_settingConfig == null)
		{
			return;
		}
		ConfigDataUnrealSeaDialogSectionInfo dialogConfig = p1.DialogSectionInfo;
		if (dialogConfig != null && dialogConfig.DialogId > 0)
		{
			DialogUITask.StartDialogUITask(dialogConfig.DialogId, DialogCallType.Normal, (int num) =>
			{
				OnDialogEnd(dialogConfig.ID);
			});
		}
	}

	private int RecordCurrentMapIdToIntent()
	{
		int currentMapId = GetCurrentMapId();
		if (currentMapId <= 0)
		{
			return 0;
		}
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("mapId", currentMapId);
		}
		return currentMapId;
	}

	private int GetCurrentMapId()
	{
		if (m_viewData == null || m_viewData.CurrentMapId <= 0)
		{
			return m_mapId;
		}
		return m_viewData.CurrentMapId;
	}

	private void OnDialogEnd(int p1)
	{
		if (m_settingConfig != null)
		{
			UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_settingConfig.ActivityID, p1);
			unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnDialogRewardAck;
			unRealSeaDialogueFinishNetTask.Start();
		}
	}

	private void OnDialogRewardAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (p3 != null && p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p2);
		if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
			if (configDataCutInVideo != null && CommonUITask.Instance != null && CommonUITask.Instance.m_videoCtrl != null)
			{
				CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
			}
		}
		StartUpdateView();
	}

	private void BuildViewDataCache()
	{
		if (m_settingConfig == null)
		{
			m_settingConfig = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		}
		if (m_settingConfig == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] missing UnrealSeaSetting, settingId:" + m_settingId);
		}
		m_clientConfig = ConfigDataLoader.Instance.GetConfigDataTaiWuUnrealSeaClientInfo(m_settingId);
		m_viewData = new TaiWuUnrealSeaViewData(m_settingId, m_settingConfig, m_clientConfig);
		if (m_clientConfig != null)
		{
			for (int i = 0; i < m_clientConfig.NodeIds.Count; i++)
			{
				ConfigDataTaiWuUnrealSeaNodeClientInfo configDataTaiWuUnrealSeaNodeClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuUnrealSeaNodeClientInfo(m_clientConfig.NodeIds.get_Item(i));
				if (configDataTaiWuUnrealSeaNodeClientInfo != null)
				{
					m_viewData.Nodes.Add(new TaiWuUnrealSeaNodeViewData(m_viewData, configDataTaiWuUnrealSeaNodeClientInfo));
				}
				else
				{
					TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] missing TaiWuUnrealSeaNodeClientInfo, nodeId:" + m_clientConfig.NodeIds.get_Item(i) + ", settingId:" + m_settingId);
				}
			}
		}
		else
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] missing TaiWuUnrealSeaClientInfo, settingId:" + m_settingId);
		}
		BuildEnterMapData();
	}

	private void BuildEnterMapData()
	{
		bool isFromBattle = m_isFromBattle;
		if (m_viewData != null)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = FindNodeBySeaInfoId(m_intentBattleSeaInfoId);
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData2 = FindEnterFocusNode(isFromBattle, taiWuUnrealSeaNodeViewData, m_mapId);
			m_viewData.FocusNode = taiWuUnrealSeaNodeViewData2;
			m_viewData.BattleReturnFromNode = taiWuUnrealSeaNodeViewData;
			m_viewData.IsBattleReturn = isFromBattle;
			bool flag = isFromBattle && taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.IsComplete;
			bool flag2 = taiWuUnrealSeaNodeViewData2 != null && taiWuUnrealSeaNodeViewData2.IsBattle && taiWuUnrealSeaNodeViewData2.IsOpen && !taiWuUnrealSeaNodeViewData2.IsComplete && taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData2.UnrealSeaInfoId != taiWuUnrealSeaNodeViewData.UnrealSeaInfoId;
			bool flag3 = taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData2 != null && taiWuUnrealSeaNodeViewData.MapId == taiWuUnrealSeaNodeViewData2.MapId;
			m_viewData.NeedRoleMove = (flag && !m_isBattleSectionCompleteBefore) & flag2 & flag3;
			m_viewData.CurrentMapId = taiWuUnrealSeaNodeViewData2?.MapId ?? m_mapId;
			m_isFromBattle = false;
		}
	}

	private TaiWuUnrealSeaNodeViewData FindEnterFocusNode(bool p1, TaiWuUnrealSeaNodeViewData p2, int p3)
	{
		if (p3 > 0)
		{
			return FindNodeInMap(p3, p2: false);
		}
		if (!p1 || p2 == null)
		{
			return FindNodeInMaps(p1: true) ?? FindNodeInMaps(p1: false);
		}
		if (!p2.IsComplete)
		{
			return p2;
		}
		return FindNodeInMap(p2.MapId, p2: true) ?? FindNodeInMaps(p1: true) ?? FindNodeInMap(p2.MapId, p2: false) ?? FindNodeInMaps(p1: false);
	}

	private void OnMap1ButtonClick(UIControllerBase p1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_YZC");
		OnMapButtonClick(0);
	}

	private void OnMap2ButtonClick(UIControllerBase p1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TWHJ_DT_GM");
		OnMapButtonClick(1);
	}

	private void OnMapButtonClick(int p1)
	{
		if (!(m_mainCtrl == null))
		{
			int mapIdByIndex = GetMapIdByIndex(p1);
			if (mapIdByIndex > 0)
			{
				SwitchMapByPlayer(mapIdByIndex);
			}
		}
	}

	private void SwitchMapByPlayer(int p1)
	{
		if (m_viewData == null || p1 <= 0)
		{
			return;
		}
		int currentMapId = m_viewData.CurrentMapId;
		if (p1 != currentMapId)
		{
			m_viewData.CurrentMapId = p1;
			if (!m_mainCtrl.SwitchMap(p1))
			{
				m_viewData.CurrentMapId = currentMapId;
				m_mainCtrl.UpdateMapToggleState();
				TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] SwitchMapByPlayer switch map failed, mapId:" + p1);
			}
			else
			{
				m_mainCtrl.CloseChapterInfo();
				AutoFocusProgressBattleNodeInMap(p1);
			}
		}
	}

	private int GetMapIdByIndex(int p1)
	{
		if (m_viewData == null || m_viewData.ClientConfig == null || p1 < 0 || p1 >= m_viewData.ClientConfig.MapIds.Count)
		{
			return 0;
		}
		return m_viewData.ClientConfig.MapIds.get_Item(p1);
	}

	private void AutoFocusProgressBattleNodeInMap(int p1)
	{
		TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = FindNodeInMap(p1, p2: false);
		if (taiWuUnrealSeaNodeViewData != null)
		{
			m_mainCtrl.PlaceRolesToNode(taiWuUnrealSeaNodeViewData);
			m_mainCtrl.SelectBattleNode(taiWuUnrealSeaNodeViewData);
			m_mainCtrl.FocusNode(taiWuUnrealSeaNodeViewData);
			m_mainCtrl.ShowChapterInfo(taiWuUnrealSeaNodeViewData);
		}
	}

	private TaiWuUnrealSeaNodeViewData FindNodeInMap(int p1, bool p2)
	{
		if (m_viewData == null || p1 <= 0)
		{
			return null;
		}
		TaiWuUnrealSeaNodeViewData result = null;
		for (int i = 0; i < m_viewData.Nodes.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = m_viewData.Nodes.get_Item(i);
			if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.IsBattle && taiWuUnrealSeaNodeViewData.MapId == p1 && taiWuUnrealSeaNodeViewData.IsVisible)
			{
				result = taiWuUnrealSeaNodeViewData;
				if (taiWuUnrealSeaNodeViewData.IsOpen && !taiWuUnrealSeaNodeViewData.IsComplete)
				{
					return taiWuUnrealSeaNodeViewData;
				}
			}
		}
		if (!p2)
		{
			return result;
		}
		return null;
	}

	private TaiWuUnrealSeaNodeViewData FindNodeInMaps(bool p1)
	{
		if (m_viewData == null || m_viewData.ClientConfig == null)
		{
			return null;
		}
		for (int i = 0; i < m_viewData.ClientConfig.MapIds.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = FindNodeInMap(m_viewData.ClientConfig.MapIds.get_Item(i), p1);
			if (taiWuUnrealSeaNodeViewData != null)
			{
				return taiWuUnrealSeaNodeViewData;
			}
		}
		return null;
	}

	private TaiWuUnrealSeaNodeViewData FindNodeBySeaInfoId(int p1)
	{
		if (m_viewData == null || p1 <= 0)
		{
			return null;
		}
		for (int i = 0; i < m_viewData.Nodes.Count; i++)
		{
			TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = m_viewData.Nodes.get_Item(i);
			if (taiWuUnrealSeaNodeViewData != null && taiWuUnrealSeaNodeViewData.UnrealSeaInfoId == p1)
			{
				return taiWuUnrealSeaNodeViewData;
			}
		}
		return null;
	}

	protected override void OnLoadAllResCompleted()
	{
		bool flag = ShouldPlayFirstDialog();
		if (!flag)
		{
			base.OnLoadAllResCompleted();
			return;
		}
		bool shouldRestoreInputBlock = m_currPipeLineCtx != null && m_currPipeLineCtx.m_blockGlobalUIInput;
		if (shouldRestoreInputBlock)
		{
			EnableUIInput(p1: true, p2: true);
		}
		CreateFirstDialogProcessIfNeed(flag).Start((UIProcess p1, bool p2) =>
		{
			ContinueLoadAllResCompletedAfterFirstDialog(shouldRestoreInputBlock);
		});
	}

	private void ContinueLoadAllResCompletedAfterFirstDialog(bool p1)
	{
		if (State == TaskState.Running)
		{
			if (p1)
			{
				EnableUIInput(p1: false, p2: false);
			}
			base.OnLoadAllResCompleted();
		}
	}

	private void PlayEnterPerformanceAndAutoFocus()
	{
		CreateEnterPerformanceProcess()?.Start(OnEnterPerformanceEnd);
	}

	private UIProcess CreateEnterPerformanceProcess()
	{
		return ProjectUUIProcessFactory.Serial(CreateSwitchToEnterCurrentMapProcess(), ProjectUUIProcessFactory.CreateWaitCommonVisibleGateProcess(this), CreateBattleReturnPerformanceOrAutoFocusProcess());
	}

	private UIProcess CreateSwitchToEnterCurrentMapProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			bool flag = State == TaskState.Running;
			p1?.Invoke(flag && SwitchToEnterCurrentMap());
		});
	}

	private UIProcess CreateFirstDialogProcessIfNeed(bool p1)
	{
		if (!p1)
		{
			return ProjectUUIProcessFactory.CreateEmptyProcess();
		}
		return ProjectUUIProcessFactory.Serial(ProjectUUIProcessFactory.CreateActionProcess(SaveFirstDialogPlayed), ProjectUUIProcessFactory.CreateDialogProcess(this, m_settingConfig.Video));
	}

	private UIProcess CreateBattleReturnPerformanceOrAutoFocusProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			if (State != TaskState.Running)
			{
				p1?.Invoke(obj: false);
			}
			else
			{
				PlayBattleReturnPerformanceOrAutoFocus(p1);
			}
		});
	}

	private void OnEnterPerformanceEnd(UIProcess p1, bool p2)
	{
		if (!p2)
		{
			LockInput(p1: false);
		}
	}

	private bool SwitchToEnterCurrentMap()
	{
		if (m_mainCtrl == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] SwitchToEnterCurrentMap missing main controller.");
			return false;
		}
		int num = ((m_viewData != null) ? m_viewData.CurrentMapId : 0);
		if (num <= 0)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] SwitchToEnterCurrentMap missing current map id, settingId:" + m_settingId);
			m_mainCtrl.UpdateMapToggleState();
			return false;
		}
		bool flag = m_mainCtrl.SwitchMap(num);
		if (!flag)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] SwitchToEnterCurrentMap switch map failed, mapId:" + num);
		}
		return flag;
	}

	private bool ShouldPlayFirstDialog()
	{
		if (m_settingConfig != null && m_settingConfig.Video > 0)
		{
			return !IsFirstDialogPlayed();
		}
		return false;
	}

	private bool IsFirstDialogPlayed()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return false;
		}
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_UnrealSea, GetFirstDialogPlayedRedPointId(), out var p))
		{
			return p == m_settingId;
		}
		return false;
	}

	private void SaveFirstDialogPlayed()
	{
		if (GameStaticVar.gamePlayer != null)
		{
			int firstDialogPlayedRedPointId = GetFirstDialogPlayedRedPointId();
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_UnrealSea, firstDialogPlayedRedPointId);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_UnrealSea, firstDialogPlayedRedPointId, m_settingId);
		}
	}

	private int GetFirstDialogPlayedRedPointId()
	{
		return m_settingId * 100 + 2;
	}

	private void PlayBattleReturnPerformanceOrAutoFocus(Action<bool> p1)
	{
		if (m_mainCtrl == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] PlayBattleReturnPerformanceOrAutoFocus missing main controller.");
			p1?.Invoke(obj: false);
			return;
		}
		if (m_viewData == null || !m_viewData.NeedRoleMove)
		{
			AutoFocusNode();
			p1?.Invoke(obj: true);
			return;
		}
		LockInput(p1: true);
		m_mainCtrl.PlaceRolesToNode(m_viewData.BattleReturnFromNode);
		m_mainCtrl.FocusNode(m_viewData.BattleReturnFromNode);
		if (!m_mainCtrl.PlayRoleMove(m_viewData.BattleReturnFromNode, m_viewData.FocusNode, () =>
		{
			if (State != TaskState.Running || m_mainCtrl == null)
			{
				LockInput(p1: false);
				p1?.Invoke(obj: false);
			}
			else
			{
				m_mainCtrl.RefreshMapEffects();
				LockInput(p1: false);
				AutoFocusNode(p1: false);
				p1?.Invoke(obj: true);
			}
		}))
		{
			m_mainCtrl.RefreshMapEffects();
			LockInput(p1: false);
			AutoFocusNode();
			p1?.Invoke(obj: true);
		}
	}

	private void AutoFocusNode(bool p1 = true)
	{
		if (m_mainCtrl == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] AutoFocusNode missing main controller.");
			return;
		}
		TaiWuUnrealSeaNodeViewData taiWuUnrealSeaNodeViewData = ((m_viewData != null) ? m_viewData.FocusNode : null);
		if (taiWuUnrealSeaNodeViewData != null)
		{
			if (p1)
			{
				m_mainCtrl.PlaceRolesToNode(taiWuUnrealSeaNodeViewData);
			}
			m_mainCtrl.SelectBattleNode(taiWuUnrealSeaNodeViewData);
			m_mainCtrl.FocusNode(taiWuUnrealSeaNodeViewData);
			m_mainCtrl.ShowChapterInfo(taiWuUnrealSeaNodeViewData);
		}
	}
}
