using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSkyBattleBossHp : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string TXT_NAME_COLOR = "txt_name_color";

	private const string TXT_LEVEL = "txt_level";

	private const string TXT_LEVEL_COLOR = "txt_level_color";

	private const string TXT_LEVEL_LV_COLOR = "txt_level_lv_color";

	private const string TXT_NAME_FX = "txt_nameFX";

	private const string GO_DANGER_MARK = "go_danger_mark";

	private const string DANGER_MARK_COLOR = "danger_mark_color";

	private const string ELEMENT_LIST = "elementList";

	private const string LIST_BOSS_HP_POINT = "list_bossHpPoint";

	private const string GO_RAGE = "go_rage";

	private const string GO_RAGE_TXT = "go_rageTxt";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrapColor m_txtNameColor;

	private LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	private LTextMeshProUGUIBinderWrapColor m_txtLevelColor;

	private LTextMeshProUGUIBinderWrapColor m_txtLevelLvColor;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameFx;

	private GameObjectBinderWrapBool m_goDangerMark;

	private LImageBinderWrapColor m_dangerMarkColor;

	private GameObjectBinderWrapBool m_goRage;

	private GameObjectBinderWrapBool m_goRageTxt;

	private const string BOSS_HP_TYPE_ANIM = "bossHpTypeAnim";

	private const string HP_EFFECT_SHOW = "hpEffectShow";

	private const string RECT_BG = "rectBg";

	private const string BAR_FURY_ANIM = "barFuryAnim";

	private const string BAR_FURY_TXT_ANIM = "barFuryTxtAnim";

	private Animation m_bossHpTypeAnim;

	private HpEffectShow m_hpEffectShow;

	private RectTransform m_rectBg;

	private Animation m_barFuryAnim;

	private Animation m_barFuryTxtAnim;

	private int m_enemyEntityId;

	private float m_curBossHp;

	private float m_curBossHpMax;

	private int m_configId;

	private int m_rageCounter;

	private float m_weakPoint;

	private List<int> m_elementLstData;

	private List<BossHpInfoArgs> m_hpInfoArgs;

	private bool m_isNotShowHp;

	private bool m_isRage;

	private bool m_inWeek;

	private GameObject m_cacheFx;

	private TableComponent<CellBattleElement> m_battleElementTable;

	private TableComponent<CellBossHpPoint> m_bossHpPointTable;

	private LList m_elementLst;

	private LList m_list_bossHpPoint;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_bossHpTypeAnim = bind.GetComponent<Animation>("bossHpTypeAnim");
		m_hpEffectShow = bind.GetComponent<HpEffectShow>("hpEffectShow");
		m_rectBg = bind.GetComponent<RectTransform>("rectBg");
		m_barFuryAnim = bind.GetComponent<Animation>("barFuryAnim");
		m_barFuryTxtAnim = bind.GetComponent<Animation>("barFuryTxtAnim");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtNameColor = new LTextMeshProUGUIBinderWrapColor("txt_name_color", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtLevelColor = new LTextMeshProUGUIBinderWrapColor("txt_level_color", bind);
		m_txtLevelLvColor = new LTextMeshProUGUIBinderWrapColor("txt_level_lv_color", bind);
		m_txtNameFx = new LTextMeshProUGUIBinderWrap<string>("txt_nameFX", bind);
		m_goDangerMark = new GameObjectBinderWrapBool("go_danger_mark", bind);
		m_dangerMarkColor = new LImageBinderWrapColor("danger_mark_color", bind);
		m_goRage = new GameObjectBinderWrapBool("go_rage", bind);
		m_goRageTxt = new GameObjectBinderWrapBool("go_rageTxt", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_battleElementTable = AddComponent<TableComponent<CellBattleElement>>();
		m_bossHpPointTable = AddComponent<TableComponent<CellBossHpPoint>>();
		m_elementLst = bind.GetComponent<LList>("elementList");
		m_list_bossHpPoint = bind.GetComponent<LList>("list_bossHpPoint");
		LList elementLst = m_elementLst;
		elementLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(elementLst.onAddHandler, new Action<GameObject, int, bool>(AddElementLst));
		LList list_bossHpPoint = m_list_bossHpPoint;
		list_bossHpPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list_bossHpPoint.onAddHandler, new Action<GameObject, int, bool>(AddBossPoint));
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseRestart, OnFlightChaseRestart);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnFlightChaseBossHpChanged, OnBossHpChanged);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		OnUnregisterEvents();
		m_isNotShowHp = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		m_isRage = false;
		m_rageCounter = 0;
		m_goRage.Value = false;
		if (m_isNotShowHp)
		{
			m_bossHpTypeAnim.Play("anim_battle_bossHp_switch2Shield");
		}
	}

	public override void OnClose()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFlightChaseRestart, OnFlightChaseRestart);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnFlightChaseBossHpChanged, OnBossHpChanged);
		OnUnregisterEvents();
		LList elementLst = m_elementLst;
		elementLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(elementLst.onAddHandler, new Action<GameObject, int, bool>(AddElementLst));
		LList list_bossHpPoint = m_list_bossHpPoint;
		list_bossHpPoint.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_bossHpPoint.onAddHandler, new Action<GameObject, int, bool>(AddBossPoint));
		if (m_cacheFx != null)
		{
			PrefabManager.Instance.Destroy(m_cacheFx);
		}
		base.OnClose();
	}

	private void OnUnregisterEvents()
	{
		m_timer.ClearTimer();
	}

	private void OnFlightChaseRestart(EPlayableEvent id, VarList args)
	{
		m_curBossHp = m_curBossHpMax;
		InitHp();
	}

	private void OnBossHpChanged(EPlayableEvent eventType, VarList args)
	{
		if (m_enemyEntityId > 0)
		{
			RefreshWeak();
			m_curBossHpMax = args.GetFloat(1);
			m_curBossHp = args.GetFloat(2);
			m_hpEffectShow.SetHp(m_curBossHp / m_curBossHpMax);
			m_hpEffectShow.SetHpData(Mathf.FloorToInt(m_curBossHp));
		}
	}

	private void AddElementLst(GameObject go, int index, bool isAnim)
	{
		m_battleElementTable.Spawn(go, index).SetElement(m_elementLstData.get_Item(index));
	}

	private void AddBossPoint(GameObject go, int index, bool isAnim)
	{
		m_bossHpPointTable.Spawn(go, index).SetBossHpInfo(m_hpInfoArgs.get_Item(index));
	}

	public void InitBoss(int enemyId, float bossHp)
	{
		m_enemyEntityId = enemyId;
		m_curBossHp = bossHp;
		m_curBossHpMax = bossHp;
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(enemyId);
		if (!aliveEntity.IsValid())
		{
			return;
		}
		AliveData data = aliveEntity.GetEntity<MonsterEntity>().data;
		if (data == null)
		{
			return;
		}
		m_configId = data.configId;
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_configId);
		_ = data2.hpBarWeakness;
		string value = data.configName;
		if (data is MonsterData monsterData)
		{
			value = monsterData.GetMonsterNameString();
		}
		m_txtName.Value = value;
		m_txtNameFx.Value = value;
		m_txtLevel.Value = data.level.ToString();
		SetDangerColor(data);
		InitHp();
		RefreshBossHpPointList(aliveEntity);
		List<int> element = data2.element;
		if (m_elementLstData == null)
		{
			m_elementLstData = new List<int>();
		}
		m_elementLstData.Clear();
		foreach (int item in element)
		{
			m_elementLstData.Add(item);
		}
		m_elementLst.totalCount = m_elementLstData.Count;
		m_elementLst.ReloadData();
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

	private void InitHp()
	{
		int hpData = Mathf.FloorToInt(m_curBossHp);
		Mathf.FloorToInt(m_curBossHpMax);
		m_hpEffectShow.InitHp(m_curBossHp / m_curBossHpMax);
		m_hpEffectShow.SetHpData(hpData);
	}

	private void RefreshBossHpPointList(EntityHandle entity)
	{
		if (!(m_list_bossHpPoint == null))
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
			m_list_bossHpPoint.totalCount = m_hpInfoArgs.Count;
			m_list_bossHpPoint.ReloadData();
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
			_ = aliveProperty.weaknessPointMax;
			m_weakPoint = weaknessPoint;
			m_inWeek = inWeakState;
		}
	}
}
