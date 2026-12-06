using System.Collections.Generic;

public class AfterDamageTrigger : BaseTrigger
{
	private string _targetType = "0";

	private bool _needCheckAttacker = true;

	private ArmyType _checkAttackerArmyType = ArmyType.Undefined;

	private ArmySoldier _checkAttackerArmySoldier = ArmySoldier.Undefined;

	private ArmySpecify _checkAttackerArmySpecify = ArmySpecify.Undefined;

	private Dictionary<DamageType, int> _checkDamageType = new Dictionary<DamageType, int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_targetType = data.SkillParamDic.get_Item("target_type").ToString();
		_needCheckAttacker = data.SkillParamDic.get_Item("need_check_attacker").ToString() == "1";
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
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 59);
		return PerformData.NextPerform[0];
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if ((_checkDamageType.Count != 0 && !_checkDamageType.ContainsKey(onAfterDamageEventParam.damageType)) || !CheckAttacker(onAfterDamageEventParam.attacker))
		{
			return;
		}
		BaseUnitCtrl target = null;
		if (_targetType == "0")
		{
			target = onAfterDamageEventParam.attacker;
		}
		else if (_targetType == "1")
		{
			target = onAfterDamageEventParam.target;
		}
		if (_needCheckAttacker)
		{
			if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && _skillDriver != null)
			{
				NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
				battleData.Attacker = _unit;
				battleData.Target = target;
				battleData.HitPos = onAfterDamageEventParam.hitPos;
				_skillDriver.DriverExcute(onAfterDamageEventParam.PerformData, battleData);
				BattleDataPool.Inst.ClearBattleData(battleData);
			}
		}
		else if (onAfterDamageEventParam.target.model.dynamicId == _unit.model.dynamicId && _skillDriver != null)
		{
			NodeInputData battleData2 = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData2.Attacker = onAfterDamageEventParam.attacker;
			battleData2.Target = target;
			battleData2.HitPos = onAfterDamageEventParam.hitPos;
			_skillDriver.DriverExcute(onAfterDamageEventParam.PerformData, battleData2);
			BattleDataPool.Inst.ClearBattleData(battleData2);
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
		RemoveEventListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_checkDamageType.Clear();
	}
}
