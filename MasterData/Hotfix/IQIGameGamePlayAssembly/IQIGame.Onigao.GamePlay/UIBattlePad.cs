using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBattlePad : UIEntityWindow
{
	protected class UIB_UIBattlePad
	{
		public RectTransform hUD { get; protected set; }

		public ExText round { get; protected set; }

		public ExRawImage videoPlayer { get; protected set; }

		public GameObject staticPanel { get; protected set; }

		public GameObject dynamicPanel { get; protected set; }

		public GameObject uIHeroHeadItem { get; protected set; }

		public ExButton skip { get; protected set; }

		public ExButton accelerate { get; protected set; }

		public ExButton auto { get; protected set; }

		public GameObject panel { get; protected set; }

		public ExImage accelerateImg { get; protected set; }

		public ExImage autoImg { get; protected set; }

		public ExButton detail { get; protected set; }

		public RectTransform comboRoot { get; protected set; }

		public RectTransform comboRole { get; protected set; }

		public RectTransform effectParent { get; protected set; }

		public GameObject actionOrder { get; protected set; }

		public ExButton skipCloseUp { get; protected set; }

		public GameObject uIN_HpBar { get; protected set; }

		public GameObject bossHpBar { get; protected set; }

		public GameObject autoOff { get; protected set; }

		public GameObject autoOn { get; protected set; }

		public GameObject accOff { get; protected set; }

		public GameObject accOn { get; protected set; }

		public ExButton restart { get; protected set; }

		public ExButton giveUp { get; protected set; }

		public ExButton setting { get; protected set; }

		public RollText damageStatistics { get; protected set; }

		public GameObject damageStatisticsRoot { get; protected set; }

		public GameObject cancelHoverFx { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("hUD", out var value);
			hUD = value;
			__binding.TryGetVariableValue<ExText>("round", out var value2);
			round = value2;
			__binding.TryGetVariableValue<ExRawImage>("videoPlayer", out var value3);
			videoPlayer = value3;
			__binding.TryGetVariableValue<GameObject>("staticPanel", out var value4);
			staticPanel = value4;
			__binding.TryGetVariableValue<GameObject>("dynamicPanel", out var value5);
			dynamicPanel = value5;
			__binding.TryGetVariableValue<GameObject>("uIHeroHeadItem", out var value6);
			uIHeroHeadItem = value6;
			__binding.TryGetVariableValue<ExButton>("skip", out var value7);
			skip = value7;
			__binding.TryGetVariableValue<ExButton>("accelerate", out var value8);
			accelerate = value8;
			__binding.TryGetVariableValue<ExButton>("auto", out var value9);
			auto = value9;
			__binding.TryGetVariableValue<GameObject>("panel", out var value10);
			panel = value10;
			__binding.TryGetVariableValue<ExImage>("accelerateImg", out var value11);
			accelerateImg = value11;
			__binding.TryGetVariableValue<ExImage>("autoImg", out var value12);
			autoImg = value12;
			__binding.TryGetVariableValue<ExButton>("detail", out var value13);
			detail = value13;
			__binding.TryGetVariableValue<RectTransform>("comboRoot", out var value14);
			comboRoot = value14;
			__binding.TryGetVariableValue<RectTransform>("comboRole", out var value15);
			comboRole = value15;
			__binding.TryGetVariableValue<RectTransform>("effectParent", out var value16);
			effectParent = value16;
			__binding.TryGetVariableValue<GameObject>("actionOrder", out var value17);
			actionOrder = value17;
			__binding.TryGetVariableValue<ExButton>("skipCloseUp", out var value18);
			skipCloseUp = value18;
			__binding.TryGetVariableValue<GameObject>("uIN_HpBar", out var value19);
			uIN_HpBar = value19;
			__binding.TryGetVariableValue<GameObject>("bossHpBar", out var value20);
			bossHpBar = value20;
			__binding.TryGetVariableValue<GameObject>("autoOff", out var value21);
			autoOff = value21;
			__binding.TryGetVariableValue<GameObject>("autoOn", out var value22);
			autoOn = value22;
			__binding.TryGetVariableValue<GameObject>("accOff", out var value23);
			accOff = value23;
			__binding.TryGetVariableValue<GameObject>("accOn", out var value24);
			accOn = value24;
			__binding.TryGetVariableValue<ExButton>("restart", out var value25);
			restart = value25;
			__binding.TryGetVariableValue<ExButton>("giveUp", out var value26);
			giveUp = value26;
			__binding.TryGetVariableValue<ExButton>("setting", out var value27);
			setting = value27;
			__binding.TryGetVariableValue<RollText>("damageStatistics", out var value28);
			damageStatistics = value28;
			__binding.TryGetVariableValue<GameObject>("damageStatisticsRoot", out var value29);
			damageStatisticsRoot = value29;
			__binding.TryGetVariableValue<GameObject>("cancelHoverFx", out var value30);
			cancelHoverFx = value30;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private struct HUDNumInitParam
	{
		public Vector3 worldPos;

		public Vector3 worldDir;

		public EHUDNumberRenderType hudType;

		public int number;

		public Color color;

		public float scale;

		public string spritePath;
	}

	private struct HudContinuousState
	{
		public Vector3 lastActualWorldPos;

		public float remainingTime;
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattlePad",
		parentPath = "Battle",
		layer = EUILayer.Normal
	};

	private UIN_BattleActionOrder _orderPanel;

	private UIItemPool<UIN_HpBar> _hpPool;

	private UIItemPool<UIN_BattleHeroHeadItem> _headPool;

	private readonly Dictionary<UnitView, UIN_HpBar> _hpMap = new Dictionary<UnitView, UIN_HpBar>();

	private UIN_HpBar _bossHpBar;

	private readonly Dictionary<UnitView, UIN_BattleHeroHeadItem> _headMap = new Dictionary<UnitView, UIN_BattleHeroHeadItem>();

	private readonly BetterLinkedList<HUDNumInitParam> _hudQueue = new BetterLinkedList<HUDNumInitParam>();

	private UIEntityViewHelper _entityHelper;

	private EBattleInputPart _curDisplayPart = EBattleInputPart.All;

	private EBattleInputPart _functionInput = EBattleInputPart.All;

	private bool _partActiveDirty;

	private Dictionary<Vector3, int> _hudNumFrame = new Dictionary<Vector3, int>();

	private float _hudShowSpace;

	private readonly Dictionary<Vector3, HudContinuousState> _hudContinuousStateMap = new Dictionary<Vector3, HudContinuousState>();

	private readonly List<Vector3> _hudContinuousStateKeys = new List<Vector3>();

	private int _autoRotate;

	private uint _comboTimer;

	private long _totalDamage;

	private bool _isCollectingDamage;

	public override IUICreateConfig createConfig => _createConfig;

	public bool canShowDetail => (_curDisplayPart & _functionInput & EBattleInputPart.Detail) != 0;

	protected UIB_UIBattlePad ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public RectTransform effectParent => ui.effectParent;

	protected override void OnInit()
	{
		ui.cancelHoverFx.SetActive(value: false);
		_orderPanel = InitChildNode<UIN_BattleActionOrder>(ui.actionOrder, showFollowParent: true);
		_bossHpBar = InitChildNode<UIN_HpBar>(ui.bossHpBar);
		ui.uIN_HpBar.SetActive(value: false);
		_hpPool = InitPool<UIN_HpBar>(ui.uIN_HpBar);
		ui.uIHeroHeadItem.SetActive(value: false);
		_headPool = InitPool<UIN_BattleHeroHeadItem>(ui.uIHeroHeadItem);
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		for (int i = 0; i < data.units.Count; i++)
		{
			UnitView unit = data.units.get_Item(i);
			SyncHp(unit);
		}
		ui.comboRoot.gameObject.SetActive(value: false);
		_partActiveDirty = true;
		isUpdate = true;
		isLateUpdate = true;
	}

	protected override void AddUGUIListener()
	{
		base.AddUGUIListener();
		ui.skip.AddClickEvent(OnBtnSkip_Clicked);
		ui.accelerate.AddClickEvent(OnBtnAccelerate_Clicked);
		ui.auto.AddClickEvent(OnAutoClicked);
		ui.setting.AddClickEvent(OnBtnSetting_Clicked);
		ui.detail.AddClickEvent(OnDetailClicked);
		ui.skipCloseUp.AddClickEvent(OnBtnSkipCloseUp_Clicked);
		ui.restart.AddClickEvent(OnBtnRestart_Clicked);
		ui.giveUp.AddClickEvent(OnBtnGiveUp_Clicked);
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattlePad();
		ui.StartBinding(gameObject);
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.cancelHoverFx.SetActive(value: false);
		ResetDamageStatistics();
		OnBattleAccelerate(Singleton<BattleManager>.Instance.ctrl.isAccelerate);
		OnBattleSkipCloseUp(Singleton<BattleManager>.Instance.ctrl.data.skipCloseUp);
		OnBattleAuto(Singleton<BattleManager>.Instance.ctrl.data.autoBattle);
		Renderer[] componentsInChildren = ui.autoOn.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].sortingLayerName = canvasEx.sortingLayerName;
			componentsInChildren[i].sortingOrder = canvasEx.sortingOrder + 1;
		}
		Renderer[] componentsInChildren2 = ui.accelerate.GetComponentsInChildren<Renderer>(includeInactive: true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].sortingLayerName = canvasEx.sortingLayerName;
			componentsInChildren2[j].sortingOrder = canvasEx.sortingOrder + 1;
		}
	}

	protected override void OnHide()
	{
		ui.cancelHoverFx.SetActive(value: false);
		ResetDamageStatistics();
		StopComboTimer();
		_entityHelper?.Put2Pool();
		_entityHelper = null;
		ui.comboRoot.gameObject.SetActive(value: false);
		_curDisplayPart = EBattleInputPart.All;
		_functionInput = EBattleInputPart.All;
		_partActiveDirty = true;
		_autoRotate = 0;
		for (int i = 0; i < _hpPool.listItems.Count; i++)
		{
			_hpPool.listItems.get_Item(i).ClearData();
		}
		for (int j = 0; j < _headPool.listItems.Count; j++)
		{
			_headPool.listItems.get_Item(j).ClearData();
		}
		_hpPool.HideAll();
		_headPool.HideAll();
		_headMap.Clear();
		_hpMap.Clear();
		_hudQueue.Clear();
		_hudNumFrame.Clear();
		_hudContinuousStateMap.Clear();
		_hudContinuousStateKeys.Clear();
		_hudShowSpace = -1f;
		_bossHpBar.Clear();
	}

	protected override void AddMsgListeners()
	{
		base.AddMsgListeners();
		currMsgDispatcher.AddListener<DamageResponse>(MsgEventType.BattleView_TakeDamage, OnDamage);
		currMsgDispatcher.AddListener<CureResponse>(MsgEventType.BattleView_TakeCure, OnCure);
		currMsgDispatcher.AddListener<UnitView, EAttributeType>(MsgEventType.BattleView_AttrChnage, OnAttrChange);
		currMsgDispatcher.AddListener<int>(MsgEventType.BattleView_Round, OnRoundChange);
		currMsgDispatcher.AddListener<int>(MsgEventType.BattleView_Turn, OnDamageStatisticsTurnStart);
		currMsgDispatcher.AddListener<int>(MsgEventType.BattleView_TurnEnd, OnDamageStatisticsTurnEnd);
		currMsgDispatcher.AddListener<bool>(MsgEventType.BattleView_TurnQueueChange, OnQueueChange);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_UnitRemove, OnUnitRemove);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_UnitAdd, SyncHp);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_Shield, SyncHp);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_WeaknessPoint, OnWeaknessPoint);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_Dispel, OnDispel);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_Buff, SyncBuff);
		currMsgDispatcher.AddListener<UnitView, BuffData>(MsgEventType.BattleView_Buff_Add, OnBuffAdd);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_SkillOrder, SyncSkillOrder);
		currMsgDispatcher.AddListener<UnitView, bool>(MsgEventType.BattleView_UnitActive, OnUnitActive);
		currMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_Combo, OnUnitCombo);
		currMsgDispatcher.AddListener<int, bool>(MsgEventType.BattleView_UnitSelected, OnUnitSelected);
		currMsgDispatcher.AddListener<UnitView, int, bool>(MsgEventType.BattleView_SkillSelect, OnSkillSelect);
	}

	protected override void OnDispose()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		UpdateHudContinuousStates(dt);
		int maxShowCount = 2;
		if (_hudQueue.Count > 0)
		{
			if (_hudShowSpace >= 0f && _hudShowSpace < HUDGlobal.numTimeSpace)
			{
				_hudShowSpace += dt;
				return;
			}
			_hudShowSpace = 0f;
			_hudNumFrame.Clear();
			BetterLinkedListNode<HUDNumInitParam> betterLinkedListNode = _hudQueue.FirstNode;
			while (betterLinkedListNode != null)
			{
				HUDNumInitParam value = betterLinkedListNode.value;
				BetterLinkedListNode<HUDNumInitParam> next = betterLinkedListNode.next;
				Vector3 worldPos = value.worldPos;
				if (!TryAcquireHudShowSlot(worldPos, maxShowCount))
				{
					betterLinkedListNode = next;
					continue;
				}
				Vector3 hudActualWorldPos = GetHudActualWorldPos(worldPos);
				ShowHudNumber(value, hudActualWorldPos);
				_hudQueue.RemoveNode(betterLinkedListNode);
				betterLinkedListNode = next;
			}
		}
		else
		{
			_hudShowSpace = -1f;
		}
	}

	private void UpdateHudContinuousStates(float dt)
	{
		if (_hudContinuousStateMap.Count == 0)
		{
			return;
		}
		_hudContinuousStateKeys.Clear();
		foreach (KeyValuePair<Vector3, HudContinuousState> item in _hudContinuousStateMap)
		{
			_hudContinuousStateKeys.Add(item.Key);
		}
		for (int i = 0; i < _hudContinuousStateKeys.Count; i++)
		{
			Vector3 key = _hudContinuousStateKeys.get_Item(i);
			HudContinuousState value = _hudContinuousStateMap.get_Item(key);
			value.remainingTime -= dt;
			if (value.remainingTime <= 0f)
			{
				_hudContinuousStateMap.Remove(key);
			}
			else
			{
				_hudContinuousStateMap.set_Item(key, value);
			}
		}
	}

	private bool TryAcquireHudShowSlot(Vector3 baseWorldPos, int maxShowCount)
	{
		if (maxShowCount <= 0)
		{
			return false;
		}
		if (!_hudNumFrame.TryGetValue(baseWorldPos, out var value))
		{
			_hudNumFrame.Add(baseWorldPos, 1);
			return true;
		}
		if (value >= maxShowCount)
		{
			return false;
		}
		_hudNumFrame.set_Item(baseWorldPos, value + 1);
		return true;
	}

	private Vector3 GetHudActualWorldPos(Vector3 baseWorldPos)
	{
		Vector3 vector = baseWorldPos;
		if (_hudContinuousStateMap.TryGetValue(baseWorldPos, out var value) && value.remainingTime > 0f)
		{
			float x = UnityEngine.Random.Range(Mathf.Max(value.lastActualWorldPos.x - 0.3f, baseWorldPos.x - 1f), Mathf.Min(value.lastActualWorldPos.x + 0.3f, baseWorldPos.x + 1f));
			float y = UnityEngine.Random.Range(Mathf.Max(value.lastActualWorldPos.y - 0.3f, baseWorldPos.y - 1f), Mathf.Min(value.lastActualWorldPos.y + 0.3f, baseWorldPos.y + 1f));
			float z = UnityEngine.Random.Range(Mathf.Max(value.lastActualWorldPos.z - 0.3f, baseWorldPos.z - 1f), Mathf.Min(value.lastActualWorldPos.z + 0.3f, baseWorldPos.z + 1f));
			vector = new Vector3(x, y, z);
		}
		_hudContinuousStateMap.set_Item(baseWorldPos, new HudContinuousState
		{
			lastActualWorldPos = vector,
			remainingTime = 0.5f
		});
		return vector;
	}

	private void ShowHudNumber(HUDNumInitParam hudNumParam, Vector3 actualWorldPos)
	{
		if (!string.IsNullOrEmpty(hudNumParam.spritePath))
		{
			HUDNumberRender.Instance.AddHudSprite(actualWorldPos, hudNumParam.worldDir, hudNumParam.spritePath, 2f);
		}
		else
		{
			HUDNumberRender.Instance.AddHudNumber(actualWorldPos, hudNumParam.worldDir, (int)hudNumParam.hudType, hudNumParam.number, hudNumParam.color, hudNumParam.scale);
		}
	}

	protected override void OnLateUpdate()
	{
		bool cancelHoverVisible = Singleton<BattleManager>.Instance.ctrl.orderCtrl.cancelHoverVisible;
		if (ui.cancelHoverFx.activeSelf != cancelHoverVisible)
		{
			ui.cancelHoverFx.SetActive(cancelHoverVisible);
		}
		foreach (KeyValuePair<UnitView, UIN_HpBar> item in _hpMap)
		{
			UIN_HpBar value = item.Value;
			if (value.isActive)
			{
				value.SyncPos(ui.hUD, Singleton<BattleManager>.Instance.ctrl.sceneCtrl.mainCamera);
				value.LateUpdate();
			}
		}
		if (_partActiveDirty)
		{
			_partActiveDirty = false;
			EBattleInputPart eBattleInputPart = _curDisplayPart & _functionInput;
			ui.skip.gameObject.SetActive((eBattleInputPart & EBattleInputPart.Skip) > EBattleInputPart.None);
			bool flag = (eBattleInputPart & EBattleInputPart.Accelerate) > EBattleInputPart.None;
			ui.accelerate.gameObject.SetActive(flag);
			bool flag2 = (eBattleInputPart & EBattleInputPart.Auto) > EBattleInputPart.None;
			ui.auto.gameObject.SetActive(flag2);
			ui.detail.gameObject.SetActive(canShowDetail);
			ui.setting.gameObject.SetActive((eBattleInputPart & EBattleInputPart.Setting) > EBattleInputPart.None);
			if (Singleton<BattleManager>.Instance.ctrl.isAccelerate && !flag)
			{
				Singleton<BattleManager>.Instance.ctrl.Accelerate(acc: false);
			}
			if (Singleton<BattleManager>.Instance.ctrl.data.autoBattle && !flag2)
			{
				Singleton<BattleManager>.Instance.AutoBattle(bAuto: false).Forget();
			}
		}
		for (int i = 0; i < _headPool.listItems.Count; i++)
		{
			_headPool.listItems.get_Item(i).LateUpdate();
		}
	}

	public void ShowPanel()
	{
		ui.panel.SetActive(value: true);
	}

	public void HidePanel()
	{
		ui.panel.SetActive(value: false);
	}

	private bool TryGetOrCreateHpBar(UnitView unit, out UIN_HpBar rHpBar)
	{
		if (_bossHpBar.unit != null && _bossHpBar.unit == unit)
		{
			rHpBar = _bossHpBar;
		}
		else if (!_hpMap.TryGetValue(unit, out rHpBar))
		{
			rHpBar = CreateHpBar(unit);
		}
		return rHpBar != null;
	}

	private UIN_HpBar CreateHpBar(UnitView unit)
	{
		if (unit.unitType == EUnitType.Totem)
		{
			return null;
		}
		if (unit.IsBossHpBar() && _bossHpBar.unit == null)
		{
			_bossHpBar.Show();
			_bossHpBar.Initialize(unit, isBoss: true).Forget();
			_bossHpBar.RegisterActiveSkillClicked(ShowBossActiveSkillDesc);
			_bossHpBar.RegisterPassiveSkillClicked(ShowBossPassiveSkillDesc);
			return _bossHpBar;
		}
		UIN_HpBar one = _hpPool.GetOne(isShow: false);
		one.Show();
		one.Initialize(unit, isBoss: false).Forget();
		_hpMap.TryAdd(unit, one);
		return one;
	}

	private UIN_BattleHeroHeadItem CreateHead(UnitView unit)
	{
		if (unit.unitType == EUnitType.Totem || unit.unitType == EUnitType.Monster)
		{
			return null;
		}
		UIN_BattleHeroHeadItem one = _headPool.GetOne(isShow: false);
		one.Initialize(unit);
		one.Refresh(unit);
		one.Show();
		_headMap.TryAdd(unit, one);
		return one;
	}

	public void RefreshHeroHead(UnitView rUnit)
	{
		if (_headMap.TryGetValue(rUnit, out var value))
		{
			value.Refresh(rUnit);
		}
	}

	public void AddHudText(UnitView rUnit, EHUDNumberRenderType rType)
	{
		if (rUnit != null)
		{
			UnitViewComponent component = rUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			if (component != null)
			{
				AddHudNumber(component.position, Vector3.up * 2f, rType, 0, Color.white);
			}
		}
	}

	private void AddHudNumber(Vector3 worldPos, Vector3 worldDir, EHUDNumberRenderType hudType, int number, Color color, float scale = 1f)
	{
		HUDNumInitParam value = new HUDNumInitParam
		{
			hudType = hudType,
			number = number,
			worldPos = worldPos,
			worldDir = worldDir,
			color = color,
			scale = scale
		};
		_hudQueue.AddLast(value);
	}

	private void AddHudSprite(Vector3 worldPos, Vector3 worldDir, string spritePath)
	{
		HUDNumInitParam value = new HUDNumInitParam
		{
			hudType = EHUDNumberRenderType.Sprite,
			spritePath = spritePath,
			worldPos = worldPos,
			worldDir = worldDir,
			color = Color.white,
			scale = 1f
		};
		_hudQueue.AddLast(value);
	}

	public void DisablePart(EBattleInputPart disable)
	{
		_partActiveDirty = true;
		_curDisplayPart = ~disable;
	}

	public void SetFunctionOpen(EBattleFunction function)
	{
		_partActiveDirty = true;
		_functionInput = EBattleInputPart.None;
		if ((function & EBattleFunction.Skip) > EBattleFunction.None && (GameDataCenter.PlayerData == null || Singleton<DevelopSettingModule>.Instance.GetIsOn(DevelopSettingModule.DevelopSettingType.SkipFight)))
		{
			_functionInput |= EBattleInputPart.Skip;
		}
		if ((function & EBattleFunction.Accelerate) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.Accelerate;
		}
		if ((function & EBattleFunction.Auto) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.Auto;
		}
		if ((function & EBattleFunction.Detail) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.Detail;
		}
		if ((function & EBattleFunction.Setting) > EBattleFunction.None)
		{
			_functionInput |= EBattleInputPart.Setting;
		}
	}

	private void SyncHp(UnitView unit)
	{
		if (!TryGetOrCreateHpBar(unit, out var rHpBar))
		{
			return;
		}
		AttributeViewComponent component = unit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent);
		LFloat lFloat = component.Get(EAttributeType.Hp);
		LFloat lFloat2 = component.Get(EAttributeType.MaxHp);
		BuffViewComponent component2 = unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		rHpBar.SetHp(lFloat, lFloat2, component2.shield.ToLFloat());
		if (unit.teamIndex != 0)
		{
			return;
		}
		if (!_headMap.TryGetValue(unit, out var value))
		{
			value = CreateHead(unit);
		}
		if (value != null)
		{
			if (lFloat <= 0)
			{
				value.gameObject.SetActive(value: false);
				return;
			}
			value.SetHp(lFloat, lFloat2, component2.shield.ToLFloat());
			value.SetSp(component.Get(EAttributeType.SP), component.Get(EAttributeType.MaxSP));
		}
	}

	private void SyncBuff(UnitView unit)
	{
		if (!TryGetOrCreateHpBar(unit, out var rHpBar))
		{
			return;
		}
		BuffViewComponent component = unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (component == null)
		{
			return;
		}
		if (unit.teamIndex == 0)
		{
			if (!_headMap.TryGetValue(unit, out var value))
			{
				value = CreateHead(unit);
			}
			value?.SyncBuff(component.buffs);
		}
		rHpBar?.SyncBuff(component.buffs);
	}

	private void OnBuffAdd(UnitView unit, BuffData buff)
	{
		Vector3 position = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position;
		Vector3 worldDir = Vector3.up * 2f;
		CfgBuff cfgBuff = TableCenter.buff.Get(buff.buffID);
		if (!string.IsNullOrEmpty(cfgBuff.Icon))
		{
			string icon_fullPath = cfgBuff.Icon_fullPath;
			AddHudSprite(position, worldDir, icon_fullPath);
		}
	}

	private void SyncSkillOrder(UnitView unit = null)
	{
		if (unit == null)
		{
			unit = _bossHpBar?.unit;
		}
		if (_bossHpBar?.unit != unit || unit == null)
		{
			return;
		}
		SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		int orderPreviewRound = component.GetOrderPreviewRound();
		if (orderPreviewRound == 0)
		{
			return;
		}
		List<int> list = ListPool<int>.Get();
		for (int i = orderPreviewRound; i <= 20; i++)
		{
			if (list.Count >= 3)
			{
				break;
			}
			list.Add(component.GetOrderSkill(i));
		}
		_bossHpBar.SyncSkillOrder(list);
		ListPool<int>.Put(list);
	}

	private void ResetDamageStatistics()
	{
		_isCollectingDamage = false;
		_totalDamage = 0L;
		ui.damageStatistics.ResetTo0();
		ui.damageStatisticsRoot.SetActive(value: false);
	}

	private void OnDamageStatisticsTurnStart(int executorId)
	{
		ResetDamageStatistics();
		_isCollectingDamage = true;
	}

	private void OnDamageStatisticsTurnEnd(int executorId)
	{
		_isCollectingDamage = false;
	}

	private void AccumulateDamage(UnitView defender, DamageResponse damage)
	{
		if (_isCollectingDamage && defender.unitType == EUnitType.Monster && damage.finalDamage > 0)
		{
			_totalDamage += damage.finalDamage;
			ui.damageStatistics.SetTarget(_totalDamage);
			if (!ui.damageStatisticsRoot.activeSelf)
			{
				ui.damageStatisticsRoot.SetActive(value: true);
			}
		}
	}

	private void OnDamage(DamageResponse rDamage)
	{
		UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(rDamage.defender);
		if (unit == null)
		{
			return;
		}
		AccumulateDamage(unit, rDamage);
		Vector3 position = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position;
		Vector3 worldDir = Vector3.up * 2f;
		if (rDamage.finalDamage > 0)
		{
			bool flag = (rDamage.damageFrom & EDamageFrom.Buff) != 0;
			EDamageType damageType = rDamage.damageType;
			bool crit = rDamage.crit;
			EHUDNumberRenderType eHUDNumberRenderType = damageType switch
			{
				EDamageType.Physical => flag ? (crit ? EHUDNumberRenderType.Physical_Dot_Crit : EHUDNumberRenderType.Physical_Dot) : (crit ? EHUDNumberRenderType.Physical_Crit : EHUDNumberRenderType.Physical), 
				EDamageType.Magic => flag ? (crit ? EHUDNumberRenderType.Magic_Dot_Crit : EHUDNumberRenderType.Magic_Dot) : (crit ? EHUDNumberRenderType.Magic_Crit : EHUDNumberRenderType.Magic), 
				EDamageType.Ice => flag ? (crit ? EHUDNumberRenderType.Ice_Dot_Crit : EHUDNumberRenderType.Ice_Dot) : (crit ? EHUDNumberRenderType.Ice_Crit : EHUDNumberRenderType.Ice), 
				EDamageType.Fire => flag ? (crit ? EHUDNumberRenderType.Fire_Dot_Crit : EHUDNumberRenderType.Fire_Dot) : (crit ? EHUDNumberRenderType.Fire_Crit : EHUDNumberRenderType.Fire), 
				EDamageType.Electricity => flag ? (crit ? EHUDNumberRenderType.Electricity_Dot_Crit : EHUDNumberRenderType.Electricity_Dot) : (crit ? EHUDNumberRenderType.Electricity_Crit : EHUDNumberRenderType.Electricity), 
				_ => EHUDNumberRenderType.None, 
			};
			if (eHUDNumberRenderType != EHUDNumberRenderType.None)
			{
				AddHudNumber(position, worldDir, eHUDNumberRenderType, rDamage.finalDamage, Color.white);
			}
		}
		else if (rDamage.forbid)
		{
			AddHudNumber(position, worldDir, EHUDNumberRenderType.Immunity, 0, Color.white);
		}
		else if (rDamage.dodge)
		{
			AddHudNumber(position, worldDir, EHUDNumberRenderType.Dodge, 0, Color.white);
		}
	}

	private void OnCure(CureResponse rCure)
	{
		if (rCure.finalCure > 0)
		{
			UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(rCure.defender);
			if (unit != null)
			{
				UnitViewComponent component = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
				EHUDNumberRenderType hudType = (rCure.crit ? EHUDNumberRenderType.Cure_Crit : EHUDNumberRenderType.Cure);
				AddHudNumber(component.position, Vector3.up * 2f, hudType, rCure.finalCure, Color.white);
			}
		}
	}

	private void OnAttrChange(UnitView rUnit, EAttributeType rType)
	{
		if (rType == EAttributeType.Hp || rType == EAttributeType.SP)
		{
			SyncHp(rUnit);
		}
	}

	private void OnRoundChange(int nRoundNum)
	{
		ui.round.text = nRoundNum.ToString();
		foreach (KeyValuePair<UnitView, UIN_BattleHeroHeadItem> item in _headMap)
		{
			item.Value.Refresh(item.Key);
		}
	}

	private void OnQueueChange(bool roundStart)
	{
		BattleRenderTurnController turnCtrl = Singleton<BattleManager>.Instance.ctrl.turnCtrl;
		List<UnitView> list = ListPool<UnitView>.Get();
		if (turnCtrl.current != null)
		{
			list.Add(turnCtrl.current);
		}
		for (int i = 0; i < turnCtrl.afterQueue.Count; i++)
		{
			if (!turnCtrl.afterQueue.get_Item(i).IsDead())
			{
				list.Add(turnCtrl.afterQueue.get_Item(i));
			}
		}
		int count = list.Count;
		_orderPanel.OnQueueChange(list, roundStart);
		if (count > 0)
		{
			int index = list.Count - 1;
			UnitView actUnit = list.get_Item(index);
			foreach (KeyValuePair<UnitView, UIN_BattleHeroHeadItem> item in _headMap)
			{
				item.Value.OnTurn(actUnit);
			}
		}
		ListPool<UnitView>.Put(list);
		if (!roundStart || turnCtrl.afterQueue.Count > 0)
		{
			SyncSkillOrder();
		}
	}

	private void OnUnitRemove(UnitView unit)
	{
		if (_bossHpBar.unit == unit)
		{
			_bossHpBar.ClearData();
			_bossHpBar.Hide();
		}
		if (_hpMap.Remove(unit, out var value))
		{
			value.ClearData();
			_hpPool.HideOne(value);
		}
		if (_headMap.Remove(unit, out var value2))
		{
			value2.ClearData();
			_headPool.HideOne(value2);
		}
	}

	private void OnDispel(UnitView rUnit)
	{
		AddHudText(rUnit, EHUDNumberRenderType.Dispel);
	}

	private void OnWeaknessPoint(UnitView unit)
	{
		if (TryGetOrCreateHpBar(unit, out var rHpBar))
		{
			rHpBar?.SetWeaknessPoint(unit.weaknessPoint);
		}
	}

	private void OnUnitActive(UnitView unit, bool active)
	{
		if (TryGetOrCreateHpBar(unit, out var rHpBar))
		{
			if (active)
			{
				rHpBar.Show();
			}
			else
			{
				rHpBar.Hide();
			}
		}
	}

	private void OnUnitCombo(UnitView unit)
	{
		ShowCombo(unit).Forget();
	}

	private void OnUnitSelected(int unit, bool selected)
	{
		_orderPanel.OnUnitSelected(unit, selected);
	}

	private async UniTaskVoid ShowCombo(UnitView unit)
	{
		StopComboTimer();
		string assetPath = ((unit.unitType != EUnitType.Hero) ? TableCenter.monster.Get(unit.configID).MonsterPrefab_fullPath : TableCenter.skin.Get(unit.skinID).MiniL2D_fullPath);
		if (_entityHelper == null)
		{
			_entityHelper = UIEntityViewHelper.NewFromPool();
		}
		_entityHelper.ShowModel(assetPath, ui.comboRole);
		ui.comboRoot.gameObject.SetActive(value: true);
		uint nTimer = (_comboTimer = Singleton<TimerManager>.Instance.StartOneTimer(2f));
		await _comboTimer.AwaitTimer();
		if (isActive && _comboTimer == nTimer)
		{
			ui.comboRoot.gameObject.SetActive(value: false);
			_comboTimer = 0u;
		}
	}

	private void StopComboTimer()
	{
		if (_comboTimer != 0)
		{
			Singleton<TimerManager>.Instance.StopTimer(_comboTimer);
			_comboTimer = 0u;
		}
	}

	private void OnSkillSelect(UnitView unit, int skillID, bool selected)
	{
		if (selected)
		{
			int teamIndex = unit.teamIndex;
			CfgSkill cfgSkill = TableCenter.skill.Get(skillID);
			EWeaknessType elementType = (EWeaknessType)cfgSkill.ElementType;
			if (cfgSkill.WeaknessHit <= 0)
			{
				return;
			}
			foreach (KeyValuePair<UnitView, UIN_HpBar> item in _hpMap)
			{
				if (item.Key.teamIndex != teamIndex)
				{
					item.Value.LightWeakness(elementType);
				}
			}
			_bossHpBar?.LightWeakness(elementType);
		}
		else
		{
			for (int i = 0; i < _hpPool.listItems.Count; i++)
			{
				_hpPool.listItems.get_Item(i).ResetWeakness();
			}
			_bossHpBar?.ResetWeakness();
		}
	}

	private void ShowBossActiveSkillDesc(UnitView unit, int skillID)
	{
		SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (component != null && component.TryGetSkill(skillID, out var skill))
		{
			ManagerCenter.UI.ShowWindow<UIBattleBossSkillTip>(UD_BattleBossSkillTip.Create(skill));
		}
	}

	private void ShowBossPassiveSkillDesc(UnitView unit)
	{
		SkillViewComponent component = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (component == null)
		{
			return;
		}
		List<SkillViewComponent.SkillView> list = ListPool<SkillViewComponent.SkillView>.Get();
		foreach (SkillViewComponent.SkillView value in component.skillMap.Values)
		{
			if (value.skillType == ESkillType.Passive)
			{
				list.Add(value);
			}
		}
		ManagerCenter.UI.ShowWindow<UIBattleBossSkillTip>(UD_BattleBossSkillTip.Create(list));
		ListPool<SkillViewComponent.SkillView>.Put(list);
	}

	private void OnBtnSkip_Clicked()
	{
		Singleton<BattleManager>.Instance.Skip();
	}

	private void OnBtnAccelerate_Clicked()
	{
		Singleton<BattleManager>.Instance.ctrl.Accelerate(!Singleton<BattleManager>.Instance.ctrl.isAccelerate);
	}

	private void OnBtnSetting_Clicked()
	{
		ManagerCenter.UI.ShowWindowAsync<UISetting>(UD_Setting.CreateByBattle(UISettingTabType.SettingGame)).Forget();
	}

	private void OnBtnSkipCloseUp_Clicked()
	{
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		Singleton<BattleManager>.Instance.ctrl.SkipCloseUp(!data.skipCloseUp);
	}

	public void OnBattleAccelerate(bool acc)
	{
		ui.accOn.SetActive(acc);
		ui.accOff.SetActive(!acc);
	}

	public void OnBattleSkipCloseUp(bool skipCloseUp)
	{
		SetImageSprite(ui.skipCloseUp.background, APIUIBattle.GetSkipCloseUpIcon(skipCloseUp));
	}

	private void OnAutoClicked()
	{
		ChangeAutoBattle().Forget();
	}

	public void OnBattleAuto(bool auto)
	{
		ui.autoOn.SetActive(auto);
		ui.autoOff.SetActive(!auto);
	}

	private void OnDetailClicked()
	{
		if (!canShowDetail)
		{
			return;
		}
		int roleID = 0;
		int teamIndex = 0;
		IBaseBattleCommandView curCmd = Singleton<BattleManager>.Instance.ctrl.queueCtrl.curCmd;
		if (curCmd != null && curCmd.executorID > 0)
		{
			UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(curCmd.executorID);
			if (unit != null)
			{
				roleID = unit.configID;
				teamIndex = unit.teamIndex;
			}
		}
		UD_BattleDetail data = UD_BattleDetail.Create(teamIndex, roleID);
		ManagerCenter.UI.ShowWindow<UIBattleDetail>(data);
	}

	private void OnBtnGiveUp_Clicked()
	{
		Singleton<BattleManager>.Instance.GiveUp();
	}

	private void OnBtnRestart_Clicked()
	{
		Singleton<BattleManager>.Instance.RequestRestart();
	}

	private async UniTaskVoid ChangeAutoBattle()
	{
		bool autoBattle = Singleton<BattleManager>.Instance.ctrl.data.autoBattle;
		await Singleton<BattleManager>.Instance.AutoBattle(!autoBattle);
	}
}
