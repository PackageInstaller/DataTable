public class FirstStrikeCheckTrigger : BaseTrigger
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitEventListenerInfo(46, OnFirstStrikeCheck, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 46);
		return PerformData.NextPerform[0];
	}

	private void OnFirstStrikeCheck(int id, IParam param)
	{
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = firstStrikeCheckParam.Attacker;
			battleData.Target = firstStrikeCheckParam.Attacker;
			_skillDriver.DriverExcute(firstStrikeCheckParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 46);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
