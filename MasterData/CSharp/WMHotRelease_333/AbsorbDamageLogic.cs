using UnityEngine;

public class AbsorbDamageLogic : BaseSkillLogic
{
	private bool _isBaseArmor;

	private bool _isTotal;

	private int _value;

	private int _maxAbsorbValue;

	private int _maxAbsorbPercent;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_isBaseArmor = data.SkillParamDic.get_Item("is_base_armor").ToString() == "1";
		_isTotal = data.SkillParamDic.get_Item("is_total").ToString() == "1";
		_value = int.Parse(data.SkillParamDic.get_Item("value").ToString());
		if (data.SkillParamDic.ContainsKey("max_absorb_value"))
		{
			_maxAbsorbValue = int.Parse(data.SkillParamDic.get_Item("max_absorb_value").ToString());
		}
		if (data.SkillParamDic.ContainsKey("max_absorb_percent"))
		{
			_maxAbsorbPercent = int.Parse(data.SkillParamDic.get_Item("max_absorb_percent").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (_isBaseArmor)
		{
			_isTotal = false;
		}
		AfterCalculateDamageParam afterCalculateDamageParam = inputData.EventParam as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId != _unit.model.dynamicId)
		{
			return PerformData.NextPerform[0];
		}
		if (_value <= 0)
		{
			return PerformData.NextPerform[0];
		}
		Absorb(afterCalculateDamageParam);
		return PerformData.NextPerform[0];
	}

	private void Absorb(AfterCalculateDamageParam data)
	{
		int maxAbsorb = GetMaxAbsorb(data.DamageValue);
		if (_isTotal)
		{
			if (maxAbsorb <= _value)
			{
				_value -= maxAbsorb;
				data.DamageValue -= maxAbsorb;
			}
			else
			{
				data.DamageValue -= _value;
				_value = 0;
			}
			return;
		}
		int num = _value;
		if (_isBaseArmor)
		{
			WMInt armor = _unit.model.Armor;
			num = Mathf.FloorToInt((float)((int)armor * _value) * 0.01f);
		}
		if (maxAbsorb <= num)
		{
			data.DamageValue -= maxAbsorb;
		}
		else
		{
			data.DamageValue -= num;
		}
	}

	private int GetMaxAbsorb(int damage)
	{
		if (_maxAbsorbValue > 0)
		{
			return _maxAbsorbValue;
		}
		if (_maxAbsorbPercent > 0)
		{
			return Mathf.FloorToInt((float)(damage * _maxAbsorbPercent) * 0.01f);
		}
		return damage;
	}

	public override void Clear()
	{
		base.Clear();
		_isBaseArmor = false;
		_isTotal = false;
		_value = 0;
	}
}
