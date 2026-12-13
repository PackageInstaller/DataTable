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

public class UnRealSeaLiBaiUITask(string _1) : UITask(_1)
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

	public static bool HaveStoreRedPoint(int _1)
	{
		if (!IsActivityOpen(_1))
		{
			return false;
		}
		return StrangeMazeUtil.HasExchangeNewGood(_1);
	}

	public static bool IsActivityOpen(int _1, bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea, _1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (!activityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static UITaskBase StartUITask(UIIntent _1, int _1, Action _1 = null, int _1 = 0, bool _1 = false)
	{
		if (!IsActivityOpen(_1, _1: true))
		{
			return null;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		if (unrealSeaSettingIdByActivityId <= 0)
		{
			Debug.LogError("UnRealSeaLiBaiUITask StartUITask settingId is invalid, activityId:" + _1);
			return null;
		}
		bool isTaskPipelineEnd = false;
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			WorldMapUtil.DestroyScene(false, true);
			if (_1 != null)
			{
				_1();
			}
			if (isTaskPipelineEnd)
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}
		}, FadeStyle.Black, 0f, 0f);
		Action<bool> action = delegate
		{
			isTaskPipelineEnd = true;
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnRealSeaLiBaiUITask).Name);
		uIIntentReturnable.SetParam("id", unrealSeaSettingIdByActivityId);
		uIIntentReturnable.SetParam("battleId", _1);
		uIIntentReturnable.SetParam("before", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, action) as UnRealSeaLiBaiUITask;
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent _1, int _1, int _1, bool _1)
	{
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (unrealSeaSettingIdByActivityId <= 0 || configDataUnrealSeaLevelInfo == null)
		{
			Debug.LogError("UnRealSeaLiBaiUITask StartUITask settingId is invalid, activityId:" + _1);
			return null;
		}
		return StartUITask(_1, _1, null, configDataUnrealSeaLevelInfo.Belong.Belong.ID, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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
		bool flag = GameStaticVar.gamePlayer._0024OzD(m_battleSeaId);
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
			if ((value.Time <= 0 || SeaInfoCnfId2SeaInfoCnfIndex(value.Time, -1) >= 0) && (value.Time <= 0 || GameStaticVar.gamePlayer._0024OzD(value.Time)))
			{
				list.Add(value);
				List<int> list2 = new List<int>();
				list2.AddRange(value.CharId);
				list2.Shuffle();
				m_dicNPCCharIds.set_Item(value.Radio, list2);
			}
		}
		int curShowSeaCnfId = ((m_battleSeaId > 0) ? m_battleSeaId : playerSeaInfoId);
		list.Sort((ConfigDataLiBaiCharGroup configDataLiBaiCharGroup, ConfigDataLiBaiCharGroup configDataLiBaiCharGroup2) =>
		{
			int num2 = Mathf.Abs(configDataLiBaiCharGroup.Time - curShowSeaCnfId);
			int num3 = Mathf.Abs(configDataLiBaiCharGroup2.Time - curShowSeaCnfId);
			return (num2 != num3) ? (num2 - num3) : (configDataLiBaiCharGroup.ID - configDataLiBaiCharGroup2.ID);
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
			bool flag2 = GameStaticVar.gamePlayer._0024OzD(configDataUnrealSeaInfo.ID);
			UnRealSeaLiBaiTMSceneState unRealSeaLiBaiTMSceneState = ((!flag2) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any);
			if (m_isPlayBattleComplete)
			{
				unRealSeaLiBaiTMSceneState = UnRealSeaLiBaiTMSceneState.Unlock;
			}
			m_sceneCtrl.SetTimelineToScene(num, unRealSeaLiBaiTMSceneState, (m_battleSeaId > 0) ? UnRealSeaLiBaiSceneController.ENCamera.Level : UnRealSeaLiBaiSceneController.ENCamera.ALL);
			if (m_isPlayBattleComplete)
			{
				PlayUIProcess(m_mainCtrl.GetCloseUIProcess(_1: true));
				PostDelayTimeExecuteAction(NewBattleWinDrama, 0.5f);
			}
			else if (m_battleSeaId > 0)
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
				int num2 = SeaInfoCnfId2SeaInfoCnfIndex(m_battleSeaId);
				UnRealSeaLiBaiTMSceneState unRealSeaLiBaiTMSceneState2 = ((!GameStaticVar.gamePlayer._0024OzD(m_battleSeaId)) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any);
				m_sceneCtrl.SetTimelineToScene(num2, unRealSeaLiBaiTMSceneState2, UnRealSeaLiBaiSceneController.ENCamera.Level);
				m_mainCtrl.UpdateSelectLevel(m_unrealSeaInfoList.get_Item(num2));
			}
			else
			{
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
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
			PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(true, false), _1: true, delegate
			{
				PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(false, false), _1: true, delegate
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

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Stop();
		WorldMapUtil.CreateCampScene(() =>
		{
			ReturnPrevUITask();
		}, true, true);
	}

	private void OnGetPath(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartUITask(_1, _1, m_currIntent);
	}

	private void OnFunctionClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_LibaiStory);
	}

	private void OnShopBtnClick(UIControllerBase _1)
	{
		ConfigDataUnrealSeaSetting settingCnf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!IsActivityOpen(settingCnf?.ActivityID ?? 0, _1: true))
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

	private void OnBattleBtnClick(UIControllerBase _1)
	{
		if (!IsActivityOpen(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0, _1: true))
		{
			return;
		}
		int iD = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex).ID;
		bool flag = GameStaticVar.gamePlayer._0024OzD(iD);
		int playerSeaInfoId = GetPlayerSeaInfoId();
		int num = SeaInfoCnfId2SeaInfoCnfIndex(playerSeaInfoId);
		if (flag || num >= m_curSeaInfoIndex)
		{
			ShowDingChangShiBeforeBattle();
			return;
		}
		SaveSeaCnfId2Local(iD);
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(_1: true));
		m_sceneCtrl.PlayTimelineBetweenScene(num, UnRealSeaLiBaiTMSceneState.Any, m_curSeaInfoIndex, UnRealSeaLiBaiTMSceneState.Unlock, () =>
		{
			ShowDingChangShiBeforeBattle();
		});
	}

	private void ShowDingChangShiBeforeBattle()
	{
		bool flag = GameStaticVar.gamePlayer._0024OzD(m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex).ID);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
		if (string.IsNullOrEmpty(configDataUnrealSeaInfo.Scenario))
		{
			OnBattleStartClick(null);
			return;
		}
		m_sceneCtrl.SetTimelineToScene(m_curSeaInfoIndex, (!flag) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any, UnRealSeaLiBaiSceneController.ENCamera.Level);
		PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(true, true));
		m_mainCtrl.UpdateDingChangShi(configDataUnrealSeaInfo);
	}

	private void OnBattleStartClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetDingchangShiUIProcess(false, true, true));
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!IsActivityOpen(configDataUnrealSeaSetting?.ActivityID ?? 0, _1: true))
		{
			return;
		}
		ConfigDataUnrealSeaInfo unrealSeaInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
		if (unrealSeaInfo.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(unrealSeaInfo.DialogSectionId).DialogId, DialogCallType.Normal, delegate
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
				PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId).ActivityID, _1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnGetRwdAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		OnDlgActionFinish(_1);
	}

	private void OnDlgActionFinish(int _1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
		if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
	}

	private void OnSeaItemClick(ConfigDataUnrealSeaInfo _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!GameStaticVar.gamePlayer._0024PzD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		int playerSeaInfoId = GetPlayerSeaInfoId();
		SeaInfoCnfId2SeaInfoCnfIndex(playerSeaInfoId);
		_ = m_curSeaInfoIndex;
		int num = (m_curSeaInfoIndex = m_unrealSeaInfoList.IndexOf(_1));
		m_mainCtrl.UpdateSelectLevel(_1, _1: false);
		bool flag = GameStaticVar.gamePlayer._0024OzD(_1.ID);
		m_sceneCtrl.SetTimelineToScene(num, (!flag) ? UnRealSeaLiBaiTMSceneState.Unlock : UnRealSeaLiBaiTMSceneState.Any, UnRealSeaLiBaiSceneController.ENCamera.Stage);
	}

	private void SaveSeaCnfId2Local(int _1)
	{
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_CelebrityStory, -1001, out var _);
		GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_CelebrityStory, -1001);
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_CelebrityStory, -1001, _1);
	}

	private int GetPlayerSeaInfoId()
	{
		bool flag = GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_CelebrityStory, -1001, out var );
		int iD = m_unrealSeaInfoList.get_Item(0).ID;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int num = m_unrealSeaInfoList.Count - 1; num >= 0; num--)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(num);
			if (GameStaticVar.gamePlayer._0024OzD(configDataUnrealSeaInfo.ID))
			{
				iD = configDataUnrealSeaInfo.ID;
				break;
			}
		}
		int num2 = SeaInfoCnfId2SeaInfoCnfIndex(iD);
		int num3 = -1;
		if (flag)
		{
			num3 = ((GameStaticVar.gamePlayer._0024PzD(configDataUnrealSeaSetting.ActivityID, , out var _) && !GameStaticVar.gamePlayer._0024OzD()) ? SeaInfoCnfId2SeaInfoCnfIndex() : (-1));
		}
		if (num2 < num3)
		{
			return ;
		}
		return iD;
	}

	private int SeaInfoCnfId2SeaInfoCnfIndex(int _1, int _1 = 0)
	{
		for (int num = m_unrealSeaInfoList.Count - 1; num >= 0; num--)
		{
			if (m_unrealSeaInfoList.get_Item(num).ID == _1)
			{
				return num;
			}
		}
		return _1;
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
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true), _1: true, delegate
			{
				m_mainCtrl.UpdateSelectLevel(sceneInfo);
			});
		}
	}

	private void PlayPv(Action _1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private bool NeedPlayPV()
	{
		int num;
		if (GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_CelebrityStory, -1002, out var ))
		{
			num = (( != m_settingId) ? 1 : 0);
			if (num == 0)
			{
				goto IL_0059;
			}
		}
		else
		{
			num = 1;
		}
		GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_CelebrityStory, -1002);
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_CelebrityStory, -1002, m_settingId);
		goto IL_0059;
		IL_0059:
		return (byte)num != 0;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
