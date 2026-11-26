using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleBattleHeroUltimateSkillBtn : UIModule, ISkillCdTimerListener
{
	protected class Const
	{
		public static string img_ultimateSkill = "img_ultimateSkill";

		public static string fill_skillUltimate = "fill_skillUltimate";

		public static string txt_skillCdUltimate = "txt_skillCdUltimate";

		public static string fill_maskSkillUltimate = "fill_maskSkillUltimate";

		public static string go_skillUltimateCd = "go_skillUltimateCd";

		public static string onDown_ultimateSkill = "onDown_ultimateSkill";

		public static string onUp_ultimateSkill = "onUp_ultimateSkill";

		public static string go_tuning = "go_tuning";

		public static string go_tuningloop = "go_tuningloop";

		public static string anim_tuning = "anim_tuning";

		public static string anim_tuningloop = "anim_tuningloop";
	}

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private TimerComponent _timer;

	private const string TIMER_TUNING_STOP = "TuningStop";

	private const string TIMER_TUNINGLOOP_STOP = "TuningLoopStop";

	private float _fillSkillUltimate;

	private bool _bShowSkillUltimateCd;

	private bool _skillUltimate;

	private Animator _ultimateSkillAnim;

	private LButton _ultimateSkillBtn;

	private string _strSkillCdUltimate = string.Empty;

	private CanvasGroup _iconCanvasGroup;

	private bool isMobile;

	private Dictionary<int, List<RectTransform>> _systemToTrans = new Dictionary<int, List<RectTransform>>();

	private Dictionary<int, LuaTable> _systemToFunc = new Dictionary<int, LuaTable>();

	private Dictionary<int, SystemLocker> _systemLockers = new Dictionary<int, SystemLocker>();

	private LImageCacheComponent _imgCache;

	private EHeroUltimateOverLimitState _overLimitState;

	private bool _bShowGoTuning;

	private bool _bShowGoTuningloop;

	private Animation m_animTuning;

	private Animation m_animTuningloop;

	private int _playerSp;

	private SkillProperty.Skill _skill;

	private SkillCdTimer m_skillCdTimer;

	private bool m_isGamepad
	{
		get
		{
			if (!InputManager.IsEnableGamePad)
			{
				return parent is ModuleBattleControlGamepad;
			}
			return true;
		}
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		bind.SetAction(Const.onDown_ultimateSkill, OnDown_UltimateSkill);
		bind.SetAction(Const.onUp_ultimateSkill, OnUp_UltimateSkill);
		bind.SetBool(Const.go_tuning, val: false);
		bind.SetBool(Const.go_tuningloop, val: false);
		bind.SetFloat(Const.fill_skillUltimate, 0f);
		bind.SetFloat(Const.fill_maskSkillUltimate, 0f);
		_fillSkillUltimate = 0f;
		bind.SetBool(Const.go_skillUltimateCd, val: false);
		_bShowSkillUltimateCd = false;
		_ultimateSkillAnim = bind.GetComponent<Animator>("ultimateSkillAnim");
		_ultimateSkillBtn = bind.GetComponent<LButton>("ultimateSkillBtn");
		_iconCanvasGroup = bind.GetComponent<CanvasGroup>("iconCanvasGroup");
		m_animTuning = bind.GetComponent<Animation>(Const.anim_tuning);
		m_animTuningloop = bind.GetComponent<Animation>(Const.anim_tuningloop);
		isMobile = AppConfigManager.IsMobilePlatformForUI;
		_strSkillCdUltimate = string.Empty;
		bind.SetString(Const.txt_skillCdUltimate, _strSkillCdUltimate);
		if (!GamepadUtility.CheckShowGamepadHud())
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 23, 5, gameObject.transform as RectTransform, AppConfigManager.IsMobilePlatformForGamepad ? new Vector3(0f, -65f, 0f) : new Vector3(0f, -87f, 0f), AppConfigManager.IsMobilePlatformForGamepad ? 1f : 1.2f, LuaCallMode.Self);
		}
	}

	public override void OnOpen()
	{
		_imgCache = new LImageCacheComponent(3, RefreshSkillIcon);
		RegisterListeners();
		InitSystem();
		RefreshSkillIcon();
		RefreshAll();
	}

	public override void OnShow()
	{
		_skillUltimate = false;
		RefreshAll();
	}

	private void SetTime(float deltaTime)
	{
		bool flag = false;
		if (_skill != null)
		{
			int spCost = _skill.config.spCost;
			float num = (float)_playerSp / ((float)spCost * 1f);
			if (_playerSp >= spCost)
			{
				bind.SetFloat(Const.fill_skillUltimate, 1f);
				_fillSkillUltimate = 1f;
				if (isMobile && !m_isGamepad)
				{
					_iconCanvasGroup.alpha = 1f;
				}
			}
			else if (math.abs(_fillSkillUltimate - num) > 0.01f)
			{
				bind.SetFloat(Const.fill_skillUltimate, num);
				_fillSkillUltimate = num;
				if (isMobile && !m_isGamepad)
				{
					_iconCanvasGroup.alpha = 0.3f;
				}
			}
			CoolDown coolDown = _skill.coolDown;
			if (coolDown.Ready())
			{
				SetSkillCdUltimate(string.Empty);
				if (_playerSp < spCost)
				{
					flag = true;
				}
				DoEffectSkillUltimate(!flag);
			}
			else
			{
				flag = true;
				DoEffectSkillUltimate(flag: false);
				float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
				float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
				SetSkillCdUltimate(math.round(num2).ToString());
				bind.SetFloat(Const.fill_maskSkillUltimate, num2 / num3);
			}
		}
		if (_bShowSkillUltimateCd != flag)
		{
			_bShowSkillUltimateCd = flag;
			bind.SetBool(Const.go_skillUltimateCd, _bShowSkillUltimateCd);
		}
	}

	private void SetSkillCdUltimate(string str)
	{
		if (!_strSkillCdUltimate.Equals(str))
		{
			_strSkillCdUltimate = str;
			bind.SetString(Const.txt_skillCdUltimate, str);
		}
	}

	private void DoEffectSkillUltimate(bool flag)
	{
		if (!_skillUltimate.Equals(flag) && _ultimateSkillAnim.isActiveAndEnabled)
		{
			_skillUltimate = flag;
			if (flag)
			{
				_ultimateSkillAnim.Update(0f);
				_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_ready"), 1);
			}
			else
			{
				_ultimateSkillAnim.Update(0f);
				_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_init"), 1);
			}
		}
	}

	private void ResetEffect()
	{
		DoEffectSkillUltimate(flag: false);
	}

	private void ResetUltimateSkillTimer()
	{
		if (_timer.FindTimer("UltimateCostTimer"))
		{
			_timer.RemoveTimer("UltimateCostTimer");
		}
	}

	private void RefreshSkillIcon()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.entity != null && controllingHeroEntity.GetEntity<HeroEntity>() != null && controllingHeroEntity.GetEntity<HeroEntity>().data != null && controllingHeroEntity.GetEntity<HeroEntity>().data.entityType == EEntityType.Hero)
		{
			SkillProperty.Skill skillBySlot = controllingHeroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(4);
			if (skillBySlot != null && skillBySlot.id > 0)
			{
				TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id);
				bind.SetSprite(Const.img_ultimateSkill, _imgCache.GetSprite(data.icon[0]));
			}
		}
	}

	private void InitSystem()
	{
		_systemToTrans.Clear();
		_systemToFunc.Clear();
		_systemLockers.Clear();
		List<RectTransform> list = new List<RectTransform>();
		list.Add(bind.GetComponent<RectTransform>("ultimateSkill"));
		_systemToTrans.Add(100, list);
		foreach (KeyValuePair<int, List<RectTransform>> systemToTran in _systemToTrans)
		{
			SystemLocker systemLocker = AzurWorld.IntegrateMgr.SystemUnlockModule.TryGenerateLocker(systemToTran.Key);
			if (systemLocker != null)
			{
				_systemLockers.Add(systemToTran.Key, systemLocker);
				RefreshSystem(systemToTran.Key, bUnlock: false);
				systemLocker.SetCallback((int j, bool k) =>
				{
					RefreshSystem(j, k);
				}, null, gameObject);
			}
		}
	}

	private void RefreshSystem(int systemId, bool bUnlock)
	{
		List<RectTransform> list = _systemToTrans.get_Item(systemId);
		SystemLocker systemLocker = _systemLockers.get_Item(systemId);
		foreach (RectTransform item in list)
		{
			systemLocker.TryShowOrHide(item, bUnlock);
		}
	}

	private void DestroyAllLocker()
	{
		foreach (SystemLocker value in _systemLockers.Values)
		{
			AzurWorld.IntegrateMgr.SystemUnlockModule.RemoveLocker(value);
		}
		_systemToFunc.Clear();
		_systemToTrans.Clear();
	}

	private void SwitchIcon(BaseEventArgs args)
	{
		RefreshSkillIcon();
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		RefreshForControllingEntity();
	}

	private bool RefreshForControllingEntity()
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data;
		if (!m_ControllingEntitySwitchListener.UpdateHeroBinding(heroData))
		{
			return false;
		}
		RefreshSkillIcon();
		RefreshAll();
		return true;
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshSkillIcon();
		m_ControllingEntitySwitchListener.UpdateHeroBinding(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data);
	}

	private void OnPlayerOutMount()
	{
		ResetEffect();
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		m_ControllingEntitySwitchListener.UpdateHeroBinding(EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data);
		ExternalManager.AddEvent(EExternalEventType.RefreshSkillIcon, SwitchIcon);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMountEnd", OnPlayerOutMount);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroSpChange, OnHeroSpChange);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		_ultimateSkillBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainUltimateSkill);
	}

	private void RemoveListeners()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		ExternalManager.RemoveEvent(EExternalEventType.RefreshSkillIcon, SwitchIcon);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMountEnd", OnPlayerOutMount);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.HeroSpChange, OnHeroSpChange);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.HeroUltimateOverLimitChange, OnHeroUltimateOverLimitChange);
		_ultimateSkillBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainUltimateSkill);
	}

	private void OnHeroSpChange(EModuleBattleEvents id, VarList args)
	{
		_playerSp = args.GetInt(0);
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
		if (args.GetInt(0) == 4)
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

	private void RefreshAll()
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data;
		_skill = heroData?.skillProperty.GetSkillBySlot(4);
		bool flag = false;
		if (_skill != null)
		{
			int spCost = _skill.config.spCost;
			_playerSp = heroData.aliveProperty.luaSp;
			float num = (float)_playerSp / ((float)spCost * 1f);
			if (_playerSp >= spCost)
			{
				bind.SetFloat(Const.fill_skillUltimate, 1f);
				_fillSkillUltimate = 1f;
				if (isMobile && !m_isGamepad)
				{
					_iconCanvasGroup.alpha = 1f;
				}
			}
			else if (math.abs(_fillSkillUltimate - num) > 0.01f)
			{
				bind.SetFloat(Const.fill_skillUltimate, num);
				_fillSkillUltimate = num;
				if (isMobile && !m_isGamepad)
				{
					_iconCanvasGroup.alpha = 0.3f;
				}
			}
			CoolDown coolDown = _skill.coolDown;
			if (coolDown.Ready())
			{
				SetSkillCdUltimate(string.Empty);
				if (_playerSp < spCost)
				{
					flag = true;
				}
				DoEffectSkillUltimate(!flag);
			}
			else
			{
				flag = true;
				DoEffectSkillUltimate(flag: false);
				float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
				float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
				SetSkillCdUltimate(math.round(num2).ToString());
				bind.SetFloat(Const.fill_maskSkillUltimate, num2 / num3);
			}
		}
		if (_bShowSkillUltimateCd != flag)
		{
			_bShowSkillUltimateCd = flag;
			bind.SetBool(Const.go_skillUltimateCd, _bShowSkillUltimateCd);
		}
	}

	public override void OnClose()
	{
		_timer.ClearTimer();
		RemoveListeners();
		m_skillCdTimer.UnRegisterTimerCallback(SetTime);
		DestroyAllLocker();
		_imgCache.Destroy();
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void OnDown_UltimateSkill()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		if (!_skillUltimate)
		{
			return;
		}
		ResetUltimateSkillTimer();
		_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_cost"), 1);
		_timer.AddTimerOnce("UltimateCostTimer", (float deltaTime) =>
		{
			if (_skillUltimate)
			{
				_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_ready"), 1);
			}
			else
			{
				_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_init"), 1);
			}
		}, 1.12f);
		LuaShitManager.PlayerManager.DoAction("fireUltimateSkillDown");
	}

	private void OnUp_UltimateSkill()
	{
		LuaShitManager.PlayerManager.DoAction("fireUltimateSkillUp");
	}

	public void BindTimer(SkillCdTimer skillCdTimer)
	{
		m_skillCdTimer = skillCdTimer;
		skillCdTimer.RegisterTimerCallback(SetTime);
	}
}
