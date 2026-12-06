using System.Collections.Generic;

public class CheckDamageChangeTrigger : BaseTrigger
{
	private string _targetType = "0";

	private string _checkTriggerUnit = "-1";

	private int _damageSkillId = -1;

	private ArmyType _checkAttackerArmyType = ArmyType.Undefined;

	private ArmySoldier _checkAttackerArmySoldier = ArmySoldier.Undefined;

	private ArmySpecify _checkAttackerArmySpecify = ArmySpecify.Undefined;

	private Dictionary<DamageType, int> _checkDamageType = new Dictionary<DamageType, int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_targetType = data.SkillParamDic.get_Item("target_type").ToString();
		_checkTriggerUnit = data.SkillParamDic.get_Item("check_trigger_unit").ToString();
		if (data.SkillParamDic.ContainsKey("damage_skill_id"))
		{
			_damageSkillId = int.Parse(data.SkillParamDic.get_Item("damage_skill_id").ToString());
		}
		if (data.SkillParamDic.ContainsKey("check_attacker_army_type"))
		{
			_checkAttackerArmyType = (ArmyType)int.Parse(data.SkillParamDic.get_Item("check_attacker_army_type").ToString());
		}
		if (data.SkillParamDic.ContainsKey("check_attacker_army_soldier"))
		{
			_checkAttackerArmySoldier = (ArmySoldier)int.Parse(data.SkillParamDic.get_Item("check_attacker_army_soldier").ToString());
		}
		if (data.SkillParamDic.ContainsKey("check_attacker_army_specify"))
		{
			_checkAttackerArmySpecify = (ArmySpecify)int.Parse(data.SkillParamDic.get_Item("check_attacker_army_specify").ToString());
		}
		if (data.SkillParamDic.ContainsKey("check_damage_type"))
		{
			string[] array = data.SkillParamDic.get_Item("check_damage_type").ToString().Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				DamageType key = (DamageType)int.Parse(array[i]);
				_checkDamageType.Add(key, 0);
			}
		}
		InitEventListenerInfo(105, OnCheckDamageChange, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 105);
		return PerformData.NextPerform[0];
	}

	private void OnCheckDamageChange(int id, IParam param)
	{
		DamageChangeParam damageChangeParam = param as DamageChangeParam;
		if ((_damageSkillId != -1 && damageChangeParam.SkillId != _damageSkillId) || (_checkDamageType.Count > 0 && !_checkDamageType.ContainsKey(damageChangeParam.Type)))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(damageChangeParam.AttackerId);
		if (unitCtrl == null || !CheckAttacker(unitCtrl))
		{
			return;
		}
		BaseUnitCtrl target = null;
		if (_targetType == "0")
		{
			target = unitCtrl;
		}
		else if (_targetType == "1")
		{
			target = damageChangeParam.Target;
		}
		BaseUnitCtrl baseUnitCtrl = _unit;
		if (_grid != null)
		{
			if (!_grid.hasUnit)
			{
				return;
			}
			baseUnitCtrl = UnitManager.Inst.GetUnitCtrl(_grid.curUnit.dynamicId);
		}
		if (_checkTriggerUnit == "1")
		{
			if (damageChangeParam.AttackerId != baseUnitCtrl.model.dynamicId)
			{
				return;
			}
		}
		else if (_checkTriggerUnit == "0" && damageChangeParam.Target.model.dynamicId != baseUnitCtrl.model.dynamicId)
		{
			return;
		}
		if (_skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = unitCtrl;
			battleData.Target = target;
			_skillDriver.DriverExcute(damageChangeParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	private bool CheckAttacker(BaseUnitCtrl attacker)
	{
		bool flag = true;
		if (_checkAttackerArmyType != ArmyType.Undefined)
		{
			flag = attacker.model.ArmyTypes.Contains(_checkAttackerArmyType) && flag;
		}
		if (_checkAttackerArmySoldier != ArmySoldier.Undefined)
		{
			flag = attacker.model.ArmySoldier == _checkAttackerArmySoldier && flag;
		}
		if (_checkAttackerArmySpecify != ArmySpecify.Undefined)
		{
			flag = attacker.model.ArmySpecify == _checkAttackerArmySpecify && flag;
		}
		return flag;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 105);
	}

	public override void Clear()
	{
		base.Clear();
		_checkDamageType.Clear();
	}
}
