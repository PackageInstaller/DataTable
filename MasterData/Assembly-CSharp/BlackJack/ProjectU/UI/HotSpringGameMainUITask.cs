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

public class HotSpringGameMainUITask(string _1) : UITask(typeof(HotSpringGameMainUITask).Name)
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

	public static HotSpringGameMainUITask StartUITask(UIIntent _1, GameInstance _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(HotSpringGameMainUITask).Name);
		uIIntentReturnable.SetParam("gameInstance", _1);
		HotSpringGameSceneTask.ShowScene(null);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as HotSpringGameMainUITask;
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

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.HotSpringGame, _1: true);
		HotSpringGameSceneTask.HideScene(_1: true);
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.HotSpringGame, _1: true);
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
		Singleton<EventManager>.Instance._0024nNb<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemBegin, OnDragItemBegin);
		Singleton<EventManager>.Instance._0024nNb<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemEnd, OnDragItemEnd);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024PNb<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemBegin, OnDragItemBegin);
		Singleton<EventManager>.Instance._0024PNb<HotSpringGameDragHandler>(EventID.HotSpringGameDragItemEnd, OnDragItemEnd);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetGameInstance(m_gameInstance);
			m_mainCtrl.InitDragArea();
			m_mainCtrl.RefreshAllUIByLogic();
			PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_gameInstance = uIIntentCustom.GetClassParam<GameInstance>("gameInstance");
			m_gameInstance.OnEventPublish -= HandleEvent;
			m_gameInstance.OnEventPublish += HandleEvent;
		}
		m_isLoadedScene = false;
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.HotSpringGame, _1: false);
	}

	private void OnBackBtnCLick(UIControllerBase _1)
	{
		m_gameInstance._0024Gsc();
		MessageBox.Show(StringTableId.StringTableId_HotSpringGameCancelTip, () =>
		{
			SendGameCancelReq();
		}, () =>
		{
			m_gameInstance._0024hsc();
		});
	}

	private void OnDragItemBegin(HotSpringGameDragHandler _1)
	{
		if (_1.m_isTeaCup)
		{
			CanvasGroup component = m_mainCtrl.m_teaCupState.GetComponent<CanvasGroup>();
			component.alpha = 0f;
			component.interactable = false;
		}
	}

	private void OnDragItemEnd(HotSpringGameDragHandler _1)
	{
		if (_1.m_isTeaCup)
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
					Singleton<EventManager>.Instance._0024SNb(EventID.CustomGameGuideTrigger, GameFunctionType.GameFunctionType_HotSpring, m_gameInstance.m_gameContext.m_levelConfig.ID);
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
			m_gameInstance._0024Osc(Time.deltaTime);
			m_mainCtrl.Tick();
		}
	}

	private void OnLoadSceneEnd(bool _1)
	{
		Debug.Log("OnLoadSceneEnd " + _1);
		if (!_1)
		{
			DebugUtility._0024Pdb("Load HotSpringGameScene failed");
			return;
		}
		HotSpringGameSceneTask.Instance.RefreshActors(m_gameInstance.m_gameContext.m_charIdList);
		PlayUIProcess(m_mainCtrl.ShowRoundUI(), _1: true, delegate
		{
			m_gameInstance._0024Fsc(new StartGameCommand());
		});
	}

	private void HandleReturn(bool _1)
	{
		Action action = () =>
		{
			HotSpringGameSceneTask.HideScene(_1);
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FestivalSpUITask).Name);
			if (uITaskBase != null)
			{
				((FestivalSpUITask)uITaskBase).SetSceneActive(_1: true);
			}
			ReturnPrevUITask();
			if (_1)
			{
				Stop();
			}
			else
			{
				Pause();
			}
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(action);
	}

	private void SendGameEndReq()
	{
		int levelId = m_gameInstance.m_gameContext.m_levelConfig.ID;
		int randomSeedId = m_gameInstance.m_gameContext.m_randomSeedId;
		HotSpringGameFinishGameReqNetTask netTask = new HotSpringGameFinishGameReqNetTask(levelId, randomSeedId, m_gameInstance.m_statisticInfo);
		netTask.Send(delegate
		{
			if (netTask.Result == 0)
			{
				m_mainCtrl.GameEnd((bool flag) =>
				{
					if (flag)
					{
						HotSpringGameResultUITask.StartUITask(levelId, m_gameInstance.m_statisticInfo, null, null, null, () =>
						{
							HandleReturn(_1: true);
						});
					}
				});
			}
			else
			{
				HandleReturn(_1: true);
			}
		});
	}

	private void SendGameCancelReq()
	{
		new HotSpringGameCancelReqNetTask().Send(delegate
		{
			HandleReturn(_1: true);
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
		EnableUIInput(false, false);
		HotSpringGameSceneTask.Instance.PlayEnterGameTimeline(() =>
		{
			EnableUIInput(true, true);
			PlayUIProcess(m_mainCtrl.ShowRoundUI(), _1: true, delegate
			{
				m_gameInstance._0024Fsc(new StartGameCommand());
			});
		});
	}

	private void SetLocalPosByWorldPos(RectTransform _1, Vector3 _1, Camera _1)
	{
		Camera uiSceneGroup1Camera = SceneManager.Instance.m_uiSceneGroup1Camera;
		RectTransform component = _1.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		Vector3 position = _1.WorldToViewportPoint(_1);
		position.z = component.anchoredPosition3D.z;
		Vector3 position2 = uiSceneGroup1Camera.ViewportToWorldPoint(position);
		_1.position = position2;
		_1.localScale = Vector3.one;
	}

	private void HandleEvent(BlackJack.ProjectU.Common.Components.Base.HotSpringGame.Event _1)
	{
		Type type = _1.GetType();
		if (type == typeof(GameStartEvent))
		{
			OnGameStartEvent(_1 as GameStartEvent);
		}
		else if (type == typeof(GameEndEvent))
		{
			OnGameEndEvent(_1 as GameEndEvent);
		}
		else if (type == typeof(WishSpawnEvent))
		{
			OnWishSpawnEvent(_1 as WishSpawnEvent);
		}
		else if (type == typeof(WishCompleteEvent))
		{
			OnWishCompleteEvent(_1 as WishCompleteEvent);
		}
		else if (type == typeof(WishComboEndEvent))
		{
			OnWishComboEndEvent(_1 as WishComboEndEvent);
		}
		else if (type == typeof(LikeBubbleSpawnEvent))
		{
			OnLikeBubbleSpawnEvent(_1 as LikeBubbleSpawnEvent);
		}
		else if (type == typeof(LikeBubbleHideEvent))
		{
			OnLikeBubbleHideEvent(_1 as LikeBubbleHideEvent);
		}
		else if (type == typeof(LikeBubbleClickedEvent))
		{
			OnLikeBubbleClickedEvent(_1 as LikeBubbleClickedEvent);
		}
		else if (type == typeof(LikeBilityGetEvent))
		{
			OnLikeBilityGetEvent(_1 as LikeBilityGetEvent);
		}
		else if (type == typeof(SpaTimeStartEvent))
		{
			OnSpaTimeStartEvent(_1 as SpaTimeStartEvent);
		}
		else if (type == typeof(SpaTimeEndEvent))
		{
			OnSpaTimeEndEvent(_1 as SpaTimeEndEvent);
		}
		else if (type == typeof(GameTickSecondEvent))
		{
			OnGameTickSecondEvent(_1 as GameTickSecondEvent);
		}
		else if (type == typeof(TeaBurnFinishEvent))
		{
			OnTeaBurnFinishEvent(_1 as TeaBurnFinishEvent);
		}
		else if (type == typeof(GetScoreEvent))
		{
			OnGetScoreEvent(_1 as GetScoreEvent);
		}
		else if (type == typeof(AngerEvent))
		{
			OnAngerEvent(_1 as AngerEvent);
		}
		else if (type == typeof(TeaBurnStartEvent))
		{
			OnTeaBurnStartEvent(_1 as TeaBurnStartEvent);
		}
		else if (type == typeof(LikeBubbleFadeOutEvent))
		{
			OnLikeBubbleFadeOutEvent(_1 as LikeBubbleFadeOutEvent);
		}
		else
		{
			Debug.LogWarning($"Unhandled event type: {type}");
		}
	}

	private void OnGameStartEvent(GameStartEvent _1)
	{
		m_mainCtrl.RefreshAllUIByLogic();
		Debug.Log("OnGameStartEvent");
	}

	private void OnGameEndEvent(GameEndEvent _1)
	{
		Debug.Log("OnGameEndEvent");
		SendGameEndReq();
	}

	private void OnWishSpawnEvent(WishSpawnEvent _1)
	{
		int charId = _1.m_charId;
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

	private void OnWishCompleteEvent(WishCompleteEvent _1)
	{
		int charId = _1.m_charId;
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
		wishTipUIByCharId.HandleWishComplete(_1.m_isCombo, _1.m_getScore, m_mainCtrl.m_wishTipPool);
	}

	private void OnWishComboEndEvent(WishComboEndEvent _1)
	{
		int charId = _1.m_charId;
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
			wishTipUIByCharId.SwitchUIState(HotSpringGameWishTipUI.State.Require, _1: false);
		}
	}

	private void OnLikeBubbleSpawnEvent(LikeBubbleSpawnEvent _1)
	{
		LikeBubbleData likeBubbleData = m_gameInstance._0024Ssc(_1.m_bubbleInstanceId);
		if (likeBubbleData == null)
		{
			Debug.LogError($"bubbleData is null instanceId:{_1.m_bubbleInstanceId}");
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

	private void OnLikeBubbleHideEvent(LikeBubbleHideEvent _1)
	{
		Debug.Log($"OnLikeBubbleHideEvent bubbleInstanceId:{_1.m_bubbleInstanceId}");
		if (!m_mainCtrl.GetHeartUIById(_1.m_bubbleInstanceId))
		{
			Debug.LogError($"heartUI is null instanceId:{_1.m_bubbleInstanceId}");
		}
		else
		{
			m_mainCtrl.ReleaseHeartUIToPool(_1.m_bubbleInstanceId);
		}
	}

	private void OnLikeBubbleClickedEvent(LikeBubbleClickedEvent _1)
	{
		int bubbleId = _1.m_bubbleInstanceId;
		HotSpringGameHeartUI heartUIById = m_mainCtrl.GetHeartUIById(bubbleId);
		if (!heartUIById)
		{
			Debug.LogError($"heartUI is null instanceId:{bubbleId}");
			return;
		}
		heartUIById.ShowOnClickAnim(delegate
		{
			m_mainCtrl.ReleaseHeartUIToPool(bubbleId);
		});
	}

	private void OnLikeBilityGetEvent(LikeBilityGetEvent _1)
	{
	}

	private void OnSpaTimeStartEvent(SpaTimeStartEvent _1)
	{
		HotSpringGameSceneTask.Instance.m_largeFogEfx.SetActiveSafely(_1: true);
		HotSpringGameSceneTask.Instance.m_smallFogEfx.SetActiveSafely(_1: false);
		m_mainCtrl.SwitchAndRefreshRightTopUI(_1: true);
		m_mainCtrl.HideAllWishUIOnSpaTimeStart();
		m_mainCtrl.n_spaTimeUIState.SetActiveSafely(_1: true);
		m_mainCtrl.n_spaTimeUIState.SetToUIStateExtra("Success");
		m_mainCtrl.ShowOrHideDesk(_1: false);
	}

	private void OnSpaTimeEndEvent(SpaTimeEndEvent _1)
	{
		HotSpringGameSceneTask.Instance.m_largeFogEfx.SetActiveSafely(_1: false);
		HotSpringGameSceneTask.Instance.m_smallFogEfx.SetActiveSafely(_1: true);
		m_mainCtrl.SwitchAndRefreshRightTopUI(_1: false);
		m_mainCtrl.n_spaTimeUIState.SetActiveSafely(_1: false);
		m_mainCtrl.ShowOrHideDesk(_1: true);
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

	private void OnGameTickSecondEvent(GameTickSecondEvent _1)
	{
		int num = Mathf.Max(m_gameInstance.m_gameContext.m_totalCanPlaySeconds - _1.m_costSeconds, 0);
		m_mainCtrl.RefreshLeftSecondsUI(num);
	}

	private void OnTeaBurnFinishEvent(TeaBurnFinishEvent _1)
	{
		m_mainCtrl.RefreshTeaBowlUI();
		m_mainCtrl.RefreshBurnFinishedTeaCupUI(_1.m_finishTeaCup);
		if (m_mainCtrl.m_dragItemUI.gameObject.activeSelf && m_mainCtrl.m_dragItemUI.m_isTeaCup)
		{
			m_mainCtrl.m_dragItemUI.RefreshUI(HotSpringGameWishType.HotSpringGameWishType_Tea, _1.m_finishTeaCup.m_teaType, _1: true);
		}
	}

	private void OnGetScoreEvent(GetScoreEvent _1)
	{
		m_mainCtrl.RefreshCurrentScore((int)Math.Round((float)m_gameInstance.m_gameContext.m_currentTotalScore));
		bool flag = m_gameInstance._0024ssc();
		m_mainCtrl.m_scoreTargetCompeleteObj.SetActiveSafely(flag);
		m_mainCtrl.SwitchAndRefreshRightTopUI(m_gameInstance.m_gameContext.m_spaTimeStateData.m_isInSpaTimeState);
	}

	private void OnAngerEvent(AngerEvent _1)
	{
		HotSpringGameWishTipUI wishTipUIByCharId = m_mainCtrl.GetWishTipUIByCharId(_1.m_charId);
		if (!wishTipUIByCharId)
		{
			Debug.LogError($"wishTipUI is null charId:{_1.m_charId}");
		}
		else
		{
			wishTipUIByCharId.HandleAngry();
		}
	}

	private void OnTeaBurnStartEvent(TeaBurnStartEvent _1)
	{
		m_mainCtrl.RefreshTeaBowlUI();
	}

	private void OnLikeBubbleFadeOutEvent(LikeBubbleFadeOutEvent _1)
	{
		HotSpringGameHeartUI heartUIById = m_mainCtrl.GetHeartUIById(_1.m_bubbleInstanceId);
		if ((bool)heartUIById)
		{
			heartUIById.ShowFadeOut();
		}
	}
}
