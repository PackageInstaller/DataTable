using UnityEngine;

public class DamagePerformData : BattlePerformData
{
	public DamageType damageType;

	public bool IsCombo;

	public bool IsAOE;

	public bool IsImmune;

	public bool IsDodge;

	public DamageFireCtrlType DamageFireCtrlType;

	public ImgTipType AttackerTipType;

	public int AttackerId = -1;

	public BaseUnitCtrl Target;

	public string AttackerTimeLine = string.Empty;

	public string TargetTimeLine = string.Empty;

	public string HitEffect = string.Empty;

	public DamageValueAnimType damageShowType;

	private int _oldHp;

	private int _newHp;

	private int _oldArmor;

	private int _newArmor;

	private bool _needHideBottomBarWhenUndo;

	public int DamageValue { get; private set; }

	public override void PreExcute()
	{
		if (DamageValue != 0 || IsDodge || IsImmune || DamageFireCtrlType == DamageFireCtrlType.Miss)
		{
			if (_newHp != _oldHp)
			{
				SetUnitAttribute.SetAttribute(Target, AttributeType.Hp, _newHp, AttackerId);
			}
			if (_newArmor != _oldArmor)
			{
				SetUnitAttribute.SetAttribute(Target, AttributeType.Armor, _newArmor, AttackerId);
			}
			if (!Target.view.GetBottomBarState())
			{
				Target.view.SetBottomBarState(show: true);
				_needHideBottomBarWhenUndo = true;
			}
			float num = (int)Target.model.MaxArmor;
			float num2 = (int)Target.model.MaxHp;
			if (_newArmor != _oldArmor)
			{
				float ratio = (float)_newArmor / num;
				Target.view.ShowVirtualArmorBar(ratio, isRepair: false);
			}
			if (_newHp != _oldHp)
			{
				float ratio2 = (float)_newHp / num2;
				Target.view.ShowVirtualHpBar(ratio2, isRepair: false);
			}
		}
	}

	public override void Undo()
	{
		if (_newHp != _oldHp)
		{
			SetUnitAttribute.SetAttribute(Target, AttributeType.Hp, _oldHp, AttackerId);
		}
		if (_newArmor != _oldArmor)
		{
			SetUnitAttribute.SetAttribute(Target, AttributeType.Armor, _oldArmor, AttackerId);
		}
		HideBloodBarAnimation();
		if (_needHideBottomBarWhenUndo)
		{
			Target.view.SetBottomBarState(show: false);
			_needHideBottomBarWhenUndo = false;
		}
	}

	public void HideBloodBarAnimation()
	{
		if (_newArmor != _oldArmor || _newHp != _oldHp)
		{
			Target.view.HideVirtualBloodBar();
		}
	}

	public override void OnPerform()
	{
		if (DamageValue != 0 || IsDodge || IsImmune || DamageFireCtrlType == DamageFireCtrlType.Miss)
		{
			HideBloodBarAnimation();
			if (Target.model.isBlock)
			{
				((BlockUnitView)Target.view).BlockBomb();
			}
			if (!string.IsNullOrEmpty(AttackerTimeLine) && AttackerId != -1)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(AttackerId);
				SkillRenderHot.PlayPhase_1(unitCtrl, AttackerTimeLine);
			}
			if (!string.IsNullOrEmpty(TargetTimeLine) && !Target.view.hasTimelineSpine)
			{
				SkillRenderHot.PlayPhase_1(Target, TargetTimeLine);
			}
			if (!string.IsNullOrEmpty(HitEffect))
			{
				Target.view.ShowOneEffect(HitEffect);
			}
			if (IsDodge && UnitForcesManager.Inst.IsPlayerFriend(Target.model.unitForce))
			{
				PlayVoiceUtil.PlayVoiceOnUnitDodge(Target.model.cardId, Target.model.skinId);
			}
			Target.OnSyncBeDamaged(AttackerId, DamageValue, damageType, IsImmune, IsCombo, damageShowType, DamageFireCtrlType);
			if (!PlayArmorEffectAndVoice())
			{
				PlayHpDamageVoice();
			}
			RefreshArmorAndHpBar();
			if (AttackerTipType != ImgTipType.None && AttackerId != -1)
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(AttackerId);
				unitCtrl2.tipCtrl.Show(AttackerTipType);
			}
		}
	}

	public void SetDamage(PerformData performData, int damage, bool onlyHp, bool onlyArmor)
	{
		PreviewUnit previewUnit = performData.PreviewUnits.get_Item(Target.model.dynamicId);
		if (Target.model.IsPerDamageOne)
		{
			damage = Mathf.Min(1, damage);
		}
		DamageValue = damage;
		_oldArmor = (int)previewUnit.AttributeDic.get_Item(AttributeType.Armor);
		_newArmor = _oldArmor;
		_oldHp = (int)previewUnit.AttributeDic.get_Item(AttributeType.Hp);
		_newHp = _oldHp;
		if (onlyHp)
		{
			_newHp = Mathf.Max(0, _oldHp - damage);
		}
		else if (onlyArmor)
		{
			_newArmor = Mathf.Max(0, _oldArmor - damage);
		}
		else if (_oldArmor > damage)
		{
			_newArmor = _oldArmor - damage;
		}
		else if (_oldArmor > 0)
		{
			int num = damage - _oldArmor;
			_newArmor = 0;
			if (num > 0)
			{
				_newHp = Mathf.Max(0, _oldHp - num);
			}
		}
		else
		{
			_newHp = Mathf.Max(0, _oldHp - damage);
		}
		previewUnit.AttributeDic.set_Item(AttributeType.Armor, (float)_newArmor);
		previewUnit.AttributeDic.set_Item(AttributeType.Hp, (float)_newHp);
		previewUnit.ArmorAndHp = ((_newHp != 0) ? (_newHp + _newArmor) : 0);
	}

	public void SetDamageValue(int damage)
	{
		DamageValue = damage;
	}

	private void PlayHpDamageVoice()
	{
		if (_oldHp != _newHp && UnitForcesManager.Inst.IsPlayerFriend(Target.model.unitForce))
		{
			float num = Mathf.Abs(_oldHp - _newHp);
			float num2 = (float)(int)Target.model.MaxHp * 0.25f;
			if (num < num2)
			{
				GameAudioManger.Inst.PlayVoice(Target.model.cardId, "36", null, Target.model.skinId);
			}
			else
			{
				GameAudioManger.Inst.PlayVoice(Target.model.cardId, "37", null, Target.model.skinId);
			}
		}
	}

	private bool PlayArmorEffectAndVoice()
	{
		if (_oldArmor > 0 && _newArmor <= 0)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(AttackerId);
			Target.view.shieldCtrl.ShowShieldBrokenEffect();
			if (UnitForcesManager.Inst.IsPlayerFriend(Target.model.unitForce))
			{
				GameAudioManger.Inst.PlayVoice(Target.model.cardId, "27", null, Target.model.skinId);
				return true;
			}
		}
		return false;
	}

	private void RefreshArmorAndHpBar()
	{
		if (_oldHp != _newHp)
		{
			float ratio = (float)_newHp / (float)(int)Target.model.MaxHp;
			Target.view.RefreshHpBar(ratio);
		}
		if (_oldArmor != _newArmor)
		{
			float ratio2 = 0f;
			if ((int)Target.model.MaxArmor > 0)
			{
				ratio2 = (float)_newArmor / (float)(int)Target.model.MaxArmor;
			}
			Target.view.RefreshArmorBar(ratio2);
		}
	}

	public override void Clear()
	{
		base.Clear();
		IsImmune = false;
		IsDodge = false;
		AttackerTipType = ImgTipType.None;
		DamageValue = 0;
		Target = null;
		AttackerId = -1;
		_oldHp = 0;
		_newHp = 0;
		_oldArmor = 0;
		_newArmor = 0;
		AttackerTimeLine = string.Empty;
		TargetTimeLine = string.Empty;
		IsCombo = false;
		IsAOE = false;
	}
}
