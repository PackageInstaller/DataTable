using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaLiBaiUITask(string p1) : UITask(p1)
{
	private UnRealSeaLiBaiUIController m_mainCtrl;

	private UnRealSeaLiBaiSceneController m_sceneCtrl;

	private List<ConfigDataUnrealSeaInfo> m_unrealSeaInfoList = new List<ConfigDataUnrealSeaInfo>();

	private Dictionary<string, List<int>> m_dicNPCCharIds = new Dictionary<string, List<int>>();

	private List<string> m_npcCreateOrderList = new List<string>();

	private int m_settingId;

	private int m_curSeaInfoIndex;

	private int m_battleSeaId;

	private bool m_completeFlagOfUI;

	private bool m_completeFlagOfScene;

	private bool m_isPlayBattleComplete;

	private const int SaveSeaInfoKey = -1001;

	private const int SavePVKey = -1002;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaLiBaiUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/LiBai_ABS/LiBaiJvQingUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "UnRealSeaLiBaiSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LanZhou01Series/Maps/Camp_LiBai/Camp_LiBai.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSeaLiBaiUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaLiBaiUIController"),
			m_ctrlName = "UnRealSeaLiBaiUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool HaveStoreRedPoint(int p1)
	{
		if (!IsActivityOpen(p1))
		{
			return false;
		}
		return StrangeMazeUtil.HasExchangeNewGood(p1);
	}

	public static bool IsActivityOpen(int p1, bool p2 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, p2))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(p1);
		if (activityInfo == null)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (!activityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static UITaskBase StartUITask(UIIntent p1, int p2, Action p3 = null, int p4 = 0, bool p5 = false)
	{
		if (!IsActivityOpen(p2, p2: true))
		{
			return null;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		if (unrealSeaSettingIdByActivityId <= 0)
		{
			Debug.LogError("UnRealSeaLiBaiUITask StartUITask settingId is invalid, activityId:" + p2);
			return null;
		}
		bool isTaskPipelineEnd = false;
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			WorldMapUtil.DestroyScene(p1: false);
			if (p3 != null)
			{
				p3();
			}
			if (isTaskPipelineEnd)
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}
		}, FadeStyle.Black, 0f, 0f);
		Action<bool> p6 = (bool flag) =>
		{
			isTaskPipelineEnd = true;
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(UnRealSeaLiBaiUITask).Name);
		uIIntentReturnable.SetParam("id", unrealSeaSettingIdByActivityId);
		uIIntentReturnable.SetParam("battleId", p4);
		uIIntentReturnable.SetParam("before", p5);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p6) as UnRealSeaLiBaiUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent p1, int p2, int p3, bool p4)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p3);
		if (unrealSeaSettingIdByActivityId <= 0 || configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogError("UnRealSeaLiBaiUITask StartUITask settingId is invalid, activityId:" + p2);
			return null;
		}
		return StartUITask(p1, p2, null, configDataUnrealSeaLevelInfo.Belong.Belong.ID, p4);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		m_sceneCtrl.Clear();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnRealSeaLiBaiUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnFunctionClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopBtnClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleBtnClick);
			m_mainCtrl.SetButtonClickListener("m_dingChangShiCloseBtn", OnBattleStartClick);
			m_mainCtrl.OnLevelClick = OnSeaItemClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaLiBaiSceneController>(unitySceneLayer.LayerCamera.gameObject);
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
		m_unrealSeaInfoList.Clear();
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_settingId = uIIntentCustom.GetStructParam<int>("id");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo != null)
			{
				m_unrealSeaInfoList.Add(configDataUnrealSeaInfo);
			}
		}
		bool structParam = (m_currIntent as UIIntentCustom).GetStructParam<bool>("before");
		(m_currIntent as UIIntentCustom).RemoveParam("before");
		m_battleSeaId = (m_currIntent as UIIntentCustom).GetStructParam<int>("battleId");
		(m_currIntent as UIIntentCustom).RemoveParam("battleId");
		int playerSeaInfoId = GetPlayerSeaInfoId();
		m_curSeaInfoIndex = ((m_battleSeaId > 0) ? SeaInfoCnfId2SeaInfoCnfIndex(m_battleSeaId) : SeaInfoCnfId2SeaInfoCnfIndex(playerSeaInfoId));
		bool flag = GameStaticVar.gamePlayer._0024Qae(m_battleSeaId);
		m_isPlayBattleComplete = ((m_battleSeaId > 0) & flag) && !structParam;
		if (m_isPlayBattleComplete && playerSeaInfoId != m_battleSeaId)
		{
			Debug.LogError($"UnRealSeaLiBai:CompleteSeaError completeSea:{m_battleSeaId}playerSea:{playerSeaInfoId}");
		}
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return;
		}
		m_dicNPCCharIds.Clear();
		List<ConfigDataLiBaiCharGroup> list = new List<ConfigDataLiBaiCharGroup>();
		foreach (KeyValuePair<int, ConfigDataLiBaiCharGroup> item in ConfigDataLoader.Instance.GetAllConfigDataLiBaiCharGroup())
		{
			ConfigDataLiBaiCharGroup value = item.Value;
			if ((value.Time <= 0 || SeaInfoCnfId2SeaInfoCnfIndex(value.Time, -1) >= 0) && (value.Time <= 0 || GameStaticVar.gamePlayer._0024Qae(value.Time)))
			{
				list.Add(value);
				List<int> list2 = new List<int>();
				list2.AddRange(value.CharId);
				list2.Shuffle();
				m_dicNPCCharIds.set_Item(value.Radio, list2);
			}
		}
		int curShowSeaCnfId = ((m_battleSeaId > 0) ? m_battleSeaId : playerSeaInfoId);
		list.Sort((ConfigDataLiBaiCharGroup p1, ConfigDataLiBaiCharGroup p2) =>
		{
			int num2 = Mathf.Abs(p1.Time - curShowSeaCnfId);
			int num3 = Mathf.Abs(p2.Time - curShowSeaCnfId);
			return (num2 != num3) ? (num2 - num3) : (p1.ID - p2.ID);
		});
		m_npcCreateOrderList.Clear();
		for (int num = 0; num < list.Count; num++)
		{
			m_npcCreateOrderList.Add(list.get_Item(num).Radio);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanel(flag, m_settingId, m_unrealSeaInfoList);
		Action action = () =>
		{
			m_sceneCtrl.InitLayer(m_layerArray[1] as UnitySceneLayer);
			m_corutineHelper.StartCorutine(m_sceneCtrl.UpdateNPCS(m_npcCreateOrderList, m_dicNPCCharIds));
			int playerSeaInfoId = GetPlayerSeaInfoId();
			int num = SeaInfoCnfId2SeaInfoCnfIndex(playerSeaInfoId);
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(num);
			bool flag2 = GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaInfo.ID);
			UnRealSeaLiBaiTMSceneState p = ((!flag2) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any);
			if (m_isPlayBattleComplete)
			{
				p = UnRealSeaLiBaiTMSceneState.Unlock;
			}
			m_sceneCtrl.SetTimelineToScene(num, p, (m_battleSeaId > 0) ? UnRealSeaLiBaiSceneController.ENCamera.Level : UnRealSeaLiBaiSceneController.ENCamera.ALL);
			if (m_isPlayBattleComplete)
			{
				PlayUIProcess(m_mainCtrl.GetCloseUIProcess(p1: true));
				PostDelayTimeExecuteAction(NewBattleWinDrama, 0.5f);
			}
			else if (m_battleSeaId > 0)
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
				int num2 = SeaInfoCnfId2SeaInfoCnfIndex(m_battleSeaId);
				UnRealSeaLiBaiTMSceneState p2 = ((!GameStaticVar.gamePlayer._0024Qae(m_battleSeaId)) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any);
				m_sceneCtrl.SetTimelineToScene(num2, p2, UnRealSeaLiBaiSceneController.ENCamera.Level);
				m_mainCtrl.UpdateSelectLevel(m_unrealSeaInfoList.get_Item(num2));
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
				m_mainCtrl.UpdateSelectLevel(configDataUnrealSeaInfo);
			}
			Debug.Log($"UnRealSeaLiBai TaskInit:idx:{m_curSeaInfoIndex}id:{configDataUnrealSeaInfo.ID}complete:{flag2}battleComplete:{m_isPlayBattleComplete}");
			m_isPlayBattleComplete = false;
			m_battleSeaId = 0;
		};
		if (flag)
		{
			if (NeedPlayPV())
			{
				PlayPv(action);
			}
			else
			{
				action();
			}
		}
	}

	private void NewBattleWinDrama()
	{
		ConfigDataUnrealSeaInfo sceneInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
		StartBattleAfterTimeline();
		if (!string.IsNullOrEmpty(sceneInfo.Scenario))
		{
			PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(p1: true, p2: false), p2: true, (UIProcess p1, bool p2) =>
			{
				PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(p1: false, p2: false), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					m_completeFlagOfUI = true;
					FinishBattleAfterTimeline();
				});
				m_mainCtrl.UpdateDingChangShi(sceneInfo);
			});
			m_mainCtrl.UpdateDingChangShi(sceneInfo);
		}
		else
		{
			m_completeFlagOfUI = true;
		}
		m_sceneCtrl.PlayTimelineBetweenScene(m_curSeaInfoIndex, UnRealSeaLiBaiTMSceneState.Unlock, m_curSeaInfoIndex, UnRealSeaLiBaiTMSceneState.Complete, () =>
		{
			m_completeFlagOfScene = true;
			FinishBattleAfterTimeline();
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Stop();
		WorldMapUtil.CreateCampScene(() =>
		{
			ReturnPrevUITask();
		}, p2: true);
	}

	private void OnGetPath(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartUITask(p1, p2, m_currIntent);
	}

	private void OnFunctionClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_LibaiStory);
	}

	private void OnShopBtnClick(UIControllerBase p1)
	{
		ConfigDataUnrealSeaSetting settingCnf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!IsActivityOpen(settingCnf?.ActivityID ?? 0, p2: true))
		{
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(settingCnf.StoreID, CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
		});
	}

	private void OnBattleBtnClick(UIControllerBase p1)
	{
		if (!IsActivityOpen(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0, p2: true))
		{
			return;
		}
		int iD = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex).ID;
		bool flag = GameStaticVar.gamePlayer._0024Qae(iD);
		int playerSeaInfoId = GetPlayerSeaInfoId();
		int num = SeaInfoCnfId2SeaInfoCnfIndex(playerSeaInfoId);
		if (flag || num >= m_curSeaInfoIndex)
		{
			ShowDingChangShiBeforeBattle();
			return;
		}
		SaveSeaCnfId2Local(iD);
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(p1: true));
		m_sceneCtrl.PlayTimelineBetweenScene(num, UnRealSeaLiBaiTMSceneState.Any, m_curSeaInfoIndex, UnRealSeaLiBaiTMSceneState.Unlock, () =>
		{
			ShowDingChangShiBeforeBattle();
		});
	}

	private void ShowDingChangShiBeforeBattle()
	{
		bool flag = GameStaticVar.gamePlayer._0024Qae(m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex).ID);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
		if (string.IsNullOrEmpty(configDataUnrealSeaInfo.Scenario))
		{
			OnBattleStartClick(null);
			return;
		}
		m_sceneCtrl.SetTimelineToScene(m_curSeaInfoIndex, (!flag) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any, UnRealSeaLiBaiSceneController.ENCamera.Level);
		PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(p1: true, p2: true));
		m_mainCtrl.UpdateDingChangShi(configDataUnrealSeaInfo);
	}

	private void OnBattleStartClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(p1: false, p2: true, p3: true));
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!IsActivityOpen(configDataUnrealSeaSetting?.ActivityID ?? 0, p2: true))
		{
			return;
		}
		ConfigDataUnrealSeaInfo unrealSeaInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
		if (unrealSeaInfo.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(unrealSeaInfo.DialogSectionId).DialogId, DialogCallType.Normal, (int num) =>
			{
				OnDlgEnd(unrealSeaInfo.ID);
			});
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(unrealSeaInfo.BattleSectionId);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(configDataUnrealSeaSetting.ActivityID, configDataUnrealSeaLevelInfo);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
				Stop();
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void OnDlgEnd(int p1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, p1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnGetRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		OnDlgActionFinish(p2);
	}

	private void OnDlgActionFinish(int p1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p1);
		if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
	}

	private void OnSeaItemClick(ConfigDataUnrealSeaInfo p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p1.ID, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		int playerSeaInfoId = GetPlayerSeaInfoId();
		SeaInfoCnfId2SeaInfoCnfIndex(playerSeaInfoId);
		_ = m_curSeaInfoIndex;
		int p3 = (m_curSeaInfoIndex = m_unrealSeaInfoList.IndexOf(p1));
		m_mainCtrl.UpdateSelectLevel(p1, p2: false);
		bool flag = GameStaticVar.gamePlayer._0024Qae(p1.ID);
		m_sceneCtrl.SetTimelineToScene(p3, (!flag) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any, UnRealSeaLiBaiSceneController.ENCamera.Stage);
	}

	private void SaveSeaCnfId2Local(int p1)
	{
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_CelebrityStory, -1001, out var _);
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_CelebrityStory, -1001);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_CelebrityStory, -1001, p1);
	}

	private int GetPlayerSeaInfoId()
	{
		bool flag = GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_CelebrityStory, -1001, out var p);
		int iD = m_unrealSeaInfoList.get_Item(0).ID;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int num = m_unrealSeaInfoList.Count - 1; num >= 0; num--)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(num);
			if (GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaInfo.ID))
			{
				iD = configDataUnrealSeaInfo.ID;
				break;
			}
		}
		int num2 = SeaInfoCnfId2SeaInfoCnfIndex(iD);
		int num3 = -1;
		if (flag)
		{
			num3 = ((GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p, out var _) && !GameStaticVar.gamePlayer._0024Qae(p)) ? SeaInfoCnfId2SeaInfoCnfIndex(p) : (-1));
		}
		if (num2 < num3)
		{
			return p;
		}
		return iD;
	}

	private int SeaInfoCnfId2SeaInfoCnfIndex(int p1, int p2 = 0)
	{
		for (int num = m_unrealSeaInfoList.Count - 1; num >= 0; num--)
		{
			if (m_unrealSeaInfoList.get_Item(num).ID == p1)
			{
				return num;
			}
		}
		return p2;
	}

	private void StartBattleAfterTimeline()
	{
		m_completeFlagOfUI = false;
		m_completeFlagOfScene = false;
	}

	private void FinishBattleAfterTimeline()
	{
		if (m_completeFlagOfUI && m_completeFlagOfScene)
		{
			ConfigDataUnrealSeaInfo sceneInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainCtrl.UpdateSelectLevel(sceneInfo);
			});
		}
	}

	private void PlayPv(Action p1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	private bool NeedPlayPV()
	{
		int num;
		if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_CelebrityStory, -1002, out var p))
		{
			num = ((p != m_settingId) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0059;
			}
		}
		else
		{
			num = 1;
		}
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_CelebrityStory, -1002);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_CelebrityStory, -1002, m_settingId);
		goto IL_0059;
		IL_0059:
		return (byte)num != 0;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
