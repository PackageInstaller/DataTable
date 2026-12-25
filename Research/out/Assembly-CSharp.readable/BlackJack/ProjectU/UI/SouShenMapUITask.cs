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

public class SouShenMapUITask(string p1) : UITask(typeof(SouShenMapUITask).Name)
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

	public static UITaskBase StartUITask(UIIntent p1, int p2, Action p3 = null)
	{
		return StartUITask(p1, p2, p3: false, p4: false, -1, p3);
	}

	public static UITaskBase StartUITaskFromBattle(UIIntent p1, int p2, bool p3, Action p4 = null)
	{
		return StartUITask(p1, p2, p3: true, p3, -1, p4);
	}

	public static UITaskBase StartUITaskForTransfer(UIIntent p1, int p2, int p3, Action p4 = null)
	{
		return StartUITask(p1, p2, p3: true, p4: false, p3, p4);
	}

	private static UITaskBase StartUITask(UIIntent p1, int p2, bool p3, bool p4, int p5, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenMapUITask).Name);
		uIIntentReturnable.SetParam("AreaId", p2);
		uIIntentReturnable.SetParam("IsFromBattle", p3);
		uIIntentReturnable.SetParam("IsRespawn", p4);
		uIIntentReturnable.SetParam("TransferIndex", p5);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6);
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
			CheckDayNightChange(p1: true, !m_isFromBattle);
			OnEnterAreaPlace(m_sceneCtrl.CurrentAreaPlaceId);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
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
			CheckDayNightChange(p1: false, p2: false);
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
			m_sceneCtrl.SpawnHeroActor(p1: true);
		}
		else if (m_transferIndex >= 0)
		{
			m_sceneCtrl.TransferHeroActor(m_transferIndex);
		}
		else
		{
			m_sceneCtrl.SpawnHeroActor(p1: false);
		}
		m_sceneCtrl.TickAreaPlaceCheck();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		if (m_unitySceneLayer != null)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
			GameObject[] rootGameObjects = m_unitySceneLayer.Scene.GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject != null)
				{
					gameObject.SetActiveSafely(p2: true);
				}
			}
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.ResumeAll("StartNewTask");
		}
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.SaveHeroPosition(p1: true);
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
			m_sceneCtrl.SaveHeroPosition(p1: true);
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
				gameObject.SetActiveSafely(p2: false);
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

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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
			Singleton<EventManager>.Instance._0024bOb(EventID.SouShenEventEnd);
		}
	}

	private void OnEnterAreaPlace(int p1)
	{
		ConfigDataSouShenAreaPlaceInfo configDataSouShenAreaPlaceInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAreaPlaceInfo(p1);
		if (configDataSouShenAreaPlaceInfo != null)
		{
			string name = configDataSouShenAreaPlaceInfo.Name;
			m_mainCtrl.ShowNewAreaPlace(name);
			m_mainCtrl.m_dateTimeUICtrl.SetCurrentPlaceName(name);
		}
	}

	private void OnHandleEvent(int p1)
	{
		ConfigDataSouShenExploreEventInfo eventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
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
						OnEventActionFinished(p1);
					}
					else
					{
						OnEventActionFailed(p1);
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
						OnEventActionFinished(p1);
					}
					else
					{
						OnEventActionFailed(p1);
					}
				});
			}
			else if (eventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_EnterHall)
			{
				GotoHall(() =>
				{
					m_sceneCtrl.ResumeAll("HandleEvent");
					OnEventActionFinished(p1);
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
						DialogUITask.StartDialogUITask(configDataDialogueInfo.ID, DialogCallType.Normal, (int num) =>
						{
							m_sceneCtrl.ResumeAll("HandleEvent");
							OnEventActionFinished(p1);
							m_sceneCtrl.TickAreaPlaceCheck();
						});
					}
					m_sceneCtrl.TransferHeroActor(eventInfo.Param2);
					if (configDataDialogueInfo == null)
					{
						m_sceneCtrl.ResumeAll("HandleEvent");
						OnEventActionFinished(p1);
						m_sceneCtrl.TickAreaPlaceCheck();
					}
					return;
				}
				UIIntent preIntent = (m_currIntent as UIIntentReturnable)?.PrevTaskIntent;
				ConfigDataDialogueInfo configDataDialogueInfo2 = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(eventInfo.DialogBeforeId);
				if (configDataDialogueInfo2 != null)
				{
					DialogUITask.StartDialogUITask(configDataDialogueInfo2.ID, DialogCallType.Normal, (int num) =>
					{
						TransferMapArea(preIntent, eventInfo.Param1, eventInfo.Param2, eventInfo.Param3);
						OnEventActionFinished(p1);
					});
				}
				else
				{
					TransferMapArea(preIntent, eventInfo.Param1, eventInfo.Param2, eventInfo.Param3);
					OnEventActionFinished(p1);
				}
			}
		}
		else
		{
			Debug.LogError("[SouShenMapUITask] OnHandleEvent eventId = " + p1 + ", eventInfo == null or Param == 0");
			m_sceneCtrl.ResumeAll("HandleEvent");
		}
	}

	private void TransferMapArea(UIIntent p1, int p2, int p3, int p4)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(p4);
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
				StartUITaskForTransfer(p1, p2, p3, () =>
				{
					resPrepare = true;
					if (pvEnd)
					{
						UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
					}
					else
					{
						EnableUIInput(p1: true, p2: true);
					}
				});
			}, 60uL);
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			UIManager.Instance.FindUITaskWithName(typeof(SouShenMapUITask).Name)?.Stop();
			StartUITask(p1, p2, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(SouShenMapUITask));
			});
		});
	}

	private void OnFinishEvent(int p1)
	{
		m_sceneCtrl.PauseAll("OnFinishEvent");
		new SouShenEventFinishNetTask(p1).Send((SouShenEventFinishNetTask souShenEventFinishNetTask) =>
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
						SouShenLotteryUITask.StartTask(m_tempRewardCards, m_tempRewardCards, p3: false).EventOnStop += (Task task) =>
						{
							ShowTempRewardItems(p1);
						};
					}
					else
					{
						ShowTempRewardItems(p1);
					}
				}
				else
				{
					OnEventFinishedEnd(p1);
				}
			}
			m_sceneCtrl.ResumeAll("OnFinishEvent");
		});
	}

	private void ShowTempRewardItems(int p1)
	{
		if (m_tempRewardItems.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_tempRewardItems, p2: false, () =>
			{
				m_tempRewardItems.Clear();
				m_sceneCtrl.ResumeAll("GetEventReward");
				OnEventFinishedEnd(p1);
			});
		}
		else
		{
			m_sceneCtrl.ResumeAll("GetEventReward");
			OnEventFinishedEnd(p1);
		}
	}

	private void OnEventActionFinished(int p1)
	{
		if (!SouShenUIUtility.CheckEventFinished(p1) && (!ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1).IsFinishAfterFixedTime || GameStaticVar.gamePlayer._0024VFe(p1, out var _)))
		{
			OnFinishEvent(p1);
		}
	}

	private void OnEventActionFailed(int p1)
	{
		ConfigDataSouShenExploreEventInfo configDataSouShenExploreEventInfo = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(p1);
		if (configDataSouShenExploreEventInfo != null && configDataSouShenExploreEventInfo.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Puzzle)
		{
			Singleton<SouShenLocalDataManager>.Instance.SetNextPuzzleFreezeTime(p1, configDataSouShenExploreEventInfo.Param2);
		}
		if (SouShenUIUtility.ResetEventRandomValue(p1))
		{
			m_sceneCtrl.UpdateAllEvent();
		}
	}

	private void OnEventFinishedEnd(int p1)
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
			ReturnPrevUITask((bool p1) =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		});
	}

	private void CheckDayNightChange(bool p1, bool p2)
	{
		if (m_areaConfig.HideTimeChange)
		{
			return;
		}
		SouShenTimeInfo souShenTimeInfo = GameStaticVar.gamePlayer._0024dFe();
		if (souShenTimeInfo == null)
		{
			return;
		}
		bool flag = souShenTimeInfo.DayPeriod.IsNight();
		if (p1)
		{
			m_sceneCtrl.ChangeDayNight(souShenTimeInfo.DayPeriod.IsNight(), p2);
			Singleton<SouShenLocalDataManager>.Instance.SaveDayPeriod((int)souShenTimeInfo.DayPeriod);
			return;
		}
		SouShenDayPeriod dayPeriod = (SouShenDayPeriod)Singleton<SouShenLocalDataManager>.Instance.GetDayPeriod();
		if (dayPeriod != souShenTimeInfo.DayPeriod)
		{
			if (dayPeriod.IsNight() ^ flag)
			{
				m_sceneCtrl.ChangeDayNight(souShenTimeInfo.DayPeriod.IsNight(), p2);
			}
			Singleton<SouShenLocalDataManager>.Instance.SaveDayPeriod((int)souShenTimeInfo.DayPeriod);
		}
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			OnHandleReturn();
		});
		m_mainCtrl.UpdateFunOpen();
	}

	private void OnClickHall(UIControllerBase p1)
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

	private void GotoHall(Action p1)
	{
		ClearCurrentIntent();
		UIIntent p2 = CurrentIntent;
		if (CurrentIntent is UIIntentReturnable)
		{
			p2 = (CurrentIntent as UIIntentReturnable).PrevTaskIntent;
		}
		HallUITask.StartMapTask(p2, () =>
		{
			if (p1 != null)
			{
				p1();
			}
			Pause();
		});
	}

	private void OnClickMiniMap(UIControllerBase p1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.PauseAll("StartNewTask");
		}
		SouShenMiniMapUITask.StartUITask(CurrentIntent, m_areaId, m_sceneCtrl.GetMiniMapPosition());
	}

	private void OnClickBook(UIControllerBase p1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.PauseAll("StartNewTask");
		}
		MentorVolumeUITask.StartUITask(CurrentIntent);
	}
}
