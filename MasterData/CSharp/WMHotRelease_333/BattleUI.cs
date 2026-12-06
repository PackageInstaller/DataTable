using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleUI : HotBehaviour, ITrigger
{
	public GameObject finishUI;

	public Text startBattleBtnLabel;

	public HotBehaviourTrigger btnClickStartBattle;

	public Transform mapUIAnchor;

	public Transform mapUIAnchor_damageValue;

	public Transform FieldUIAnchor;

	public GameObject BeforeBattleUIAnchor;

	public Transform ClickBlankBackToBattleTip;

	public Transform RoundTipParent;

	public Text RoundCount;

	public Text EnemyCount;

	public Text TowerCount;

	public GameObject TowerCountAnchor;

	public GameObject TestGrid;

	public Text TestMapNumber;

	public GameObject LeftSelectUnitTipParent;

	public GameObject RightSelectUnitTipParent;

	public RectTransform CharaterIcons;

	public RectTransform ChangeTips;

	public RectTransform FriendIcons;

	public Image DengerousBtnImg;

	public Text InBattleNum;

	public Transform battleStartEffectAnchor;

	public RectTransform ConditionBG;

	public Text ConditionDesc;

	public Button Tip;

	private BattleUIRoundTip _roundTip;

	private BattleUITurnTip _turnTip;

	private BFTipValuePool _tipValuePool;

	public BattleUnitIcons battleUnitIconManager;

	public UndoAnim undoAnim;

	public SkillCutinCtrl skillCutinCtrl;

	public BattleGridEffectPreviewCtrl battleGridEffectPreviewCtrl;

	private BattleSettingV2Ctrl _battleSettingCtrl;

	private bool _isEnemyCountInf;

	private string _maxRoundStr;

	private TestSettingBase _battleDebugUI;

	public BattleWeatherPanelCtrl WeatherPanel;

	public GameObject ClickMask;

	public RectTransform WeatherMask;

	public Text TestTimelineSkillOpen;

	public GameObject ConditionButton;

	public GameObject[] ConditionLines;

	public BattleConditionCtrl ConditionPanel;

	public GameObject BossChanllengeScorePanelAnthor;

	public GameObject AdvanceWarsPauseBtn;

	public GameObject BackCardGroupBtn;

	private IReadOnlyDictionary<string, string> _mapConfig;

	private bool _isFirstAfterLoad = true;

	public CanvasGroup uiGroup;

	public CanvasGroup FieldUIAnchorGroup;

	private bool _isShowDengerous;

	private CallBackVoid _onClickContinueBattle;

	private int _getWZDCount;

	private int _wzdTotalCount;

	public GameObject speedBtnAnchor;

	public Text speedText;

	private Transform _btnSpeedAnchor;

	private GameObject _speedEffect;

	public Transform AutoParentPanel;

	public GameObject BtnAutoBattle;

	private Transform _autoIconTs;

	public Text autoBattleText;

	private bool _isAuto;

	private AutoBattleState _autoBattleState;

	private GameObject _autoEffect;

	private BattleMonsterInfoMiniCtrl _battleMonsterInfoMiniCtrl;

	private bool _hideMonsterInfoMini;

	private GameObject _skillReadyUIEff;

	private GameObject _skillUIEff;

	public Transform topLeftAnchor;

	private List<Graphic> _leftTopUIs;

	public GameObject battleMaskAdjustAnchor;

	public GameObject darkSliderAnchor;

	public Slider mapGridDarkSlider;

	public Slider unitDarkSlider;

	public Slider dengerousDarkSlider;

	public InputField mapGridDarkInput;

	public InputField unitDarkInput;

	public InputField dengerousDarkInput;

	public GameObject undoBtn;

	public Text undoCountText;

	public BattleSkillTipCtrl_Self battleSkillTipCtrl_Self { get; protected set; }

	public BattleSkillTipCtrl_Enemy battleSkillTipCtrl_Enemy { get; protected set; }

	public BattleUITurnTip turnTip
	{
		[CompilerGenerated]
		get
		{
			return _turnTip;
		}
	}

	public BFTipValuePool tipValuePool
	{
		[CompilerGenerated]
		get
		{
			return _tipValuePool;
		}
	}

	public BattleUISelectUnitAnimCtrl SelectUnitUIAnim { get; } = new BattleUISelectUnitAnimCtrl();

	public string MaxEnemyCount { get; private set; } = "0";

	public string MaxTowerCount { get; private set; } = "0";

	public int SelfDefeatCount { get; private set; }

	public int EnemyDefeatCount { get; private set; }

	public ElementsClickFeedBack elementsClickFeedBack { get; protected set; }

	public static BattleUI inst { get; private set; }

	public TestSettingBase battleDebugUI
	{
		[CompilerGenerated]
		get
		{
			return _battleDebugUI;
		}
	}

	public ReShaDecisionPanelCtrl ReShaDecisionPanelCtrl { get; set; }

	private void Awake()
	{
		inst = this;
	}

	private void Start()
	{
		if (!GameCtrl.IsTestModel())
		{
			battleMaskAdjustAnchor.SetActive(value: false);
		}
		else
		{
			darkSliderAnchor.SetActive(value: false);
		}
		BeforeBattleUIAnchor.SetActive(value: false);
		_roundTip = BattleUIRoundTip.GetRoundTip(RoundTipParent, null);
		_turnTip = BattleUITurnTip.GetTurnTip(RoundTipParent);
		_tipValuePool = new BFTipValuePool();
		_tipValuePool.PreLoad(1);
		UpdataMaxRound();
		SelectUnitUIAnim.Init(gameObject);
		uiGroup.alpha = 0f;
		uiGroup.blocksRaycasts = false;
		SetRoundCountText(0);
		Common.AddChild(battleStartEffectAnchor, "Effect/UIEffect/tishi_kaishi.prefab");
		ConditionDesc.text = MapCtrl.inst.mapData.desc;
		ConditionBG.sizeDelta = new Vector2(ConditionDesc.preferredWidth + 41f, ConditionBG.sizeDelta.y);
		WeatherPanel.Init(MapCtrl.inst.mapData);
		ClickMask.SetActive(value: false);
		if (GameCtrl.IsTestModel())
		{
			_battleDebugUI = Activator.CreateInstance(Type.GetType("BattleDebugUI")) as TestSettingBase;
			_battleDebugUI.Show(transform);
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("BattleTestUI")) as TestSettingBase;
			TestGrid = testSettingBase.Show(transform);
			TestMapNumber = TestGrid.FindChild("MapNumber").GetComponent<Text>();
			TestMapNumber.text = MapCtrl.inst.mapData.mapNum + "\n" + MapCtrl.inst.mapData.id;
			TestTimelineSkillOpen = TestGrid.FindChild("BtnOpenTimelineSkill").GetComponentInChildren<Text>();
			TestTimelineSkillOpen.text = ((!TimelineSkill.testOpenTimelineSkill) ? "开启\n技能表演" : "关闭\n技能表演");
			TestGrid.SetActive(value: true);
		}
		skillCutinCtrl = new SkillCutinCtrl();
		battleGridEffectPreviewCtrl = BattleGridEffectPreviewCtrl.Create(transform);
		_mapConfig = LogicCache.GetMapsDicByKey(MapCtrl.inst.mapData.id);
		if (_mapConfig.ContainsKey("first_need_guide") && _mapConfig.get_Item("first_need_guide") != string.Empty)
		{
			Tip.gameObject.SetActive(value: true);
		}
		ConditionButton.gameObject.SetActive(LocalPlayer.inst.model.playerID != null);
		ConditionPanel.Init(MapCtrl.inst.mapData);
		List<bool> starsRecord = MapData.starsRecord;
		for (int i = 0; i < ConditionLines.Length && starsRecord.Count > i; i++)
		{
			ConditionLines[i].SetActive(starsRecord.get_Item(i));
		}
		battleSkillTipCtrl_Self = BattleSkillTipCtrl_Self.Create(transform);
		battleSkillTipCtrl_Enemy = BattleSkillTipCtrl_Enemy.Create(transform);
		InitSpeed();
		BtnAutoBattle.SetActive(value: false);
		InitUndoBtn();
		BattleEventSystem.Inst.AddEventListener(-2, OnUndo, this);
		BattleEventSystem.Inst.AddEventListener(-1, OnRecord, this);
	}

	public void RefreshInfo(int order)
	{
		int num = order - 1;
		ConditionLines[num].SetActive(value: true);
	}

	public void UndoRefreshInfo(int order)
	{
		int num = order - 1;
		ConditionLines[num].SetActive(value: false);
	}

	public void Noviceguidance()
	{
		if (_mapConfig.ContainsKey("first_need_guide") && !string.IsNullOrEmpty(_mapConfig.get_Item("first_need_guide")))
		{
			string[] array = _mapConfig.get_Item("first_need_guide").Split(':');
			if (array.Length == 2)
			{
				GuideDictionaryDialogCtrl dialog = GuideDictionaryDialogCtrl.GetDialog();
				dialog.Init((GuideDictionaryType)int.Parse(array[0]), null, int.Parse(array[1]));
			}
		}
		else
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("该关卡没有提示"));
		}
	}

	private void MapCondition()
	{
	}

	public void UpdataMaxRound()
	{
		_maxRoundStr = RoundManager.inst.MaxRound.ToString();
		if (RoundManager.inst.MaxRound == 0)
		{
			_maxRoundStr = "∞";
		}
	}

	public void AfterGameCtrlLoad()
	{
		bool active = GameCtrl.inst.MapInfo.fixedCardModes.Count < GameCtrl.inst.MapInfo.limitUnitCount;
		BackCardGroupBtn.SetActive(active);
		if (!_isFirstAfterLoad)
		{
			BeforeBattleUIAnchor.SetActive(value: true);
			return;
		}
		_isFirstAfterLoad = false;
		battleUnitIconManager = new BattleUnitIcons(CharaterIcons, FriendIcons);
		BeforeBattleUIAnchor.SetActive(value: true);
		ShowUnitNumBeforeBattle();
		ChangeTips.sizeDelta = new Vector2(ChangeTips.GetChild(0).GetComponent<Text>().preferredWidth + 20f, ChangeTips.sizeDelta.y);
		List<int> list = MapCtrl.inst.mapData.WZDIdGet();
		_wzdTotalCount = list.Count;
		_getWZDCount = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (MapData.wzdServerRecord.Contains(list.get_Item(i)))
			{
				_getWZDCount++;
			}
		}
		UpdateWZDCount();
	}

	private void OnEnable()
	{
		BattleEventSystem.Inst.AddEventListener(4, OnArmyDead, this);
		BattleEventSystem.Inst.AddEventListener(30, OnAllUnitsDiplayFinish, this);
		mapGridDarkInput.onEndEdit.AddListener(OnMapGridDarkInputEnd);
		unitDarkInput.onEndEdit.AddListener(OnUnitDarkInputEnd);
		dengerousDarkInput.onEndEdit.AddListener(OnDengerousDarkInputEnd);
		if (BattleStarManager.Inst != null && MapCtrl.inst.mapData.useNewStarRules)
		{
			BattleStarManager.Inst.OnStarCompleted += RefreshInfo;
			BattleStarManager.Inst.OnStarUndoCompleted += UndoRefreshInfo;
		}
	}

	private void OnDisable()
	{
		BattleEventSystem.Inst.RemoveEventListener(4, OnArmyDead, this);
		BattleEventSystem.Inst.RemoveEventListener(30, OnAllUnitsDiplayFinish, this);
		mapGridDarkInput.onEndEdit.RemoveAllListeners();
		unitDarkInput.onEndEdit.RemoveAllListeners();
		dengerousDarkInput.onEndEdit.RemoveAllListeners();
		if (BattleStarManager.Inst != null && MapCtrl.inst.mapData.useNewStarRules)
		{
			BattleStarManager.Inst.OnStarCompleted -= RefreshInfo;
			BattleStarManager.Inst.OnStarUndoCompleted -= UndoRefreshInfo;
		}
	}

	public void BeforDestroy()
	{
		gameObject.SetActive(value: false);
		SelectUnitUIAnim.BeforeDestroy();
		HotBehaviour.Destroy(BattleNewMonsterInfoCtrl.Inst().gameObject);
		HotBehaviour.Destroy(_skillReadyUIEff);
		HotBehaviour.Destroy(_skillUIEff);
		if (_battleSettingCtrl != null)
		{
			_battleSettingCtrl.IgnoreClick.SetActive(value: false);
		}
	}

	public bool IsSpeedUp()
	{
		if (_battleSettingCtrl == null)
		{
			return false;
		}
		return _battleSettingCtrl.IsSpeedUp;
	}

	public void OnBattleFinish()
	{
		GameCtrl.inst.isInFighting = false;
		battleUnitIconManager.OnBattleFinish();
	}

	public void ShowUnitNumBeforeBattle()
	{
		string text = UnitManager.Inst.GetEnterCount().ToString();
		InBattleNum.text = "<color=#DC9321>" + text + "/</color>" + MapGridLayout.inst.gridData.GetMaxUnitCount();
	}

	private void OnDestroy()
	{
		_tipValuePool.Clear();
		inst = null;
		DestorySettingUI();
		if (UIRootCtrl.inst.defaultCamera != null)
		{
			UIRootCtrl.inst.defaultCamera.clearFlags = CameraClearFlags.Color;
		}
	}

	private void DestorySettingUI()
	{
		if (_battleSettingCtrl != null)
		{
			_battleSettingCtrl.HideDialog();
		}
	}

	public void ShowTurnTipUIAnimation()
	{
		_turnTip.ShowAnimation();
	}

	public void ShowRoundTipUIAnimation()
	{
		_roundTip.SetRoundInfo(RoundManager.inst.CurRound + "/" + _maxRoundStr);
		SetRoundCountText(RoundManager.inst.CurRound);
		_roundTip.GotoEnd();
	}

	private void SetRoundCountText(int curRound)
	{
		RoundCount.text = "<color=#DC9321>" + curRound + "</color>/" + _maxRoundStr;
	}

	public void ShowDamageTip(int damage, BaseUnitCtrl target)
	{
		target.tipCtrl.Show(damage * -1);
	}

	public void ShowTipEditorTest(BaseUnitCtrl target, string tip)
	{
		if (WMUtilPlatform.IsEditor)
		{
			_tipValuePool.GetValueTip().RefreshUIEditorTest(target.view.headAnchor, tip);
		}
	}

	private void OnArmyDead(int eventId, IParam param)
	{
		if (BaseBattleScene.inst.Mode == BattleMode.KeepTower || BaseBattleScene.inst.Mode == BattleMode.AttackTower || BaseBattleScene.inst.Mode == BattleMode.KeepPackage)
		{
			UpdateWZDCount();
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (UnitForcesManager.Inst.IsPlayerFriend(unitCtrl.model.unitForce))
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleUI, 0, 0, null, finishOnTrigger: false);
		}
		else
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleUI, 0, 1, null, finishOnTrigger: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
			SelfDefeatCount++;
			break;
		case 1:
			EnemyDefeatCount++;
			UpdateShowEnemyCount();
			break;
		}
	}

	public void OnClickNextTurn()
	{
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.FinishRound);
		GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OnClickNextTurn, null);
	}

	public void OnClickCondition()
	{
		bool isShow = !bool.Parse(Cookie.GetPublic("ClickCondition", "false"));
		Cookie.SetPublic("ClickCondition", isShow.ToString());
		ConditionPanel.ChangePanel(isShow);
	}

	public void InitContion()
	{
		bool isShow = bool.Parse(Cookie.GetPublic("ClickCondition", "false"));
		ConditionPanel.ChangePanel(isShow);
	}

	public void OnClickCounter()
	{
		UnitCounterTipCtrl.GetDialog();
	}

	public void FadeIn()
	{
		uiGroup.DOFade(1f, 0.01f).OnComplete(() =>
		{
			SelectUnitUIAnim.SetHeroHeadAfterStory();
			uiGroup.blocksRaycasts = true;
			if (string.IsNullOrEmpty(GameCtrl.inst.MapInfo.maxEnemyCount))
			{
				MaxEnemyCount = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true).Count.ToString();
			}
			else
			{
				MaxEnemyCount = GameCtrl.inst.MapInfo.maxEnemyCount;
				_isEnemyCountInf = true;
			}
			UpdateShowEnemyCount();
		});
	}

	public void HideFieldUIAnchor()
	{
		FieldUIAnchorGroup.alpha = 0f;
		FieldUIAnchorGroup.blocksRaycasts = false;
		if (_isAuto && !RoundManager.inst.IsPlayerTurn)
		{
			BtnAutoBattle.SetActive(value: false);
		}
	}

	public void ShowFieldUIAnchor(bool force = false)
	{
		if (RoundManager.inst.IsPlayerTurn || force)
		{
			InitAutoBattleBtnState();
			if (!_isAuto)
			{
				FieldUIAnchorGroup.DOFade(1f, 0.3f);
				FieldUIAnchorGroup.blocksRaycasts = true;
			}
		}
	}

	public void OnClickDengerous()
	{
		_isShowDengerous = !_isShowDengerous;
		if (_isShowDengerous)
		{
			DengerousBtnImg.color = Color.red;
			SelectGridManager.inst.ShowDengerousArea();
		}
		else
		{
			DengerousBtnImg.color = Color.white;
			SelectGridManager.inst.HideDengerousArea();
		}
	}

	public void OnClickSwithCamera()
	{
		GameCamera.inst.SwitchCamera();
	}

	public void OnClickWeather()
	{
		ReShaDecisionPanelCtrl?.gameObject.SetActive(value: false);
		BossChanllengeScorePanelAnthor.SetActive(value: false);
		WeatherMask.gameObject.SetActive(value: true);
		WeatherMask.DOSizeDelta(new Vector2(WeatherMask.sizeDelta.x, 800f), 0.2f).OnComplete(() =>
		{
		}).SetEase(Ease.InOutQuad);
		ClickMask.SetActive(value: true);
	}

	public void OnClickWeatherMask()
	{
		if (!BaseBattleScene.inst.FromVideo)
		{
			WeatherMask.DOSizeDelta(new Vector2(WeatherMask.sizeDelta.x, 0f), 0.2f).OnComplete(() =>
			{
				WeatherMask.gameObject.SetActive(value: false);
				ClickMask.SetActive(value: false);
				ReShaDecisionPanelCtrl?.gameObject.SetActive(value: true);
				BossChanllengeScorePanelAnthor.SetActive(value: true);
			}).SetEase(Ease.InOutQuad);
		}
	}

	public void OnFormationInBattle(CallBackVoid onClickContinueBattle)
	{
		_onClickContinueBattle = onClickContinueBattle;
		AfterGameCtrlLoad();
		ShowFieldUIAnchor(force: true);
		SelectUnitUIAnim.ShowNoSelectUnitUI();
		ShowUnitNumBeforeBattle();
		FormationCtrl.inst.InitFormation();
		FormationCtrl.inst.SetDragState(enable: true);
		FormationCtrl.inst.canDragCardToBattle = true;
		startBattleBtnLabel.text = HotBehaviour.LANG("1240");
		btnClickStartBattle.triggerFunc = "OnClickContinueBattle";
	}

	public void OnClickContinueBattle()
	{
		if (_onClickContinueBattle != null)
		{
			_onClickContinueBattle();
		}
		_onClickContinueBattle = null;
		BeforeBattleUIAnchor.SetActive(value: false);
		FormationCtrl.inst.CompleteFormation();
	}

	public void OnClickStartBattle()
	{
		List<BaseUnitCtrl> selfUnitInBattle = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		if (!GameCtrl.inst.MapInfo.isLockUnits && selfUnitInBattle.Count == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("771"));
			return;
		}
		HideFieldUIAnchor();
		SpeedBtnOnStartBattle();
		InitAutoBattle();
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.StartBatle);
		MapCtrl.inst.formCtrl.CompleteFormation();
		BeforeBattleUIAnchor.SetActive(value: false);
		GameCamera.inst.LookAtWhenBattleStart(() =>
		{
			GameCtrl.inst.isInFighting = true;
			SelectUnitUIAnim.ShowTopLeftBtns();
			GameCtrl.inst.OnBattleStart();
			elementsClickFeedBack = new ElementsClickFeedBack();
			elementsClickFeedBack.Init();
			AddLitIntensityElements();
			BattleEventSystem.Inst.DispatchEvent(121, null);
			PerformData performData = new PerformData();
			BattleGridEffectHandler.inst.OnBattleBegin(performData);
			UnitManager.Inst.InitOnStartBattle(performData);
			GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.PerformState, performData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.ChangeRoundState, null);
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.OnClickStartBattle, null);
			ElementsClickFeedBack.inst.EnableClick(enable: true);
			BattleVideoManager.Inst.OnBattleStart();
			if (selfUnitInBattle.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, selfUnitInBattle.Count);
				GameAudioManger.Inst.PlayVoice(selfUnitInBattle.get_Item(index).model.cardId, "23", null, selfUnitInBattle.get_Item(index).model.skinId);
			}
			finishUI.SetActive(value: true);
		});
	}

	private void AddLitIntensityElements()
	{
		BattleLitIntensity.inst.Add(GameCamera.inst);
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls();
		for (int i = 0; i < allAliveUnitCtrls.Count; i++)
		{
			BattleLitIntensity.inst.Add(allAliveUnitCtrls.get_Item(i).view);
		}
		BattleLitIntensity.inst.Add(MapCtrl.inst.mapLightCtrl);
	}

	public void ClickSetting()
	{
		if (_battleSettingCtrl == null)
		{
			_battleSettingCtrl = BattleSettingV2Ctrl.GetBattleSettingDialog();
			_battleSettingCtrl.Init();
		}
		_battleSettingCtrl.Show();
	}

	public void UpdateShowEnemyCount(bool newEnemyEntry = false)
	{
		if (newEnemyEntry && !_isEnemyCountInf)
		{
			MaxEnemyCount = (int.Parse(MaxEnemyCount) + 1).ToString();
		}
		int count = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true).Count;
		EnemyCount.text = "<color=#DC9321>" + count + "</color>/" + MaxEnemyCount;
	}

	public void GetOneWZD()
	{
		_getWZDCount++;
		UpdateWZDCount();
	}

	public void UndoGetOneWZD()
	{
		_getWZDCount--;
		UpdateWZDCount();
	}

	private void UpdateWZDCount()
	{
		if (_wzdTotalCount > 0)
		{
			TowerCountAnchor.transform.localScale = Vector3.one;
			TowerCountAnchor.SetActive(value: true);
			TowerCount.text = "<color=#DC9321>" + _getWZDCount + "</color>/" + _wzdTotalCount;
		}
	}

	private void OnSpeedClick()
	{
		BattleTimeScale.TimeScaleX timeScaleX = BattleTimeScale.inst.OnSwitch();
		SetSpeedText(timeScaleX);
	}

	private void InitSpeed()
	{
		_btnSpeedAnchor = transform.Find("FieldUIAnchor/TopRight/Panel/Multispeed/SpeedIcon");
		BattleTimeScale.TimeScaleX timeScaleFromCookie = BattleTimeScale.inst.GetTimeScaleFromCookie();
		BattleTimeScale.inst.Play();
		SetSpeedText(timeScaleFromCookie);
		speedBtnAnchor.SetActive(value: false);
	}

	private void SetSpeedText(BattleTimeScale.TimeScaleX timeScale)
	{
		bool flag = timeScale == BattleTimeScale.TimeScaleX.Two;
		speedText.text = ((!flag) ? "OFF" : "<color=#DC9321>ON</color>");
		ShowSpeedTipEffect(flag);
	}

	private void ShowSpeedTipEffect(bool show)
	{
		if (_speedEffect == null)
		{
			_speedEffect = Common.AddChild(_btnSpeedAnchor, "Effect/UIEffect/effect_ui_bs").gameObject;
		}
		if (!(_speedEffect == null))
		{
			_speedEffect.SetActive(show);
		}
	}

	private void SpeedBtnOnStartBattle()
	{
		string id = MapCtrl.inst.mapData.id;
		if ((id == "10001" && Cookie.GetPrivate("guide_NewBeginnerGuide001") != "1") || (id == "10002" && Cookie.GetPrivate("guide_NewBeginnerGuide002") != "1") || (id == "10003" && Cookie.GetPrivate("guide_NewBeginnerGuide003") != "1"))
		{
			speedBtnAnchor.SetActive(value: false);
		}
		else
		{
			speedBtnAnchor.SetActive(value: true);
		}
	}

	private void OnAutoBattleClick()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.AutoBattle, showTips: true))
		{
			return;
		}
		if (_autoBattleState == AutoBattleState.Forbidden)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key2079"));
		}
		else if (_autoBattleState == AutoBattleState.Open)
		{
			_isAuto = !_isAuto;
			SetAutoBattleText(_isAuto);
			AutoBattleChangeEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<AutoBattleChangeEvtParam>();
			eventParamData.isAuto = _isAuto;
			BattleEventSystem.Inst.DispatchEvent(135, eventParamData);
			if (_isAuto)
			{
				BtnAutoBattle.transform.SetParent(transform);
				HideFieldUIAnchor();
			}
			else
			{
				BtnAutoBattle.transform.SetParent(AutoParentPanel);
				BtnAutoBattle.transform.SetAsFirstSibling();
				ShowFieldUIAnchor();
			}
		}
	}

	private void InitAutoBattle()
	{
		_autoIconTs = BtnAutoBattle.transform.Find("AutoIcon");
		_isAuto = BattleAutoCtrl.inst.isAutoOnUI;
		MapData mapData = MapCtrl.inst.mapData;
		_autoBattleState = mapData.autoBattleState;
		if ((mapData.id == "010101" || mapData.id == "010102") && FeatureUnlockManager.FeatureLocked(FeatureType.AutoBattle))
		{
			_autoBattleState = AutoBattleState.Forbidden;
		}
		InitAutoBattleBtnState();
	}

	private void InitAutoBattleBtnState()
	{
		if (_autoBattleState == AutoBattleState.Open)
		{
			SetAutoBattleText(_isAuto);
			BtnAutoBattle.SetActive(value: true);
		}
		else if (_autoBattleState == AutoBattleState.Hide)
		{
			BtnAutoBattle.SetActive(value: false);
		}
		else
		{
			BtnAutoBattle.SetActive(value: true);
			ForbideAutoBattle();
		}
	}

	private void SetAutoBattleText(bool on)
	{
		autoBattleText.text = ((!on) ? "OFF" : "<color=#DC9321>ON</color>");
		ShowAutoTipEffect(on);
	}

	private void ForbideAutoBattle()
	{
		Transform transform = BtnAutoBattle.transform.Find("AutoBan");
		transform.gameObject.SetActive(value: true);
		SetAutoBattleText(on: false);
	}

	private void ShowAutoTipEffect(bool show)
	{
		if (_autoEffect == null)
		{
			_autoEffect = Common.AddChild(_autoIconTs, "Effect/UIEffect/effect_ui_auto").gameObject;
		}
		if (!(_autoEffect == null))
		{
			_autoEffect.SetActive(show);
		}
	}

	public void HideMonsterInfoMini()
	{
		if (!_hideMonsterInfoMini && _battleMonsterInfoMiniCtrl != null)
		{
			_hideMonsterInfoMini = true;
			_battleMonsterInfoMiniCtrl.HideSelf();
		}
	}

	private void OnAllUnitsDiplayFinish(int eventId, IParam param)
	{
		if (HotApp.inst.IsEditor && BaseBattleScene.inst.FromVideo)
		{
			BattleVideoManager.Inst.PlayVideo();
		}
	}

	public void HideAllTestBtns()
	{
		TestGrid.SetActive(value: false);
		battleMaskAdjustAnchor.SetActive(value: false);
		darkSliderAnchor.SetActive(value: false);
	}

	public void ShowTestGrid()
	{
		TestGrid.SetActive(value: true);
	}

	public void ShowSkillReadyUIEff()
	{
		if (_skillReadyUIEff == null)
		{
			_skillReadyUIEff = Common.AddChild(GameCamera.inst.transform, "Effect/UIEffect/screen.prefab").gameObject;
		}
		if (_skillReadyUIEff != null)
		{
			_skillReadyUIEff.SetActive(value: true);
		}
	}

	public void HideSkillReadyUIEff()
	{
		if (_skillReadyUIEff != null)
		{
			_skillReadyUIEff.SetActive(value: false);
		}
	}

	public void ShowSkillUIEff()
	{
		if (_skillUIEff == null)
		{
			_skillUIEff = Common.AddChild(GameCamera.inst.transform, "Effect/UIEffect/piao_skill.prefab").gameObject;
		}
		if (_skillUIEff != null)
		{
			_skillUIEff.SetActive(value: false);
			_skillUIEff.SetActive(value: true);
		}
		WMTimer.Delay(5f, () =>
		{
			HideSkillUIEff();
		});
	}

	public void HideSkillUIEff()
	{
		if (_skillUIEff != null)
		{
			_skillUIEff.SetActive(value: false);
		}
	}

	public void SetTopLeftUIClickState(bool enable)
	{
		if (_leftTopUIs == null)
		{
			_leftTopUIs = new List<Graphic>();
			int childCount = topLeftAnchor.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = topLeftAnchor.GetChild(i);
				if (child.gameObject.activeSelf)
				{
					Graphic component = child.GetComponent<Graphic>();
					if ((bool)component)
					{
						_leftTopUIs.Add(component);
					}
				}
			}
		}
		for (int j = 0; j < _leftTopUIs.Count; j++)
		{
			_leftTopUIs.get_Item(j).raycastTarget = enable;
		}
	}

	public void ShowClickBlankBackToBattleTip(bool show)
	{
		if (BaseBattleScene.inst.IsNewplayerMap())
		{
			ClickBlankBackToBattleTip.transform.localScale = ((!show) ? Vector3.zero : Vector3.one);
		}
	}

	public void OnClickReturnGroup()
	{
		GameCtrl.inst.OnBattleStart();
		BattleTimeScale.inst.BackToOne();
		GameCtrl.inst.OnReturnGroup();
	}

	public void ChangeDark()
	{
		BattleMask.inst.Change(mapGridDarkSlider.value, unitDarkSlider.value);
		mapGridDarkInput.text = mapGridDarkSlider.value.ToString("0.00");
		unitDarkInput.text = unitDarkSlider.value.ToString("0.00");
	}

	public void ChangeDengerousDark()
	{
		SelectGridManager.inst.DarkDengerousForTest(dengerousDarkSlider.value);
		dengerousDarkInput.text = dengerousDarkSlider.value.ToString("0.00");
	}

	private void OnMapGridDarkInputEnd(string v)
	{
		float value = float.Parse(v);
		mapGridDarkSlider.value = value;
		ChangeDark();
	}

	private void OnUnitDarkInputEnd(string v)
	{
		float value = float.Parse(v);
		unitDarkSlider.value = value;
		ChangeDark();
	}

	private void OnDengerousDarkInputEnd(string v)
	{
		float value = float.Parse(v);
		dengerousDarkSlider.value = value;
		ChangeDengerousDark();
	}

	public void OnClickShowBattleMaskAnchor()
	{
		if (!darkSliderAnchor.activeSelf)
		{
			darkSliderAnchor.SetActive(value: true);
			mapGridDarkSlider.value = BattleMask.MASK_COLOR.r;
			unitDarkSlider.value = BattleMask.UNIT_MASK_COLOR.r;
			dengerousDarkSlider.value = BattleMask.MASK_DENGEROUS_COLOR.r;
			mapGridDarkInput.text = BattleMask.MASK_COLOR.r.ToString();
			unitDarkInput.text = BattleMask.UNIT_MASK_COLOR.r.ToString();
			dengerousDarkInput.text = BattleMask.MASK_DENGEROUS_COLOR.r.ToString();
		}
		else
		{
			darkSliderAnchor.SetActive(value: false);
		}
	}

	public void OnSaveBattleMask()
	{
		BattleMaskAdjust.Save(mapGridDarkSlider.value, unitDarkSlider.value, dengerousDarkSlider.value);
		darkSliderAnchor.SetActive(value: false);
	}

	public void OnUndo(int id, IParam param)
	{
		UpdataMaxRound();
		SetRoundCountText(RoundManager.inst.CurRound);
		UpdateShowEnemyCount();
		SelectUnitUIAnim.HideSelectUnitUI();
	}

	public void InitUndoBtn()
	{
		undoBtn.SetActive(MapCtrl.inst.mapData.isSupportUndo);
		RefreshUndoCount();
		undoAnim = UndoAnim.Show();
	}

	public void OnClickUndo()
	{
		if (GameCtrl.inst.curBattleStateType != BattleStateType.PlayerOperateState)
		{
			Debug.LogError("非玩家操作阶段，不能响应悔棋操作。" + GameCtrl.inst.curBattleStateType);
		}
		else if (UndoCtrl.inst.RecordCount > 1)
		{
			undoAnim.OnUndo(() =>
			{
				GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.CurrentUnitDeselect, null);
				BattleEventSystem.Inst.DispatchEvent(-2, null);
				RefreshUndoCount();
			});
		}
		else
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key2241"));
		}
	}

	private void RefreshUndoCount()
	{
		undoCountText.text = (UndoCtrl.inst.RecordCount - 1).ToString();
	}

	public void OnRecord(int id, IParam param)
	{
		RefreshUndoCount();
	}
}
