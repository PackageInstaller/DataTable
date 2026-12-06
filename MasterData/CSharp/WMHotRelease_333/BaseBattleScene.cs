using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class BaseBattleScene : WMBaseScene
{
	public Transform ShowUIBtn;

	protected MapData _mapData;

	protected string _mapId = "0";

	protected int _teamId;

	protected bool _isFirst;

	protected bool _haveWin;

	public bool FromVideo;

	protected string _teamUnitPos;

	private CallBackobject _onClick;

	private CallBackobject _onDrag;

	private CallBackobject _onBeginDrag;

	private CallBackobject _onEndDrag;

	public bool useMapVillage;

	private bool _complete;

	private GameObject _effects;

	private GameObject _environment;

	private GameObject _lightBake;

	public static BaseBattleScene inst { get; protected set; }

	public BattleVideoManager BattleVideoManager { get; protected set; }

	public BattleEventSystem battleEventSystem { get; protected set; }

	public UnitManager unitManager { get; protected set; }

	public BattleProbabilityNumManager probabilityNumManager { get; protected set; }

	public UnitSignCtrl unitSignCtrl { get; protected set; }

	public GameCtrl gameCtrl { get; protected set; }

	public MapCtrl mapCtrl { get; set; }

	public GameCamera cameraCtrl { get; protected set; }

	public SkillBuffRelationshipManager BuffRelationshipManager { get; protected set; }

	public BattleAudioManger GameBattleAudioManger { get; protected set; }

	public BattleStoryManager BattleStory { get; protected set; }

	public BattleEventTrigger BattleEventTrigger { get; protected set; }

	public BattleStatisticsCtrl BattleStatistics { get; protected set; }

	public BattleStarManager BattleStarManager { get; protected set; }

	public BaseBattleModeCtrl BattleModeCtrl { get; protected set; }

	public BattleMode Mode { get; protected set; }

	public BattleClickFilter ClickFilter { get; protected set; }

	public UnitShadowEffect UnitShadowEffect { get; protected set; }

	public UnitShadowGlitch UnitShadowGlitch { get; protected set; }

	public SkillShow SkillShow { get; protected set; }

	public SkillComponentManager SkillComponentManager { get; protected set; }

	public BattleDataPool BattleDataPool { get; protected set; }

	public QualityCheck[] qualityChecks { get; protected set; }

	public GameObject BlurUI { get; protected set; }

	public BlockSelectBoxCtrl blockSelectBoxCtrl { get; protected set; }

	public MapGridEdge mapGridEdge { get; protected set; }

	public BattleSubstituteCtrl battleSubstituteCtrl { get; protected set; }

	public UnitAnimGroup unitAnimGroup { get; set; }

	public BattleTimeScale battleTimeScale { get; protected set; }

	public BattleAutoCtrl battleAutoCtrl { get; protected set; }

	public UndoCtrl UndoCtrl { get; private set; }

	public MapData mapData
	{
		[CompilerGenerated]
		get
		{
			return _mapData;
		}
	}

	public static bool IsInBattle => inst != null;

	private void OnEnable()
	{
		GuestureCtrl.onPointClick = (GuestureCtrl.OnPointerClickEvent)Delegate.Combine(GuestureCtrl.onPointClick, new GuestureCtrl.OnPointerClickEvent(OnClick));
	}

	private void OnDisable()
	{
		GuestureCtrl.onPointClick = (GuestureCtrl.OnPointerClickEvent)Delegate.Remove(GuestureCtrl.onPointClick, new GuestureCtrl.OnPointerClickEvent(OnClick));
	}

	private void OnClick(PointerEventData eventData)
	{
		if (_onClick != null)
		{
			_onClick(eventData);
		}
	}

	public virtual void SetGuestureCtrlCallBack(CallBackobject click, CallBackobject beginDrag, CallBackobject drag, CallBackobject endDrag)
	{
		if (_onClick != null)
		{
			Debug.LogError("严重错误，之前的加的事件没销毁，检查战斗流程是否出错");
			return;
		}
		_onClick = click;
		_onDrag = drag;
		_onBeginDrag = beginDrag;
		_onEndDrag = endDrag;
	}

	public virtual void ClearGuestureCtrlCallBack()
	{
		_onClick = null;
		_onDrag = null;
		_onBeginDrag = null;
		_onEndDrag = null;
	}

	public override void OnSceneCreated()
	{
		base.OnSceneCreated();
		inst = this;
		_complete = false;
	}

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		WMResources.ClearCache(unloadUnusedAssets: true);
		Dictionary<string, object> dictionary = sceneData.objParam as Dictionary<string, object>;
		_mapId = dictionary.get_Item("mapId").ToString();
		_teamId = (int)dictionary.get_Item("teamId");
		object obj = dictionary.get_Item("teamUnitPos");
		if (obj == null)
		{
			_teamUnitPos = null;
		}
		else
		{
			_teamUnitPos = obj.ToString();
		}
		if (dictionary.ContainsKey("isFirst"))
		{
			_isFirst = bool.Parse(dictionary.get_Item("isFirst").ToString());
		}
		else
		{
			_isFirst = true;
		}
		if (dictionary.ContainsKey("haveWin"))
		{
			_haveWin = bool.Parse(dictionary.get_Item("haveWin").ToString());
		}
		else
		{
			_haveWin = false;
		}
		FromVideo = dictionary.ContainsKey("video");
		string videoPath = string.Empty;
		if (FromVideo)
		{
			_isFirst = false;
			_haveWin = true;
			videoPath = dictionary.get_Item("videoPath").ToString();
		}
		if (LocalPlayer.inst.model.playerID != null)
		{
			Cookie.SetPrivate("MapIsFirstBattle", _isFirst.ToString());
			Cookie.SetPrivate("MapHaveWinBattle", _haveWin.ToString());
		}
		_mapData = new MapData(_mapId);
		if (dictionary.ContainsKey("tryCards"))
		{
			string cards = dictionary.get_Item("tryCards").ToString();
			_mapData.GetTryCard(cards);
		}
		if (dictionary.ContainsKey("supportCard"))
		{
			_mapData.supportCard = dictionary.get_Item("supportCard") as CardBaseModel;
		}
		if (_mapData.type == MapType.BossChallenge)
		{
			if (dictionary.ContainsKey("bossId"))
			{
				_mapData.bossId = int.Parse(dictionary.get_Item("bossId").ToString());
			}
			if (dictionary.ContainsKey("bossShowCount"))
			{
				_mapData.bossShowCount = int.Parse(dictionary.get_Item("bossShowCount").ToString());
			}
			if (dictionary.ContainsKey("bossHighestScore"))
			{
				_mapData.bossHighestScore = int.Parse(dictionary.get_Item("bossHighestScore").ToString());
			}
		}
		BattleVideoManager = new BattleVideoManager();
		BattleVideoManager.Init(videoPath);
		SkillComponentManager = new SkillComponentManager();
		battleTimeScale = new BattleTimeScale();
		BattleDataPool = new BattleDataPool();
		ClickFilter = new BattleClickFilter();
		BuffRelationshipManager = new SkillBuffRelationshipManager();
		unitManager = new UnitManager();
		unitSignCtrl = new UnitSignCtrl();
		GameBattleAudioManger = new BattleAudioManger(_mapData.bgmName);
		battleEventSystem = new BattleEventSystem();
		UndoCtrl = new UndoCtrl();
		BattleStatistics = new BattleStatisticsCtrl();
		probabilityNumManager = new BattleProbabilityNumManager();
		cameraCtrl = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<GameCamera>();
		if (_mapData.useNewStarRules)
		{
			BattleStarManager = new BattleStarManager();
			BattleStarManager.Init(_mapData.starsConditionDic);
		}
		qualityChecks = gameObject.GetHotComponentsInChildren<QualityCheck>();
		UIRootCtrl.inst.Open3DCamera();
		BlurUI = gameObject.FindChild("Blur");
		StartCoroutine(LoadScene());
		BattleEventSystem.Inst.AddEventListener(92, OnStoryStart, this);
		BattleEventSystem.Inst.AddEventListener(93, OnStoryEnd, this);
	}

	private IEnumerator LoadScene()
	{
		float totalCostTick = WMUtils.Tick;
		LoadingCommon loading = LoadingCommon.Show(_mapData, _teamId);
		while (!loading.IsFadeFinish)
		{
			yield return new WaitForEndOfFrame();
		}
		string sceneName = _mapData.artConfigId;
		float beginTick = WMUtils.Tick;
		WMResources.LoadSceneAB("Scenes/MapScenes/num/num.unity".Replace("num", sceneName));
		_mapData.scenePath = sceneName;
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		if (asyncLoad == null)
		{
			loading.Destroy();
			Debug.LogError("not find scene: " + sceneName);
			WMSceneManager.inst.Forward(Scenes.MainScene);
			yield break;
		}
		loading.InitNextBaseProgress(0.8f);
		while (!asyncLoad.isDone)
		{
			yield return new WaitForEndOfFrame();
		}
		if (AppOptions.inst.showLoadTime)
		{
			Debug.LogError("场景（" + sceneName + "）创建耗时：" + ((float)WMUtils.Tick - beginTick) + " ms");
		}
		yield return new WaitForEndOfFrame();
		mapCtrl = GameObject.Find("Map").gameObject.RequireHotComponent<MapCtrl>();
		mapCtrl.Init(_mapData, useMapVillage);
		battleAutoCtrl = new BattleAutoCtrl();
		UnitShadowEffect = UnitShadowEffect.Create(mapCtrl.transform);
		UnitShadowGlitch = UnitShadowEffect.gameObject.GetHotComponent<UnitShadowGlitch>();
		SkillShow = new SkillShow();
		mapGridEdge = new MapGridEdge();
		BattleGridEffectHandler.inst.Init();
		yield return new WaitForEndOfFrame();
		gameCtrl = new GameCtrl(_mapData);
		UnitsFrameLoader unitsFrameLoader = gameCtrl.CreateUnitsInMapV2(_teamId, _teamUnitPos, _mapData.recommendLevel, _mapData.recommendElite);
		while (!unitsFrameLoader.totalFinish)
		{
			yield return new WaitForEndOfFrame();
		}
		HotBehaviour.Destroy(unitsFrameLoader.hotRef);
		yield return new WaitForEndOfFrame();
		RoleEffectPool.inst.PreLoadEffect();
		FrameLoader frameLoader = new RoleTimelinePreload().Preload();
		while (!frameLoader.finish)
		{
			yield return new WaitForEndOfFrame();
		}
		HotBehaviour.Destroy(frameLoader.hotRef);
		yield return new WaitForEndOfFrame();
		cameraCtrl.Init();
		MapGridLayout.inst.LoadGridMobilityCost();
		EffectAnchorUtils.Init();
		MapRender.LoadRender(_mapData.artConfigId, sceneName, !useMapVillage);
		if (BattleUI.inst != null)
		{
			HotBehaviour.DestroyImmediate(BattleUI.inst.gameObject);
		}
		Common.InitFullRect(LogicUtils.AddGameObjectChild(base.transform, "ScenePrefabs/Battle/BattleUI/BattleUI", -1, string.Empty).transform);
		blockSelectBoxCtrl = BlockSelectBoxCtrl.Create(GetUIAnchor());
		Transform battleUITransform = BattleUI.inst.transform;
		for (int i = 0; i < Define.NeedPreloadUIs.Length; i++)
		{
			Transform transform = Common.AddChild(battleUITransform, Define.NeedPreloadUIs[i]);
			HotBehaviour.Destroy(transform.gameObject);
		}
		yield return new WaitForEndOfFrame();
		float unitInitTick = WMUtils.Tick;
		int totalCount = UnitManager.Inst.DicUnits.Count;
		int finishedCount = 0;
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			dicUnit.Value.InitOnMapLoadFinished();
			int num;
			finishedCount = (num = finishedCount + 1);
			float progress = (float)num * 1f / (float)totalCount;
			if ((float)WMUtils.Tick - unitInitTick > Define.LoadPerFrameCost)
			{
				unitInitTick = WMUtils.Tick;
				yield return new WaitForEndOfFrame();
			}
		}
		yield return new WaitForEndOfFrame();
		BattleUI.inst.AfterGameCtrlLoad();
		BattleEventTrigger = new BattleEventTrigger();
		BattleStory = new BattleStoryManager(_mapId);
		Mode = _mapData.battleMode;
		BattleModeCtrl = Activator.CreateInstance(Type.GetType(Mode.ToString() + "ModeCtrl")) as BaseBattleModeCtrl;
		battleSubstituteCtrl = new BattleSubstituteCtrl();
		_effects = GameObject.Find("Effects");
		_environment = GameObject.Find("Environment");
		_lightBake = GameObject.Find("LightBake");
		ShowUIBtn.SetAsLastSibling();
		if (!GameCtrl.IsTestModel())
		{
			ShowUIBtn.gameObject.SetActive(value: false);
		}
		loading.SetProgress(1f);
		loading.LoadFinish(() =>
		{
			List<BattleStateType> stateList = BattleModeCtrl.StateList;
			for (int j = 0; j < stateList.Count; j++)
			{
				GameCtrl.inst.AddStateToQueue(stateList.get_Item(j), null);
			}
			GameCtrl.inst.StartLoop();
			if (NodeMapInfoPanelCtrl._mapConfig == null || NodeMapInfoPanelCtrl._mapConfig.get_Item("before_battle_story") == "-1" || NodeMapInfoPanelCtrl._mapConfig.get_Item("before_battle_story") == null || !_isFirst)
			{
				GameBattleAudioManger.PlayBGM();
				GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.Weather, (int)mapData.weather);
			}
		});
	}

	private void OnDestroy()
	{
		if (!_complete && WMUtilPlatform.IsEditor)
		{
			OnBattleComplete();
		}
	}

	public virtual void OnBattleComplete()
	{
		_complete = true;
		unitManager.DisableSkillAndBuff();
		BattleGridEffectHandler.inst.DisableGridEffect();
		unitAnimGroup?.Clear();
		unitAnimGroup = null;
		UndoCtrl.Clear();
		battleSubstituteCtrl.DestroySelf();
		BattleModeCtrl.OnDestroy();
		BattleStory.OnDestroy();
		BattleEventTrigger.OnDestroy();
		BattleUI.inst.BeforDestroy();
		gameCtrl.OnDestroy();
		BattleGridEffectHandler.inst.Clear();
		battleAutoCtrl.Clear();
		mapGridEdge.Clear();
		unitManager.ClearUnitSkillAndBuffBeforeDestroy();
		mapCtrl.DestroyMap();
		mapCtrl = null;
		cameraCtrl.Clear();
		cameraCtrl.SetUIParam();
		BattleStatistics.Destroy();
		BattleStarManager?.Clear();
		probabilityNumManager.OnDestroy();
		battleEventSystem.Clear();
		battleEventSystem = null;
		GameBattleAudioManger.OnDestroy();
		unitSignCtrl = null;
		unitManager.OnDestroy();
		BuffRelationshipManager.OnDestroy();
		ClickFilter.Clear();
		battleTimeScale.Clear();
		BattleDataPool.OnDestroy();
		SkillComponentManager.OnDestroy();
		BattleVideoManager.Clear();
		GuidePointerCtrl.Inst.Reset();
		UnitAnimCtrl.ClearClipCache();
		HotQualitySetting.SetScreenSize(needHighResolution: true);
		UIRootCtrl.inst.Close3DCamera();
		qualityChecks = null;
		_effects = null;
		_environment = null;
		_lightBake = null;
	}

	public override void OnSceneWillDestroy()
	{
		base.OnSceneWillDestroy();
		GameAudioManger.Inst.PlayBGM();
		inst = null;
	}

	public virtual Transform GetUIAnchor()
	{
		return BattleUI.inst.mapUIAnchor;
	}

	public void OnStoryStart(int id, IParam param)
	{
		SetActive(active: false);
	}

	public void OnStoryEnd(int id, IParam param)
	{
		SetActive(active: true);
	}

	private void SetActive(bool active)
	{
		MapCtrl.inst.gameObject.SetActive(active);
		MapGridLayout.inst.gameObject.SetActive(active);
		SetSceneAnchorActive(_effects, active);
		SetSceneAnchorActive(_environment, active);
		SetSceneAnchorActive(_lightBake, active);
		if (active)
		{
			BlurUI.SetActive(HotQualitySetting.CurQualityLevel == QualityLevel.High);
		}
		else
		{
			BlurUI.SetActive(value: false);
		}
	}

	private void SetSceneAnchorActive(GameObject anchor, bool active)
	{
		if (anchor != null)
		{
			anchor.SetActive(active);
		}
	}

	public bool IsNewplayerMap()
	{
		return Mode == BattleMode.NewBeginnerGuide001 || Mode == BattleMode.NewBeginnerGuide002 || Mode == BattleMode.NewBeginnerGuide003 || Mode == BattleMode.NewBeginnerGuide004;
	}
}
