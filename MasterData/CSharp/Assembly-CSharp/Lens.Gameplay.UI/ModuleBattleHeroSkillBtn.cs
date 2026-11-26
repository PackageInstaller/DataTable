using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleHeroSkillBtn : UIModule, ISkillCdTimerListener
{
	protected class Const
	{
		public static string img_skill1 = "img_skill1";

		public static string go_chargeRoot = "go_chargeRoot";

		public static string fill_multiSkill = "fill_multiSkill";

		public static string rot_multiSkill = "rot_multiSkill";

		public static string go_multiSkill = "go_multiSkill";

		public static string fill_switchSkill = "fill_switchSkill";

		public static string rot_switchSkill = "rot_switchSkill";

		public static string go_switchSkill = "go_switchSkill";

		public static string go_skillCanUseEft = "go_skillCanUseEft";

		public static string go_skillCd = "go_skillCd";

		public static string txt_skillCd = "txt_skillCd";

		public static string fill_blackMaskSkill = "fill_blackMaskSkill";

		public static string fill_whiteMaskSkill = "fill_whiteMaskSkill";

		public static string rotate_whiteMask2Skill = "rotate_whiteMask2Skill";

		public static string fill_whiteMask2Skill = "fill_whiteMask2Skill";

		public static string onDown_skill = "onDown_skill";

		public static string onUp_skill = "onUp_skill";

		public static string go_tuning = "go_tuning";

		public static string go_tuningloop = "go_tuningloop";

		public static string anim_tuning = "anim_tuning";

		public static string anim_tuningloop = "anim_tuningloop";

		public static string go_hero_link = "go_hero_link";

		public static string onDown_heroLink = "onDown_heroLink";

		public static string onUp_heroLink = "onUp_heroLink";
	}

	private SkillProperty.Skill m_BoundSkill;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private TimerComponent _timer;

	private const string TIMER_TUNING_STOP = "TuningStop";

	private const string TIMER_TUNINGLOOP_STOP = "TuningLoopStop";

	private const string TIMER_HERO_LINK_DISTANCE = "HeroLinkDistanceCheck";

	private const float LINK_DISTANCE_CHECK_INTERVAL = 0.2f;

	private EMultiSkillNoticeOperateType _operateType;

	private bool _skillShowResponse;

	private int _multiSkillId = -1;

	private int _coolDownCount;

	private Animation _multiAnim;

	private Animator _skillAnim;

	private LButton _skillBtn;

	private Animation _switchAnim;

	private Animation m_animTuning;

	private Animation m_animTuningloop;

	private RectTransform m_heroLinkButtonTrans;

	private int _lastChargeCount = -1;

	private bool _bPlayedAnim;

	private bool _bInited;

	private bool _bShowMultiSkill;

	private bool _bShowSkillCd;

	private List<GameObject> _chargeChildInfo = new List<GameObject>();

	private List<Animation> _chargeChildAnim = new List<Animation>();

	private LImageCacheComponent _imgCache;

	private EHeroUltimateOverLimitState _overLimitState;

	private bool _bShowGoTuning;

	private bool _bShowGoTuningloop;

	private bool _bLinkStateActive;

	private bool _bShowHeroLink;

	private SkillCdTimer m_skillCdTimer;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_multiAnim = bind.GetComponent<Animation>("multiAnim");
		_skillAnim = bind.GetComponent<Animator>("skillAnim");
		_skillBtn = bind.GetComponent<LButton>("skillBtn");
		_switchAnim = bind.GetComponent<Animation>("switchAnim");
		m_animTuning = bind.GetComponent<Animation>(Const.anim_tuning);
		m_animTuningloop = bind.GetComponent<Animation>(Const.anim_tuningloop);
		m_heroLinkButtonTrans = bind.GetComponent<RectTransform>(Const.go_hero_link);
		bind.SetAction(Const.onDown_skill, OnDown_skill);
		bind.SetAction(Const.onUp_skill, OnUp_skill);
		bind.SetBool(Const.go_skillCd, val: false);
		_bShowSkillCd = false;
		bind.SetBool(Const.go_tuning, val: false);
		bind.SetBool(Const.go_tuningloop, val: false);
		bind.SetBool(Const.go_multiSkill, val: false);
		_bShowMultiSkill = false;
		bind.SetBool(Const.go_hero_link, val: false);
		_bLinkStateActive = false;
		_bShowHeroLink = false;
		bind.SetAction(Const.onDown_heroLink, onDown_heroLink);
		bind.SetAction(Const.onUp_heroLink, onUp_heroLink);
		if (_imgCache == null)
		{
			_imgCache = new LImageCacheComponent(3, RefrehSkillIcon);
		}
		if (!GamepadUtility.CheckShowGamepadHud())
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 22, 5, gameObject.transform as RectTransform, AppConfigManager.IsMobilePlatformForGamepad ? new Vector3(0f, -65f, 0f) : new Vector3(0f, -87f, 0f), AppConfigManager.IsMobilePlatformForGamepad ? 1f : 1.2f, LuaCallMode.Self);
		}
		if (m_heroLinkButtonTrans != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainPetBreakSkill", 8, m_heroLinkButtonTrans, new Vector3(0f, -3f, 0f), 1.3f, LuaCallMode.Self);
		}
	}

	public override void OnOpen()
	{
		RegisterListeners();
		RefreshAll();
		RefreshESkillNotice();
		RefrehSkillIcon();
	}

	public override void OnShow()
	{
		_multiSkillId = -1;
		_multiAnim.Stop();
		ResetTimer();
		bind.SetBool(Const.go_multiSkill, val: false);
		_bShowMultiSkill = false;
		_lastChargeCount = -1;
		_bPlayedAnim = false;
	}

	private void SetTime(float deltaTime)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null)
		{
			return;
		}
		SkillProperty.Skill skill2Runtime = GetSkill2Runtime();
		bool flag = false;
		if (skill2Runtime != null && !_bShowMultiSkill)
		{
			CoolDown coolDown = skill2Runtime.coolDown;
			if (coolDown.Ready() && (coolDown.currentChargeCount >= coolDown.chargeMaxCount || _coolDownCount <= 0))
			{
				_bPlayedAnim = false;
			}
			else
			{
				flag = true;
				float num = MyFloatUtility.GetFloat(coolDown.coolTime);
				bind.SetString(Const.txt_skillCd, Mathf.Round(num).ToString());
				float num2 = MyFloatUtility.GetFloat(coolDown.coolDown);
				if (coolDown.currentChargeCount.Equals(0))
				{
					bind.SetFloat(Const.fill_blackMaskSkill, num / num2);
					if (!_bPlayedAnim)
					{
						_skillAnim.Play("anim_battle_skill_cd_black", 1);
						_bPlayedAnim = true;
					}
				}
				else
				{
					bind.SetFloat(Const.fill_whiteMaskSkill, 1f - num / num2);
					bind.SetVector3(Const.rotate_whiteMask2Skill, new Vector3(0f, 0f, 360f - 360f * (1f - num / num2)));
					bind.SetFloat(Const.fill_whiteMask2Skill, Mathf.Clamp01(1.5f - num / num2));
					if (!_bPlayedAnim)
					{
						_skillAnim.Play("anim_battle_skill_cd_white", 1);
						_bPlayedAnim = true;
					}
				}
			}
		}
		if (_bShowSkillCd != flag)
		{
			bind.SetBool(Const.go_skillCd, flag);
			_bShowSkillCd = flag;
			if (!flag && _coolDownCount <= 0 && _bInited)
			{
				bind.SetBool(Const.go_skillCanUseEft, val: false);
				bind.SetBool(Const.go_skillCanUseEft, val: true);
			}
		}
		if (_coolDownCount > 0 && skill2Runtime != null)
		{
			CoolDown coolDown2 = skill2Runtime.coolDown;
			if (_lastChargeCount != coolDown2.currentChargeCount)
			{
				if (_lastChargeCount >= 0 && coolDown2.currentChargeCount > _lastChargeCount && _bInited)
				{
					bind.SetBool(Const.go_skillCanUseEft, val: false);
					bind.SetBool(Const.go_skillCanUseEft, val: true);
				}
				if (_lastChargeCount >= 0 && _bInited)
				{
					if (coolDown2.currentChargeCount > _lastChargeCount)
					{
						_chargeChildAnim.get_Item(coolDown2.currentChargeCount - 1).Play("anim_battle_skill_charge_ready");
						_bPlayedAnim = false;
					}
					else
					{
						_chargeChildAnim.get_Item(_lastChargeCount - 1).Play("anim_battle_skill_charge_use");
						_bPlayedAnim = false;
					}
				}
				else
				{
					for (int i = 0; i < _chargeChildInfo.Count; i++)
					{
						if (i >= coolDown2.currentChargeCount)
						{
							PlayChargeAnimAndAutoStop(i, "anim_battle_skill_charge_init_hide");
						}
					}
				}
				_lastChargeCount = coolDown2.currentChargeCount;
			}
		}
		_bInited = true;
	}

	private void RefreshChargeInfo()
	{
		if (_coolDownCount <= 0)
		{
			bind.SetBool(Const.go_chargeRoot, val: false);
			return;
		}
		_lastChargeCount = -1;
		bind.SetBool(Const.go_chargeRoot, val: true);
		_chargeChildInfo.Clear();
		_chargeChildAnim.Clear();
		for (int i = 0; i < bind.GetComponent<RectTransform>("rectChargeRoot").transform.childCount; i++)
		{
			Transform child = bind.GetComponent<RectTransform>("rectChargeRoot").transform.GetChild(i);
			if (i <= _coolDownCount - 1)
			{
				_chargeChildInfo.Add(child.gameObject);
				_chargeChildAnim.Add(child.GetComponent<Animation>());
				child.gameObject.ActiveTrans(isActive: true);
			}
			else
			{
				child.gameObject.ActiveTrans(isActive: false);
			}
		}
		float num = (float)(360 - 10 * _coolDownCount) / (1f * (float)_coolDownCount);
		for (int j = 0; j < _chargeChildInfo.Count; j++)
		{
			GameObject gameObject = _chargeChildInfo.get_Item(j);
			gameObject.GetComponent<LImage>().fillAmount = num / 360f;
			gameObject.transform.GetChild(0).GetComponent<LImage>().fillAmount = num / 360f;
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, 0f - (5f + (float)j * (num + 10f)));
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null)
		{
			return;
		}
		SkillProperty.Skill skill2Runtime = GetSkill2Runtime();
		if (skill2Runtime == null)
		{
			return;
		}
		for (int k = 0; k < _chargeChildInfo.Count; k++)
		{
			if (k >= skill2Runtime.coolDown.currentChargeCount)
			{
				PlayChargeAnimAndAutoStop(k, "anim_battle_skill_charge_init_hide");
			}
			else
			{
				_chargeChildAnim.get_Item(k).Play("anim_battle_skill_charge_init_show");
			}
		}
		_lastChargeCount = skill2Runtime.coolDown.currentChargeCount;
	}

	private SkillProperty.Skill GetSkill2Runtime()
	{
		SkillProperty skillProperty = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data?.skillProperty;
		SkillProperty.Skill skill = skillProperty?.GetSkillBySlot(3);
		if (skill == null)
		{
			return null;
		}
		return skillProperty.GetSkill(skill.id) ?? skill;
	}

	private void RefreshESkillNotice()
	{
		_multiSkillId = -1;
		ResetTimer();
		bind.SetBool(Const.fill_multiSkill, val: false);
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.entity != null && controllingHeroEntity.GetEntity<HeroEntity>() != null && controllingHeroEntity.GetEntity<HeroEntity>().data != null)
		{
			_skillShowResponse = false;
			SkillProperty.Skill skill2Runtime = GetSkill2Runtime();
			if (skill2Runtime != null)
			{
				_skillShowResponse = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skill2Runtime.id).skillShowResponse == 1;
				_coolDownCount = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill2Runtime.id).coolDownCount;
			}
			RefreshChargeInfo();
			_bPlayedAnim = false;
		}
	}

	private void RefrehSkillIcon()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null || controllingHeroEntity.GetEntity<HeroEntity>().data.entityType != EEntityType.Hero)
		{
			return;
		}
		bind.SetBool(Const.go_switchSkill, controllingHeroEntity.GetEntity<HeroEntity>().data.skillProperty.GetInTimerBySlot(3));
		SkillProperty.Skill skill2Runtime = GetSkill2Runtime();
		if (skill2Runtime != null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skill2Runtime.id);
			if (!(data == null) && data.icon != null && data.icon.Length != 0)
			{
				bind.SetSprite(Const.img_skill1, _imgCache.GetSprite(data.icon[0]));
			}
		}
	}

	private void RefreshMultiSkillFill(float percent)
	{
		bind.SetFloat(Const.fill_multiSkill, 1f - percent);
		bind.SetVector3(Const.rot_multiSkill, new Vector3(0f, 0f, 360f * (1f - percent)));
	}

	private void DoSkillStart()
	{
		_multiAnim.Stop();
		_multiAnim.Play("anim_battle_skill_response_ready");
	}

	private void DoShowStart()
	{
		bind.SetBool(Const.go_multiSkill, val: true);
		_bShowMultiSkill = true;
		bind.SetFloat(Const.fill_multiSkill, 1f);
		bind.SetVector3(Const.rot_multiSkill, Vector3.zero);
	}

	private void DelayMultiHide(float delayTime)
	{
		_timer.AddTimerOnce("DelayMultiHide", (float deltaTime) =>
		{
			bind.SetBool(Const.go_multiSkill, val: false);
			_bShowMultiSkill = false;
		}, delayTime);
	}

	private void DelaySwitchSkillHide(float delayTime)
	{
		_timer.AddTimerOnce("DelaySwitchSkillHide", (float deltaTime) =>
		{
			bind.SetBool(Const.go_switchSkill, val: false);
		}, delayTime);
	}

	private void DoShowUse()
	{
		_multiSkillId = 0;
		ResetTimer();
		_multiAnim.Stop();
		_multiAnim.Play("anim_battle_skill_response_finish");
		DelayMultiHide(0.25f);
	}

	private void DoShowEnd()
	{
		if (_multiSkillId > 0)
		{
			_multiSkillId = -1;
			ResetTimer();
			_multiAnim.Stop();
			_multiAnim.Play("anim_battle_skill_response_failed");
			DelayMultiHide(0.2f);
		}
	}

	private void ResetTimer()
	{
		if (_timer.FindTimer("DelayMultiHide"))
		{
			_timer.RemoveTimer("DelayMultiHide");
		}
		if (_timer.FindTimer("DelaySwitchSkillHide"))
		{
			_timer.RemoveTimer("DelaySwitchSkillHide");
		}
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshForControllingEntity();
	}

	private bool RefreshForControllingEntity()
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data;
		SkillProperty.Skill skill2Runtime = GetSkill2Runtime();
		bool num = m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData) || m_BoundSkill != skill2Runtime;
		m_BoundSkill = skill2Runtime;
		if (!num)
		{
			return false;
		}
		_bInited = false;
		SwitchSkill();
		return true;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefrehSkillIcon();
		RefreshESkillNotice();
		m_ControllingEntitySwitchListener.UpdateHeroBinding(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data);
		m_BoundSkill = GetSkill2Runtime();
		_bInited = false;
	}

	private void OnCastSkill(BaseEventArgs args)
	{
		if (!_skillShowResponse)
		{
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.entity != null && controllingHeroEntity.GetEntity<HeroEntity>() != null && controllingHeroEntity.GetEntity<HeroEntity>().data != null)
		{
			CommonIntEventArgs e = args as CommonIntEventArgs;
			SkillProperty.Skill skillBySlot = controllingHeroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(3);
			if (skillBySlot != null && skillBySlot.id == e.intArg)
			{
				_multiSkillId = e.intArg;
				DoShowStart();
			}
			else if (_multiSkillId > 0 && _multiSkillId != e.intArg)
			{
				DoShowEnd();
			}
		}
	}

	private void OnRefreshSkillIcon(BaseEventArgs args)
	{
		if (!(args is CommonIntEventArgs { intArg: not 3 }))
		{
			SwitchSkill();
		}
	}

	private void OnRefreshPetSkill(BaseEventArgs args)
	{
		SwitchSkill();
	}

	private void OnFlowOver(EGameFlowEvent id, VarList args)
	{
		AzurWorld.playerMgr.myPlayerUnit?.Unregister3CEntityEvent(OnPlayerEventCheck);
		AzurWorld.playerMgr.myPlayerUnit?.Register3CEntityEvent(OnPlayerEventCheck);
	}

	private void SwitchSkill()
	{
		m_BoundSkill = GetSkill2Runtime();
		RefrehSkillIcon();
		RefreshESkillNotice();
		RefreshAll();
	}

	private void OnMultiSkillNotice(BaseEventArgs args)
	{
		if (_multiSkillId > 0)
		{
			MultiSkillNoticeArgs multiSkillNoticeArgs = args as MultiSkillNoticeArgs;
			_operateType = multiSkillNoticeArgs.oprateType;
			_multiSkillId = multiSkillNoticeArgs.skillId;
			if (_operateType == EMultiSkillNoticeOperateType.Start)
			{
				DoSkillStart();
			}
			else if (_operateType == EMultiSkillNoticeOperateType.End)
			{
				DoShowEnd();
			}
			else if (_operateType == EMultiSkillNoticeOperateType.Update)
			{
				RefreshMultiSkillFill(multiSkillNoticeArgs.skillFill);
			}
			else if (_operateType == EMultiSkillNoticeOperateType.Use)
			{
				DoShowUse();
			}
		}
	}

	private void OnSkillStopNotice(BaseEventArgs args)
	{
		if ((args as CommonTwoIntEventArgs).int1Arg == _multiSkillId)
		{
			DoShowEnd();
		}
	}

	private void OnSkillEventNotice(BaseEventArgs args)
	{
		SkillEventEventArgs e = args as SkillEventEventArgs;
		if (e.curSkillId == _multiSkillId && e.type == ESkillEventType.InterruptSkill)
		{
			DoShowEnd();
		}
	}

	private void OnSwitchSkillNotice(BaseEventArgs args)
	{
		SwitchSkillNoticeArgs switchSkillNoticeArgs = args as SwitchSkillNoticeArgs;
		if (switchSkillNoticeArgs.skillSlot == 3)
		{
			if (switchSkillNoticeArgs.switchSkillState == ESwitchSkillState.Start)
			{
				ResetTimer();
				bind.SetBool(Const.go_switchSkill, val: true);
				bind.SetFloat(Const.fill_multiSkill, 1f);
				bind.SetVector3(Const.rot_multiSkill, Vector3.zero);
				_switchAnim.Stop();
				_switchAnim.Play("anim_battle_skill_response_ready");
			}
			else if (switchSkillNoticeArgs.switchSkillState == ESwitchSkillState.Update)
			{
				bind.SetVector3(Const.rot_switchSkill, new Vector3(0f, 0f, switchSkillNoticeArgs.skillFill * 360f));
				bind.SetFloat(Const.fill_switchSkill, switchSkillNoticeArgs.skillFill);
			}
			else if (switchSkillNoticeArgs.switchSkillState == ESwitchSkillState.End)
			{
				_switchAnim.Play("anim_battle_skill_response_finish");
				DelaySwitchSkillHide(0.2f);
			}
		}
	}

	private void OnPlayerEventCheck(EUIEventType type, BaseEventArgs args)
	{
		switch (type)
		{
		case EUIEventType.MultiSkillNotice:
			OnMultiSkillNotice(args);
			break;
		case EUIEventType.SkillStopNotice:
			OnSkillStopNotice(args);
			break;
		case EUIEventType.SkillEventNotice:
			OnSkillEventNotice(args);
			break;
		case EUIEventType.SwitchSkillNotice:
			OnSwitchSkillNotice(args);
			break;
		}
	}

	private void OnSyncHeroServerData(EHeroEvent id, VarList args)
	{
		SwitchSkill();
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		m_ControllingEntitySwitchListener.UpdateHeroBinding(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data);
		m_BoundSkill = GetSkill2Runtime();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ESyncHeroServerData, OnSyncHeroServerData);
		ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.AddEvent(EExternalEventType.RefreshSkillIcon, OnRefreshSkillIcon);
		ExternalManager.AddEvent(EExternalEventType.RefreshPetSkill, OnRefreshPetSkill);
		ExternalManager.AddEvent(EExternalEventType.BreakCombineStateChange, OnBreakCombineStateChange);
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.CanRescueOtherChange, OnCanRescueChange);
		EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.CanRescueSelfChange, OnCanRescueChange);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		_skillBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainSkill);
	}

	private void RemoveListeners()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ESyncHeroServerData, OnSyncHeroServerData);
		ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshSkillIcon, OnRefreshSkillIcon);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshPetSkill, OnRefreshPetSkill);
		ExternalManager.RemoveEvent(EExternalEventType.BreakCombineStateChange, OnBreakCombineStateChange);
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.CanRescueOtherChange, OnCanRescueChange);
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.CanRescueSelfChange, OnCanRescueChange);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnFlowOver);
		AzurWorld.playerMgr?.myPlayerUnit?.Unregister3CEntityEvent(OnPlayerEventCheck);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		_skillBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainSkill);
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		if (!RefreshForControllingEntity())
		{
			RefreshAll();
		}
	}

	private void OnHeroUltimateOverLimitChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) == 3)
		{
			EHeroUltimateOverLimitState eHeroUltimateOverLimitState = (EHeroUltimateOverLimitState)args.GetInt(1);
			if (_overLimitState != eHeroUltimateOverLimitState)
			{
				_overLimitState = eHeroUltimateOverLimitState;
				RefreshOverLimitTuningVisual();
			}
		}
	}

	private void RefreshOverLimitTuningVisual()
	{
		bool flag = (_overLimitState & EHeroUltimateOverLimitState.ClickOverLimit) != 0;
		bool flag2 = (_overLimitState & EHeroUltimateOverLimitState.LongPressOverLimit) != 0;
		if (_bShowGoTuning != flag)
		{
			_bShowGoTuning = flag;
			ResetTuningStopTimer("TuningStop");
			if (flag)
			{
				bind.SetBool(Const.go_tuning, val: true);
				m_animTuning.Stop();
				m_animTuning.Play("anim_TuningBtnloop01");
			}
			else
			{
				m_animTuning.Stop();
				m_animTuning.Play("anim_TuningBtnout");
				float length = m_animTuning.get_Item("anim_TuningBtnout").length;
				_timer.AddTimerOnce("TuningStop", (float _) =>
				{
					m_animTuning.Stop();
					bind.SetBool(Const.go_tuning, val: false);
				}, length);
			}
		}
		if (_bShowGoTuningloop == flag2)
		{
			return;
		}
		_bShowGoTuningloop = flag2;
		ResetTuningStopTimer("TuningLoopStop");
		if (flag2)
		{
			bind.SetBool(Const.go_tuningloop, val: true);
			m_animTuningloop.Stop();
			m_animTuningloop.Play("anim_TuningBtnloop01");
			return;
		}
		m_animTuningloop.Stop();
		m_animTuningloop.Play("anim_TuningBtnout2");
		float length2 = m_animTuningloop.get_Item("anim_TuningBtnout2").length;
		_timer.AddTimerOnce("TuningLoopStop", (float _) =>
		{
			m_animTuningloop.Stop();
			bind.SetBool(Const.go_tuningloop, val: false);
		}, length2);
	}

	private void ResetTuningStopTimer(string timerName)
	{
		if (_timer.FindTimer(timerName))
		{
			_timer.RemoveTimer(timerName);
		}
	}

	private void PlayChargeAnimAndAutoStop(int index, string clipName)
	{
		Animation anim = _chargeChildAnim.get_Item(index);
		string timerName = $"ChargeHideStop_{index}";
		if (_timer.FindTimer(timerName))
		{
			_timer.RemoveTimer(timerName);
		}
		anim.Play(clipName);
		if (clipName == "anim_battle_skill_charge_init_hide")
		{
			float length = anim.get_Item(clipName).length;
			_timer.AddTimerOnce(timerName, (float _) =>
			{
				anim.Stop();
			}, length);
		}
	}

	private void RefreshAll()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null)
		{
			return;
		}
		bool flag = false;
		SkillProperty.Skill skill2Runtime = GetSkill2Runtime();
		if (skill2Runtime != null && !_bShowMultiSkill)
		{
			CoolDown coolDown = skill2Runtime.coolDown;
			if (coolDown.Ready() && (coolDown.currentChargeCount >= coolDown.chargeMaxCount || _coolDownCount <= 0))
			{
				_bPlayedAnim = false;
			}
			else
			{
				flag = true;
				float num = MyFloatUtility.GetFloat(coolDown.coolTime);
				bind.SetString(Const.txt_skillCd, Mathf.Round(num).ToString());
				float num2 = MyFloatUtility.GetFloat(coolDown.coolDown);
				if (coolDown.currentChargeCount.Equals(0))
				{
					bind.SetFloat(Const.fill_blackMaskSkill, num / num2);
					if (!_bPlayedAnim)
					{
						_skillAnim.Play("anim_battle_skill_cd_black", 1);
						_bPlayedAnim = true;
					}
				}
				else
				{
					bind.SetFloat(Const.fill_whiteMaskSkill, 1f - num / num2);
					bind.SetVector3(Const.rotate_whiteMask2Skill, new Vector3(0f, 0f, 360f - 360f * (1f - num / num2)));
					bind.SetFloat(Const.fill_whiteMask2Skill, Mathf.Clamp01(1.5f - num / num2));
					if (!_bPlayedAnim)
					{
						_skillAnim.Play("anim_battle_skill_cd_white", 1);
						_bPlayedAnim = true;
					}
				}
			}
		}
		if (_bShowSkillCd != flag)
		{
			bind.SetBool(Const.go_skillCd, flag);
			_bShowSkillCd = flag;
			if (!flag && _coolDownCount <= 0 && _bInited)
			{
				bind.SetBool(Const.go_skillCanUseEft, val: false);
				bind.SetBool(Const.go_skillCanUseEft, val: true);
			}
		}
		if (_coolDownCount > 0 && skill2Runtime != null)
		{
			CoolDown coolDown2 = skill2Runtime.coolDown;
			if (_lastChargeCount != coolDown2.currentChargeCount)
			{
				if (_lastChargeCount >= 0 && coolDown2.currentChargeCount > _lastChargeCount && _bInited)
				{
					bind.SetBool(Const.go_skillCanUseEft, val: false);
					bind.SetBool(Const.go_skillCanUseEft, val: true);
				}
				if (_lastChargeCount >= 0 && _bInited)
				{
					if (coolDown2.currentChargeCount > _lastChargeCount)
					{
						_chargeChildAnim.get_Item(coolDown2.currentChargeCount - 1).Play("anim_battle_skill_charge_ready");
						_bPlayedAnim = false;
					}
					else
					{
						_chargeChildAnim.get_Item(_lastChargeCount - 1).Play("anim_battle_skill_charge_use");
						_bPlayedAnim = false;
					}
				}
				else
				{
					for (int i = 0; i < _chargeChildInfo.Count; i++)
					{
						if (i >= coolDown2.currentChargeCount)
						{
							PlayChargeAnimAndAutoStop(i, "anim_battle_skill_charge_init_hide");
						}
					}
				}
				_lastChargeCount = coolDown2.currentChargeCount;
			}
		}
		_bInited = true;
	}

	public override void OnHide()
	{
		bind.SetBool(Const.go_skillCanUseEft, val: false);
	}

	public override void OnClose()
	{
		_timer.ClearTimer();
		_bLinkStateActive = false;
		_bShowHeroLink = false;
		bind.SetBool(Const.go_hero_link, val: false);
		RemoveListeners();
		m_skillCdTimer.UnRegisterTimerCallback(SetTime);
	}

	public override void Destroy()
	{
		_imgCache.Destroy();
		_imgCache = null;
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void OnDown_skill()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		LuaShitManager.PlayerManager.DoAction("fireSkillDown");
	}

	private void OnUp_skill()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		LuaShitManager.PlayerManager.DoAction("fireSkillUp");
	}

	public void BindTimer(SkillCdTimer skillCdTimer)
	{
		m_skillCdTimer = skillCdTimer;
		skillCdTimer.RegisterTimerCallback(SetTime);
	}

	private void OnBreakCombineStateChange(BaseEventArgs args)
	{
		if (_bLinkStateActive = (args as CommonBoolEventArgs).boolArg)
		{
			if (!_timer.FindTimer("HeroLinkDistanceCheck"))
			{
				_timer.AddTimer("HeroLinkDistanceCheck", UpdateHeroLinkByDistance, 0.2f);
			}
			UpdateHeroLinkByDistance(0f);
		}
		else
		{
			_timer.RemoveTimer("HeroLinkDistanceCheck");
			SetHeroLinkShow(show: false);
		}
	}

	private void OnCanRescueChange(EBattleEvents id, VarList args)
	{
		if (_bLinkStateActive)
		{
			UpdateHeroLinkByDistance(0f);
		}
	}

	private void UpdateHeroLinkByDistance(float deltaTime)
	{
		SetHeroLinkShow(_bLinkStateActive && ServiceProxy.Instance.Get<SkillService>().CanTriggerBreakCombine(out var _));
	}

	private void SetHeroLinkShow(bool show)
	{
		if (_bShowHeroLink != show)
		{
			_bShowHeroLink = show;
			bind.SetBool(Const.go_hero_link, show);
		}
	}

	private void onDown_heroLink()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainPetBreakSkill, isPress: true);
	}

	private void onUp_heroLink()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainPetBreakSkill, isPress: false);
	}
}
