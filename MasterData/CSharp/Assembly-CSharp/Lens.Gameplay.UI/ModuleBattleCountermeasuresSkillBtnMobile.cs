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

public class ModuleBattleCountermeasuresSkillBtnMobile : UIModule, ISkillCdTimerListener
{
	private enum CountermeasuresStatus
	{
		Idle,
		Fill,
		Cd
	}

	protected const string FILL_COUNTERMEASURES = "fill_Countermeasures";

	protected const string IMG_EVADE_SKILL_ICON1 = "img_EvadeSkillIcon1";

	protected const string IMG_EVADE_SKILL_ICON2 = "img_EvadeSkillIcon2";

	protected const string TXT_CD_TIME = "txt_cdTime";

	protected const string GO_CD_TIME = "go_cdTime";

	protected const string ON_DOWN_COUNTERMEASURES = "onDown_Countermeasures";

	protected const string ON_UP_COUNTERMEASURES = "onUp_Countermeasures";

	protected const string CD_COUNTERMEASURES = "cdCountermeasures";

	protected const string IMG_EVADE_SKILL_ICON3 = "img_EvadeSkillIcon3";

	protected const string ACTIVE_CD = "active_cd";

	protected const string ACTIVE_FLARE = "active_flare";

	protected const string FLARE_ANCHOR1 = "flare_anchor1";

	protected const string FLARE_ANCHOR2 = "flare_anchor2";

	protected const string GO_GROUP_BAR = "go_groupBar";

	protected const string GO_CHARGE_BG1 = "go_chargeBg1";

	protected const string GO_CHARGE_BG2 = "go_chargeBg2";

	protected const string GO_CHARGE_BG3 = "go_chargeBg3";

	protected LImageBinderWrapFloat m_fillCountermeasures;

	protected LImageBinderWrap<string> m_imgEvadeSkillIcon1;

	protected LImageBinderWrap<string> m_imgEvadeSkillIcon2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCdTime;

	protected GameObjectBinderWrapBool m_goCdTime;

	protected LButtonBinderWrap<UnityAction> m_onDownCountermeasures;

	protected LButtonBinderWrap<UnityAction> m_onUpCountermeasures;

	protected LImageBinderWrapFloat m_cdCountermeasures;

	protected LImageBinderWrap<string> m_imgEvadeSkillIcon3;

	protected GameObjectBinderWrapBool m_activeCd;

	protected GameObjectBinderWrapBool m_activeFlare;

	protected RectTransformBinderWrapVector2 m_flareAnchor1;

	protected RectTransformBinderWrapVector2 m_flareAnchor2;

	protected GameObjectBinderWrapBool m_goGroupBar;

	protected GameObjectBinderWrapBool m_goChargeBg1;

	protected GameObjectBinderWrapBool m_goChargeBg2;

	protected GameObjectBinderWrapBool m_goChargeBg3;

	protected const string RECT_CHARGE_ROOT3 = "rect_chargeRoot3";

	protected const string RECT_CHARGE_ROOT2 = "rect_chargeRoot2";

	protected const string RECT_CHARGE_ROOT1 = "rect_chargeRoot1";

	protected const string COUNTER_ANIMATOR = "counter_animator";

	protected const string COUNTER_BTN = "counter_btn";

	protected RectTransform m_rectChargeRoot3;

	protected RectTransform m_rectChargeRoot2;

	protected RectTransform m_rectChargeRoot1;

	protected Animator m_counterAnimator;

	protected LButton m_counterBtn;

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private TimerComponent _timer;

	private CountermeasuresStatus _countermeasuresStatus;

	private int _countermeasuresCount = 3;

	private int _coolDownCount;

	private List<Animation> m_counterAnimList = new List<Animation>();

	private int _lastEntityId;

	private int _lastDisplayCount = -1;

	private Animator p_counterAnimator;

	private bool _bInited;

	private Tween _tween;

	private bool _bShowGoCdTime;

	private bool _wasFullyDepleted;

	private float _fillCountermeasures;

	private float _fillCdCountermeasures;

	private const string AnimChargeConsume = "anim_battle_dodgeskillbtnmobile_cando_consume";

	private const string AnimChargeInit = "anim_battle_dodgeskillbtnmobile_cando_init";

	private const string AnimChargeRecover = "anim_battle_dodgeskillbtnmobile_cando_recover";

	private const float CdFillMax = 0.74f;

	private const float CdFillMin = 0.26f;

	private SkillProperty.Skill _skill;

	private SkillCdTimer m_skillCdTimer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectChargeRoot3 = bind.GetComponent<RectTransform>("rect_chargeRoot3");
		m_rectChargeRoot2 = bind.GetComponent<RectTransform>("rect_chargeRoot2");
		m_rectChargeRoot1 = bind.GetComponent<RectTransform>("rect_chargeRoot1");
		m_counterAnimator = bind.GetComponent<Animator>("counter_animator");
		m_counterBtn = bind.GetComponent<LButton>("counter_btn");
		m_fillCountermeasures = new LImageBinderWrapFloat("fill_Countermeasures", bind);
		m_imgEvadeSkillIcon1 = new LImageBinderWrap<string>("img_EvadeSkillIcon1", bind);
		m_imgEvadeSkillIcon2 = new LImageBinderWrap<string>("img_EvadeSkillIcon2", bind);
		m_txtCdTime = new LTextMeshProUGUIBinderWrap<string>("txt_cdTime", bind);
		m_goCdTime = new GameObjectBinderWrapBool("go_cdTime", bind);
		m_onDownCountermeasures = new LButtonBinderWrap<UnityAction>("onDown_Countermeasures", bind);
		m_onUpCountermeasures = new LButtonBinderWrap<UnityAction>("onUp_Countermeasures", bind);
		m_cdCountermeasures = new LImageBinderWrapFloat("cdCountermeasures", bind);
		m_imgEvadeSkillIcon3 = new LImageBinderWrap<string>("img_EvadeSkillIcon3", bind);
		m_activeCd = new GameObjectBinderWrapBool("active_cd", bind);
		m_activeFlare = new GameObjectBinderWrapBool("active_flare", bind);
		m_flareAnchor1 = new RectTransformBinderWrapVector2("flare_anchor1", bind);
		m_flareAnchor2 = new RectTransformBinderWrapVector2("flare_anchor2", bind);
		m_goGroupBar = new GameObjectBinderWrapBool("go_groupBar", bind);
		m_goChargeBg1 = new GameObjectBinderWrapBool("go_chargeBg1", bind);
		m_goChargeBg2 = new GameObjectBinderWrapBool("go_chargeBg2", bind);
		m_goChargeBg3 = new GameObjectBinderWrapBool("go_chargeBg3", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_onDownCountermeasures.Add = OnDown_Countermeasures;
		m_onUpCountermeasures.Add = OnUp_Countermeasures;
		p_counterAnimator = m_counterAnimator;
		m_goGroupBar.Value = false;
		m_fillCountermeasures.Value = 0f;
		m_cdCountermeasures.Value = 0f;
		m_activeCd.Value = false;
		m_goCdTime.Value = false;
		_fillCountermeasures = 0f;
		_fillCdCountermeasures = 0f;
		_bShowGoCdTime = false;
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainCountermeasures", 5, gameObject.transform as RectTransform, new Vector3(13f, -67f, 0f), 1f, LuaCallMode.Self);
	}

	public override void OnOpen()
	{
		_countermeasuresStatus = CountermeasuresStatus.Idle;
		_countermeasuresCount = 3;
		_bInited = false;
		_bShowGoCdTime = false;
		RegisterListeners();
		RefreshAll();
		RefreshSkillIcon();
	}

	public override void OnShow()
	{
		CloseDotween();
		_lastDisplayCount = -1;
		_bInited = false;
		_bShowGoCdTime = false;
		_countermeasuresStatus = CountermeasuresStatus.Idle;
		m_goCdTime.Value = false;
		m_activeCd.Value = false;
		m_txtCdTime.Value = string.Empty;
		RefreshAll();
	}

	private void RefreshChargeRoot()
	{
		if (_coolDownCount <= 0)
		{
			m_goGroupBar.Value = false;
			m_counterAnimList.Clear();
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
		m_counterAnimList.Clear();
		if (!(rectTransform == null))
		{
			for (int i = 0; i < rectTransform.childCount; i++)
			{
				m_counterAnimList.Add(rectTransform.GetChild(i).GetComponent<Animation>());
			}
			_lastDisplayCount = -1;
		}
	}

	private int GetChargeSegmentDisplayCount()
	{
		if (_countermeasuresStatus == CountermeasuresStatus.Idle)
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
		if (_coolDownCount <= 0 || m_counterAnimList.Count == 0)
		{
			return;
		}
		int count = m_counterAnimList.Count;
		for (int i = 0; i < count; i++)
		{
			int index = count - 1 - i;
			Animation animation = m_counterAnimList.get_Item(index);
			if (!(animation == null))
			{
				if (chargeCount <= i)
				{
					animation.gameObject.ActiveTrans(isActive: true);
					animation.Stop();
					PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_consume");
				}
				else
				{
					animation.gameObject.ActiveTrans(isActive: true);
					animation.Stop();
					PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_init");
				}
			}
		}
		_lastDisplayCount = chargeCount;
	}

	private void SetTime(float deltaTime)
	{
		if (_skill == null)
		{
			return;
		}
		CoolDown coolDown = _skill.coolDown;
		float num = TimeManager.globalTime - coolDown.lastCastTime;
		float coolDownHintTime = coolDown.coolDownHintTime;
		float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num2 <= 0f && num >= coolDownHintTime)
		{
			RefreshCountermeasuresStatus(CountermeasuresStatus.Idle);
			_countermeasuresCount = _coolDownCount;
		}
		else
		{
			_countermeasuresCount = coolDown.currentChargeCount;
			if (coolDown.currentChargeCount == 0)
			{
				if (num2 > 0f)
				{
					m_fillCountermeasures.Value = 0f;
					_fillCountermeasures = 0f;
					RefreshCountermeasuresStatus(CountermeasuresStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
					if (!_wasFullyDepleted)
					{
						_wasFullyDepleted = true;
						if (p_counterAnimator != null)
						{
							p_counterAnimator.SetTrigger("useout");
						}
					}
					RefreshCountermeasuresStatus(CountermeasuresStatus.Fill, 1f - num / coolDownHintTime);
				}
			}
			else if (num < coolDownHintTime)
			{
				RefreshCountermeasuresStatus(CountermeasuresStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		int chargeSegmentDisplayCount = GetChargeSegmentDisplayCount();
		if (chargeSegmentDisplayCount != _lastDisplayCount)
		{
			ApplyChargeSegmentVisual(chargeSegmentDisplayCount);
		}
		_bInited = true;
	}

	private void HideCdTimeText()
	{
		m_goCdTime.Value = false;
		m_activeCd.Value = false;
		m_txtCdTime.Value = string.Empty;
		_bShowGoCdTime = false;
	}

	private void RefreshCountermeasuresStatus(CountermeasuresStatus status, float fill = 0f, float leftTime = 0f)
	{
		switch (status)
		{
		case CountermeasuresStatus.Idle:
			HideCdTimeText();
			if (_countermeasuresStatus != status || !_bInited)
			{
				int countermeasuresCount = _countermeasuresCount;
				if (_tween != null)
				{
					_tween.Kill();
					_tween = null;
				}
				m_fillCountermeasures.Value = 0f;
				_fillCountermeasures = 0f;
				m_cdCountermeasures.Value = 0f;
				_fillCdCountermeasures = 0f;
				_countermeasuresStatus = status;
				for (int num = 0; num < _coolDownCount - countermeasuresCount && num < m_counterAnimList.Count; num++)
				{
					Animation animation = m_counterAnimList.get_Item(num);
					animation.Stop();
					PlayChargeAnim(animation, "anim_battle_dodgeskillbtnmobile_cando_recover");
				}
				if (_wasFullyDepleted && p_counterAnimator != null)
				{
					p_counterAnimator.ResetTrigger("useout");
					p_counterAnimator.SetTrigger("Refresh");
					_wasFullyDepleted = false;
				}
				m_activeFlare.Value = false;
				_lastDisplayCount = _coolDownCount;
			}
			break;
		case CountermeasuresStatus.Fill:
			HideCdTimeText();
			if (_countermeasuresStatus == CountermeasuresStatus.Idle || _countermeasuresStatus == CountermeasuresStatus.Cd)
			{
				m_fillCountermeasures.Value = fill;
				_fillCountermeasures = fill;
				m_cdCountermeasures.Value = 0f;
				_fillCdCountermeasures = 0f;
			}
			_countermeasuresStatus = status;
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			m_activeFlare.Value = true;
			_tween = DOTween.To(() => _fillCountermeasures, (float value) =>
			{
				_fillCountermeasures = value;
				m_fillCountermeasures.Value = value;
				Vector2 value2 = new Vector2(0.5f, value);
				m_flareAnchor1.Value = value2;
				m_flareAnchor2.Value = value2;
			}, fill, 0.1f).SetEase(Ease.Linear);
			break;
		case CountermeasuresStatus.Cd:
			if (_countermeasuresStatus != CountermeasuresStatus.Cd)
			{
				m_fillCountermeasures.Value = 0f;
				_fillCountermeasures = 0f;
				m_cdCountermeasures.Value = 0.74f;
				_fillCdCountermeasures = 1f;
				_wasFullyDepleted = true;
				if (p_counterAnimator != null)
				{
					p_counterAnimator.SetTrigger("useout");
				}
				_countermeasuresStatus = status;
			}
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			_tween = DOTween.To(() => _fillCdCountermeasures, (float value) =>
			{
				_fillCdCountermeasures = value;
				m_cdCountermeasures.Value = Mathf.Lerp(0.26f, 0.74f, value);
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (!_bShowGoCdTime)
			{
				m_goCdTime.Value = true;
				m_activeCd.Value = true;
				_bShowGoCdTime = true;
			}
			m_activeFlare.Value = false;
			m_txtCdTime.Value = Mathf.Round(leftTime).ToString();
			break;
		}
	}

	private void RefreshSkillIcon()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null || controllingHeroEntity.GetEntity<HeroEntity>().data.entityType != EEntityType.Hero)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = controllingHeroEntity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(209);
		if (skillBySlot != null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id);
			if (data != null && data.icon != null && data.icon.Length != 0)
			{
				m_imgEvadeSkillIcon1.Value = data.icon[0];
				m_imgEvadeSkillIcon2.Value = data.icon[0];
				m_imgEvadeSkillIcon3.Value = data.icon[0];
			}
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
			RefreshSkillIcon();
			RefreshAll();
		}
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshSkillIcon();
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
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
		m_counterBtn?.BindInputKeyToSimulateDown(EInputKeyType.EMainCountermeasures);
		m_counterBtn?.BindInputKeyToSimulateUp(EInputKeyType.EMainCountermeasures);
	}

	private void RemoveListeners()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
		m_counterBtn?.UnbindInputKeyToSimulateDown(EInputKeyType.EMainCountermeasures);
		m_counterBtn?.UnbindInputKeyToSimulateUp(EInputKeyType.EMainCountermeasures);
	}

	private void OnSkillChargeCountChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) == 209 && _skill != null)
		{
			SetTime(0f);
		}
	}

	private static void PlayChargeAnim(Animation anim, string clipName)
	{
		if (!(anim == null) && anim.gameObject.activeSelf)
		{
			anim.Play(clipName, PlayMode.StopSameLayer);
		}
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		Lens.Gameplay.Modules.BigWorld.HeroData heroData = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>()?.data;
		if (heroData != null && _lastEntityId != heroData.entityId)
		{
			RefreshSkillIcon();
		}
		RefreshAll();
	}

	private void RefreshAll()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		SkillProperty.Skill skill = (_skill = (controllingHeroEntity?.GetEntity<HeroEntity>())?.data?.skillProperty.GetSkillBySlot(209));
		if (skill == null)
		{
			return;
		}
		bool flag = false;
		int entityId = controllingHeroEntity.GetEntity<HeroEntity>().data.entityId;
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
		_coolDownCount = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skill.id).coolDownCount;
		RefreshChargeRoot();
		CoolDown coolDown = skill.coolDown;
		float num = TimeManager.globalTime - coolDown.lastCastTime;
		float coolDownHintTime = coolDown.coolDownHintTime;
		float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num2 <= 0f && num >= coolDownHintTime)
		{
			RefreshCountermeasuresStatus(CountermeasuresStatus.Idle);
			_countermeasuresCount = _coolDownCount;
		}
		else
		{
			_countermeasuresCount = coolDown.currentChargeCount;
			if (coolDown.currentChargeCount == 0)
			{
				if (num2 > 0f)
				{
					m_fillCountermeasures.Value = 0f;
					_fillCountermeasures = 0f;
					RefreshCountermeasuresStatus(CountermeasuresStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
					if (!_wasFullyDepleted)
					{
						_wasFullyDepleted = true;
						if (p_counterAnimator != null)
						{
							p_counterAnimator.SetTrigger("useout");
						}
					}
					RefreshCountermeasuresStatus(CountermeasuresStatus.Fill, 1f - num / coolDownHintTime);
				}
			}
			else if (num < coolDownHintTime)
			{
				RefreshCountermeasuresStatus(CountermeasuresStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		if (flag)
		{
			int currentChargeCount = coolDown.currentChargeCount;
			int count = m_counterAnimList.Count;
			for (int i = 0; i < count; i++)
			{
				int index = count - 1 - i;
				Animation animation = m_counterAnimList.get_Item(index);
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
			_countermeasuresCount = currentChargeCount;
			_lastDisplayCount = currentChargeCount;
		}
		else
		{
			int chargeSegmentDisplayCount = GetChargeSegmentDisplayCount();
			if (chargeSegmentDisplayCount != _lastDisplayCount)
			{
				ApplyChargeSegmentVisual(chargeSegmentDisplayCount);
			}
		}
		_bInited = true;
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
		m_skillCdTimer.UnRegisterTimerCallback(SetTime);
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void OnDown_Countermeasures()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		LuaShitManager.PlayerManager.DoAction("fireCountermeasuresSkillDown");
	}

	private void OnUp_Countermeasures()
	{
		LuaShitManager.PlayerManager.DoAction("fireCountermeasuresSkillUp");
	}

	public void BindTimer(SkillCdTimer skillCdTimer)
	{
		m_skillCdTimer = skillCdTimer;
		skillCdTimer.RegisterTimerCallback(SetTime);
	}
}
