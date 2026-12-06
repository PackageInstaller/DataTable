public class BeforeSearchTargetTrigger : BaseTrigger
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		InitEventListenerInfo(57, OnBeforeSearchTarget, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 57);
		return PerformData.NextPerform[0];
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		BaseUnitModel baseUnitModel;
		if (_grid != null)
		{
			if (!_grid.hasUnit)
			{
				return;
			}
			baseUnitModel = _grid.curUnit;
		}
		else
		{
			baseUnitModel = _unit.model;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(baseUnitModel.dynamicId);
		BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(beforeSearchPararm.Attacker.dynamicId);
		if (_skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = unitCtrl2;
			battleData.Target = unitCtrl;
			battleData.EventParam = beforeSearchPararm;
			_skillDriver.DriverExcute(null, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 57);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
