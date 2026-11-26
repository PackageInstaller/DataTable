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
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleDodgeSkillBtn : UIModule, ISkillCdTimerListener
{
	private enum ConstEvadeBtnStatus
	{
		Idle,
		Fill,
		Cd
	}

	protected class Const
	{
		public static string fill_cdEvade = "fill_cdEvade";

		public static string fill_evade = "fill_evade";

		public static string txt_evade = "txt_evade";

		public static string go_txtEvade = "go_txtEvade";

		public static string go_DodgeSkillCanUseEft = "go_DodgeSkillCanUseEft";

		public static string onDown_evade = "onDown_evade";

		public static string onUp_evade = "onUp_evade";

		public static string go_charge = "go_charge";

		public static string img_slot = "img_slot";

		public static string rect_chargeRoot3 = "rect_chargeRoot3";

		public static string rect_chargeRoot2 = "rect_chargeRoot2";

		public static string rect_chargeRoot1 = "rect_chargeRoot1";
	}

	private TimerComponent _timer;

	private ConstEvadeBtnStatus _evadeStatus;

	private int _evadeCount = 3;

	private int _coolDownCount;

	private List<Animation> _dodgeAnimList = new List<Animation>();

	private int _lastEntityId;

	private Animator _dodgeAnim;

	private RectTransform _chargeRoot3;

	private RectTransform _chargeRoot2;

	private RectTransform _chargeRoot1;

	private int _lastDisplayCount = -1;

	private bool _bInited;

	private Tween _tween;

	private bool _bShowGoCdTime;

	private float _fillEvade;

	private float _fillCdEvade;

	private SkillProperty.Skill _skill;

	private SkillCdTimer m_skillCdTimer;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		bind.SetAction(Const.onDown_evade, OnDown_Evade);
		bind.SetAction(Const.onUp_evade, OnUp_Evade);
		_chargeRoot3 = bind.GetComponent<RectTransform>(Const.rect_chargeRoot3);
		_chargeRoot2 = bind.GetComponent<RectTransform>(Const.rect_chargeRoot2);
		_chargeRoot1 = bind.GetComponent<RectTransform>(Const.rect_chargeRoot1);
		_dodgeAnim = bind.GetComponent<Animator>("dodgeAnim");
		bind.SetBool(Const.go_charge, val: false);
		bind.SetFloat(Const.fill_cdEvade, 0f);
		bind.SetFloat(Const.fill_evade, 0f);
		bind.SetBool(Const.go_txtEvade, val: false);
		_fillEvade = 0f;
		_fillCdEvade = 0f;
		_bShowGoCdTime = false;
	}

	public override void OnOpen()
	{
		_evadeStatus = ConstEvadeBtnStatus.Idle;
		_evadeCount = 3;
		RegisterListeners();
		RefreshAll();
		Transform transform = gameObject.transform.Find("Handle/BgKey");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainEvade", 5, gameObject.transform as RectTransform, new Vector3(0f, -77.4f, 0f), 1.2f, LuaCallMode.Self);
		}
	}

	private void RefreshAll()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.entity == null || EntityManager.ControllingEntity.GetEntity<MountEntity>() == null || EntityManager.ControllingEntity.GetEntity<MountEntity>().data == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = EntityManager.ControllingEntity.GetEntity<MountEntity>().data.skillProperty.GetSkillBySlot(758);
		if (skillBySlot == null)
		{
			return;
		}
		_skill = skillBySlot;
		int entityId = controllingHeroEntity.entity.data.entityId;
		if (_lastEntityId == 0)
		{
			_lastEntityId = entityId;
		}
		else if (_lastEntityId != entityId && entityId > 0)
		{
			_lastEntityId = entityId;
		}
		_coolDownCount = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(skillBySlot.id).coolDownCount;
		RefreshChargeRoot();
		CoolDown coolDown = skillBySlot.coolDown;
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
					bind.SetFloat(Const.fill_evade, 0f);
					_fillEvade = 0f;
					RefreshEvadeStatus(ConstEvadeBtnStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
					RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
				}
			}
			else if (num < coolDownHintTime)
			{
				RefreshEvadeStatus(ConstEvadeBtnStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		ApplyChargeSegmentVisual(GetChargeSegmentDisplayCount());
		_bInited = true;
	}

	public override void OnShow()
	{
		ResetEffeft();
	}

	private void RefreshChargeRoot()
	{
		if (_coolDownCount <= 0)
		{
			bind.SetBool(Const.go_charge, val: false);
			_dodgeAnimList.Clear();
			_lastDisplayCount = -1;
			return;
		}
		bind.SetBool(Const.go_charge, val: true);
		string val;
		RectTransform rectTransform;
		switch (_coolDownCount)
		{
		case 1:
			val = "UI/Atlas/BSBattle_Page/tex_battle_btn_pao_slot03.png";
			rectTransform = _chargeRoot1;
			break;
		case 2:
			val = "UI/Atlas/BSBattle_Page/tex_battle_btn_pao_slot02.png";
			rectTransform = _chargeRoot2;
			break;
		default:
			val = "UI/Atlas/BSBattle_Page/tex_battle_btn_pao_slot.png";
			rectTransform = _chargeRoot3;
			break;
		}
		_chargeRoot3.gameObject.ActiveTrans(_coolDownCount == 3);
		_chargeRoot2.gameObject.ActiveTrans(_coolDownCount == 2);
		_chargeRoot1.gameObject.ActiveTrans(_coolDownCount == 1);
		bind.SetString(Const.img_slot, val);
		_dodgeAnimList.Clear();
		for (int i = 0; i < rectTransform.childCount; i++)
		{
			_dodgeAnimList.Add(rectTransform.GetChild(i).GetComponent<Animation>());
		}
		_lastDisplayCount = -1;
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
		if (_coolDownCount <= 0 || _dodgeAnimList.Count == 0)
		{
			return;
		}
		int count = _dodgeAnimList.Count;
		for (int i = 0; i < count; i++)
		{
			int index = count - 1 - i;
			Animation animation = _dodgeAnimList.get_Item(index);
			if (!(animation == null))
			{
				if (chargeCount <= i)
				{
					animation.gameObject.ActiveTrans(isActive: false);
					continue;
				}
				animation.gameObject.ActiveTrans(isActive: true);
				animation.Stop();
				animation.Play("anim_battle_dodge_charge_init");
			}
		}
		_lastDisplayCount = chargeCount;
	}

	private void ResetEffeft()
	{
		CloseDotween();
		_evadeCount = _coolDownCount;
		_lastDisplayCount = -1;
		if (_evadeStatus == ConstEvadeBtnStatus.Fill)
		{
			_evadeStatus = ConstEvadeBtnStatus.Idle;
		}
		else if (_evadeStatus == ConstEvadeBtnStatus.Cd)
		{
			_dodgeAnim.Play("anim_battle_dodge_useout", 1);
			_evadeStatus = ConstEvadeBtnStatus.Fill;
		}
		else
		{
			_evadeStatus = ConstEvadeBtnStatus.Idle;
		}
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
					bind.SetFloat(Const.fill_evade, 0f);
					_fillEvade = 0f;
					RefreshEvadeStatus(ConstEvadeBtnStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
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
		_bInited = true;
	}

	private void RefreshEvadeStatus(ConstEvadeBtnStatus status, float fill = 0f, float leftTime = 0f)
	{
		switch (status)
		{
		case ConstEvadeBtnStatus.Idle:
			if (_evadeStatus != status || !_bInited)
			{
				if (_tween != null)
				{
					_tween.Kill();
					_tween = null;
				}
				bind.SetFloat(Const.fill_evade, 0f);
				_fillEvade = 0f;
				bind.SetFloat(Const.fill_cdEvade, 0f);
				_fillCdEvade = 0f;
				_evadeStatus = status;
				_dodgeAnim.SetBool(Animator.StringToHash("active"), value: false);
				_dodgeAnim.SetBool(Animator.StringToHash("cd"), value: false);
				if (_bInited)
				{
					bind.SetBool(Const.go_DodgeSkillCanUseEft, val: false);
					bind.SetBool(Const.go_DodgeSkillCanUseEft, val: true);
				}
				if (_bShowGoCdTime)
				{
					bind.SetBool(Const.go_txtEvade, val: false);
					_bShowGoCdTime = false;
				}
			}
			break;
		case ConstEvadeBtnStatus.Fill:
			if (_evadeStatus == ConstEvadeBtnStatus.Idle)
			{
				bind.SetFloat(Const.fill_evade, 1f);
				_fillEvade = 1f;
				bind.SetFloat(Const.fill_cdEvade, 0f);
				_fillCdEvade = 0f;
				_dodgeAnim.SetBool(Animator.StringToHash("active"), value: true);
			}
			else if (_evadeStatus == ConstEvadeBtnStatus.Cd)
			{
				bind.SetFloat(Const.fill_cdEvade, 0f);
				_fillCdEvade = 0f;
			}
			_evadeStatus = status;
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			_tween = DOTween.To(() => _fillEvade, (float value) =>
			{
				_fillEvade = value;
				bind.SetFloat(Const.fill_evade, value);
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (_bShowGoCdTime)
			{
				bind.SetBool(Const.go_txtEvade, val: false);
				_bShowGoCdTime = false;
			}
			break;
		case ConstEvadeBtnStatus.Cd:
			if (_evadeStatus != ConstEvadeBtnStatus.Cd)
			{
				bind.SetFloat(Const.fill_evade, 0f);
				_fillEvade = 0f;
				bind.SetFloat(Const.fill_cdEvade, 1f);
				_fillCdEvade = 1f;
				_dodgeAnim.SetBool(Animator.StringToHash("active"), value: false);
				_dodgeAnim.SetBool(Animator.StringToHash("cd"), value: true);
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
				bind.SetFloat(Const.fill_cdEvade, value);
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (!_bShowGoCdTime)
			{
				bind.SetBool(Const.go_txtEvade, val: true);
				_bShowGoCdTime = true;
			}
			bind.SetString(Const.txt_evade, Mathf.Round(leftTime).ToString());
			break;
		}
	}

	public override void OnHide()
	{
		bind.SetBool(Const.go_DodgeSkillCanUseEft, val: false);
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshAll();
		_bInited = false;
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.AddEvent(EExternalEventType.RefreshSkillIcon, OnCastSkill);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Listen(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
	}

	private void OnCastSkill(BaseEventArgs args)
	{
		RefreshAll();
	}

	private void OnMainControlSnapshot(EModuleBattleEvents id, VarList args)
	{
		RefreshAll();
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshSkillIcon, OnCastSkill);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
	}

	private void OnSkillChargeCountChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) != 101)
		{
			return;
		}
		int num = args.GetInt(1);
		int num2 = args.GetInt(2);
		_evadeCount = num;
		if (_skill != null)
		{
			SetTime(0f);
		}
		if (num2 > num && _coolDownCount > 0)
		{
			int num3 = _coolDownCount - 1 - num;
			if (num3 >= 0 && num3 < _dodgeAnimList.Count)
			{
				_dodgeAnimList.get_Item(num3).gameObject.ActiveTrans(isActive: true);
				_dodgeAnimList.get_Item(num3).Play("anim_battle_dodge_charge_use");
			}
			_lastDisplayCount = num;
		}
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
		m_skillCdTimer?.UnRegisterTimerCallback(SetTime);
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

	public void BindTimer(SkillCdTimer skillCdTimer)
	{
		m_skillCdTimer = skillCdTimer;
		skillCdTimer.RegisterTimerCallback(SetTime);
	}
}
