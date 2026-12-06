public class BeforeDeadUnitDestroyTrigger : BaseTrigger
{
	private int _needSkillId = -1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("need_skill_id"))
		{
			_needSkillId = int.Parse(data.SkillParamDic.get_Item("need_skill_id").ToString());
		}
		InitEventListenerInfo(119, OnBeforeDeadUnitDestroy, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 119);
		return PerformData.NextPerform[0];
	}

	private void OnBeforeDeadUnitDestroy(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _unit.model.dynamicId && (_needSkillId == -1 || _needSkillId == battleUnitDeadEvtParam.skillId) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId);
			battleData.Attacker = _unit;
			battleData.Target = unitCtrl;
			_skillDriver.DriverExcute(battleUnitDeadEvtParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 119);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
