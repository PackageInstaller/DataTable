public class SkillDX64_IceCaveBuff : BaseSkillStatus
{
	public SkillDX64_IceCaveBuff(MapGridItemCtrl gridTarget)
	{
		StatusId = 10064;
		GridTarget = gridTarget;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (!(unitCtrl.model.pos != GridTarget.gridPos) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
		{
			RawUnitDeadCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, unitCtrl, -1, DamageType.None, forceDead: true);
		}
	}
}
