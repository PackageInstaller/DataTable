using UnityEngine;

public class RepairPerformData : BattlePerformData
{
	public bool IsCrit;

	public bool IsImmune;

	public bool OnlyArmor;

	public ImgTipType AttackerTipType;

	public BaseUnitCtrl Target;

	public BaseUnitCtrl Attacker;

	private int _oldHp;

	private int _newHp;

	private int _oldArmor;

	private int _newArmor;

	public override void PreExcute()
	{
		int casterId = ((!(Attacker == null)) ? Attacker.model.dynamicId : (-1));
		if (OnlyArmor)
		{
			if (_newArmor != _oldArmor)
			{
				SetUnitAttribute.SetAttribute(Target, AttributeType.Armor, _newArmor, casterId);
			}
		}
		else
		{
			if (_newHp != _oldHp)
			{
				SetUnitAttribute.SetAttribute(Target, AttributeType.Hp, _newHp, casterId);
			}
			if (_newArmor != _oldArmor)
			{
				SetUnitAttribute.SetAttribute(Target, AttributeType.Armor, _newArmor, casterId);
			}
		}
		float num = (int)Target.model.MaxArmor;
		float num2 = (int)Target.model.MaxHp;
		if (_newArmor != _oldArmor)
		{
			float ratio = (float)_newArmor / num;
			Target.view.ShowVirtualArmorBar(ratio, isRepair: true);
		}
		if (_newHp != _oldHp)
		{
			float ratio2 = (float)_newHp / num2;
			Target.view.ShowVirtualHpBar(ratio2, isRepair: true);
		}
	}

	public override void Undo()
	{
		int casterId = ((!(Attacker == null)) ? Attacker.model.dynamicId : (-1));
		if (_newHp != _oldHp)
		{
			SetUnitAttribute.SetAttribute(Target, AttributeType.Hp, _oldHp, casterId);
		}
		if (_newArmor != _oldArmor)
		{
			SetUnitAttribute.SetAttribute(Target, AttributeType.Armor, _oldArmor, casterId);
		}
		HideBloodBarAnimation();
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
		HideBloodBarAnimation();
		Target.view.SetBottomBarState(show: true);
		if (_oldArmor <= 0 && _newArmor > 0)
		{
			Target.view.shieldCtrl.ShowShieldRepairEffect();
		}
		int num = ((!(Attacker == null)) ? Attacker.model.dynamicId : (-1));
		int num2 = 0;
		if (OnlyArmor)
		{
			if (_newArmor != _oldArmor)
			{
				num2 = _newArmor - _oldArmor;
			}
		}
		else
		{
			if (_newHp != _oldHp)
			{
				num2 = _newHp - _oldHp;
			}
			if (_newArmor != _oldArmor)
			{
				num2 += _newArmor - _oldArmor;
			}
		}
		if (num2 > 0)
		{
			Target.tipCtrl.ShowGreenNum(num2);
		}
		RefreshArmorAndHpBar();
		StatisticInfo();
	}

	public override void Clear()
	{
		base.Clear();
		IsCrit = false;
		IsImmune = false;
		AttackerTipType = ImgTipType.None;
		Target = null;
		Attacker = null;
	}

	private void StatisticInfo()
	{
		int casterId = ((!(Attacker == null)) ? Attacker.model.dynamicId : (-1));
		if (OnlyArmor)
		{
			if (_newArmor != _oldArmor)
			{
				BattleStatisticsCtrl.Inst.OnRepair(Target, casterId, _newArmor - _oldArmor, DamageType.RecoverArmor);
			}
			return;
		}
		if (_newHp != _oldHp)
		{
			BattleStatisticsCtrl.Inst.OnRepair(Target, casterId, _newHp - _oldHp, DamageType.RecoverHp);
		}
		if (_newArmor != _oldArmor)
		{
			BattleStatisticsCtrl.Inst.OnRepair(Target, casterId, _newArmor - _oldArmor, DamageType.RecoverArmor);
		}
	}

	public void SetRepair(PerformData performData, int repairValue)
	{
		PreviewUnit previewUnit = performData.PreviewUnits.get_Item(Target.model.dynamicId);
		WMInt maxHp = Target.model.MaxHp;
		WMInt maxArmor = Target.model.MaxArmor;
		int num = repairValue;
		_oldArmor = (int)previewUnit.AttributeDic.get_Item(AttributeType.Armor);
		_newArmor = _oldArmor;
		_oldHp = (int)previewUnit.AttributeDic.get_Item(AttributeType.Hp);
		_newHp = _oldHp;
		if (OnlyArmor)
		{
			if ((int)maxArmor > _oldArmor)
			{
				int num2 = Mathf.Min((int)maxArmor - _oldArmor, repairValue);
				_newArmor = _oldArmor + num2;
			}
		}
		else
		{
			if ((int)maxHp > _oldHp)
			{
				int num3 = Mathf.Min((int)maxHp - _oldHp, repairValue);
				_newHp = _oldHp + num3;
				num -= num3;
			}
			if ((int)maxArmor > _oldArmor && num > 0)
			{
				int num4 = Mathf.Min((int)maxArmor - _oldArmor, num);
				_newArmor = _oldArmor + num4;
			}
		}
		previewUnit.AttributeDic.set_Item(AttributeType.Armor, (float)_newArmor);
		previewUnit.AttributeDic.set_Item(AttributeType.Hp, (float)_newHp);
		previewUnit.ArmorAndHp = _newHp + _newArmor;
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
}
