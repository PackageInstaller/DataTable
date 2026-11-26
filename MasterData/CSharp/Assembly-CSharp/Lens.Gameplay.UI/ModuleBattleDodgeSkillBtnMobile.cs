using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleBattleDodgeSkillBtnMobile : UIModule, ISkillCdTimerListener
{
	private enum ConstEvadeBtnStatus
	{
		Idle,
		Fill,
		Cd
	}

	protected const string TXT_EVADE = "txt_evade";

	protected const string GO_TXT_EVADE = "go_txtEvade";

	protected const string ON_DOWN_EVADE = "onDown_evade";

	protected const string ON_UP_EVADE = "onUp_evade";

	protected const string ACTIVE_CD = "active_cd";

	protected const string FILL_EVADE = "fill_evade";

	protected const string ACTIVE_RUNNING = "active_running";

	protected const string CD_COUNTERMEASURES = "cdCountermeasures";

	protected const string COLOR_ICON = "color_icon";

	protected const string ACTIVE_RUNNING_LOOP = "active_running_loop";

	protected const string ACTIVE_FLARE = "active_flare";

	protected const string FLARE_ANCHOR1 = "flare_anchor1";

	protected const string FLARE_ANCHOR2 = "flare_anchor2";

	protected const string GO_GROUP_BAR = "go_groupBar";

	protected const string GO_CHARGE_BG3 = "go_chargeBg3";

	protected const string GO_CHARGE_BG2 = "go_chargeBg2";

	protected const string GO_CHARGE_BG1 = "go_chargeBg1";

	protected LTextMeshProUGUIBinderWrap<string> m_txtEvade;

	protected GameObjectBinderWrapBool m_goTxtEvade;

	protected LButtonBinderWrap<UnityAction> m_onDownEvade;

	protected LButtonBinderWrap<UnityAction> m_onUpEvade;

	protected GameObjectBinderWrapBool m_activeCd;

	protected LImageBinderWrapFloat m_fillEvade;

	protected GameObjectBinderWrapBool m_activeRunning;

	protected LImageBinderWrapFloat m_cdCountermeasures;

	protected LImageBinderWrapColor m_colorIcon;

	protected GameObjectBinderWrapBool m_activeRunningLoop;

	protected GameObjectBinderWrapBool m_activeFlare;

	protected RectTransformBinderWrapVector2 m_flareAnchor1;

	protected RectTransformBinderWrapVector2 m_flareAnchor2;

	protected GameObjectBinderWrapBool m_goGroupBar;

	protected GameObjectBinderWrapBool m_goChargeBg3;

	protected GameObjectBinderWrapBool m_goChargeBg2;

	protected GameObjectBinderWrapBool m_goChargeBg1;

	protected const string RECT_CHARGE_ROOT3 = "rect_chargeRoot3";

	protected const string RECT_CHARGE_ROOT2 = "rect_chargeRoot2";

	protected const string RECT_CHARGE_ROOT1 = "rect_chargeRoot1";

	protected const string DODGE_ANIMATOR = "dodge_animator";

	protected const string DODGE_BTN = "dodge_btn";

	protected RectTransform m_rectChargeRoot3;

	protected RectTransform m_rectChargeRoot2;

	protected RectTransform m_rectChargeRoot1;

	protected Animator m_dodgeAnimator;

	protected LButton m_dodgeBtn;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private TimerComponent _timer;

	private ConstEvadeBtnStatus _evadeStatus;

	private int _evadeCount = 3;

	private int _coolDownCount;

	private List<Animation> m_dodgeAnimList = new List<Animation>();

	private int _lastEntityId;

	private int _lastDisplayCount = -1;

	private Animator p_dodgeAnimator;

	private bool _bInited;

	private Tween _tween;

	private bool _bShowGoCdTime;

	private bool _wasFullyDepleted;

	private float _fillEvade;

	private float _fillCdEvade;

	private const float MAX_FILL = 0.74f;

	private const float MIN_FILL = 0.26f;

	private const float MAX_FILL_S = 0.63f;

	private const float MIN_FILL_S = 0.37f;

	private bool m_smallSize;

	private const string AnimChargeConsume = "anim_battle_dodgeskillbtnmobile_cando_consume";

	private const string AnimChargeInit = "anim_battle_dodgeskillbtnmobile_cando_init";

	private const string AnimChargeRecover = "anim_battle_dodgeskillbtnmobile_cando_recover";

	private SkillProperty.Skill _skill;

	private SkillCdTimer m_skillCdTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectChargeRoot3 = bind.GetComponent<RectTransform>("rect_chargeRoot3");
		m_rectChargeRoot2 = bind.GetComponent<RectTransform>("rect_chargeRoot2");
		m_rectChargeRoot1 = bind.GetComponent<RectTransform>("rect_chargeRoot1");
		m_dodgeAnimator = bind.GetComponent<Animator>("dodge_animator");
		m_dodgeBtn = bind.GetComponent<LButton>("dodge_btn");
		m_txtEvade = new LTextMeshProUGUIBinderWrap<string>("txt_evade", bind);
		m_goTxtEvade = new GameObjectBinderWrapBool("go_txtEvade", bind);
		m_onDownEvade = new LButtonBinderWrap<UnityAction>("onDown_evade", bind);
		m_onUpEvade = new LButtonBinderWrap<UnityAction>("onUp_evade", bind);
		m_activeCd = new GameObjectBinderWrapBool("active_cd", bind);
		m_fillEvade = new LImageBinderWrapFloat("fill_evade", bind);
		m_activeRunning = new GameObjectBinderWrapBool("active_running", bind);
		m_cdCountermeasures = new LImageBinderWrapFloat("cdCountermeasures", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_activeRunningLoop = new GameObjectBinderWrapBool("active_running_loop", bind);
		m_activeFlare = new GameObjectBinderWrapBool("active_flare", bind);
		m_flareAnchor1 = new RectTransformBinderWrapVector2("flare_anchor1", bind);
		m_flareAnchor2 = new RectTransformBinderWrapVector2("flare_anchor2", bind);
		m_goGroupBar = new GameObjectBinderWrapBool("go_groupBar", bind);
		m_goChargeBg3 = new GameObjectBinderWrapBool("go_chargeBg3", bind);
		m_goChargeBg2 = new GameObjectBinderWrapBool("go_chargeBg2", bind);
		m_goChargeBg1 = new GameObjectBinderWrapBool("go_chargeBg1", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_onDownEvade.Add = OnDown_Evade;
		m_onUpEvade.Add = OnUp_Evade;
		p_dodgeAnimator = m_dodgeAnimator;
		m_goGroupBar.Value = false;
		m_fillEvade.Value = 0f;
		m_cdCountermeasures.Value = 0f;
		m_goTxtEvade.Value = false;
		m_activeCd.Value = false;
		_fillEvade = 0f;
		_fillCdEvade = 0f;
		_bShowGoCdTime = false;
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainEvade", 5, gameObject.transform as RectTransform, new Vector3(0f, -65f, 0f), 1f, LuaCallMode.Self);
	}

	public override void OnOpen()
	{
		_evadeStatus = ConstEvadeBtnStatus.Idle;
		_evadeCount = 3;
		_bInited = false;
		_bShowGoCdTime = false;
		m_smallSize = KiboDuelAPI.IsInKiBoDuel();
		RegisterListeners();
		RefreshAll();
	}

	public override void OnShow()
	{
		ResetEffeft();
	}

	private void ResetEffeft()
	{
		CloseDotween();
		_lastDisplayCount = -1;
		_bInited = false;
		_bShowGoCdTime = false;
		_evadeStatus = ConstEvadeBtnStatus.Idle;
		m_goTxtEvade.Value = false;
		m_txtEvade.Value = string.Empty;
		RefreshAll();
	}

	private void RefreshChargeRoot()
	{
		if (_coolDownCount <= 0)
		{
			m_goGroupBar.Value = false;
			m_dodgeAnimList.Clear();
			_lastDisplayCount = -1;
			return;
		}
		m_goGroupBar.Value = true;
		m_goChargeBg1.Value = _coolDownCount == 1;
		m_goChargeBg2.Value = _coolDownCount == 2;
		m_goChargeBg3.Value = _coolDownCount == 3;
		m_rectChargeRoot1.gameObject.ActiveTrans(_coolDownCount == 1);
		m_rectChargeRoot2.gameObject.ActiveTrans(_coolDownCount == 2);
		m_rectChargeRoot3.gameObject.ActiveTrans(_coolDownCount == 3);
		RectTransform rectTransform = _coolDownCount switch
		{
			1 => m_rectChargeRoot1, 
			2 => m_rectChargeRoot2, 
			_ => m_rectChargeRoot3, 
		};
		m_dodgeAnimList.Clear();
		if (!(rectTransform == null))
		{
			for (int i = 0; i < rectTransform.childCount; i++)
			{
				m_dodgeAnimList.Add(rectTransform.GetChild(i).GetComponent<Animation>());
			}
			_lastDisplayCount = -1;
		}
	}

	private int GetChargeSegmentDisplayCount()
	{
		if (_evadeStatus == ConstEvadeBtnStatus.Idle)
		{
			return _coolDownCount;
		}
		if (_skill == null)
		{
			return _coolDownCount;
		}
		return _skill.coolDown.currentChargeCount;
	}

	private void ApplyChargeSegmentVisual(int chargeCount)
	{
		if (_coolDownCount <= 0 || m_dodgeAnimList.Count == 0)
		{
			return;
		}
		int count = m_dodgeAnimList.Count;
		for (int i = 0; i < count; i++)
		{
			int index = count - 1 - i;
			Animation animation = m_dodgeAnimList.get_Item(index);
			if (!(animation == null))
			{
				if (chargeCount <= i)
				{
					animation.gameObject.ActiveTrans(isActive: false);
					continue;
				}
				animation.gameObject.ActiveTrans(isActive: true);
				animation.Stop();
				PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_init");
			}
		}
		_lastDisplayCount = chargeCount;
	}

	private void ApplyCooldownState(CoolDown coolDown)
	{
		float num = TimeManager.globalTime - coolDown.lastCastTime;
		float coolDownHintTime = coolDown.coolDownHintTime;
		float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num2 <= 0f && num >= coolDownHintTime)
		{
			RefreshEvadeStatus(ConstEvadeBtnStatus.Idle);
			_evadeCount = _coolDownCount;
		}
		else
		{
			_evadeCount = coolDown.currentChargeCount;
			if (coolDown.currentChargeCount == 0)
			{
				if (num2 > 0f)
				{
					m_fillEvade.Value = 0f;
					_fillEvade = 0f;
					RefreshEvadeStatus(ConstEvadeBtnStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
					if (!_wasFullyDepleted)
					{
						_wasFullyDepleted = true;
						if (p_dodgeAnimator != null)
						{
							p_dodgeAnimator.SetTrigger("useout");
						}
					}
					RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
				}
			}
			else if (num < coolDownHintTime)
			{
				RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		int chargeSegmentDisplayCount = GetChargeSegmentDisplayCount();
		if (chargeSegmentDisplayCount != _lastDisplayCount)
		{
			ApplyChargeSegmentVisual(chargeSegmentDisplayCount);
		}
	}

	private void SetTime(float deltaTime)
	{
		if (_skill != null)
		{
			ApplyCooldownState(_skill.coolDown);
			_bInited = true;
		}
	}

	private void RefreshEvadeStatus(ConstEvadeBtnStatus status, float fill = 0f, float leftTime = 0f)
	{
		switch (status)
		{
		case ConstEvadeBtnStatus.Idle:
			if (_evadeStatus != status || !_bInited)
			{
				int evadeCount = _evadeCount;
				if (_tween != null)
				{
					_tween.Kill();
					_tween = null;
				}
				m_fillEvade.Value = 0f;
				_fillEvade = 0f;
				m_cdCountermeasures.Value = 0f;
				_fillCdEvade = 0f;
				_evadeStatus = status;
				for (int num = 0; num < _coolDownCount - evadeCount && num < m_dodgeAnimList.Count; num++)
				{
					Animation animation = m_dodgeAnimList.get_Item(num);
					animation.gameObject.ActiveTrans(isActive: true);
					animation.Stop();
					PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_recover");
				}
				if (_wasFullyDepleted && p_dodgeAnimator != null)
				{
					p_dodgeAnimator.ResetTrigger("useout");
					p_dodgeAnimator.SetTrigger("Refresh");
					_wasFullyDepleted = false;
				}
				if (_bShowGoCdTime)
				{
					m_goTxtEvade.Value = false;
					m_activeCd.Value = false;
					_bShowGoCdTime = false;
				}
				m_activeFlare.Value = false;
				_lastDisplayCount = _coolDownCount;
			}
			break;
		case ConstEvadeBtnStatus.Fill:
			if (_evadeStatus == ConstEvadeBtnStatus.Fill && _bInited)
			{
				_fillEvade = fill;
				m_fillEvade.Value = fill;
				Vector2 value = new Vector2(fill, 0.5f);
				m_flareAnchor1.Value = value;
				m_flareAnchor2.Value = value;
				break;
			}
			if (_evadeStatus == ConstEvadeBtnStatus.Idle || _evadeStatus == ConstEvadeBtnStatus.Cd)
			{
				m_fillEvade.Value = fill;
				_fillEvade = fill;
				m_cdCountermeasures.Value = 0f;
				_fillCdEvade = 0f;
			}
			_evadeStatus = status;
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			m_activeFlare.Value = true;
			_tween = DOTween.To(() => _fillEvade, (float num2) =>
			{
				_fillEvade = num2;
				m_fillEvade.Value = num2;
				Vector2 value2 = new Vector2(num2, 0.5f);
				m_flareAnchor1.Value = value2;
				m_flareAnchor2.Value = value2;
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (_bShowGoCdTime)
			{
				m_goTxtEvade.Value = false;
				m_activeCd.Value = false;
				_bShowGoCdTime = false;
			}
			break;
		case ConstEvadeBtnStatus.Cd:
			if (_evadeStatus == ConstEvadeBtnStatus.Cd && _bInited)
			{
				_fillCdEvade = fill;
				m_cdCountermeasures.Value = (m_smallSize ? Mathf.Lerp(0.37f, 0.63f, fill) : Mathf.Lerp(0.26f, 0.74f, fill));
				m_txtEvade.Value = Mathf.Round(leftTime).ToString();
				break;
			}
			if (_evadeStatus != ConstEvadeBtnStatus.Cd)
			{
				m_fillEvade.Value = 0f;
				_fillEvade = 0f;
				m_cdCountermeasures.Value = (m_smallSize ? 0.63f : 0.74f);
				_fillCdEvade = 1f;
				_wasFullyDepleted = true;
				if (p_dodgeAnimator != null)
				{
					p_dodgeAnimator.SetTrigger("useout");
				}
				_evadeStatus = status;
			}
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			_tween = DOTween.To(() => _fillCdEvade, (float num2) =>
			{
				_fillCdEvade = num2;
				m_cdCountermeasures.Value = (m_smallSize ? Mathf.Lerp(0.37f, 0.63f, num2) : Mathf.Lerp(0.26f, 0.74f, num2));
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (!_bShowGoCdTime)
			{
				m_goTxtEvade.Value = true;
				m_activeCd.Value = true;
				_bShowGoCdTime = true;
			}
			m_activeFlare.Value = false;
			m_txtEvade.Value = Mathf.Round(leftTime).ToString();
			break;
		}
	}

	public override void OnHide()
	{
	}

	private void OnControllingEntitySwitch(EntityHandle lastHandle, EntityHandle nextHandle)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data;
		if (heroData == null || _lastEntityId != heroData.entityId)
		{
			RefreshAll();
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshAll();
		_bInited = false;
	}

	private void RegisterListeners()
	{
		if (m_ControllingEntitySwitchListener == null)
		{
			m_ControllingEntitySwitchListener = new ControllingEntitySwitchListener();
		}
		m_ControllingEntitySwitchListener.Bind(OnControllingEntitySwitch);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.HeroFastRunChange, OnHeroFastRunChange);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
		m_dodgeBtn?.BindInputKeyToSimulateClick(EInputKeyType.EMainEvade);
	}

	private void RemoveListeners()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EModuleBattleEvents>.instance?.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance?.Cancel(EModuleBattleEvents.HeroFastRunChange, OnHeroFastRunChange);
		EventAdapter<EModuleBattleEvents>.instance?.Cancel(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
		m_dodgeBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainEvade);
	}

	private void OnSkillChargeCountChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) != 101)
		{
			return;
		}
		int num = args.GetInt(1);
		if (args.GetInt(2) > num && _coolDownCount > 0)
		{
			int num2 = _coolDownCount - 1 - num;
			if (num2 >= 0 && num2 < m_dodgeAnimList.Count)
			{
				PlayChargeAnim(m_dodgeAnimList.get_Item(num2), "anim_battle_dodgeskillbtnmobile_cando_consume");
			}
			_lastDisplayCount = num;
		}
		if (_skill != null)
		{
			ApplyCooldownState(_skill.coolDown);
		}
	}

	private static void PlayChargeAnim(Animation anim, string clipName)
	{
		if (!(anim == null) && anim.gameObject.activeSelf)
		{
			anim.Play(clipName, PlayMode.StopSameLayer);
		}
	}

	private void OnHeroFastRunChange(EModuleBattleEvents id, VarList args)
	{
		SetFastRunVisual(args.GetBool(0));
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		RefreshAll();
	}

	private void RefreshAll()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		HeroEntity heroEntity = controllingHeroEntity?.GetEntity<HeroEntity>();
		SkillProperty.Skill skill = (_skill = heroEntity?.data?.skillProperty.GetSkillBySlot(101));
		if (skill == null)
		{
			return;
		}
		bool flag = false;
		int entityId = controllingHeroEntity.entity.data.entityId;
		if (_lastEntityId == 0)
		{
			flag = true;
			_lastEntityId = entityId;
		}
		else if (_lastEntityId != entityId && entityId > 0)
		{
			flag = true;
			_lastEntityId = entityId;
		}
		SetFastRunVisual(heroEntity.state.GetBool(23));
		_coolDownCount = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill.id).coolDownCount;
		RefreshChargeRoot();
		CoolDown coolDown = skill.coolDown;
		float num = TimeManager.globalTime - coolDown.lastCastTime;
		float coolDownHintTime = coolDown.coolDownHintTime;
		float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num2 <= 0f && num >= coolDownHintTime)
		{
			RefreshEvadeStatus(ConstEvadeBtnStatus.Idle);
			_evadeCount = _coolDownCount;
		}
		else
		{
			_evadeCount = coolDown.currentChargeCount;
			if (coolDown.currentChargeCount == 0)
			{
				if (num2 > 0f)
				{
					m_fillEvade.Value = 0f;
					_fillEvade = 0f;
					RefreshEvadeStatus(ConstEvadeBtnStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
					if (!_wasFullyDepleted)
					{
						_wasFullyDepleted = true;
						if (p_dodgeAnimator != null)
						{
							p_dodgeAnimator.SetTrigger("useout");
						}
					}
					RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
				}
			}
			else if (num < coolDownHintTime)
			{
				RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		if (flag)
		{
			int currentChargeCount = coolDown.currentChargeCount;
			int count = m_dodgeAnimList.Count;
			for (int i = 0; i < count; i++)
			{
				int index = count - 1 - i;
				Animation animation = m_dodgeAnimList.get_Item(index);
				if (!(animation == null))
				{
					if (currentChargeCount <= i)
					{
						PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_consume");
					}
					else
					{
						PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_init");
					}
				}
			}
			_evadeCount = currentChargeCount;
			_lastDisplayCount = currentChargeCount;
		}
		else
		{
			ApplyChargeSegmentVisual(GetChargeSegmentDisplayCount());
		}
		_bInited = true;
	}

	private void SetFastRunVisual(bool isFastRun)
	{
		m_activeRunning.Value = isFastRun;
		m_activeRunningLoop.Value = isFastRun;
		m_colorIcon.Value = (isFastRun ? new Color32(147, byte.MaxValue, 225, 204) : new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 204));
	}

	private void CloseDotween()
	{
		if (_tween != null)
		{
			_tween.Kill();
			_tween = null;
		}
	}

	public override void OnClose()
	{
		RemoveListeners();
		_skill = null;
		CloseDotween();
		m_skillCdTimer?.UnRegisterTimerCallback(SetTime);
		m_skillCdTimer = null;
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void OnDown_Evade()
	{
		if (EntityManager.ControllingEntity?.entity is AliveEntity aliveEntity && aliveEntity.state.IsSwimming())
		{
			InputManager.OnUITriggerKey(EInputKeyType.EMainSwimSprint, isPress: true);
		}
		else
		{
			LuaShitManager.PlayerManager.DoAction("fireEvadeDown");
		}
	}

	private void OnUp_Evade()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainSwimSprint, isPress: false);
		LuaShitManager.PlayerManager.DoAction("fireEvadeUp");
	}

	public void BindTimer(SkillCdTimer skillCdTimer)
	{
		m_skillCdTimer = skillCdTimer;
		skillCdTimer.RegisterTimerCallback(SetTime);
	}
}
