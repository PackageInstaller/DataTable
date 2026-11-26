using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleBattleEffect : UIModule
{
	public enum BattleBuffAttr
	{
		AttrFire = 1,
		AttrWind,
		AttrSoil,
		AttrWood,
		AttrIced,
		AttrWater,
		AttrLightning,
		AttrLight,
		AttrDark
	}

	private const string GO_WEAK = "goWeak";

	private const string GO_EFFECT = "go_effect";

	private const string IMG_TITLE_ICON = "img_titleIcon";

	private const string COLOR_BG = "color_bg";

	private const string COLOR_TEXT_A = "color_textA";

	private const string COLOR_TEXT_B = "color_textB";

	private const string MODULE_BATTLE_BOSS_TIP = "moduleBattleBossTip";

	private const string MODULE_BATTLE_ELITE_LIST = "moduleBattleEliteList";

	private const string GO_LOOK_AT_BOSS = "goLookAtBoss";

	private const string MODULE_BATTLE_BOSS_SKILL = "moduleBattleBossSkill";

	private const string IMG_BUFF_TYPE = "imgBuffType";

	private const string IMG_BUFF_ANIMA1 = "imgBuffAnima1";

	private const string IMG_BUFF_ANIMA2 = "imgBuffAnima2";

	private const string IMG_BUFF_ANIMA3 = "imgBuffAnima3";

	private GameObjectBinderWrapBool m_goWeak;

	private GameObjectBinderWrapBool m_goEffect;

	private LImageBinderWrap<string> m_imgTitleIcon;

	private LImageBinderWrapColor m_colorBg;

	private LImageBinderWrapColor m_colorTextA;

	private LImageBinderWrapColor m_colorTextB;

	private GameObjectBinderWrapBool m_goLookAtBoss;

	private LImageBinderWrap<string> m_imgBuffType;

	private LImageBinderWrap<string> m_imgBuffAnima1;

	private LImageBinderWrap<string> m_imgBuffAnima2;

	private LImageBinderWrap<string> m_imgBuffAnima3;

	private const string LOOK_CAMERA_ANIM = "lookCameraAnim";

	private const string GLOW4 = "glow4";

	private const string GLOW3 = "glow3";

	private const string GLOW = "glow";

	private const string LINE = "line";

	private const string LINE1 = "line1";

	private const string LOCK_BOSS_CAMERA = "lockBossCamera";

	private const string BREAK_ELITE_EFFECT_ROOT = "BreakEliteEffectRoot";

	private const string BUFF_TEXT_COLOR = "buffTextColor";

	private const string BUFF_TEXT_IMAGE = "buffTextImage";

	private const string BUFF_ANIME = "buffAnime";

	private const string COUNTER_ANIME = "counterAnime";

	private const string NEWPAR3 = "newpar3";

	private const string NEWPAR5 = "newpar5";

	private const string NEWPAR6 = "newpar6";

	private const string NEWPAR_STAR = "newpar_star";

	private const string LOCK_BOSS_CAMERA_PARENT = "lockBossCameraParent";

	private Animation m_lookCameraAnim;

	private MeshRenderer m_glow4;

	private MeshRenderer m_glow3;

	private MeshRenderer m_glow;

	private ParticleSystem m_line;

	private ParticleSystem m_line1;

	private RectTransform m_lockBossCamera;

	private RectTransform m_breakEliteEffectRoot;

	private LUIGradient m_buffTextColor;

	private LImage m_buffTextImage;

	private Animation m_buffAnime;

	private Animation m_counterAnime;

	private ParticleSystem m_newpar3;

	private ParticleSystem m_newpar5;

	private ParticleSystem m_newpar6;

	private ParticleSystem m_newparStar;

	private RectTransform m_moduleBattleBossTip;

	private LList m_moduleBattleEliteList;

	private RectTransform m_moduleBattleBossSkill;

	private RectTransform m_lockBossCameraParent;

	private const int m_ELITE_COUNT = 5;

	private const string m_COLOR_WHITE = "#FFFFFF";

	private static readonly Dictionary<int, string> m_pathTable = new Dictionary<int, string>
	{
		{ 1, "UI/Page/Battle/tex_battle_word_msz_gmcx.png" },
		{ 2, "UI/Page/Battle/tex_battle_word_msz_gmyb.png" },
		{ 3, "UI/Page/Battle/tex_battle_word_msz_gmcx.png" },
		{ 4, "UI/Page/Battle/tex_battle_word_msz_gmyb.png" }
	};

	private static readonly Dictionary<BattleBuffAttr, string> m_colorTable = new Dictionary<BattleBuffAttr, string>
	{
		{
			BattleBuffAttr.AttrFire,
			"#FF6364"
		},
		{
			BattleBuffAttr.AttrWind,
			"#FFAD6B"
		},
		{
			BattleBuffAttr.AttrSoil,
			"#E3C25D"
		},
		{
			BattleBuffAttr.AttrWood,
			"#82DB84"
		},
		{
			BattleBuffAttr.AttrIced,
			"#A0FAF8"
		},
		{
			BattleBuffAttr.AttrWater,
			"#4BC6FF"
		},
		{
			BattleBuffAttr.AttrLightning,
			"#8088FF"
		},
		{
			BattleBuffAttr.AttrLight,
			"#EFC161"
		},
		{
			BattleBuffAttr.AttrDark,
			"#8E65DA"
		}
	};

	private static readonly Dictionary<BattleBuffAttr, string> m_colorBgTable = new Dictionary<BattleBuffAttr, string>
	{
		{
			BattleBuffAttr.AttrFire,
			"#FF4647"
		},
		{
			BattleBuffAttr.AttrWind,
			"#FF772D"
		},
		{
			BattleBuffAttr.AttrSoil,
			"#A37908"
		},
		{
			BattleBuffAttr.AttrWood,
			"#209E23"
		},
		{
			BattleBuffAttr.AttrIced,
			"#1C9F9C"
		},
		{
			BattleBuffAttr.AttrWater,
			"#198DC2"
		},
		{
			BattleBuffAttr.AttrLightning,
			"#535BD1"
		},
		{
			BattleBuffAttr.AttrLight,
			"#CF870B"
		},
		{
			BattleBuffAttr.AttrDark,
			"#6D3DC5"
		}
	};

	private TimerComponent m_timer;

	private Transform m_bossBindBone;

	private ModuleBattleBossTip m_moduleBattleBossTip_Module;

	private ModuleBattleBossSkill m_moduleBattleBossSkill_Module;

	private TableComponent<ModuleBattleEliteCell> m_moduleBattleEliteCellTable;

	private bool m_isEffectUpdate;

	private bool m_safeTime;

	private LuaTable L_EntityManager = LuaShitManager.GetTable("L_EntityManager");

	public override void BindComponent()
	{
		base.BindComponent();
		m_lookCameraAnim = bind.GetComponent<Animation>("lookCameraAnim");
		m_glow4 = bind.GetComponent<MeshRenderer>("glow4");
		m_glow3 = bind.GetComponent<MeshRenderer>("glow3");
		m_glow = bind.GetComponent<MeshRenderer>("glow");
		m_line = bind.GetComponent<ParticleSystem>("line");
		m_line1 = bind.GetComponent<ParticleSystem>("line1");
		m_lockBossCamera = bind.GetComponent<RectTransform>("lockBossCamera");
		m_breakEliteEffectRoot = bind.GetComponent<RectTransform>("BreakEliteEffectRoot");
		m_buffTextColor = bind.GetComponent<LUIGradient>("buffTextColor");
		m_buffTextImage = bind.GetComponent<LImage>("buffTextImage");
		m_buffAnime = bind.GetComponent<Animation>("buffAnime");
		m_counterAnime = bind.GetComponent<Animation>("counterAnime");
		m_newpar3 = bind.GetComponent<ParticleSystem>("newpar3");
		m_newpar5 = bind.GetComponent<ParticleSystem>("newpar5");
		m_newpar6 = bind.GetComponent<ParticleSystem>("newpar6");
		m_newparStar = bind.GetComponent<ParticleSystem>("newpar_star");
		m_moduleBattleBossTip = bind.GetComponent<RectTransform>("moduleBattleBossTip");
		m_moduleBattleEliteList = bind.GetComponent<LList>("moduleBattleEliteList");
		m_moduleBattleBossSkill = bind.GetComponent<RectTransform>("moduleBattleBossSkill");
		m_lockBossCameraParent = bind.GetComponent<RectTransform>("lockBossCameraParent");
		m_goWeak = new GameObjectBinderWrapBool("goWeak", bind);
		m_goEffect = new GameObjectBinderWrapBool("go_effect", bind);
		m_imgTitleIcon = new LImageBinderWrap<string>("img_titleIcon", bind);
		m_colorBg = new LImageBinderWrapColor("color_bg", bind);
		m_colorTextA = new LImageBinderWrapColor("color_textA", bind);
		m_colorTextB = new LImageBinderWrapColor("color_textB", bind);
		m_goLookAtBoss = new GameObjectBinderWrapBool("goLookAtBoss", bind);
		m_imgBuffType = new LImageBinderWrap<string>("imgBuffType", bind);
		m_imgBuffAnima1 = new LImageBinderWrap<string>("imgBuffAnima1", bind);
		m_imgBuffAnima2 = new LImageBinderWrap<string>("imgBuffAnima2", bind);
		m_imgBuffAnima3 = new LImageBinderWrap<string>("imgBuffAnima3", bind);
	}

	public override void Created()
	{
		m_goWeak.Value = false;
		m_goEffect.Value = false;
		m_goLookAtBoss.Value = false;
		m_timer = AddComponent<TimerComponent>();
		m_moduleBattleBossTip_Module = AddModule<ModuleBattleBossTip, GameObject>(this, m_moduleBattleBossTip.gameObject);
		m_moduleBattleBossSkill_Module = AddModule<ModuleBattleBossSkill, GameObject>(this, m_moduleBattleBossSkill.gameObject);
		m_moduleBattleEliteCellTable = AddComponent<TableComponent<ModuleBattleEliteCell>>();
		LList moduleBattleEliteList = m_moduleBattleEliteList;
		moduleBattleEliteList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(moduleBattleEliteList.onAddHandler, new Action<GameObject, int, bool>(OnEliteCell));
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_timer.AddTimer(EffectUpdate);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<WeakBreakNoticeArgs>("WeakBreakNotice", OnEventWeak);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CameraLookAtNoticeArgs>("CameraLookAtNotice", OnEventCameraLookAt);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<SkillNoticeArgs>("SkillNotice", OnEventSkillNotice);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<SkillProcessEventArgs>("bossShowSkillProcessBar", OnEventBossShowSkillProcessBar);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonTwoIntEventArgs>("onStopSkill", OnEventOnStopSkill);
		L_EntityManager.DoMgrAddListenerFunc<LuaTable>("triggerStack", OnEventStack);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		m_goWeak.Value = false;
		m_goEffect.Value = false;
		m_goLookAtBoss.Value = false;
		m_colorBg.Value = Color.white;
		m_colorTextA.Value = Color.white;
		m_colorTextB.Value = Color.white;
		m_moduleBattleEliteList.totalCount = 5;
		m_moduleBattleEliteList.ReloadData();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		LList moduleBattleEliteList = m_moduleBattleEliteList;
		moduleBattleEliteList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(moduleBattleEliteList.onAddHandler, new Action<GameObject, int, bool>(OnEliteCell));
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<WeakBreakNoticeArgs>("WeakBreakNotice", OnEventWeak);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CameraLookAtNoticeArgs>("CameraLookAtNotice", OnEventCameraLookAt);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<SkillNoticeArgs>("SkillNotice", OnEventSkillNotice);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<SkillProcessEventArgs>("bossShowSkillProcessBar", OnEventBossShowSkillProcessBar);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonTwoIntEventArgs>("onStopSkill", OnEventOnStopSkill);
		L_EntityManager.DoMgrRemoveListenerFunc<LuaTable>("triggerStack", OnEventStack);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		StopWeakEffect();
		StopLookAtEffect();
	}

	public override void OnHide()
	{
		base.OnHide();
		HideEffect();
		StopWeakEffect();
	}

	private void EffectUpdate(float deltaTime)
	{
		if (m_isEffectUpdate && m_bossBindBone != null)
		{
			Vector3 position = m_bossBindBone.position;
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(CameraManager.mainCamera, position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(m_lockBossCameraParent, screenPoint, CameraManager.uiCamera, out var localPoint);
			m_lockBossCamera.SetAnchoredPosition(localPoint.x, localPoint.y);
		}
	}

	private void OnEliteCell(GameObject go, int index, bool isAnim)
	{
		m_moduleBattleEliteCellTable.Spawn(go, index);
	}

	private void HideEffect()
	{
		m_moduleBattleBossTip_Module?.HideContent();
		m_moduleBattleBossSkill_Module?.HideContent();
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		if (args != null && args.GetInt(0) != 2)
		{
			HideEffect();
		}
	}

	private bool CanPlayWeakEffect(WeakBreakNoticeArgs args)
	{
		if (args == null || args.entityId == 0)
		{
			return true;
		}
		EntityHandle entity = EntityManager.GetEntity(args.entityId);
		if (entity == null)
		{
			return false;
		}
		return BattleManager.IsInBattle(entity);
	}

	private void StopWeakEffect()
	{
		ResetWeakTimer();
		m_goWeak.Value = false;
	}

	private void StopLookAtEffect()
	{
		m_isEffectUpdate = false;
		m_bossBindBone = null;
		m_goLookAtBoss.Value = false;
		if (m_lookCameraAnim != null)
		{
			m_lookCameraAnim.Stop();
		}
	}

	private void OnEventWeak(WeakBreakNoticeArgs args)
	{
		if (args == null || !CanPlayWeakEffect(args))
		{
			return;
		}
		if (args.monsterType == 1)
		{
			ResetWeakTimer();
			m_goWeak.Value = true;
			m_timer.AddTimerOnce("WeakTimer", (float deltaTime) =>
			{
				m_goWeak.Value = false;
			}, 3f);
			return;
		}
		foreach (KeyValuePair<GameObject, ModuleBattleEliteCell> cell in m_moduleBattleEliteCellTable.GetCells())
		{
			ModuleBattleEliteCell value = cell.Value;
			if (value.GetCanUse())
			{
				value.ShowEffect(args.vfxCentralPosX, args.vfxCentralPosY, m_breakEliteEffectRoot);
				break;
			}
		}
	}

	private void OnEventCameraLookAt(CameraLookAtNoticeArgs args)
	{
		if (args.isLookAt && args.entityId != 0 && EntityManager.GetEntity(args.entityId) == null)
		{
			return;
		}
		m_goLookAtBoss.Value = args.isLookAt;
		if (args.isLookAt)
		{
			Entity entity = EntityManager.GetEntity(args.entityId)?.entity;
			if (entity != null)
			{
				m_isEffectUpdate = true;
				m_lookCameraAnim.Stop();
				m_lookCameraAnim.Play("anim_lookat_show_v2");
				Transform transByName = entity.transform.gameObject.GetComponent<ModelControl>().GetTransByName(args.lockBoneName);
				m_bossBindBone = transByName;
			}
		}
		else
		{
			StopLookAtEffect();
		}
	}

	private void OnEventSkillNotice(SkillNoticeArgs args)
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && BattleManager.IsInBattle(mainPlayer))
		{
			m_moduleBattleBossTip_Module?.ShowSKill(args.skillId, args.time);
		}
	}

	private void OnEventBossShowSkillProcessBar(SkillProcessEventArgs args)
	{
		m_moduleBattleBossSkill_Module?.ShowBossSKill(args.curSkillId, args.process, args.entityId);
	}

	private void OnEventOnStopSkill(CommonTwoIntEventArgs args)
	{
		m_moduleBattleBossSkill_Module?.StopSkill(args.int1Arg, args.entityId);
	}

	private void OnEventStack(LuaTable luaTable)
	{
		if (luaTable == null)
		{
			return;
		}
		int num = luaTable.Get<int>("type");
		if (num != 0)
		{
			int num2 = luaTable.Get<int>("elementId");
			if (num2 != 0 && !CheckSafeTime())
			{
				ShowBuffEffect(num, num2);
			}
		}
	}

	private void ShowBuffEffect(int type, int elementId)
	{
		TDBuffInfo data = TDBaseTable<TDBuffInfoTable, TDBuffInfo, int>.GetData(elementId);
		if (data == null)
		{
			MJLog.LogError("[buffInfo表不存在该Id = ]{0}", elementId, ELogModule.Element);
			return;
		}
		TDBattleDamagetext data2 = TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetData(elementId);
		if (data2 == null)
		{
			MJLog.LogError("[BattleDamagetext表不存在该Id = ]{0}", elementId, ELogModule.Element);
			return;
		}
		m_imgTitleIcon.Value = data.attrIcon[0];
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
		switch (type)
		{
		case 1:
		case 3:
			MediaPackUtility.CustomMediaPackPlay(playerMainControl, EMediaPackBattleEvent.ElementOverMaximum);
			break;
		case 2:
		case 4:
			MediaPackUtility.CustomMediaPackPlay(playerMainControl, EMediaPackBattleEvent.ElementBomb);
			break;
		}
		string value = m_pathTable.get_Item(type);
		m_imgBuffType.Value = value;
		m_imgBuffAnima1.Value = value;
		m_imgBuffAnima2.Value = value;
		m_imgBuffAnima3.Value = value;
		m_buffTextImage.SetNativeSize();
		int element = data2.element;
		ColorUtility.TryParseHtmlString("#FFFFFF", out var color);
		ColorUtility.TryParseHtmlString(m_colorTable.get_Item((BattleBuffAttr)element), out var color2);
		ColorUtility.TryParseHtmlString(m_colorBgTable.get_Item((BattleBuffAttr)element), out var color3);
		CustomColorUtility.TryParseHDRHtmlString(m_colorTable.get_Item((BattleBuffAttr)element), 1.5f, out var color4);
		Gradient linearGradient = CustomColorUtility.GenerateGradientLinear(color2, 1f, 0f, color, 1f, 1f);
		ParticleSystem.MinMaxGradient startColor = CustomColorUtility.ColorTransitionMinMaxGradient(color2);
		m_colorBg.Value = color3;
		m_colorTextA.Value = color2;
		m_colorTextB.Value = color2;
		m_buffTextColor.LinearGradient = linearGradient;
		ParticleSystem.MainModule main = m_line1.main;
		main.startColor = startColor;
		ParticleSystem.MainModule main2 = m_line.main;
		main2.startColor = startColor;
		m_glow.sharedMaterial.SetColor("_MainColor", color4);
		m_glow3.sharedMaterial.SetColor("_MainColor", color4);
		m_glow4.sharedMaterial.SetColor("_MainColor", color2);
		Color color5 = color2;
		color5.a = m_newpar3.main.startColor.color.a;
		ParticleSystem.MinMaxGradient startColor2 = CustomColorUtility.ColorTransitionMinMaxGradient(color5);
		ParticleSystem.MainModule main3 = m_newpar3.main;
		main3.startColor = startColor2;
		ParticleSystem.MainModule main4 = m_newpar5.main;
		main4.startColor = startColor;
		ParticleSystem.MainModule main5 = m_newpar6.main;
		main5.startColor = startColor;
		ParticleSystem.MainModule main6 = m_newparStar.main;
		main6.startColor = startColor;
		ResetEffectTimer();
		m_goEffect.Value = true;
		if (m_buffAnime != null)
		{
			m_buffAnime.Stop();
			m_buffAnime.Play("anim_battle_buffeffect_in");
		}
		m_timer.AddTimerOnce("EffectTimer", (float deltaTime) =>
		{
			if (m_buffAnime != null)
			{
				m_buffAnime.Stop();
			}
			m_goEffect.Value = false;
		}, 3f);
	}

	private void ResetWeakTimer()
	{
		if (m_timer.FindTimer("WeakTimer"))
		{
			m_timer.RemoveTimer("WeakTimer");
		}
	}

	private void ResetEffectTimer()
	{
		if (m_timer.FindTimer("EffectTimer"))
		{
			m_timer.RemoveTimer("EffectTimer");
		}
	}

	private void ResetSafeTimer()
	{
		if (m_timer.FindTimer("SafeTimer"))
		{
			m_timer.RemoveTimer("SafeTimer");
		}
	}

	private void ResetCounterTimer()
	{
		if (m_timer.FindTimer("CounterTimer"))
		{
			m_timer.RemoveTimer("CounterTimer");
		}
	}

	private bool CheckSafeTime()
	{
		if (m_safeTime)
		{
			return true;
		}
		float interval = TDGameTable.QueryFloat(ConstType.BATTLE_WEAKBREAK_SAFETIME, 0.2f);
		m_safeTime = true;
		ResetSafeTimer();
		m_timer.AddTimerOnce("SafeTimer", (float deltaTime) =>
		{
			m_safeTime = false;
		}, interval);
		return false;
	}
}
