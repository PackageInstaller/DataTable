using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleAttackBtn : UIModule
{
	private enum ConstAttackBtnStatus
	{
		None,
		Init,
		BoostDo
	}

	protected const string GO_TUNING = "go_tuning";

	protected const string GO_TUNINGLOOP = "go_tuningloop";

	protected const string IMG_ICON = "img_icon";

	protected GameObjectBinderWrapBool m_goTuning;

	protected GameObjectBinderWrapBool m_goTuningloop;

	protected LImageBinderWrap<string> m_imgIcon;

	protected const string ATTACK_ANIM = "attackAnim";

	protected const string MODULE_BATTLE_ATTACK_BTN = "moduleBattleAttackBtn";

	protected const string ANIM_TUNING = "anim_tuning";

	protected const string ANIM_TUNINGLOOP = "anim_tuningloop";

	protected Animator m_attackAnim;

	protected LButton m_moduleBattleAttackBtn;

	protected Animation m_animTuning;

	protected Animation m_animTuningloop;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private const string TIMER_TUNING_STOP = "TuningStop";

	private const string TIMER_TUNINGLOOP_STOP = "TuningLoopStop";

	private ConstAttackBtnStatus m_attackStatus;

	private EHeroUltimateOverLimitState _overLimitState;

	private bool _bShowGoTuning;

	private bool _bShowGoTuningloop;

	private TimerComponent _timer;

	private bool _enableShortcutHint = true;

	public bool EnableShortcutHint
	{
		get
		{
			return _enableShortcutHint;
		}
		set
		{
			_enableShortcutHint = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_attackAnim = bind.GetComponent<Animator>("attackAnim");
		m_moduleBattleAttackBtn = bind.GetComponent<LButton>("moduleBattleAttackBtn");
		m_animTuning = bind.GetComponent<Animation>("anim_tuning");
		m_animTuningloop = bind.GetComponent<Animation>("anim_tuningloop");
		m_goTuning = new GameObjectBinderWrapBool("go_tuning", bind);
		m_goTuningloop = new GameObjectBinderWrapBool("go_tuningloop", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		bind.SetBool("go_tuning", val: false);
		bind.SetBool("go_tuningloop", val: false);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ResetEffect();
		RegisterListeners();
		if (_enableShortcutHint && AppConfigManager.IsMobilePlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainAttack", 5, m_moduleBattleAttackBtn.transform as RectTransform, new Vector3(0f, -100f, 0f), 1.1f, LuaCallMode.Self);
		}
		RefreshForControllingEntity();
	}

	public override void OnShow()
	{
		base.OnShow();
		ResetEffect();
	}

	public override void OnClose()
	{
		base.OnClose();
		_timer.ClearTimer();
		RemoveListeners();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		m_moduleBattleAttackBtn.onDown.AddListener(OnDownAttack);
		m_moduleBattleAttackBtn.onUp.AddListener(OnUpAttack);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonIntEventArgs>("RefreshAttackStatus", OnEventRefreshAttackStatus);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonIntEventArgs>("OnCastSkill", OnEventOnCastSkill);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMountEnd", OnPlayerOutMount);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ExternalManager.AddEvent(EExternalEventType.RefreshSkillIcon, OnRefreshSkillIcon);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		m_moduleBattleAttackBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainAttack);
	}

	private void RemoveListeners()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		m_moduleBattleAttackBtn.onDown.RemoveListener(OnDownAttack);
		m_moduleBattleAttackBtn.onUp.RemoveListener(OnUpAttack);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonIntEventArgs>("RefreshAttackStatus", OnEventRefreshAttackStatus);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonIntEventArgs>("OnCastSkill", OnEventOnCastSkill);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMountEnd", OnPlayerOutMount);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshSkillIcon, OnRefreshSkillIcon);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		m_moduleBattleAttackBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainAttack);
	}

	private void OnEventRefreshAttackStatus(CommonIntEventArgs args)
	{
		int intArg = args.intArg;
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity?.GetEntity<HeroEntity>() != null)
		{
			SkillProperty.Skill skillBySlot = controllingHeroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(207);
			if (skillBySlot != null && skillBySlot.id == intArg)
			{
				PlayAnim("anim_battle_attack_fightback_cost");
				m_attackStatus = ConstAttackBtnStatus.BoostDo;
			}
		}
	}

	private void OnEventOnCastSkill(CommonIntEventArgs args)
	{
		if (args.intArg == 207)
		{
			PlayAnim("anim_battle_attack_fightback_ready");
		}
		else if (args.intArg == 1)
		{
			if (m_attackStatus == ConstAttackBtnStatus.Init)
			{
				PlayAnim("anim_battle_attack_fightback_fade");
			}
			else
			{
				m_attackStatus = ConstAttackBtnStatus.Init;
			}
		}
	}

	private void OnPlayerOutMount()
	{
		ResetEffect();
	}

	private void ResetEffect()
	{
		m_attackStatus = ConstAttackBtnStatus.Init;
	}

	private void RefreshSkillIcon()
	{
		HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
		string value = string.Empty;
		if (heroEntity != null && heroEntity.data?.entityType == EEntityType.Hero)
		{
			int attackSkillId = heroEntity.data.skillProperty.attackSkillId;
			if (attackSkillId > 0)
			{
				TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(attackSkillId);
				if (data.icon != null && data.icon.Length != 0)
				{
					value = data.icon[0];
				}
			}
		}
		m_imgIcon.Value = value;
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data;
		if (m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData))
		{
			RefreshSkillIcon();
		}
	}

	private void RefreshForControllingEntity()
	{
		m_ControllingEntitySwitchListener.UpdateHeroBinding(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data);
		RefreshSkillIcon();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshForControllingEntity();
	}

	private void OnRefreshSkillIcon(BaseEventArgs args)
	{
		if (!(args is CommonIntEventArgs { intArg: not 207 }))
		{
			RefreshSkillIcon();
		}
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		RefreshForControllingEntity();
	}

	private void OnDownAttack()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: true);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
	}

	private void OnUpAttack()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: false);
	}

	private void PlayAnim(string animName)
	{
		if (!(m_attackAnim == null))
		{
			m_attackAnim.Play(animName, 1);
		}
	}

	private void OnHeroUltimateOverLimitChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) == 1)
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
				bind.SetBool("go_tuning", val: true);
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
					bind.SetBool("go_tuning", val: false);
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
			bind.SetBool("go_tuningloop", val: true);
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
			bind.SetBool("go_tuningloop", val: false);
		}, length2);
	}

	private void ResetTuningStopTimer(string timerName)
	{
		if (_timer.FindTimer(timerName))
		{
			_timer.RemoveTimer(timerName);
		}
	}
}
