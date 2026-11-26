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

namespace Lens.Gameplay.UI;

public class ModuleBattleCountermeasuresSkillBtn : UIModule, ISkillCdTimerListener
{
	private enum CountermeasuresStatus
	{
		Idle,
		Fill,
		Cd
	}

	protected class Const
	{
		public static string fill_cdCountermeasures = "fill_cdCountermeasures";

		public static string fill_Countermeasures = "fill_Countermeasures";

		public static string txt_cdTime = "txt_cdTime";

		public static string go_cdTime = "go_cdTime";

		public static string img_EvadeSkillIcon1 = "img_EvadeSkillIcon1";

		public static string img_EvadeSkillIcon2 = "img_EvadeSkillIcon2";

		public static string go_skillCanUseEft = "go_skillCanUseEft";

		public static string onDown_Countermeasures = "onDown_Countermeasures";

		public static string onUp_Countermeasures = "onUp_Countermeasures";

		public static string go_charge = "go_charge";

		public static string img_slot = "img_slot";

		public static string rect_chargeRoot3 = "rect_chargeRoot3";

		public static string rect_chargeRoot2 = "rect_chargeRoot2";

		public static string rect_chargeRoot1 = "rect_chargeRoot1";

		public static string countermeasuresSkillBtn = "countermeasuresSkillBtn";
	}

	private ControllingEntitySwitchListener m_ControllingEntitySwitchListener;

	private TimerComponent _timer;

	private CountermeasuresStatus _countermeasuresStatus;

	private int _countermeasuresCount = 3;

	private int _coolDownCount;

	private List<Animation> _dodgeAnimList = new List<Animation>();

	private int _lastEntityId;

	private int _lastDisplayCount = -1;

	private Animator _dodgeAnim;

	private RectTransform _chargeRoot3;

	private RectTransform _chargeRoot2;

	private RectTransform _chargeRoot1;

	private LButton _skillBtn;

	private bool _bInited;

	private Tween _tween;

	private bool _bShowGoCdTime;

	private float _fillCountermeasures;

	private float _fillCdCountermeasures;

	private SkillProperty.Skill _skill;

	private SkillCdTimer m_skillCdTimer;

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		bind.SetAction(Const.onDown_Countermeasures, OnDown_Countermeasures);
		bind.SetAction(Const.onUp_Countermeasures, OnUp_Countermeasures);
		_chargeRoot3 = bind.GetComponent<RectTransform>(Const.rect_chargeRoot3);
		_chargeRoot2 = bind.GetComponent<RectTransform>(Const.rect_chargeRoot2);
		_chargeRoot1 = bind.GetComponent<RectTransform>(Const.rect_chargeRoot1);
		_skillBtn = bind.GetComponent<LButton>(Const.countermeasuresSkillBtn);
		_dodgeAnim = bind.GetComponent<Animator>("dodgeAnim");
		bind.SetBool(Const.go_charge, val: false);
		bind.SetFloat(Const.fill_Countermeasures, 0f);
		bind.SetFloat(Const.fill_cdCountermeasures, 0f);
		bind.SetBool(Const.go_cdTime, val: false);
		_fillCountermeasures = 0f;
		_fillCdCountermeasures = 0f;
		_bShowGoCdTime = false;
		Transform transform = gameObject.transform.Find("Handle/BgKey");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: false);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainCountermeasures", 5, gameObject.transform as RectTransform, new Vector3(0f, -77.4f, 0f), 1.2f, LuaCallMode.Self);
		}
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
		bind.SetBool(Const.go_cdTime, val: false);
		bind.SetString(Const.txt_cdTime, string.Empty);
		RefreshAll();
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
					bind.SetFloat(Const.fill_Countermeasures, 0f);
					_fillCountermeasures = 0f;
					RefreshCountermeasuresStatus(CountermeasuresStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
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
		bind.SetBool(Const.go_cdTime, val: false);
		bind.SetString(Const.txt_cdTime, string.Empty);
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
				if (_tween != null)
				{
					_tween.Kill();
					_tween = null;
				}
				bind.SetFloat(Const.fill_Countermeasures, 0f);
				_fillCountermeasures = 0f;
				bind.SetFloat(Const.fill_cdCountermeasures, 0f);
				_fillCdCountermeasures = 0f;
				_countermeasuresStatus = status;
				_dodgeAnim.SetBool(Animator.StringToHash("active"), value: false);
				_dodgeAnim.SetBool(Animator.StringToHash("cd"), value: false);
				if (_bInited)
				{
					bind.SetBool(Const.go_skillCanUseEft, val: false);
					bind.SetBool(Const.go_skillCanUseEft, val: true);
				}
			}
			break;
		case CountermeasuresStatus.Fill:
			HideCdTimeText();
			if (_countermeasuresStatus == CountermeasuresStatus.Idle)
			{
				bind.SetFloat(Const.fill_Countermeasures, 1f);
				_fillCountermeasures = 1f;
				bind.SetFloat(Const.fill_cdCountermeasures, 0f);
				_fillCdCountermeasures = 0f;
				_dodgeAnim.SetBool(Animator.StringToHash("active"), value: true);
			}
			else if (_countermeasuresStatus == CountermeasuresStatus.Cd)
			{
				bind.SetFloat(Const.fill_cdCountermeasures, 0f);
				_fillCdCountermeasures = 0f;
			}
			_countermeasuresStatus = status;
			if (_tween != null)
			{
				_tween.Kill();
				_tween = null;
			}
			_tween = DOTween.To(() => _fillCountermeasures, (float value) =>
			{
				_fillCountermeasures = value;
				bind.SetFloat(Const.fill_Countermeasures, value);
			}, fill, 0.1f).SetEase(Ease.Linear);
			break;
		case CountermeasuresStatus.Cd:
			if (_countermeasuresStatus != CountermeasuresStatus.Cd)
			{
				bind.SetFloat(Const.fill_Countermeasures, 0f);
				_fillCountermeasures = 0f;
				bind.SetFloat(Const.fill_cdCountermeasures, 1f);
				_fillCdCountermeasures = 1f;
				_dodgeAnim.SetBool(Animator.StringToHash("active"), value: false);
				_dodgeAnim.SetBool(Animator.StringToHash("cd"), value: true);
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
				bind.SetFloat(Const.fill_cdCountermeasures, value);
			}, fill, 0.1f).SetEase(Ease.Linear);
			if (!_bShowGoCdTime)
			{
				bind.SetBool(Const.go_cdTime, val: true);
				_bShowGoCdTime = true;
			}
			bind.SetString(Const.txt_cdTime, Mathf.Round(leftTime).ToString());
			break;
		}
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

	private void RefreshSkillIcon()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null)
		{
			return;
		}
		HeroEntity entity = controllingHeroEntity.GetEntity<HeroEntity>();
		if (entity == null || entity.data == null || entity.data.entityType != EEntityType.Hero)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot(209);
		if (skillBySlot != null)
		{
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id);
			if (data != null && data.icon != null && data.icon.Length != 0)
			{
				bind.SetString(Const.img_EvadeSkillIcon1, data.icon[0]);
				bind.SetString(Const.img_EvadeSkillIcon2, data.icon[0]);
			}
		}
	}

	public override void OnHide()
	{
		bind.SetBool(Const.go_skillCanUseEft, val: false);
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
		_skillBtn?.BindInputKeyToSimulateDown(EInputKeyType.EMainCountermeasures);
		_skillBtn?.BindInputKeyToSimulateUp(EInputKeyType.EMainCountermeasures);
	}

	private void RemoveListeners()
	{
		m_ControllingEntitySwitchListener?.Unbind();
		m_ControllingEntitySwitchListener = null;
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.MainControlSnapshot, OnMainControlSnapshot);
		EventAdapter<EModuleBattleEvents>.instance.Cancel(EModuleBattleEvents.SkillChargeCountChange, OnSkillChargeCountChange);
		_skillBtn?.UnbindInputKeyToSimulateDown(EInputKeyType.EMainCountermeasures);
		_skillBtn?.UnbindInputKeyToSimulateUp(EInputKeyType.EMainCountermeasures);
	}

	private void OnSkillChargeCountChange(EModuleBattleEvents id, VarList args)
	{
		if (args.GetInt(0) != 209)
		{
			return;
		}
		int num = args.GetInt(1);
		int num2 = args.GetInt(2);
		_countermeasuresCount = num;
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
		int entityId = controllingHeroEntity.GetEntity<HeroEntity>().data.entityId;
		if (_lastEntityId == 0)
		{
			_lastEntityId = entityId;
		}
		else if (_lastEntityId != entityId && entityId > 0)
		{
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
					bind.SetFloat(Const.fill_Countermeasures, 0f);
					_fillCountermeasures = 0f;
					RefreshCountermeasuresStatus(CountermeasuresStatus.Cd, num2 / num3, num2);
				}
				else if (num < coolDownHintTime)
				{
					RefreshCountermeasuresStatus(CountermeasuresStatus.Fill, 1f - num / coolDownHintTime);
				}
			}
			else if (num < coolDownHintTime)
			{
				RefreshCountermeasuresStatus(CountermeasuresStatus.Fill, 1f - num / coolDownHintTime);
			}
		}
		ApplyChargeSegmentVisual(GetChargeSegmentDisplayCount());
		_bInited = true;
	}

	public override void OnClose()
	{
		RemoveListeners();
		_skill = null;
		m_skillCdTimer.UnRegisterTimerCallback(SetTime);
		CloseDotween();
	}

	public override void Destroy()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	private void CloseDotween()
	{
		if (_tween != null)
		{
			_tween.Kill();
			_tween = null;
		}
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
