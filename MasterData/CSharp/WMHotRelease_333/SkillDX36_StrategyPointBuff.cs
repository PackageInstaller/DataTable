public class SkillDX36_StrategyPointBuff : BaseSkillStatus
{
	private UnitForces _currentUnitOnPoint;

	public SkillDX36_StrategyPointBuff(MapGridItemCtrl gridTarget)
	{
		StatusId = 10036;
		GridTarget = gridTarget;
		InitEventListenerInfo(21, OnRoundEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 21);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 21);
	}

	private void OnRoundEnd(int id, IParam param)
	{
		if (GridTarget.curUnit != null && _currentUnitOnPoint != GridTarget.curUnit.unitForce)
		{
			_currentUnitOnPoint = GridTarget.curUnit.unitForce;
			DestroyObstacle();
			BroadcastEvent(GridTarget.curUnit.dynamicId);
		}
	}

	private void BroadcastEvent(int unitId)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = new OnlyUnitIdEvtParam();
		onlyUnitIdEvtParam.dynamicId = unitId;
		OnlyUnitIdEvtParam param = onlyUnitIdEvtParam;
		BattleEventSystem.Inst.DispatchEvent(29, param);
	}

	private void DestroyObstacle()
	{
		GridVector gridPos = GridTarget.gridPos;
		CheckDestroyObstacle(gridPos.x, gridPos.y + 1);
		CheckDestroyObstacle(gridPos.x, gridPos.y - 1);
		CheckDestroyObstacle(gridPos.x - 1, gridPos.y);
		CheckDestroyObstacle(gridPos.x + 1, gridPos.y);
		CheckDestroyObstacle(gridPos.x - 1, gridPos.y + 1);
		CheckDestroyObstacle(gridPos.x - 1, gridPos.y - 1);
		CheckDestroyObstacle(gridPos.x + 1, gridPos.y + 1);
		CheckDestroyObstacle(gridPos.x + 1, gridPos.y - 1);
	}

	private void CheckDestroyObstacle(int x, int y)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(x, y);
		if (byPos != null && byPos.data.effects.Contains(GridEffect.DX36))
		{
			byPos.ClearAndUpdateGridEffect("DX01", "DX02", "DX03");
		}
	}
}
