public class NPCRescue_NPCStartPointBuff : BaseSkillStatus
{
	private BaseUnitCtrl _npc;

	public NPCRescue_NPCStartPointBuff(MapGridItemCtrl gridTarget)
	{
		StatusId = 10040;
		GridTarget = gridTarget;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		_npc = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		_npc.UnitAI.SetAIEnable(isEnable: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (UnitForcesManager.Inst.IsPlayerFriend(unitCtrl.model.unitForce) && GridTarget.gridPos.ManhattanDistanceTo(unitCtrl.model.pos) <= 2)
		{
			_npc.UnitAI.SetAIEnable(isEnable: true);
			RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, GridTarget, StatusId);
		}
	}
}
