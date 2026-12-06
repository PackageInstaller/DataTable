using System.Collections.Generic;

public class AfterPerformTrigger : BaseTrigger
{
	private string _targetType = "0";

	private bool _attackerIsSelf = true;

	private int _needSkillId = -1;

	private List<PerformProcessType> _needPerformType = new List<PerformProcessType>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_targetType = data.SkillParamDic.get_Item("target_type").ToString();
		_attackerIsSelf = data.SkillParamDic.get_Item("need_attacker_is_self").ToString() == "1";
		if (data.SkillParamDic.ContainsKey("need_skill_id"))
		{
			_needSkillId = int.Parse(data.SkillParamDic.get_Item("need_skill_id").ToString());
		}
		string[] array = data.SkillParamDic.get_Item("need_perform_type").ToString().Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			PerformProcessType item = (PerformProcessType)int.Parse(array[i]);
			_needPerformType.Add(item);
		}
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 50);
		return PerformData.NextPerform[0];
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (_needSkillId != -1)
		{
			if (performCheckParam.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID != _needSkillId)
			{
				return;
			}
		}
		if (!_needPerformType.Contains(performCheckParam.Type))
		{
			return;
		}
		if (performCheckParam.Type == PerformProcessType.Attack || performCheckParam.Type == PerformProcessType.AttackBack || performCheckParam.Type == PerformProcessType.SkillBack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			DriverExcute(performCheckParam.PerformData, attackCheckParam.Attacker, attackCheckParam.Target);
		}
		else if (performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam2 = performCheckParam.CheckParm as SkillCheckParam;
			if (_targetType == "0")
			{
				DriverExcute(performCheckParam.PerformData, skillCheckParam2.Attacker, skillCheckParam2.Attacker);
			}
			else if (_targetType == "1")
			{
				for (int i = 0; i < skillCheckParam2.SkillTargets.Count; i++)
				{
					BaseUnitCtrl target = skillCheckParam2.SkillTargets.get_Item(i);
					DriverExcute(performCheckParam.PerformData, skillCheckParam2.Attacker, target);
				}
			}
			else
			{
				DriverExcute(performCheckParam.PerformData, skillCheckParam2.Attacker, null);
			}
		}
		else if (performCheckParam.Type == PerformProcessType.Reapir)
		{
			RepairCheckParam repairCheckParam = performCheckParam.CheckParm as RepairCheckParam;
			DriverExcute(performCheckParam.PerformData, repairCheckParam.Attacker, repairCheckParam.Target);
		}
	}

	private void DriverExcute(PerformData data, BaseUnitCtrl attacker, BaseUnitCtrl target)
	{
		if (!_attackerIsSelf || attacker.model.dynamicId == _unit.model.dynamicId)
		{
			BaseUnitCtrl target2 = null;
			if (_targetType == "0")
			{
				target2 = attacker;
			}
			else if (_targetType == "1")
			{
				target2 = target;
			}
			if (_skillDriver != null)
			{
				NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
				battleData.Attacker = attacker;
				battleData.Target = target2;
				_skillDriver.DriverExcute(data, battleData);
				BattleDataPool.Inst.ClearBattleData(battleData);
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_targetType = "0";
		_attackerIsSelf = true;
		_needSkillId = -1;
		_needPerformType.Clear();
	}
}
