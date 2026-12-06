using System.Collections.Generic;

public class AfterDamageCalcTrigger : BaseTrigger
{
	private List<DamageType> _damageType = new List<DamageType>();

	private bool _needCheckAttacker = true;

	private string _targetType = "0";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("damage_type"))
		{
			string[] array = data.SkillParamDic.get_Item("damage_type").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_damageType.Add((DamageType)int.Parse(array[i]));
			}
		}
		if (data.SkillParamDic.ContainsKey("need_check_attacker"))
		{
			_needCheckAttacker = data.SkillParamDic.get_Item("need_check_attacker").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("target_type"))
		{
			_targetType = data.SkillParamDic.get_Item("target_type").ToString();
		}
		InitEventListenerInfo(84, OnAfterCalculateDamage, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 84);
		return PerformData.NextPerform[0];
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if ((_needCheckAttacker || afterCalculateDamageParam.Target.model.dynamicId == _unit.model.dynamicId) && (!_needCheckAttacker || (!(afterCalculateDamageParam.Attacker == null) && afterCalculateDamageParam.Attacker.model.dynamicId == _unit.model.dynamicId)) && (_damageType.Count <= 0 || _damageType.Contains(afterCalculateDamageParam.DamageType)) && _skillDriver != null)
		{
			BaseUnitCtrl target = null;
			if (_targetType == "0")
			{
				target = afterCalculateDamageParam.Attacker;
			}
			else if (_targetType == "1")
			{
				target = afterCalculateDamageParam.Target;
			}
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = afterCalculateDamageParam.Attacker;
			battleData.Target = target;
			battleData.EventParam = afterCalculateDamageParam;
			_skillDriver.DriverExcute(afterCalculateDamageParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 84);
	}

	public override void Clear()
	{
		base.Clear();
		_damageType.Clear();
	}
}
