using UnityEngine;

public class ArmorHpChangeTrigger : BaseTrigger
{
	private AttributeType _attributeType;

	private int _checkPercent;

	private int _checkValue;

	private string _compareType = "-1";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_attributeType = (AttributeType)int.Parse(data.SkillParamDic.get_Item("attribute_type").ToString());
		_compareType = data.SkillParamDic.get_Item("compare_type").ToString();
		_checkValue = int.Parse(data.SkillParamDic.get_Item("check_value").ToString());
		if (data.SkillParamDic.ContainsKey("check_percent"))
		{
			_checkPercent = int.Parse(data.SkillParamDic.get_Item("check_percent").ToString());
		}
		InitEventListenerInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 1);
		return PerformData.NextPerform[0];
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId != _unit.model.dynamicId)
		{
			return;
		}
		if (_attributeType == AttributeType.Hp)
		{
			if (!CheckHp(unitHpAndArmorChangeEvtParam.OldHp, unitHpAndArmorChangeEvtParam.NewHp))
			{
				return;
			}
		}
		else
		{
			if (_attributeType != AttributeType.Armor)
			{
				if (HotApp.inst.IsEditor)
				{
					Debug.LogError("配置了错误的属性类型，检查技能配置，技能：" + PerformData.SkillId);
				}
				return;
			}
			if (!CheckArmor(unitHpAndArmorChangeEvtParam.OldArmor, unitHpAndArmorChangeEvtParam.NewArmor))
			{
				return;
			}
		}
		if (_skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Target = _unit;
			_skillDriver.DriverExcute(unitHpAndArmorChangeEvtParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	private bool CheckArmor(int oldValue, int newValue)
	{
		if (_checkValue > -1)
		{
			return Compare(oldValue, newValue, _checkValue);
		}
		int checkValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _checkPercent) * 0.01f);
		return Compare(oldValue, newValue, checkValue);
	}

	private bool CheckHp(int oldValue, int newValue)
	{
		if (_checkValue > -1)
		{
			return Compare(oldValue, newValue, _checkValue);
		}
		int checkValue = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _checkPercent) * 0.01f);
		return Compare(oldValue, newValue, checkValue);
	}

	private bool Compare(int oldValue, int newValue, int checkValue)
	{
		if (_compareType == "-1")
		{
			return oldValue >= checkValue && newValue < checkValue;
		}
		if (_compareType == "-10")
		{
			return oldValue > checkValue && newValue <= checkValue;
		}
		if (_compareType == "1")
		{
			return oldValue <= checkValue && newValue > checkValue;
		}
		if (_compareType == "10")
		{
			return oldValue < checkValue && newValue >= checkValue;
		}
		return oldValue != checkValue && newValue == checkValue;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_attributeType = AttributeType.None;
		_checkPercent = 0;
		_checkValue = 0;
		_compareType = "-1";
	}
}
