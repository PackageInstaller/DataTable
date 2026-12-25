using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameMainUITask(string p1) : UITask(typeof(HotSpringGameMainUITask).Name)
{
	private bool m_hasInvokeGuideEvent;

	private GameInstance m_gameInstance;

	private HotSpringGameMainUIController m_mainCtrl;

	private bool m_isLoadedScene;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringGameMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFesivalSpringMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HotSpringGameMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HotSpringGameMainUIController"),
			m_ctrlName = "HotSpringGameMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringGameMainUITask StartUITask(UIIntent p1, GameInstance p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HotSpringGameMainUITask).Name);
		uIIntentReturnable.SetParam("gameInstance", p2);
		HotSpringGameSceneTask.ShowScene(null);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) as HotSpringGameMainUITask;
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

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.HotSpringGame, p3: true);
		HotSpringGameSceneTask.HideScene(p1: true);
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.HotSpringGame, p3: true);
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as HotSpringGameMainUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackBtnCLick);
		}
		UIUtility.SetLayerProperty(MainLayer, 100);
		Singleton<EventManager>.Instance._0024Wob<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemBegin, OnDragItemBegin);
		Singleton<EventManager>.Instance._0024Wob<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemEnd, OnDragItemEnd);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024zob<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemBegin, OnDragItemBegin);
		Singleton<EventManager>.Instance._0024zob<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemEnd, OnDragItemEnd);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetGameInstance(m_gameInstance);
			m_mainCtrl.InitDragArea();
			m_mainCtrl.RefreshAllUIByLogic();
			PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_gameInstance = uIIntentCustom.GetClassParam<GameInstance>("gameInstance");
			m_gameInstance.OnEventPublish -= HandleEvent;
			m_gameInstance.OnEventPublish += HandleEvent;
		}
		m_isLoadedScene = false;
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.HotSpringGame, p3: false);
	}

	private void OnBackBtnCLick(UIControllerBase p1)
	{
		m_gameInstance._0024Xxc();
		MessageBox.Show(StringTableId.StringTableId_HotSpringGameCancelTip, () =>
		{
			SendGameCancelReq();
		}, () =>
		{
			m_gameInstance._0024yxc();
		});
	}

	private void OnDragItemBegin(HotSpringGameDragHandler p1)
	{
		if (p1.m_isTeaCup)
		{
			CanvasGroup component = m_mainCtrl.m_teaCupState.GetComponent<CanvasGroup>();
			component.alpha = 0f;
			component.interactable = false;
		}
	}

	private void OnDragItemEnd(HotSpringGameDragHandler p1)
	{
		if (p1.m_isTeaCup)
		{
			m_mainCtrl.RefreshBurnFinishedTeaCupUI(m_gameInstance.m_gameContext.m_hotSpringTeaBowl.m_finishTeaCup);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_currPipeLineCtx.m_isRuning)
		{
			return;
		}
		if (!m_isLoadedScene)
		{
			if (HotSpringGameSceneTask.Instance != null && !HotSpringGameSceneTask.m_isLoading)
			{
				if (!m_hasInvokeGuideEvent)
				{
					m_hasInvokeGuideEvent = true;
					Singleton<EventManager>.Instance._0024cOb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_HotSpring, m_gameInstance.m_gameContext.m_levelConfig.ID);
				}
				else if (!Singleton<GuideManager>.Instance.isGuiding)
				{
					m_isLoadedScene = true;
					TryStartGame();
				}
			}
		}
		else if (m_gameInstance != null && m_gameInstance.GameState == BlackJack.ProjectU.Common.Components.Base.HotSpringGame.GameState.Running && (bool)m_mainCtrl)
		{
			m_gameInstance._0024FXc(Time.deltaTime);
			m_mainCtrl.Tick();
		}
	}

	private void OnLoadSceneEnd(bool p1)
	{
		Debug.Log("OnLoadSceneEnd " + p1);
		if (!p1)
		{
			DebugUtility._0024WDb("Load HotSpringGameScene failed");
			return;
		}
		HotSpringGameSceneTask.Instance.RefreshActors(m_gameInstance.m_gameContext.m_charIdList);
		PlayUIProcess(m_mainCtrl.ShowRoundUI(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_gameInstance._0024Wxc(new StartGameCommand());
		});
	}

	private void HandleReturn(bool p1)
	{
		Action p2 = () =>
		{
			HotSpringGameSceneTask.HideScene(p1);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
			if (uITaskBase != null)
			{
				((FestivalSpUITask)uITaskBase).SetSceneActive(p1: true);
			}
			ReturnPrevUITask();
			if (p1)
			{
				Stop();
			}
			else
			{
				Pause();
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p2);
	}

	private void SendGameEndReq()
	{
		int levelId = m_gameInstance.m_gameContext.m_levelConfig.ID;
		int randomSeedId = m_gameInstance.m_gameContext.m_randomSeedId;
		HotSpringGameFinishGameReqNetTask netTask = new HotSpringGameFinishGameReqNetTask(levelId, randomSeedId, m_gameInstance.m_statisticInfo);
		netTask.Send((HotSpringGameFinishGameReqNetTask p1) =>
		{
			if (netTask.Result == 0)
			{
				m_mainCtrl.GameEnd((bool flag) =>
				{
					if (flag)
					{
						HotSpringGameResultUITask.StartUITask(levelId, m_gameInstance.m_statisticInfo, null, null, null, () =>
						{
							HandleReturn(p1: true);
						});
					}
				});
			}
			else
			{
				HandleReturn(p1: true);
			}
		});
	}

	private void SendGameCancelReq()
	{
		new HotSpringGameCancelReqNetTask().Send((HotSpringGameCancelReqNetTask p1) =>
		{
			HandleReturn(p1: true);
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Pleasure_1");
	}

	public void TryStartGame()
	{
		HotSpringGameSceneTask.Instance.RefreshActors(m_gameInstance.m_gameContext.m_charIdList);
		m_mainCtrl.RefreshAllUIByLogic();
		EnableUIInput(p1: false, p2: false);
		HotSpringGameSceneTask.Instance.PlayEnterGameTimeline(() =>
		{
			EnableUIInput(p1: true, p2: true);
			PlayUIProcess(m_mainCtrl.ShowRoundUI(), p2: true, (UIProcess p1, bool p2) =>
			{
				m_gameInstance._0024Wxc(new StartGameCommand());
			});
		});
	}

	private void SetLocalPosByWorldPos(RectTransform p1, Vector3 p2, Camera p3)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform component = p1.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		Vector3 position = p3.WorldToViewportPoint(p2);
		position.z = component.anchoredPosition3D.z;
		Vector3 position2 = uiSceneGroup1Camera.ViewportToWorldPoint(position);
		p1.position = position2;
		p1.localScale = Vector3.one;
	}

	private void HandleEvent(BlackJack.ProjectU.Common.Components.Base.HotSpringGame.Event p1)
	{
		Type type = p1.GetType();
		if (type == typeof(GameStartEvent))
		{
			OnGameStartEvent(p1 as GameStartEvent);
		}
		else if (type == typeof(GameEndEvent))
		{
			OnGameEndEvent(p1 as GameEndEvent);
		}
		else if (type == typeof(WishSpawnEvent))
		{
			OnWishSpawnEvent(p1 as WishSpawnEvent);
		}
		else if (type == typeof(WishCompleteEvent))
		{
			OnWishCompleteEvent(p1 as WishCompleteEvent);
		}
		else if (type == typeof(WishComboEndEvent))
		{
			OnWishComboEndEvent(p1 as WishComboEndEvent);
		}
		else if (type == typeof(LikeBubbleSpawnEvent))
		{
			OnLikeBubbleSpawnEvent(p1 as LikeBubbleSpawnEvent);
		}
		else if (type == typeof(LikeBubbleHideEvent))
		{
			OnLikeBubbleHideEvent(p1 as LikeBubbleHideEvent);
		}
		else if (type == typeof(LikeBubbleClickedEvent))
		{
			OnLikeBubbleClickedEvent(p1 as LikeBubbleClickedEvent);
		}
		else if (type == typeof(LikeBilityGetEvent))
		{
			OnLikeBilityGetEvent(p1 as LikeBilityGetEvent);
		}
		else if (type == typeof(SpaTimeStartEvent))
		{
			OnSpaTimeStartEvent(p1 as SpaTimeStartEvent);
		}
		else if (type == typeof(SpaTimeEndEvent))
		{
			OnSpaTimeEndEvent(p1 as SpaTimeEndEvent);
		}
		else if (type == typeof(GameTickSecondEvent))
		{
			OnGameTickSecondEvent(p1 as GameTickSecondEvent);
		}
		else if (type == typeof(TeaBurnFinishEvent))
		{
			OnTeaBurnFinishEvent(p1 as TeaBurnFinishEvent);
		}
		else if (type == typeof(GetScoreEvent))
		{
			OnGetScoreEvent(p1 as GetScoreEvent);
		}
		else if (type == typeof(AngerEvent))
		{
			OnAngerEvent(p1 as AngerEvent);
		}
		else if (type == typeof(TeaBurnStartEvent))
		{
			OnTeaBurnStartEvent(p1 as TeaBurnStartEvent);
		}
		else if (type == typeof(LikeBubbleFadeOutEvent))
		{
			OnLikeBubbleFadeOutEvent(p1 as LikeBubbleFadeOutEvent);
		}
		else
		{
			Debug.LogWarning($"Unhandled event type: {type}");
		}
	}

	private void OnGameStartEvent(GameStartEvent p1)
	{
		m_mainCtrl.RefreshAllUIByLogic();
		Debug.Log("OnGameStartEvent");
	}

	private void OnGameEndEvent(GameEndEvent p1)
	{
		Debug.Log("OnGameEndEvent");
		SendGameEndReq();
	}

	private void OnWishSpawnEvent(WishSpawnEvent p1)
	{
		int charId = p1.m_charId;
		HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(charId);
		if (!actor)
		{
			Debug.LogError($"actor is null charId:{charId}");
			return;
		}
		HotSpringGameWishTipUI hotSpringGameWishTipUI = m_mainCtrl.SpawnWishTipUI(charId);
		Transform hudRoot = actor.m_normalSceneActor.HudRoot;
		SetLocalPosByWorldPos(hotSpringGameWishTipUI.transform as RectTransform, hudRoot.position, HotSpringGameSceneTask.Instance.m_mainCamera);
	}

	private void OnWishCompleteEvent(WishCompleteEvent p1)
	{
		int charId = p1.m_charId;
		HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(charId);
		if (!actor)
		{
			Debug.LogError($"actor is null charId:{charId}");
			return;
		}
		HotSpringGameWishTipUI wishTipUIByCharId = m_mainCtrl.GetWishTipUIByCharId(charId);
		if (!wishTipUIByCharId)
		{
			Debug.LogError($"wishTipUI is null charId:{charId}");
			return;
		}
		actor.PlayAnimation(actor.CompleteWishAnim);
		wishTipUIByCharId.HandleWishComplete(p1.m_isCombo, p1.m_getScore, m_mainCtrl.m_wishTipPool);
	}

	private void OnWishComboEndEvent(WishComboEndEvent p1)
	{
		int charId = p1.m_charId;
		if (!HotSpringGameSceneTask.Instance.GetActor(charId))
		{
			Debug.LogError($"actor is null charId:{charId}");
			return;
		}
		HotSpringGameWishTipUI wishTipUIByCharId = m_mainCtrl.GetWishTipUIByCharId(charId);
		if (!wishTipUIByCharId)
		{
			Debug.LogError($"wishTipUI is null charId:{charId}");
		}
		else
		{
			wishTipUIByCharId.SwitchUIState(HotSpringGameWishTipUI.State.Require, p2: false);
		}
	}

	private void OnLikeBubbleSpawnEvent(LikeBubbleSpawnEvent p1)
	{
		LikeBubbleData likeBubbleData = m_gameInstance._0024JXc(p1.m_bubbleInstanceId);
		if (likeBubbleData == null)
		{
			Debug.LogError($"bubbleData is null instanceId:{p1.m_bubbleInstanceId}");
			return;
		}
		HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(likeBubbleData.m_charId);
		HotSpringGameHeartUI hotSpringGameHeartUI = m_mainCtrl.SpawnHeartUI(likeBubbleData.m_instanceId);
		hotSpringGameHeartUI.Init(likeBubbleData.m_instanceId, m_gameInstance);
		Transform hudRoot = actor.m_normalSceneActor.HudRoot;
		SetLocalPosByWorldPos(hotSpringGameHeartUI.transform as RectTransform, hudRoot.position, HotSpringGameSceneTask.Instance.m_mainCamera);
		int likeBubbleSpawnRadius = m_gameInstance.m_gameContext.m_gameConfig.LikeBubbleSpawnRadius;
		int likeBubbleSpawnCirclePosDelta = m_gameInstance.m_gameContext.m_gameConfig.LikeBubbleSpawnCirclePosDelta;
		Vector3 vector = new Vector3(UnityEngine.Random.Range(-likeBubbleSpawnRadius, likeBubbleSpawnRadius), UnityEngine.Random.Range(-likeBubbleSpawnRadius, likeBubbleSpawnRadius), 0f) + new Vector3(0f, likeBubbleSpawnCirclePosDelta, 0f);
		hotSpringGameHeartUI.transform.localPosition += vector;
		hotSpringGameHeartUI.SwitchBigOrSmallHeart(likeBubbleData.m_isBigLikeBubble);
	}

	private void OnLikeBubbleHideEvent(LikeBubbleHideEvent p1)
	{
		Debug.Log($"OnLikeBubbleHideEvent bubbleInstanceId:{p1.m_bubbleInstanceId}");
		if (!m_mainCtrl.GetHeartUIById(p1.m_bubbleInstanceId))
		{
			Debug.LogError($"heartUI is null instanceId:{p1.m_bubbleInstanceId}");
		}
		else
		{
			m_mainCtrl.ReleaseHeartUIToPool(p1.m_bubbleInstanceId);
		}
	}

	private void OnLikeBubbleClickedEvent(LikeBubbleClickedEvent p1)
	{
		int bubbleId = p1.m_bubbleInstanceId;
		HotSpringGameHeartUI heartUIById = m_mainCtrl.GetHeartUIById(bubbleId);
		if (!heartUIById)
		{
			Debug.LogError($"heartUI is null instanceId:{bubbleId}");
			return;
		}
		heartUIById.ShowOnClickAnim((bool flag) =>
		{
			m_mainCtrl.ReleaseHeartUIToPool(bubbleId);
		});
	}

	private void OnLikeBilityGetEvent(LikeBilityGetEvent p1)
	{
	}

	private void OnSpaTimeStartEvent(SpaTimeStartEvent p1)
	{
		HotSpringGameSceneTask.Instance.m_largeFogEfx.SetActiveSafely(p2: true);
		HotSpringGameSceneTask.Instance.m_smallFogEfx.SetActiveSafely(p2: false);
		m_mainCtrl.SwitchAndRefreshRightTopUI(p1: true);
		m_mainCtrl.HideAllWishUIOnSpaTimeStart();
		m_mainCtrl.n_spaTimeUIState.SetActiveSafely(p2: true);
		m_mainCtrl.n_spaTimeUIState.SetToUIStateExtra("Success");
		m_mainCtrl.ShowOrHideDesk(p1: false);
	}

	private void OnSpaTimeEndEvent(SpaTimeEndEvent p1)
	{
		HotSpringGameSceneTask.Instance.m_largeFogEfx.SetActiveSafely(p2: false);
		HotSpringGameSceneTask.Instance.m_smallFogEfx.SetActiveSafely(p2: true);
		m_mainCtrl.SwitchAndRefreshRightTopUI(p1: false);
		m_mainCtrl.n_spaTimeUIState.SetActiveSafely(p2: false);
		m_mainCtrl.ShowOrHideDesk(p1: true);
		foreach (HotSpringActor value in m_gameInstance.m_gameContext.m_actorDict.Values)
		{
			if (value.m_currentWishData.HasValue)
			{
				HotSpringGameActor actor = HotSpringGameSceneTask.Instance.GetActor(value.m_charId);
				if (!actor)
				{
					Debug.LogError($"actor is null charId:{value.m_charId}");
					break;
				}
				HotSpringGameWishTipUI hotSpringGameWishTipUI = m_mainCtrl.SpawnWishTipUI(value.m_charId);
				Transform hudRoot = actor.m_normalSceneActor.HudRoot;
				SetLocalPosByWorldPos(hotSpringGameWishTipUI.transform as RectTransform, hudRoot.position, HotSpringGameSceneTask.Instance.m_mainCamera);
			}
		}
	}

	private void OnGameTickSecondEvent(GameTickSecondEvent p1)
	{
		int p2 = Mathf.Max(m_gameInstance.m_gameContext.m_totalCanPlaySeconds - p1.m_costSeconds, 0);
		m_mainCtrl.RefreshLeftSecondsUI(p2);
	}

	private void OnTeaBurnFinishEvent(TeaBurnFinishEvent p1)
	{
		m_mainCtrl.RefreshTeaBowlUI();
		m_mainCtrl.RefreshBurnFinishedTeaCupUI(p1.m_finishTeaCup);
		if (m_mainCtrl.m_dragItemUI.gameObject.activeSelf && m_mainCtrl.m_dragItemUI.m_isTeaCup)
		{
			m_mainCtrl.m_dragItemUI.RefreshUI(HotSpringGameWishType.HotSpringGameWishType_Tea, p1.m_finishTeaCup.m_teaType, p3: true);
		}
	}

	private void OnGetScoreEvent(GetScoreEvent p1)
	{
		m_mainCtrl.RefreshCurrentScore((int)Math.Round((float)m_gameInstance.m_gameContext.m_currentTotalScore));
		bool p2 = m_gameInstance._0024jXc();
		m_mainCtrl.m_scoreTargetCompeleteObj.SetActiveSafely(p2);
		m_mainCtrl.SwitchAndRefreshRightTopUI(m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState);
	}

	private void OnAngerEvent(AngerEvent p1)
	{
		HotSpringGameWishTipUI wishTipUIByCharId = m_mainCtrl.GetWishTipUIByCharId(p1.m_charId);
		if (!wishTipUIByCharId)
		{
			Debug.LogError($"wishTipUI is null charId:{p1.m_charId}");
		}
		else
		{
			wishTipUIByCharId.HandleAngry();
		}
	}

	private void OnTeaBurnStartEvent(TeaBurnStartEvent p1)
	{
		m_mainCtrl.RefreshTeaBowlUI();
	}

	private void OnLikeBubbleFadeOutEvent(LikeBubbleFadeOutEvent p1)
	{
		HotSpringGameHeartUI heartUIById = m_mainCtrl.GetHeartUIById(p1.m_bubbleInstanceId);
		if ((bool)heartUIById)
		{
			heartUIById.ShowFadeOut();
		}
	}
}
