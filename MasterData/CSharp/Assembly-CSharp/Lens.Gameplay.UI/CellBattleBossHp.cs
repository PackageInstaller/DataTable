using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattleBossHp : UIModule
{
	private enum PetBreakLinkStatus
	{
		Disable,
		Init,
		Ready
	}

	private struct BattleToLimit
	{
		public int m_stack;

		public int m_buff;
	}

	protected const string MODULE_BUFF = "moduleBuff";

	protected const string TXT_NAME = "txt_name";

	protected const string GO_NO_BREAK = "go_noBreak";

	protected const string GO_BREAK = "go_break";

	protected const string GO_INFO_BOX = "go_infoBox";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_NAME_FX = "txt_nameFX";

	protected const string ANIM_BREAK_PLAY_ANIMATION = "anim_break_playAnimation";

	protected const string TXT_BREAK = "txt_break";

	protected const string GO_BREAK_TXT = "go_breakTxt";

	protected const string TXT_BREAK_BG = "txt_break_bg";

	protected const string ACTIVE_HP_SHIELD = "active_hpShield";

	protected const string ACTIVE_F_XHP_SHIELD = "active_FXhpShield";

	protected const string SLIDER_HP_SHIELD = "slider_hpShield";

	protected const string ACTIVE_SHIELD_FX = "active_ShieldFX";

	protected const string MODULE_BUFF_INFO = "moduleBuffInfo";

	protected const string GO_RAGE = "go_rage";

	protected const string GO_RAGE_TXT = "go_rageTxt";

	protected const string TXT_NAME_COLOR = "txt_name_color";

	protected const string TXT_LEVEL_COLOR = "txt_level_color";

	protected const string GO_DANGER_MARK = "go_danger_mark";

	protected const string TXT_LEVEL_LV_COLOR = "txt_level_lv_color";

	protected const string DANGER_MARK_COLOR = "danger_mark_color";

	protected const string GO_BREAK_ICON = "go_breakIcon";

	protected const string GO_BREAK_VX = "go_breakVX";

	protected const string CONCLUDE = "conclude";

	protected const string GO_TOUGHNESS_INFO_ROOT = "go_toughnessInfoRoot";

	protected const string GO_TOUGHNESS_INFO_ICON = "go_toughnessInfoIcon";

	protected const string TXT_TOUGHNESS_INFO_NUM = "txt_toughnessInfoNum";

	protected UIBindingBinderWrap<ModuleBattleBuff_Boss> m_moduleBuff;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goNoBreak;

	protected GameObjectBinderWrapBool m_goBreak;

	protected GameObjectBinderWrapBool m_goInfoBox;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameFx;

	protected LAnimationBinderWrap<string> m_animBreakPlayAnimation;

	protected LTextBinderWrap<string> m_txtBreak;

	protected GameObjectBinderWrapBool m_goBreakTxt;

	protected LTextBinderWrap<string> m_txtBreakBg;

	protected GameObjectBinderWrapBool m_activeHpShield;

	protected GameObjectBinderWrapBool m_activeFxhpShield;

	protected LImageBinderWrapFloat m_sliderHpShield;

	protected GameObjectBinderWrapBool m_activeShieldFx;

	protected UIBindingBinderWrap<ModuleBattleBuffInfoBox> m_moduleBuffInfo;

	protected GameObjectBinderWrapBool m_goRage;

	protected GameObjectBinderWrapBool m_goRageTxt;

	protected LTextMeshProUGUIBinderWrapColor m_txtNameColor;

	protected LTextMeshProUGUIBinderWrapColor m_txtLevelColor;

	protected GameObjectBinderWrapBool m_goDangerMark;

	protected LTextMeshProUGUIBinderWrapColor m_txtLevelLvColor;

	protected LImageBinderWrapColor m_dangerMarkColor;

	protected GameObjectBinderWrapBool m_goBreakIcon;

	protected GameObjectBinderWrapBool m_goBreakVx;

	protected UIBindingBinderWrap<CellBattleBossHp_CatchPoint> m_conclude;

	protected GameObjectBinderWrapBool m_goToughnessInfoRoot;

	protected GameObjectBinderWrapBool m_goToughnessInfoIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtToughnessInfoNum;

	protected const string BREAK_ANIM = "breakAnim";

	protected const string RECT_BREAK_BAR = "rectBreakBar";

	protected const string PRE_BREAK_NODE = "preBreakNode";

	protected const string PRE_BREAK_ICON = "preBreakIcon";

	protected const string BOSS_HP_TYPE_ANIM = "bossHpTypeAnim";

	protected const string EMPTY_WEAK_ANIM = "emptyWeakAnim";

	protected const string BREAK_EFFECT_SHOW = "breakEffectShow";

	protected const string HP_EFFECT_SHOW = "hpEffectShow";

	protected const string RECT_HP_SHIELD = "rect_hpShield";

	protected const string ANIM_SHIELD_BAR = "anim_shieldBar";

	protected const string ANIM_SHIELD_TOHP = "anim_shieldTohp";

	protected const string COVER_MASK = "coverMask";

	protected const string COVER_MASK_1 = "coverMask_1";

	protected const string RECT_BG = "rectBg";

	protected const string BAR_FURY_ANIM = "barFuryAnim";

	protected const string BAR_FURY_TXT_ANIM = "barFuryTxtAnim";

	protected const string MODULE_BATTLE_BUFF = "moduleBattleBuff";

	protected const string MODULE_BATTLE_BUFF_INFO = "moduleBattleBuffInfo";

	protected const string ELEMENT_LIST = "elementList";

	protected const string LIST_BOSS_HP_POINT = "list_bossHpPoint";

	protected const string LIST_KINS_ATK_POINT = "list_kinsAtkPoint";

	protected const string TOUGHNESS_DYNAMIC_NUM = "toughnessDynamicNum";

	protected Animation m_breakAnim;

	protected RectTransform m_rectBreakBar;

	protected RectTransform m_preBreakNode;

	protected RectTransform m_preBreakIcon;

	protected Animation m_bossHpTypeAnim;

	protected Animation m_emptyWeakAnim;

	protected HpEffectShow m_breakEffectShow;

	protected HpEffectShow m_hpEffectShow;

	protected RectTransform m_rectHpShield;

	protected Animation m_animShieldBar;

	protected Animation m_animShieldTohp;

	protected LImage m_coverMask;

	protected LImage m_coverMask1;

	protected RectTransform m_rectBg;

	protected Animation m_barFuryAnim;

	protected Animation m_barFuryTxtAnim;

	protected RectTransform m_moduleBattleBuff;

	protected RectTransform m_moduleBattleBuffInfo;

	protected LList m_elementList;

	protected LList m_listBossHpPoint;

	protected LList m_listKinsAtkPoint;

	protected LImage m_toughnessDynamicNum;

	private readonly Dictionary<int, BattleToLimit> m_listCountToLimit = new Dictionary<int, BattleToLimit>
	{
		{
			1,
			new BattleToLimit
			{
				m_stack = 7,
				m_buff = 7
			}
		},
		{
			2,
			new BattleToLimit
			{
				m_stack = 7,
				m_buff = 7
			}
		},
		{
			3,
			new BattleToLimit
			{
				m_stack = 4,
				m_buff = 4
			}
		}
	};

	private int m_listCount;

	private int m_lastEnemyEntityId = -1;

	private int m_enemyEntityId;

	private int m_configId;

	private int m_rageCounter;

	private PetBreakLinkStatus m_breakPointStatus;

	private float m_weakPoint;

	private List<int> m_elementLstData;

	private List<BossHpInfoArgs> m_hpInfoArgs;

	private List<KinsAtkPointArgs> m_kinsAtkPointArgs;

	private List<int> m_kinsAtkPointConfigs;

	private readonly List<int> m_allKinsAtkPointConfigs = new List<int>();

	private bool m_refreshEnabled = true;

	private bool m_isOpen;

	private int m_breakPointConfig;

	private bool m_isNotShowHp;

	private bool m_isShowShield;

	private bool m_noBreakFlag;

	private float m_lastBreakPercent = float.MinValue;

	private bool m_isRage;

	private bool m_inWeek;

	private bool m_toughnessEnabled;

	private int m_lastBreakCount = -1;

	private Vector2 m_preBreakPosZero = Vector2.zero;

	private Vector2 m_preBreakAnchorV2 = new Vector2(0f, 0.5f);

	private Vector2 m_anchorPos = new Vector2(0.5f, 0.5f);

	private GameObject m_cacheFx;

	private Material m_material;

	private Material m_material_1;

	private ModuleBattleBuff_Boss m_battleBuffModule;

	private ModuleBattleBuffInfoBox m_moduleBuffInfoBox;

	private TableComponent<CellBattleElement> m_battleElementTable;

	private TableComponent<CellBossHpPoint> m_bossHpPointTable;

	private TableComponent<CellKinsAtkPoint> m_kinsAtkPointTable;

	private const string m_fxShieldPath = "UI/UIEffect/BattleHp/FX.prefab";

	private const string m_toughnessNumberPathFormat = "Assets/Arts/UI/Icon/BuffS/tex_word_skillsbattlel_{0:00}.png";

	private const int m_toughnessNumberMax = 9;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_breakAnim = bind.GetComponent<Animation>("breakAnim");
		m_rectBreakBar = bind.GetComponent<RectTransform>("rectBreakBar");
		m_preBreakNode = bind.GetComponent<RectTransform>("preBreakNode");
		m_preBreakIcon = bind.GetComponent<RectTransform>("preBreakIcon");
		m_bossHpTypeAnim = bind.GetComponent<Animation>("bossHpTypeAnim");
		m_emptyWeakAnim = bind.GetComponent<Animation>("emptyWeakAnim");
		m_breakEffectShow = bind.GetComponent<HpEffectShow>("breakEffectShow");
		m_hpEffectShow = bind.GetComponent<HpEffectShow>("hpEffectShow");
		m_rectHpShield = bind.GetComponent<RectTransform>("rect_hpShield");
		m_animShieldBar = bind.GetComponent<Animation>("anim_shieldBar");
		m_animShieldTohp = bind.GetComponent<Animation>("anim_shieldTohp");
		m_coverMask = bind.GetComponent<LImage>("coverMask");
		m_coverMask1 = bind.GetComponent<LImage>("coverMask_1");
		m_rectBg = bind.GetComponent<RectTransform>("rectBg");
		m_barFuryAnim = bind.GetComponent<Animation>("barFuryAnim");
		m_barFuryTxtAnim = bind.GetComponent<Animation>("barFuryTxtAnim");
		m_moduleBattleBuff = bind.GetComponent<RectTransform>("moduleBattleBuff");
		m_moduleBattleBuffInfo = bind.GetComponent<RectTransform>("moduleBattleBuffInfo");
		m_elementList = bind.GetComponent<LList>("elementList");
		m_listBossHpPoint = bind.GetComponent<LList>("list_bossHpPoint");
		m_listKinsAtkPoint = bind.GetComponent<LList>("list_kinsAtkPoint");
		m_toughnessDynamicNum = bind.GetComponent<LImage>("toughnessDynamicNum");
		m_moduleBuff = new UIBindingBinderWrap<ModuleBattleBuff_Boss>("moduleBuff", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goNoBreak = new GameObjectBinderWrapBool("go_noBreak", bind);
		m_goBreak = new GameObjectBinderWrapBool("go_break", bind);
		m_goInfoBox = new GameObjectBinderWrapBool("go_infoBox", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtNameFx = new LTextMeshProUGUIBinderWrap<string>("txt_nameFX", bind);
		m_animBreakPlayAnimation = new LAnimationBinderWrap<string>("anim_break_playAnimation", bind);
		m_txtBreak = new LTextBinderWrap<string>("txt_break", bind);
		m_goBreakTxt = new GameObjectBinderWrapBool("go_breakTxt", bind);
		m_txtBreakBg = new LTextBinderWrap<string>("txt_break_bg", bind);
		m_activeHpShield = new GameObjectBinderWrapBool("active_hpShield", bind);
		m_activeFxhpShield = new GameObjectBinderWrapBool("active_FXhpShield", bind);
		m_sliderHpShield = new LImageBinderWrapFloat("slider_hpShield", bind);
		m_activeShieldFx = new GameObjectBinderWrapBool("active_ShieldFX", bind);
		m_moduleBuffInfo = new UIBindingBinderWrap<ModuleBattleBuffInfoBox>("moduleBuffInfo", bind, this);
		m_goRage = new GameObjectBinderWrapBool("go_rage", bind);
		m_goRageTxt = new GameObjectBinderWrapBool("go_rageTxt", bind);
		m_txtNameColor = new LTextMeshProUGUIBinderWrapColor("txt_name_color", bind);
		m_txtLevelColor = new LTextMeshProUGUIBinderWrapColor("txt_level_color", bind);
		m_goDangerMark = new GameObjectBinderWrapBool("go_danger_mark", bind);
		m_txtLevelLvColor = new LTextMeshProUGUIBinderWrapColor("txt_level_lv_color", bind);
		m_dangerMarkColor = new LImageBinderWrapColor("danger_mark_color", bind);
		m_goBreakIcon = new GameObjectBinderWrapBool("go_breakIcon", bind);
		m_goBreakVx = new GameObjectBinderWrapBool("go_breakVX", bind);
		m_conclude = new UIBindingBinderWrap<CellBattleBossHp_CatchPoint>("conclude", bind, this);
		m_goToughnessInfoRoot = new GameObjectBinderWrapBool("go_toughnessInfoRoot", bind);
		m_goToughnessInfoIcon = new GameObjectBinderWrapBool("go_toughnessInfoIcon", bind);
		m_txtToughnessInfoNum = new LTextMeshProUGUIBinderWrap<string>("txt_toughnessInfoNum", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleBuff.Dispose();
		m_moduleBuffInfo.Dispose();
		m_conclude.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_battleBuffModule = AddModule<ModuleBattleBuff_Boss, GameObject>(this, m_moduleBattleBuff.gameObject);
		m_moduleBuffInfoBox = AddModule<ModuleBattleBuffInfoBox, GameObject>(this, m_moduleBattleBuffInfo.gameObject);
		m_battleElementTable = AddComponent<TableComponent<CellBattleElement>>();
		m_bossHpPointTable = AddComponent<TableComponent<CellBossHpPoint>>();
		m_kinsAtkPointTable = AddComponent<TableComponent<CellKinsAtkPoint>>();
		EnsureListHandlers();
		m_goInfoBox.Value = false;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_material = new Material(m_coverMask.material);
		m_coverMask.material = m_material;
		m_material_1 = new Material(m_coverMask1.material);
		m_coverMask1.material = m_material_1;
		EnsureListHandlers();
		m_goInfoBox.Value = false;
		OnUnregisterEvents();
		m_isOpen = true;
		if (m_refreshEnabled)
		{
			RegisterRefreshEvents();
		}
		m_isNotShowHp = false;
		ClearShieldVisual();
		if (m_refreshEnabled)
		{
			SyncShieldFromEntity(hideIfNone: false);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		m_noBreakFlag = false;
		m_isRage = false;
		m_rageCounter = 0;
		m_goNoBreak.Value = false;
		m_goRage.Value = false;
		m_goToughnessInfoRoot.Value = false;
		m_lastBreakCount = -1;
		m_breakPointStatus = PetBreakLinkStatus.Disable;
		ApplyBreakPointVisibility(PetBreakLinkStatus.Disable);
		if (m_isNotShowHp)
		{
			m_bossHpTypeAnim.Play("anim_battle_bossHp_switch2Shield");
		}
	}

	public override void OnClose()
	{
		m_isOpen = false;
		base.OnClose();
		if (m_material != null)
		{
			UnityEngine.Object.Destroy(m_material);
			m_material = null;
		}
		if (m_material_1 != null)
		{
			UnityEngine.Object.Destroy(m_material_1);
			m_material_1 = null;
		}
		OnUnregisterEvents();
		m_lastEnemyEntityId = -1;
		LList elementList = m_elementList;
		elementList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(elementList.onAddHandler, new Action<GameObject, int, bool>(AddElementLst));
		LList listBossHpPoint = m_listBossHpPoint;
		listBossHpPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listBossHpPoint.onAddHandler, new Action<GameObject, int, bool>(AddBossPoint));
		if (m_listKinsAtkPoint != null)
		{
			LList listKinsAtkPoint = m_listKinsAtkPoint;
			listKinsAtkPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listKinsAtkPoint.onAddHandler, new Action<GameObject, int, bool>(AddKinsAtkPoint));
		}
		if (m_cacheFx != null)
		{
			PrefabManager.Instance.Destroy(m_cacheFx);
			m_cacheFx = null;
		}
	}

	public void SetRefreshEnabled(bool enabled)
	{
		if (m_refreshEnabled != enabled)
		{
			m_refreshEnabled = enabled;
			if (!enabled)
			{
				OnUnregisterEvents(clearTimers: false);
				m_animShieldTohp.Stop();
				m_animShieldBar.Stop();
				ClearShieldVisual();
			}
			else if (m_isOpen)
			{
				RegisterRefreshEvents();
				OnEventPlayerLevelChange(EWorldEvent.HeroLevelChange, null);
				SyncShieldFromEntity();
			}
		}
	}

	private void RegisterRefreshEvents()
	{
		m_timer.AddTimer("cellBattleBossHP", OnUpdateFunc, 0.1f);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonIntEventArgs>("AddShield", onEventAddShield);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonFloatEventArgs>("RefreshShield", onEventRefreshShield);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<Lens.Gameplay.Modules.BigWorld.BaseEventArgs>("RemoveShield", onEventRemoveShield);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonIntEventArgs>("bossHpIndexChange", onEventBossHpIndexChange);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroLevelChange, OnEventPlayerLevelChange);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void OnUnregisterEvents(bool clearTimers = true)
	{
		if (clearTimers)
		{
			m_timer.ClearTimer();
		}
		else
		{
			m_timer.RemoveTimer("cellBattleBossHP");
		}
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonIntEventArgs>("AddShield", onEventAddShield);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonFloatEventArgs>("RefreshShield", onEventRefreshShield);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<Lens.Gameplay.Modules.BigWorld.BaseEventArgs>("RemoveShield", onEventRemoveShield);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonIntEventArgs>("bossHpIndexChange", onEventBossHpIndexChange);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroLevelChange, OnEventPlayerLevelChange);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
	}

	private void OnUpdateFunc(float deltaTime)
	{
		if (!m_refreshEnabled || !m_isOpen || m_enemyEntityId <= 0)
		{
			return;
		}
		RefreshWeak();
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_enemyEntityId);
		AliveEntity aliveEntity2 = aliveEntity?.GetEntity<AliveEntity>();
		if (aliveEntity2 != null)
		{
			AliveData data = aliveEntity2.data;
			AliveProperty aliveProperty = data.aliveProperty;
			float hp = aliveProperty.hp;
			float maxHp = aliveProperty.maxHp;
			float hp2 = hp / maxHp;
			m_hpEffectShow.SetHp(hp2);
			m_hpEffectShow.SetHpData(Mathf.FloorToInt(hp));
			m_conclude.Value.CheckCatch(aliveEntity);
			float weaknessPointMax = aliveProperty.weaknessPointMax;
			float weaknessPoint = aliveProperty.weaknessPoint;
			bool inWeakState = data.controlProperty.inWeakState;
			RefreshBreakTriggerPoints(weaknessPoint, weaknessPointMax, inWeakState);
			RefreshToughnessInfo(data);
			TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configId);
			if (!(data2 == null))
			{
				data2.TryGetBasePet(out var _);
			}
		}
	}

	private void onEventAddShield(CommonIntEventArgs args)
	{
		if (m_refreshEnabled && m_isOpen && m_enemyEntityId == args.entityId)
		{
			SyncShieldFromEntity();
		}
	}

	private void onEventRefreshShield(CommonFloatEventArgs args)
	{
		if (m_refreshEnabled && m_isOpen && m_enemyEntityId == args.entityId)
		{
			SyncShieldFromEntity();
		}
	}

	private void onEventRemoveShield(Lens.Gameplay.Modules.BigWorld.BaseEventArgs args)
	{
		if (m_refreshEnabled && m_isOpen && m_enemyEntityId == args.entityId)
		{
			HideShield();
		}
	}

	private void ShowShield()
	{
		if (!m_isShowShield)
		{
			m_isShowShield = true;
			m_animShieldBar.Stop();
			m_animShieldBar.Play("anim_shield_bar_hurt_reset");
			PlayShieldTohp("anim_boss_hp2shield");
			m_activeShieldFx.Value = true;
			m_activeFxhpShield.Value = true;
			SetFxVisible(isVisible: true);
			m_activeHpShield.Value = true;
		}
	}

	private void HideShield()
	{
		if (m_isShowShield)
		{
			m_isShowShield = false;
			m_animShieldBar.Stop();
			PlayShieldTohp("anim_boss_shield2hp");
			ClearShieldVisual();
		}
	}

	private void PlayShieldTohp(string clipName)
	{
		m_timer.RemoveTimer("stopShieldTohp");
		m_animShieldTohp.Play(clipName);
		AnimationClip clip = m_animShieldTohp.GetClip(clipName);
		if (clip != null)
		{
			m_timer.AddTimerOnce("stopShieldTohp", (float dt) =>
			{
				m_animShieldTohp.Stop();
			}, clip.length);
		}
	}

	private void ClearShieldVisual()
	{
		m_isShowShield = false;
		m_activeShieldFx.Value = false;
		m_activeHpShield.Value = false;
		m_activeFxhpShield.Value = false;
		if (m_cacheFx != null)
		{
			m_cacheFx.SetActive(value: false);
		}
	}

	private void SyncShieldFromEntity(bool hideIfNone = true)
	{
		if (m_enemyEntityId > 0)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_enemyEntityId);
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				SyncShieldUI(aliveEntity.GetEntity<AliveEntity>().data.aliveProperty, hideIfNone);
			}
		}
	}

	private void SyncShieldUI(AliveProperty aliveProperty, bool hideIfNone = true)
	{
		if (HasVisibleShield(aliveProperty))
		{
			ShowShield();
			UpdateShield();
		}
		else if (hideIfNone)
		{
			HideShield();
		}
	}

	private static bool HasVisibleShield(AliveProperty aliveProperty)
	{
		List<ShieldData> shieldOutputValueList = aliveProperty.shieldOutputValueList;
		for (int i = 0; i < shieldOutputValueList.Count; i++)
		{
			if (shieldOutputValueList.get_Item(i).isShowShieldUI && shieldOutputValueList.get_Item(i).shieldHp > 0)
			{
				return true;
			}
		}
		List<ShieldData> shieldHitValueList = aliveProperty.shieldHitValueList;
		for (int j = 0; j < shieldHitValueList.Count; j++)
		{
			if (shieldHitValueList.get_Item(j).isShowShieldUI && shieldHitValueList.get_Item(j).shieldHp > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void onEventBossHpIndexChange(CommonIntEventArgs args)
	{
		if (m_refreshEnabled && m_isOpen && m_enemyEntityId == args.entityId)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_enemyEntityId);
			InitHp(aliveEntity);
			RefreshBossHpPointList(aliveEntity);
			m_conclude.Value.LocateStarPosition(aliveEntity);
		}
	}

	private void OnEventPlayerLevelChange(EWorldEvent _, VarList args)
	{
		if (!m_refreshEnabled || !m_isOpen)
		{
			return;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_enemyEntityId);
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop && aliveEntity != null && aliveEntity.IsValid())
		{
			AliveData data = aliveEntity.GetEntity<MonsterEntity>().data;
			if (data != null)
			{
				SetDangerColor(data);
			}
		}
	}

	private void OnMainControlSet(EPlayerEvent _, VarList args)
	{
		OnEventPlayerLevelChange(EWorldEvent.HeroLevelChange, null);
	}

	private void AddElementLst(GameObject go, int index, bool isAnim)
	{
		m_battleElementTable.Spawn(go, index).SetElement(m_elementLstData.get_Item(index));
	}

	private void AddBossPoint(GameObject go, int index, bool isAnim)
	{
		m_bossHpPointTable.Spawn(go, index).SetBossHpInfo(m_hpInfoArgs.get_Item(index));
	}

	private void AddKinsAtkPoint(GameObject go, int index, bool isAnim)
	{
		m_kinsAtkPointTable.Spawn(go, index).SetPointInfo(m_kinsAtkPointArgs.get_Item(index));
	}

	public void InitBoss(int enemyId, int listCount)
	{
		EnsureListHandlers();
		m_listCount = listCount;
		float aniLength = 0f;
		if (m_lastEnemyEntityId != enemyId)
		{
			string text = ((m_listCount == 1) ? "anim_battle_bossHp_show" : "anim_battle_bossHp_show_simple");
			aniLength = m_bossHpTypeAnim.GetClip(text).length;
			m_bossHpTypeAnim.Play(text);
			m_lastEnemyEntityId = enemyId;
		}
		m_enemyEntityId = enemyId;
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(enemyId);
		if (!aliveEntity.IsValid())
		{
			return;
		}
		AliveData aliveData = null;
		aliveData = ((!AzurWorld.KiboDuelSystemMgr.isNestCoop) ? ((AliveData)aliveEntity.GetEntity<MonsterEntity>().data) : ((AliveData)aliveEntity.GetEntity<KiBoBossEntity>().data));
		if (aliveData == null)
		{
			return;
		}
		m_configId = aliveData.configId;
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_configId);
		int hpBarWeakness = data.hpBarWeakness;
		m_goBreak.Value = hpBarWeakness == 1;
		string value = aliveData.configName;
		if (aliveData is MonsterData monsterData)
		{
			value = monsterData.GetMonsterNameString();
		}
		m_txtName.Value = value;
		m_txtNameFx.Value = value;
		m_txtLevel.Value = aliveData.level.ToString();
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			SetDangerColor(aliveData);
		}
		else
		{
			m_goDangerMark.Value = false;
			m_txtNameColor.Value = Color.white;
			m_txtLevelColor.Value = Color.white;
			m_txtLevelLvColor.Value = Color.white;
		}
		m_battleBuffModule.InitBuff(aliveEntity, m_listCountToLimit.get_Item(listCount).m_stack, m_listCountToLimit.get_Item(listCount).m_buff, subBuff: false);
		m_battleBuffModule.SetHPType(m_listCount);
		InitHp(aliveEntity);
		if (m_refreshEnabled)
		{
			SyncShieldUI(aliveData.aliveProperty);
		}
		RefreshBossHpPointList(aliveEntity);
		m_conclude.Value.LocateStarPosition(aniLength, aliveEntity);
		List<int> element = data.element;
		if (m_elementLstData == null)
		{
			m_elementLstData = new List<int>();
		}
		m_elementLstData.Clear();
		foreach (int item in element)
		{
			m_elementLstData.Add(item);
		}
		m_elementList.totalCount = m_elementLstData.Count;
		m_elementList.ReloadData();
		InitBreakTriggerPoints(data);
		m_toughnessEnabled = IsDynamicToughnessEnabled(aliveData);
		m_lastBreakCount = -1;
		if (!m_toughnessEnabled)
		{
			m_goToughnessInfoRoot.Value = false;
		}
	}

	private void EnsureListHandlers()
	{
		if (m_elementList != null && m_elementList.onAddHandler == null)
		{
			LList elementList = m_elementList;
			elementList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(elementList.onAddHandler, new Action<GameObject, int, bool>(AddElementLst));
		}
		if (m_listBossHpPoint != null && m_listBossHpPoint.onAddHandler == null)
		{
			LList listBossHpPoint = m_listBossHpPoint;
			listBossHpPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listBossHpPoint.onAddHandler, new Action<GameObject, int, bool>(AddBossPoint));
		}
		if (m_listKinsAtkPoint != null && m_listKinsAtkPoint.onAddHandler == null)
		{
			LList listKinsAtkPoint = m_listKinsAtkPoint;
			listKinsAtkPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listKinsAtkPoint.onAddHandler, new Action<GameObject, int, bool>(AddKinsAtkPoint));
		}
	}

	private void SetDangerColor(AliveData aliveData)
	{
		TDEnemyMark data = TDBaseTable<TDEnemyMarkTable, TDEnemyMark, int>.GetData(1);
		if (!(data == null))
		{
			Color color = Color.white;
			Color color2 = Color.white;
			int num = aliveData.level - GetPlayerLv(data.displaymode);
			int num2 = 0;
			if (data.normalmarkParameter.get_Item(0) <= num)
			{
				num2++;
			}
			if (data.hardmarkParameter.get_Item(0) <= num)
			{
				num2++;
			}
			switch (num2)
			{
			case 0:
				m_goDangerMark.Value = false;
				break;
			case 1:
				m_goDangerMark.Value = false;
				ColorUtility.TryParseHtmlString("#" + data.normalnamemarkcolor, out color);
				ColorUtility.TryParseHtmlString("#" + data.normallvmarkcolor, out color2);
				break;
			case 2:
				m_goDangerMark.Value = true;
				ColorUtility.TryParseHtmlString("#" + data.hardnamemarkcolor, out color);
				ColorUtility.TryParseHtmlString("#" + data.hardlvmarkcolor, out color2);
				break;
			}
			m_txtNameColor.Value = color;
			m_txtLevelColor.Value = color2;
			m_txtLevelLvColor.Value = color2;
			m_dangerMarkColor.Value = color2;
		}
	}

	private static int GetPlayerLv(int displayMode)
	{
		switch (displayMode)
		{
		case 1:
		{
			FormationHero formationHero = AzurWorld.playerMgr.myPlayerData.GetFormationHero(AzurWorld.playerMgr.myPlayerData.formationMainControlIndex);
			if (formationHero == null)
			{
				return int.MaxValue;
			}
			return AzurWorld.playerMgr.myPlayerData.heroData.GetHero(formationHero.createData.heroGuid)?.lv ?? int.MaxValue;
		}
		case 2:
		{
			int num = -1;
			foreach (KeyValuePair<int, FormationHero> formationHero2 in AzurWorld.playerMgr.myPlayerData.formationHeroes)
			{
				Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(formationHero2.Value.createData.heroGuid);
				if (hero != null)
				{
					num = Math.Max(num, hero.lv);
				}
			}
			if (num < 0)
			{
				return int.MaxValue;
			}
			return num;
		}
		default:
			return int.MaxValue;
		}
	}

	private void InitHp(EntityHandle entity)
	{
		AliveProperty aliveProperty = entity.GetEntity<AliveEntity>().data.aliveProperty;
		float hp = aliveProperty.hp;
		float maxHp = aliveProperty.maxHp;
		int hpData = Mathf.FloorToInt(hp);
		Mathf.FloorToInt(maxHp);
		m_hpEffectShow.InitHp(hp / maxHp);
		m_hpEffectShow.SetCatchIconData(entity.GetEntity<AliveEntity>().data);
		m_hpEffectShow.SetHpData(hpData);
	}

	private void RefreshBossHpPointList(EntityHandle entity)
	{
		if (!(m_listBossHpPoint == null))
		{
			AliveProperty aliveProperty = entity.GetEntity<AliveEntity>().data.aliveProperty;
			if (m_hpInfoArgs == null)
			{
				m_hpInfoArgs = new List<BossHpInfoArgs>();
			}
			m_hpInfoArgs.Clear();
			for (int i = 0; i < aliveProperty.hpCount; i++)
			{
				m_hpInfoArgs.Add(new BossHpInfoArgs
				{
					active_point = (aliveProperty.hpIndex <= i),
					active_curPoint = (aliveProperty.hpIndex == i)
				});
			}
			m_listBossHpPoint.totalCount = m_hpInfoArgs.Count;
			m_listBossHpPoint.ReloadData();
		}
	}

	private void UpdateShield()
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_enemyEntityId);
		if (aliveEntity != null)
		{
			AliveProperty aliveProperty = aliveEntity.GetEntity<AliveEntity>().data.aliveProperty;
			float maxHp = aliveProperty.maxHp;
			if (aliveProperty.luaShieldOutputCount > 0)
			{
				UpdateShieldDisplay(aliveProperty.luaShieldOutputHp, maxHp);
			}
			else if (aliveProperty.luaShieldHitCount > 0)
			{
				UpdateShieldDisplay(aliveProperty.luaShieldHitHp, maxHp);
			}
		}
	}

	private void UpdateShieldDisplay(float shieldHp, float maxHp)
	{
		if (m_material == null || m_material_1 == null)
		{
			return;
		}
		if (shieldHp <= maxHp)
		{
			if (!m_activeFxhpShield.Value)
			{
				m_animShieldBar.Stop();
				m_animShieldBar.Play("anim_shield_bar_hurt_reset");
				m_activeFxhpShield.Value = true;
			}
			float num = shieldHp / maxHp;
			num = num * 0.905f + 0.055f;
			m_material.SetFloat("_Intensity", 1f - num);
			m_material_1.SetFloat("_Intensity", 1f - num);
			num = Mathf.Clamp(num, 0.055f, 0.96f);
			if (!Mathf.Approximately(m_sliderHpShield.Value, num))
			{
				m_animShieldBar.Stop();
				m_animShieldBar.Play("anim_shield_bar_hurt");
			}
			m_anchorPos.x = num;
			m_sliderHpShield.Value = num;
			m_rectHpShield.anchorMin = m_anchorPos;
			m_rectHpShield.anchorMax = m_anchorPos;
			m_rectHpShield.anchoredPosition = Vector2.zero;
		}
		else
		{
			m_activeFxhpShield.Value = false;
			m_sliderHpShield.Value = 1f;
			m_material.SetFloat("_Intensity", 1f);
			m_material_1.SetFloat("_Intensity", 1f);
		}
	}

	private void DoRage(bool flag, int intV, bool f)
	{
		if (m_isRage == flag)
		{
			return;
		}
		m_isRage = flag;
		m_rageCounter = intV;
		if (flag)
		{
			m_barFuryAnim.Play("anim_BossHP_furry_open");
			m_barFuryTxtAnim.Play("anim_BossHP_furryword_open");
			AnimationClip clip = m_barFuryAnim.GetClip("anim_BossHP_furry_open");
			m_timer.AddTimerOnce("playBarFuryAnim_open", (float deltaTime) =>
			{
				m_barFuryAnim.Play("anim_BossHP_furry_loop");
				m_barFuryTxtAnim.Play("anim_BossHP_furryword_loop");
			}, (clip != null) ? clip.length : 5.74f);
			m_timer.RemoveTimer("playBarFuryAnim_close");
			m_timer.RemoveTimer("playBarFuryTxtAnim_close");
			m_goRage.Value = m_isRage;
			m_goRageTxt.Value = m_isRage;
			return;
		}
		m_timer.RemoveTimer("playBarFuryAnim_open");
		m_barFuryAnim.Play("anim_BossHP_furry_close");
		m_barFuryTxtAnim.Play("anim_BossHP_furryword_close");
		AnimationClip clip2 = m_barFuryAnim.GetClip("anim_BossHP_furry_close");
		float interval = ((clip2 != null) ? clip2.length : 2.8f);
		m_timer.AddTimerOnce("playBarFuryAnim_close", (float deltaTime) =>
		{
			m_goRage.Value = false;
			m_barFuryAnim.Stop();
		}, interval);
		m_timer.AddTimerOnce("playBarFuryTxtAnim_close", (float deltaTime) =>
		{
			m_goRageTxt.Value = false;
			m_barFuryTxtAnim.Stop();
		}, interval);
	}

	private void DoNoBreak(bool flag, AliveProperty aliveProperty)
	{
		if (flag)
		{
			RefreshBreakTxt(aliveProperty);
		}
		if (m_noBreakFlag == flag)
		{
			if (!flag && !m_timer.FindTimer("hideBreakTxt"))
			{
				m_goNoBreak.Value = false;
			}
			return;
		}
		m_noBreakFlag = flag;
		if (flag)
		{
			m_goNoBreak.Value = flag;
			m_goBreakTxt.Value = flag;
			m_emptyWeakAnim.Stop();
			m_emptyWeakAnim.Play("anim_battle_bossBreak_icon_show");
			m_breakAnim.Stop();
			m_breakAnim.Play("anim_damagemult_show");
			return;
		}
		m_emptyWeakAnim.Stop();
		m_emptyWeakAnim.Play("anim_battle_bossBreak_icon_hide");
		m_breakAnim.Stop();
		m_breakAnim.Play("anim_damagemult_hide");
		float a = m_emptyWeakAnim.GetClip("anim_battle_bossBreak_icon_hide")?.length ?? 0.2f;
		float b = m_breakAnim.GetClip("anim_damagemult_hide")?.length ?? 0.2f;
		m_timer.AddTimerOnce("hideBreakTxt", (float deltaTime) =>
		{
			m_goBreakTxt.Value = false;
			m_emptyWeakAnim.Stop();
			m_breakAnim.Stop();
		}, Mathf.Max(a, b));
	}

	private void RefreshBreakTxt(AliveProperty aliveProperty)
	{
		float num = aliveProperty.breakDmgUp * 100f + 100f;
		if (!Mathf.Approximately(num, m_lastBreakPercent))
		{
			m_lastBreakPercent = num;
			string value = "x" + num + "%";
			m_txtBreak.Value = value;
			m_txtBreakBg.Value = value;
		}
	}

	private void RefreshWeak()
	{
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_enemyEntityId);
		if (aliveEntity != null)
		{
			AliveData data = aliveEntity.GetEntity<AliveEntity>().data;
			AliveProperty aliveProperty = data.aliveProperty;
			bool inWeakState = data.controlProperty.inWeakState;
			float weaknessPoint = aliveProperty.weaknessPoint;
			float weaknessPointMax = aliveProperty.weaknessPointMax;
			if (weaknessPoint < m_weakPoint)
			{
				m_breakEffectShow.SetHp(weaknessPoint / weaknessPointMax);
			}
			else
			{
				m_breakEffectShow.InitHp(weaknessPoint / weaknessPointMax);
			}
			m_weakPoint = weaknessPoint;
			m_inWeek = inWeakState;
			DoNoBreak(inWeakState, aliveProperty);
			DoRage(data.controlProperty.isRage, data.controlProperty.rageCounter, inWeakState);
		}
	}

	private void RefreshToughnessInfo(AliveData aliveData)
	{
		if (!m_toughnessEnabled)
		{
			return;
		}
		EWeakBreakState weakState = aliveData.controlProperty.GetWeakState();
		int breakCount = GetBreakCount(aliveData);
		if (breakCount < 1)
		{
			m_goToughnessInfoRoot.Value = false;
			m_lastBreakCount = breakCount;
			return;
		}
		bool flag = weakState == EWeakBreakState.WeakBreaking;
		m_goToughnessInfoRoot.Value = !flag;
		if (breakCount != m_lastBreakCount)
		{
			m_txtToughnessInfoNum.Value = breakCount.ToString();
			RefreshToughnessNumberImage(breakCount);
		}
		m_lastBreakCount = breakCount;
	}

	private void RefreshToughnessNumberImage(int count)
	{
		int num = Mathf.Clamp(count, 0, 9);
		string path = $"Assets/Arts/UI/Icon/BuffS/tex_word_skillsbattlel_{num:00}.png";
		m_toughnessDynamicNum.LoadSprite(path, isAtlas: true, ELImageLoadType.ForceSync);
	}

	private int GetBreakCount(AliveData data)
	{
		return data.aliveProperty.lookupBreakCount;
	}

	private bool IsDynamicToughnessEnabled(AliveData data)
	{
		return data.aliveProperty.dynamicToughnessEnabled;
	}

	private void ChangeBreakPointStatus(PetBreakLinkStatus status)
	{
		if (m_breakPointStatus != status)
		{
			PetBreakLinkStatus breakPointStatus = m_breakPointStatus;
			m_breakPointStatus = status;
			ApplyBreakPointVisibility(status, breakPointStatus);
		}
	}

	private void ApplyBreakPointVisibility(PetBreakLinkStatus status, PetBreakLinkStatus prevStatus = PetBreakLinkStatus.Disable)
	{
		switch (status)
		{
		case PetBreakLinkStatus.Init:
			m_preBreakIcon.gameObject.SetActive(value: true);
			m_goBreakIcon.Value = true;
			m_goBreakVx.Value = false;
			m_preBreakNode.gameObject.SetActive(value: true);
			m_animBreakPlayAnimation.Value = "anim_battle_HP_petlink_init";
			break;
		case PetBreakLinkStatus.Ready:
			m_preBreakIcon.gameObject.SetActive(value: true);
			m_goBreakIcon.Value = false;
			m_goBreakVx.Value = true;
			m_preBreakNode.gameObject.SetActive(value: true);
			m_animBreakPlayAnimation.Value = ((prevStatus == PetBreakLinkStatus.Disable) ? "anim_battle_HP_petlink_ready_change" : "anim_battle_HP_petlink_ready");
			break;
		default:
			m_preBreakIcon.gameObject.SetActive(value: false);
			m_goBreakIcon.Value = false;
			m_goBreakVx.Value = false;
			m_preBreakNode.gameObject.SetActive(value: false);
			break;
		}
	}

	private void InitBreakTriggerPoints(TDEnemy enemyTpl)
	{
		m_breakPointConfig = enemyTpl.breakPoint;
		List<int> kinsAtkPoint = enemyTpl.kinsAtkPoint;
		if (m_kinsAtkPointConfigs == null)
		{
			m_kinsAtkPointConfigs = new List<int>();
		}
		m_kinsAtkPointConfigs.Clear();
		m_allKinsAtkPointConfigs.Clear();
		if (kinsAtkPoint != null)
		{
			m_allKinsAtkPointConfigs.AddRange(kinsAtkPoint);
			m_allKinsAtkPointConfigs.Sort((int a, int b) => b.CompareTo(a));
			foreach (int allKinsAtkPointConfig in m_allKinsAtkPointConfigs)
			{
				if (allKinsAtkPointConfig > m_breakPointConfig)
				{
					m_kinsAtkPointConfigs.Add(allKinsAtkPointConfig);
				}
			}
		}
		if (m_kinsAtkPointArgs == null)
		{
			m_kinsAtkPointArgs = new List<KinsAtkPointArgs>();
		}
		m_kinsAtkPointArgs.Clear();
		for (int num = 0; num < m_kinsAtkPointConfigs.Count; num++)
		{
			m_kinsAtkPointArgs.Add(new KinsAtkPointArgs
			{
				anchorX = (float)m_kinsAtkPointConfigs.get_Item(num) / 10000f,
				status = 1
			});
		}
		if (m_listKinsAtkPoint != null)
		{
			m_listKinsAtkPoint.totalCount = m_kinsAtkPointArgs.Count;
			m_listKinsAtkPoint.ReloadData();
		}
		if (m_breakPointConfig > 0)
		{
			m_preBreakAnchorV2.x = (float)m_breakPointConfig / 10000f;
			m_preBreakIcon.anchorMin = m_preBreakAnchorV2;
			m_preBreakIcon.anchorMax = m_preBreakAnchorV2;
			m_preBreakIcon.anchoredPosition = m_preBreakPosZero;
		}
		m_breakPointStatus = PetBreakLinkStatus.Disable;
		ApplyBreakPointVisibility(PetBreakLinkStatus.Disable);
	}

	private void RefreshBreakTriggerPoints(float weaknessPoint, float weaknessPointMax, bool inWeakState)
	{
		if (weaknessPointMax <= 0f)
		{
			return;
		}
		float num = weaknessPoint / weaknessPointMax;
		if (m_breakPointConfig <= 0 && m_kinsAtkPointConfigs.Count == 0)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Disable);
			return;
		}
		if (inWeakState)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Disable);
			SetAllKinsAtkStatus(0);
			return;
		}
		MonsterData monsterData = EntityManager.GetAliveEntity(m_enemyEntityId)?.GetEntity<MonsterEntity>()?.data;
		bool flag = monsterData?.IsWeaknessPointBreak ?? false;
		int num2 = -1;
		float num3 = 0f;
		if (monsterData != null && monsterData.WeaknessPointIdx >= 0 && monsterData.WeaknessIdxCoolDownTime > 0f)
		{
			if (monsterData.WeaknessPointIdx < m_allKinsAtkPointConfigs.Count)
			{
				int item = m_allKinsAtkPointConfigs.get_Item(monsterData.WeaknessPointIdx);
				num2 = m_kinsAtkPointConfigs.IndexOf(item);
			}
			num3 = monsterData.WeaknessIdxCoolDownTime;
		}
		if ((m_breakPointConfig > 0) & flag)
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Ready);
			SetAllKinsAtkStatus(0);
			return;
		}
		if (m_breakPointConfig > 0)
		{
			m_preBreakAnchorV2.x = (float)m_breakPointConfig / 10000f;
			m_preBreakIcon.anchorMin = m_preBreakAnchorV2;
			m_preBreakIcon.anchorMax = m_preBreakAnchorV2;
			m_preBreakIcon.anchoredPosition = m_preBreakPosZero;
			ChangeBreakPointStatus(PetBreakLinkStatus.Init);
		}
		else
		{
			ChangeBreakPointStatus(PetBreakLinkStatus.Disable);
		}
		bool flag2 = false;
		for (int i = 0; i < m_kinsAtkPointConfigs.Count; i++)
		{
			float num4 = (float)m_kinsAtkPointConfigs.get_Item(i) / 10000f;
			int num5 = ((i == num2 && num3 > 0f) ? 2 : ((num >= num4) ? 1 : 0));
			KinsAtkPointArgs value = m_kinsAtkPointArgs.get_Item(i);
			value.anchorX = num4;
			if (value.status != num5)
			{
				value.status = num5;
				flag2 = true;
			}
			m_kinsAtkPointArgs.set_Item(i, value);
		}
		if (flag2 && m_listKinsAtkPoint != null)
		{
			m_listKinsAtkPoint.ReloadData();
		}
	}

	private void SetAllKinsAtkStatus(int status)
	{
		bool flag = false;
		for (int i = 0; i < m_kinsAtkPointArgs.Count; i++)
		{
			KinsAtkPointArgs value = m_kinsAtkPointArgs.get_Item(i);
			if (value.status != status)
			{
				value.status = status;
				m_kinsAtkPointArgs.set_Item(i, value);
				flag = true;
			}
		}
		if (flag && m_listKinsAtkPoint != null)
		{
			m_listKinsAtkPoint.ReloadData();
		}
	}

	private void SetFxVisible(bool isVisible)
	{
		if (m_cacheFx == null)
		{
			m_cacheFx = PrefabManager.Instance.Instantiate("UI/UIEffect/BattleHp/FX.prefab", EAssetOperationModule.UI, m_rectBg.transform);
			m_cacheFx.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
			m_cacheFx.transform.SetAsFirstSibling();
			m_cacheFx.name = "FX";
		}
		m_cacheFx.SetActive(isVisible);
	}
}
