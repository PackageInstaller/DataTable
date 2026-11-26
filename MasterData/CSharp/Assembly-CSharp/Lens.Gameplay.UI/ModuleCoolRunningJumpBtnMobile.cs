using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningJumpBtnMobile : UIModule
{
	private enum ConstEvadeBtnStatus
	{
		Idle,
		Fill,
		Cd
	}

	private const string TXT_EVADE = "txt_evade";

	private const string GO_TXT_EVADE = "go_txtEvade";

	private const string ON_DOWN_EVADE = "onDown_evade";

	private const string ON_UP_EVADE = "onUp_evade";

	private const string ACTIVE_CD = "active_cd";

	private const string CD_COUNTERMEASURES = "cdCountermeasures";

	private const string FILL_EVADE = "fill_evade";

	private const string ACTIVE_RUNNING = "active_running";

	private const string ACTIVE_RUNNING_LOOP = "active_running_loop";

	private const string COLOR_ICON = "color_icon";

	private const string ACTIVE_FLARE = "active_flare";

	private const string FLARE_ANCHOR1 = "flare_anchor1";

	private const string FLARE_ANCHOR2 = "flare_anchor2";

	private LTextMeshProUGUIBinderWrap<string> m_txtEvade;

	private GameObjectBinderWrapBool m_goTxtEvade;

	private LButtonBinderWrap<UnityAction> m_onDownEvade;

	private LButtonBinderWrap<UnityAction> m_onUpEvade;

	private GameObjectBinderWrapBool m_activeCd;

	private BinderWrap<float> m_cdCountermeasures;

	private LImageBinderWrapFloat m_fillEvade;

	private BinderWrap2<bool> m_activeRunning;

	private LImageBinderWrapColor m_colorIcon;

	private BinderWrap<bool> m_activeFlare;

	private BinderWrap2<Vector2> m_flareAnchor;

	private const string CD_ENERGY_ROOT = "cdEnergyRoot";

	private const string DODGE_ANIMATOR = "dodge_animator";

	protected const string DODGE_BTN = "dodge_btn";

	private RectTransform m_cdEnergyRoot;

	private Animator m_dodgeAnimator;

	protected LButton m_dodgeBtn;

	private TimerComponent _timer;

	private ConstEvadeBtnStatus _evadeStatus;

	private int _evadeCount = 3;

	private List<Animation> m_dodgeAnimList = new List<Animation>();

	private List<GameObject> _dodgeSkills = new List<GameObject>();

	private int _lastEntityId;

	private Animator p_dodgeAnimator;

	private bool _bInited;

	private Tween _tween;

	private bool _bShowGoCdTime;

	private float _fillEvade;

	private float _fillCdEvade;

	private const float MAX_FILL = 0.74f;

	private const float MIN_FILL = 0.26f;

	private const float MAX_FILL_S = 0.63f;

	private const float MIN_FILL_S = 0.37f;

	private bool m_smallSize;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cdEnergyRoot = bind.GetComponent<RectTransform>("cdEnergyRoot");
		m_dodgeAnimator = bind.GetComponent<Animator>("dodge_animator");
		m_dodgeBtn = bind.GetComponent<LButton>("dodge_btn");
		m_txtEvade = new LTextMeshProUGUIBinderWrap<string>("txt_evade", bind);
		m_goTxtEvade = new GameObjectBinderWrapBool("go_txtEvade", bind);
		m_onDownEvade = new LButtonBinderWrap<UnityAction>("onDown_evade", bind);
		m_onUpEvade = new LButtonBinderWrap<UnityAction>("onUp_evade", bind);
		m_activeCd = new GameObjectBinderWrapBool("active_cd", bind);
		m_cdCountermeasures = new BinderWrap<float>("cdCountermeasures", bind);
		m_fillEvade = new LImageBinderWrapFloat("fill_evade", bind);
		m_activeRunning = new BinderWrap<bool>("active_running", bind).AddBind("active_running_loop", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_onDownEvade.Add = OnDown_Evade;
		m_onUpEvade.Add = OnUp_Evade;
		for (int i = 0; i < m_cdEnergyRoot.childCount; i++)
		{
			Transform child = m_cdEnergyRoot.GetChild(i);
			m_dodgeAnimList.Add(child.GetComponent<Animation>());
			_dodgeSkills.Add(child.gameObject);
		}
		p_dodgeAnimator = m_dodgeAnimator;
		m_fillEvade.Value = 0f;
		m_cdCountermeasures.value = 0f;
		m_goTxtEvade.Value = false;
		m_activeCd.Value = false;
		_fillEvade = 0f;
		_fillCdEvade = 0f;
		_bShowGoCdTime = false;
	}

	public override void OnOpen()
	{
		_evadeStatus = ConstEvadeBtnStatus.Idle;
		_evadeCount = 3;
		m_smallSize = KiboDuelAPI.IsInKiBoDuel();
		RegisterListeners();
		_timer.AddTimer("ModuleCoolRunningJumpBtnMobile", SetTime);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "SkyBattleRollSkill", 8, gameObject.transform as RectTransform, new Vector3(0f, 20f, 0f), 1f, LuaCallMode.Self);
	}

	public override void OnShow()
	{
		ResetEffeft();
	}

	private void ResetEffeft()
	{
		if (_evadeStatus == ConstEvadeBtnStatus.Fill)
		{
			_evadeStatus = ConstEvadeBtnStatus.Idle;
		}
		else if (_evadeStatus == ConstEvadeBtnStatus.Cd)
		{
			_evadeStatus = ConstEvadeBtnStatus.Fill;
		}
		else
		{
			_evadeStatus = ConstEvadeBtnStatus.Idle;
		}
	}

	private void SetTime(float deltaTime)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		HeroEntity heroEntity = controllingHeroEntity?.GetEntity<HeroEntity>();
		if (heroEntity?.data == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = heroEntity.data.skillProperty.GetSkillBySlot(758);
		if (skillBySlot == null)
		{
			return;
		}
		bool flag = false;
		int entityId = controllingHeroEntity.entity.data.entityId;
		if (_lastEntityId == 0)
		{
			_lastEntityId = entityId;
		}
		if (_lastEntityId != entityId && entityId > 0)
		{
			flag = true;
			_lastEntityId = entityId;
		}
		bool flag2 = heroEntity.state.GetBool(heroEntity.state.globalData.FastRun);
		m_activeRunning.value = flag2;
		m_colorIcon.Value = (flag2 ? new Color32(147, byte.MaxValue, 225, 204) : new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 204));
		CoolDown coolDown = skillBySlot.coolDown;
		float num = TimeManager.globalTime - coolDown.lastCastTime;
		float coolDownHintTime = coolDown.coolDownHintTime;
		float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
		float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
		if (num2 <= 0f && num >= coolDownHintTime)
		{
			RefreshEvadeStatus(ConstEvadeBtnStatus.Idle);
			_evadeCount = 3;
		}
		else
		{
			if (_evadeCount > coolDown.currentChargeCount)
			{
				m_dodgeAnimList.get_Item(2 - coolDown.currentChargeCount).Play("anim_battle_dodgeskillbtnmobile_cando_consume");
				_evadeCount = coolDown.currentChargeCount;
			}
			if (flag)
			{
				int count = m_dodgeAnimList.Count;
				int currentChargeCount = coolDown.currentChargeCount;
				for (int i = 0; i < count; i++)
				{
					int index = count - 1 - i;
					if (currentChargeCount <= i)
					{
						m_dodgeAnimList.get_Item(index).Play("anim_battle_dodgeskillbtnmobile_cando_consume");
					}
					else
					{
						m_dodgeAnimList.get_Item(index).Play("anim_battle_dodgeskillbtnmobile_cando_init");
					}
				}
				_evadeCount = currentChargeCount;
			}
			if (coolDown.currentChargeCount == 0)
			{
				m_fillEvade.Value = 0f;
				_fillEvade = 0f;
				RefreshEvadeStatus(ConstEvadeBtnStatus.Cd, num2 / num3, num2);
			}
			else if (num < coolDownHintTime)
			{
				RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		_bInited = true;
	}

	private void RefreshEvadeStatus(ConstEvadeBtnStatus status, float fill = 0f, float leftTime = 0f)
	{
		switch (status)
		{
		case ConstEvadeBtnStatus.Idle:
			if (_evadeStatus != status || _evadeCount != 3)
			{
				if (_tween != null)
				{
					_tween.Kill();
					_tween = null;
				}
				m_fillEvade.Value = 0f;
				_fillEvade = 0f;
				m_cdCountermeasures.value = 0f;
				_fillCdEvade = 0f;
				_evadeStatus = status;
				for (int num = 0; num < 3 - _evadeCount; num++)
				{
					Animation animation = m_dodgeAnimList.get_Item(num);
					animation.Stop();
					animation.Play("anim_battle_dodgeskillbtnmobile_cando_recover");
				}
				if (_evadeCount == 0)
				{
					p_dodgeAnimator.ResetTrigger("useout");
					p_dodgeAnimator.SetTrigger("Refresh");
				}
				_ = _bInited;
				if (_bShowGoCdTime)
				{
					m_goTxtEvade.Value = false;
					m_activeCd.Value = false;
					_bShowGoCdTime = false;
				}
				m_activeFlare.value = false;
			}
			break;
		case ConstEvadeBtnStatus.Fill:
			if (_evadeStatus == ConstEvadeBtnStatus.Idle || _evadeStatus == ConstEvadeBtnStatus.Cd)
			{
				m_fillEvade.Value = fill;
				_fillEvade = fill;
				m_cdCountermeasures.value = 0f;
				_fillCdEvade = 0f;
			}
			_evadeStatus = status;
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			m_activeFlare.value = true;
			_tween = DOTween.To(() => _fillEvade, (float value) =>
			{
				_fillEvade = value;
				m_fillEvade.Value = value;
				m_flareAnchor.value = new Vector2(value, 0.5f);
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (_bShowGoCdTime)
			{
				m_goTxtEvade.Value = false;
				m_activeCd.Value = false;
				_bShowGoCdTime = false;
			}
			break;
		case ConstEvadeBtnStatus.Cd:
			if (_evadeStatus == ConstEvadeBtnStatus.Fill)
			{
				m_fillEvade.Value = 0f;
				_fillEvade = 0f;
				m_cdCountermeasures.value = (m_smallSize ? 0.63f : 0.74f);
				_fillCdEvade = 1f;
			}
			if (_evadeStatus != ConstEvadeBtnStatus.Cd)
			{
				p_dodgeAnimator.SetTrigger("useout");
				_evadeStatus = status;
			}
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			_tween = DOTween.To(() => _fillCdEvade, (float value) =>
			{
				_fillCdEvade = value;
				m_cdCountermeasures.value = (m_smallSize ? Mathf.Lerp(0.37f, 0.63f, value) : Mathf.Lerp(0.26f, 0.74f, value));
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (!_bShowGoCdTime)
			{
				m_goTxtEvade.Value = true;
				m_activeCd.Value = true;
				_bShowGoCdTime = true;
			}
			m_activeFlare.value = false;
			m_txtEvade.Value = Mathf.Round(leftTime).ToString();
			break;
		}
	}

	public override void OnHide()
	{
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		_bInited = false;
	}

	private void RegisterListeners()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_dodgeBtn?.BindInputKeyToSimulateClick(EInputKeyType.EPageSkyBattleRollSkill);
	}

	private void RemoveListeners()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_dodgeBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EPageSkyBattleRollSkill);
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
		_timer.RemoveTimer("ModuleCoolRunningJumpBtnMobile");
		CloseDotween();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void OnDown_Evade()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageSkyBattleRollSkill, isPress: true);
	}

	private void OnUp_Evade()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageSkyBattleRollSkill, isPress: false);
	}
}
