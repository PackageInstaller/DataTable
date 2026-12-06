public class TurnBeginTrigger : BaseTrigger
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitEventListenerInfo(10, OnBattleTurnBegin, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 10);
		return PerformData.NextPerform[0];
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == _unit.model.unitForce && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Target = _unit;
			_skillDriver.DriverExcute(battleTurnEvtParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 10);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
