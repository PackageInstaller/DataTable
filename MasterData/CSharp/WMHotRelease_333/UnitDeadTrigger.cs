public class UnitDeadTrigger : BaseTrigger
{
	private string _deadUnitType = "0";

	private bool _exceptSuicide;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("dead_unit_type"))
		{
			_deadUnitType = data.SkillParamDic.get_Item("dead_unit_type").ToString();
		}
		if (data.SkillParamDic.ContainsKey("except_suicide"))
		{
			_exceptSuicide = data.SkillParamDic.get_Item("except_suicide").ToString() == "1";
		}
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 4);
		return PerformData.NextPerform[0];
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (!CheckDeadUnitType(battleUnitDeadEvtParam) || _skillDriver == null)
		{
			return;
		}
		NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
		battleData.Attacker = _unit;
		if (battleUnitDeadEvtParam.casterDynamicId > -1)
		{
			battleData.Target = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId, onlyAlive: true);
			if (battleData.Target != null && !battleData.Target.model.isBlock)
			{
				_skillDriver.DriverExcute(battleUnitDeadEvtParam.PerformData, battleData);
			}
		}
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private bool CheckDeadUnitType(BattleUnitDeadEvtParam data)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(data.victimDynamicId);
		if (_exceptSuicide && data.victimDynamicId == _unit.model.dynamicId && data.casterDynamicId == _unit.model.dynamicId)
		{
			return false;
		}
		if (_deadUnitType == "0")
		{
			return data.victimDynamicId == _unit.model.dynamicId;
		}
		if (_deadUnitType == "1")
		{
			return !_unit.model.IsEnemyForce(unitCtrl.model);
		}
		if (_deadUnitType == "2")
		{
			return _unit.model.IsEnemyForce(unitCtrl.model);
		}
		if (_deadUnitType == "3")
		{
			return true;
		}
		return true;
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 4);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
