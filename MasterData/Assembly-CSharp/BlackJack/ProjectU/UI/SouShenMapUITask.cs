using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.UI;

public class SouShenMapUITask(string _1) : UITask(typeof(SouShenMapUITask).Name)
{
	private const string ParamKeyAreaId = "AreaId";

	private const string ParamKeyIsFromBattle = "IsFromBattle";

	private const string ParamKeyIsRespawn = "IsRespawn";

	private const string ParamKeyTransferIndex = "TransferIndex";

	private int m_areaId;

	private ConfigDataSouShenExploreAreaInfo m_areaConfig;

	private bool m_isRespawn;

	private bool m_isFromBattle;

	private int m_transferIndex = -1;

	private readonly List<int> m_tempRewardCards = new List<int>(8);

	private readonly List<BagItem> m_tempRewardItems = new List<BagItem>(8);

	private SouShenMapUIController m_mainCtrl;

	private SouShenMapSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SouShenMapUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodFreeExploreUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "SouShenMapSceneLayer",
			m_layerResPath = ""
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenMapUILayer",
			m_attachPath = "/",
			m_ctrlName = "SouShenMapUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenMapUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent _1, int _1, Action _1 = null)
	{
		return StartUITask(_1, _1, _1: false, _1: false, -1, _1);
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent _1, int _1, bool _1, Action _1 = null)
	{
		return StartUITask(_1, _1, _1: true, _1, -1, _1);
	}

	public static UITaskBase StartUITaskForTransfer(UIIntent _1, int _1, int _1, Action _1 = null)
	{
		return StartUITask(_1, _1, _1: true, _1: false, _1, _1);
	}

	private static UITaskBase StartUITask(UIIntent _1, int _1, bool _1, bool _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SouShenMapUITask).Name);
		uIIntentReturnable.SetParam("AreaId", _1);
		uIIntentReturnable.SetParam("IsFromBattle", _1);
		uIIntentReturnable.SetParam("IsRespawn", _1);
		uIIntentReturnable.SetParam("TransferIndex", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public static void StopUITask()
	{
		UIManager.Instance.StopUITask(typeof(SouShenMapUITask).Name);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SouShenMapUIController;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnClickClose);
		m_mainCtrl.SetButtonClickListener("m_backToHallButton", OnClickHall);
		m_mainCtrl.SetButtonClickListener("m_miniMapButton", OnClickMiniMap);
		m_mainCtrl.SetButtonClickListener("m_bookButton", OnClickBook);
		if (m_layerArray.Length > 1)
		{
			m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<SouShenMapSceneController>(m_unitySceneLayer.gameObject);
			m_sceneCtrl.Init(m_unitySceneLayer, m_areaId);
			m_sceneCtrl.EventOnHandleEvent += OnHandleEvent;
			m_sceneCtrl.EventOnFinishEvent += OnFinishEvent;
			m_sceneCtrl.EventOnResumeAll += OnSceneResumeAll;
			m_sceneCtrl.EventOnEnterAreaPlace += OnEnterAreaPlace;
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
		}
		if (m_sceneCtrl != null)
		{
			m_mainCtrl.m_joystick.EventOnDrag += m_sceneCtrl.StartMoveActor;
			m_mainCtrl.m_joystick.EventOnDragEnd += m_sceneCtrl.StopMoveActor;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			WorldMapUtil.HideScene();
			InitHeroActor();
			m_mainCtrl.InitState(m_areaId);
			CheckDayNightChange(_1: true, !m_isFromBattle);
			OnEnterAreaPlace(m_sceneCtrl.CurrentAreaPlaceId);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true), _1: true, delegate
			{
				if (SouShenUIUtility.HaveProcessBlock())
				{
					m_sceneCtrl.PauseAll("WaitProcessBlockClear");
				}
				m_sceneCtrl.ResumeAll(m_currPipeLineCtx.m_isInitPipeLine ? "Init" : "OnPause");
			});
		}
		m_mainCtrl.UpdateView(m_areaId, m_currPipeLineCtx.m_isInitPipeLine);
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			CheckDayNightChange(false, false);
			m_sceneCtrl.UpdateAllEvent();
		}
		SouShenUIUtility.UpdateRedPoint();
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		Singleton<SouShenLocalDataManager>.Instance.InHall = false;
	}

	private void InitHeroActor()
	{
		if (m_isRespawn)
		{
			m_sceneCtrl.SpawnHeroActor(_1: true);
		}
		else if (m_transferIndex >= 0)
		{
			m_sceneCtrl.TransferHeroActor(m_transferIndex);
		}
		else
		{
			m_sceneCtrl.SpawnHeroActor(_1: false);
		}
		m_sceneCtrl.TickAreaPlaceCheck();
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		if (m_unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
			GameObject[] rootGameObjects = m_unitySceneLayer.Scene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject != null)
				{
					gameObject.SetActiveSafely(_1: true);
				}
			}
		}
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.ResumeAll("StartNewTask");
		}
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.SaveHeroPosition(_1: true);
			m_sceneCtrl.SaveHeroPositionToServer();
			m_sceneCtrl.ClearCache();
		}
		base.OnStop();
		Singleton<SouShenLocalDataManager>.Instance.FlushSave();
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		SouShenUIUtility.ClearProcessBlock();
		UIManager.Instance.FindUITaskWithName(typeof(SouShenMiniMapUITask).Name)?.Stop();
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.PauseAll("OnPause");
			m_sceneCtrl.SaveHeroPosition(_1: true);
			m_sceneCtrl.SaveHeroPositionToServer();
		}
		if (!(m_unitySceneLayer != null))
		{
			return;
		}
		GameObject[] rootGameObjects = m_unitySceneLayer.Scene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (gameObject != null)
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		m_playerContext.EventOnGameServerDisconnected += OnGameSetverDisconnected;
		SouShenUIUtility.EventOnProcessBlock += OnEventProcessBlock;
		SouShenUIUtility.EventOnProcessBlockClear += OnEventProcessBlockClear;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		m_playerContext.EventOnGameServerDisconnected -= OnGameSetverDisconnected;
		SouShenUIUtility.EventOnProcessBlock -= OnEventProcessBlock;
		SouShenUIUtility.EventOnProcessBlockClear -= OnEventProcessBlockClear;
	}

	public void OnGameSetverDisconnected()
	{
		m_sceneCtrl.PauseAll("ServerDisconnected");
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		if (State == TaskState.Running)
		{
			m_sceneCtrl.ResumeAll("ServerDisconnected");
			StartUpdatePipeLine();
		}
	}

	protected void OnEventProcessBlock()
	{
		m_sceneCtrl.PauseAll("WaitProcessBlockClear");
	}

	protected void OnEventProcessBlockClear()
	{
		m_sceneCtrl.ResumeAll("WaitProcessBlockClear");
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Tick(m_sceneCtrl != null && m_sceneCtrl.IsRunning);
		}
		Singleton<SouShenLocalDataManager>.Instance.Tick();
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_areaId = uIIntentCustom.GetStructParam<int>("AreaId");
			m_isFromBattle = uIIntentCustom.GetStructParam<bool>("IsFromBattle");
			m_isRespawn = uIIntentCustom.GetStructParam<bool>("IsRespawn");
			m_transferIndex = uIIntentCustom.GetStructParam<int>("TransferIndex");
			m_areaConfig = ConfigDataLoader.Instance.GetConfigDataSouShenExploreAreaInfo(m_areaId);
			m_layerDescArray[1].m_layerResPath = ((m_areaConfig != null) ? m_areaConfig.ScenePath : "Assets/GameProject/RuntimeAssets/Scenes/SouShenSeries/Maps/SouShen_0_ABS/SouShen_0.unity");
		}
	}

	private void ClearCurrentIntent()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("IsRespawn", false);
			uIIntentCustom.SetParam("IsFromBattle", false);
			uIIntentCustom.SetParam("TransferIndex", -1);
		}
	}

	private void OnSceneResumeAll()
	{
		if (State == TaskState.Running)
		{
			m_mainCtrl.ResetJoystickState();
			Singleton<EventManager>.Instance._0024vNb(EventID.SouShenEventEnd);
		}
	}

	private void OnEnterAreaPlace(int _1)
	{
		ConfigDataSouShenAreaPlaceInfo configDataSouShenAreaPlaceInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAreaPlaceInfo(_1);
		if (configDataSouShenAreaPlaceInfo != null)
		{
			string name = configDataSouShenAreaPlaceInfo.Name;
			m_mainCtrl.ShowNewAreaPlace(name);
			m_mainCtrl.m_dateTimeUICtrl.SetCurrentPlaceName(name);
		}
	}

	private void OnHandleEvent(int _1)
	{
		ConfigDataSouShenExploreEventInfo eventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (eventInfo != null)
		{
			if (eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal || eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss || eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner)
			{
				SouShenUIUtility.StartEventBattle(eventInfo, () =>
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
				});
			}
			else if (eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Dialogue)
			{
				DialogUITask.StartDialogUITaskForChooseItem(eventInfo.Param1, DialogCallType.Normal, (int num) =>
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
					if (eventInfo.Param2 == 0 || eventInfo.Param2 == num)
					{
						OnEventActionFinished(_1);
					}
					else
					{
						OnEventActionFailed(_1);
					}
				});
			}
			else if (eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Puzzle)
			{
				if (GameStaticVar.playerContext.GetCurrServerTime() < Singleton<SouShenLocalDataManager>.Instance.GetPuzzleFreezeTime(eventInfo.ID))
				{
					if (ConfigDataLoader.Instance.GetConfigDataDialogueInfo(eventInfo.Param3) != null)
					{
						DialogUITask.StartDialogUITask(eventInfo.Param3);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenPuzzleFreezeTip);
					}
					m_sceneCtrl.ResumeAll("HandleEvent");
					return;
				}
				YunShanPuzzleUITask.StartUITask(eventInfo.Param1, (bool flag) =>
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
					if (flag)
					{
						OnEventActionFinished(_1);
					}
					else
					{
						OnEventActionFailed(_1);
					}
				});
			}
			else if (eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_EnterHall)
			{
				GotoHall(() =>
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
					OnEventActionFinished(_1);
				});
			}
			else
			{
				if (eventInfo.TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Tranfer)
				{
					return;
				}
				int param = eventInfo.Param1;
				if (m_areaId == param)
				{
					ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(eventInfo.DialogBeforeId);
					if (configDataDialogueInfo != null)
					{
						DialogUITask.StartDialogUITask(configDataDialogueInfo.ID, DialogCallType.Normal, delegate
						{
							m_sceneCtrl.ResumeAll("HandleEvent");
							OnEventActionFinished(_1);
							m_sceneCtrl.TickAreaPlaceCheck();
						});
					}
					m_sceneCtrl.TransferHeroActor(eventInfo.Param2);
					if (configDataDialogueInfo == null)
					{
						m_sceneCtrl.ResumeAll("HandleEvent");
						OnEventActionFinished(_1);
						m_sceneCtrl.TickAreaPlaceCheck();
					}
					return;
				}
				UIIntent preIntent = (m_currIntent as UIIntentReturnable)?.PrevTaskIntent;
				ConfigDataDialogueInfo configDataDialogueInfo2 = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(eventInfo.DialogBeforeId);
				if (configDataDialogueInfo2 != null)
				{
					DialogUITask.StartDialogUITask(configDataDialogueInfo2.ID, DialogCallType.Normal, delegate
					{
						TransferMapArea(preIntent, eventInfo.Param1, eventInfo.Param2, eventInfo.Param3);
						OnEventActionFinished(_1);
					});
				}
				else
				{
					TransferMapArea(preIntent, eventInfo.Param1, eventInfo.Param2, eventInfo.Param3);
					OnEventActionFinished(_1);
				}
			}
		}
		else
		{
			Debug.LogError("[SouShenMapUITask] OnHandleEvent eventId = " + _1 + ", eventInfo == null or Param == 0");
			m_sceneCtrl.ResumeAll("HandleEvent");
		}
	}

	private void TransferMapArea(UIIntent _1, int _1, int _1, int _1)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1);
		if (configDataCutInVideo != null)
		{
			bool resPrepare = false;
			bool pvEnd = false;
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				pvEnd = true;
				if (resPrepare)
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
				}
			});
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
			ExecAfterTicks(() =>
			{
				UIManager.Instance.FindUITaskWithName(typeof(SouShenMapUITask).Name)?.Stop();
				StartUITaskForTransfer(_1, _1, _1, () =>
				{
					resPrepare = true;
					if (pvEnd)
					{
						UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
					}
					else
					{
						EnableUIInput(true, true);
					}
				});
			}, 60uL);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIManager.Instance.FindUITaskWithName(typeof(SouShenMapUITask).Name)?.Stop();
			StartUITask(_1, _1, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
			});
		});
	}

	private void OnFinishEvent(int _1)
	{
		m_sceneCtrl.PauseAll("OnFinishEvent");
		new SouShenEventFinishNetTask(_1).Send((SouShenEventFinishNetTask souShenEventFinishNetTask) =>
		{
			if (souShenEventFinishNetTask.Result == 0)
			{
				if (souShenEventFinishNetTask.CompletedRewards.Count > 0)
				{
					m_sceneCtrl.PauseAll("GetEventReward");
					m_tempRewardCards.Clear();
					m_tempRewardItems.Clear();
					foreach (BagItem completedReward in souShenEventFinishNetTask.CompletedRewards)
					{
						if (completedReward.m_type == ItemType.ItemType_SouShenOriginalCard && completedReward.ItemConfig.FunParams.Count > 0)
						{
							m_tempRewardCards.Add(completedReward.ItemConfig.FunParams.get_Item(0));
						}
						else
						{
							m_tempRewardItems.Add(completedReward);
						}
					}
					if (m_tempRewardCards.Count > 0)
					{
						SouShenLotteryUITask.StartTask(m_tempRewardCards, m_tempRewardCards, false).EventOnStop += delegate
						{
							ShowTempRewardItems(_1);
						};
					}
					else
					{
						ShowTempRewardItems(_1);
					}
				}
				else
				{
					OnEventFinishedEnd(_1);
				}
			}
			m_sceneCtrl.ResumeAll("OnFinishEvent");
		});
	}

	private void ShowTempRewardItems(int _1)
	{
		if (m_tempRewardItems.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_tempRewardItems, _1: false, () =>
			{
				m_tempRewardItems.Clear();
				m_sceneCtrl.ResumeAll("GetEventReward");
				OnEventFinishedEnd(_1);
			});
		}
		else
		{
			m_sceneCtrl.ResumeAll("GetEventReward");
			OnEventFinishedEnd(_1);
		}
	}

	private void OnEventActionFinished(int _1)
	{
		if (!SouShenUIUtility.CheckEventFinished(_1) && (!ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1).IsFinishAfterFixedTime || GameStaticVar.gamePlayer._0024nEe(_1, out var _)))
		{
			OnFinishEvent(_1);
		}
	}

	private void OnEventActionFailed(int _1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(_1);
		if (configDataSouShenExploreEventInfo != null && configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Puzzle)
		{
			Singleton<SouShenLocalDataManager>.Instance.SetNextPuzzleFreezeTime(_1, configDataSouShenExploreEventInfo.Param2);
		}
		if (SouShenUIUtility.ResetEventRandomValue(_1))
		{
			m_sceneCtrl.UpdateAllEvent();
		}
	}

	private void OnEventFinishedEnd(int _1)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
			m_mainCtrl.OnEventFinishedEnd();
		}
	}

	private void HandleUIAudio()
	{
		if (m_areaId == 11)
		{
			AudioPlayUtility.PlayUISound("UI_YunHeShan_InnerWorld");
		}
		else if (m_areaId == 10)
		{
			AudioPlayUtility.PlayUISound("UI_YunHeShan_OuterWorld");
		}
	}

	private void OnHandleReturn()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Stop();
			WorldMapUtil.ShowScene();
			ReturnPrevUITask((Action<bool>)delegate
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void CheckDayNightChange(bool _1, bool _1)
	{
		if (m_areaConfig.HideTimeChange)
		{
			return;
		}
		SouShenTimeInfo souShenTimeInfo = GameStaticVar.gamePlayer._0024Uee();
		if (souShenTimeInfo == null)
		{
			return;
		}
		bool flag = souShenTimeInfo.DayPeriod.IsNight();
		if (_1)
		{
			m_sceneCtrl.ChangeDayNight(souShenTimeInfo.DayPeriod.IsNight(), _1);
			Singleton<SouShenLocalDataManager>.Instance.SaveDayPeriod((int)souShenTimeInfo.DayPeriod);
			return;
		}
		SouShenDayPeriod dayPeriod = (SouShenDayPeriod)Singleton<SouShenLocalDataManager>.Instance.GetDayPeriod();
		if (dayPeriod != souShenTimeInfo.DayPeriod)
		{
			if (dayPeriod.IsNight() ^ flag)
			{
				m_sceneCtrl.ChangeDayNight(souShenTimeInfo.DayPeriod.IsNight(), _1);
			}
			Singleton<SouShenLocalDataManager>.Instance.SaveDayPeriod((int)souShenTimeInfo.DayPeriod);
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			OnHandleReturn();
		});
		m_mainCtrl.UpdateFunOpen();
	}

	private void OnClickHall(UIControllerBase _1)
	{
		if (HallUtils.IsHallOpen())
		{
			if (m_areaConfig.HideLuanKongBtn)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCanNotEnterHallTip);
			}
			else
			{
				GotoHall(null);
			}
		}
	}

	private void GotoHall(Action _1)
	{
		ClearCurrentIntent();
		UIIntent uIIntent = CurrentIntent;
		if (CurrentIntent is UIIntentReturnable)
		{
			uIIntent = (CurrentIntent as UIIntentReturnable).PrevTaskIntent;
		}
		HallUITask.StartMapTask(uIIntent, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			Pause();
		});
	}

	private void OnClickMiniMap(UIControllerBase _1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.PauseAll("StartNewTask");
		}
		SouShenMiniMapUITask.StartUITask(CurrentIntent, m_areaId, m_sceneCtrl.GetMiniMapPosition());
	}

	private void OnClickBook(UIControllerBase _1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.PauseAll("StartNewTask");
		}
		MentorVolumeUITask.StartUITask(CurrentIntent);
	}
}
