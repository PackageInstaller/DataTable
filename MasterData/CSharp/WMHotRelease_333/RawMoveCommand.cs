public class RawMoveCommand : RawPerformCommand
{
	public GridVector StartPos;

	public GridVector TargetPos;

	public BaseUnitCtrl MovedUnit;

	public string EffectName = string.Empty;

	public bool NeedTimelineEvent;

	public bool IsTimelineMove = true;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl movedUnit, GridVector startPos, GridVector targetPos, string effectName, bool needTimelineEvent, bool isTimelineMove)
	{
		RawMoveCommand battleData = BattleDataPool.Inst.GetBattleData<RawMoveCommand>();
		battleData.Init(movedUnit, startPos, targetPos, effectName, needTimelineEvent, isTimelineMove);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl movedUnit, GridVector startPos, GridVector targetPos, string effectName, bool needTimelineEvent, bool isTimelineMove)
	{
		MovedUnit = movedUnit;
		StartPos = startPos;
		TargetPos = targetPos;
		EffectName = effectName;
		NeedTimelineEvent = needTimelineEvent;
		IsTimelineMove = isTimelineMove;
	}

	public override void Clear()
	{
		base.Clear();
		MovedUnit = null;
		StartPos = GridVector.zero;
		TargetPos = GridVector.zero;
		EffectName = string.Empty;
	}

	public override void PreExcute(PerformData performData)
	{
		performData.TryAddPreviewUnit(MovedUnit);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = MovedUnit.model.dynamicId;
		battleUnitLeaveEvtParam.leavePos = MovedUnit.model.OriginPos;
		battleUnitLeaveEvtParam.toPos = TargetPos;
		battleUnitLeaveEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		if (NeedTimelineEvent)
		{
			battleData.TimelineEvent = "setMove";
		}
		battleData.SetMovePos(StartPos, TargetPos);
		battleData.BeMovedUnit = MovedUnit;
		battleData.IsTimelineMove = IsTimelineMove;
		if (!string.IsNullOrEmpty(EffectName))
		{
			battleData.AddEffect(EffectName, TargetPos);
		}
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = MovedUnit.model.dynamicId;
		battleReachGridEvtParam.grids = MovedUnit.model.GetCurViewOccupyGrids(TargetPos);
		battleReachGridEvtParam.isChangePos = TargetPos != MovedUnit.model.OriginPos;
		battleReachGridEvtParam.leavePos = MovedUnit.model.OriginPos;
		battleReachGridEvtParam.toPos = TargetPos;
		battleReachGridEvtParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
		BattleWarningCheck.Check(performData, MovedUnit, TargetPos);
		if (!MovedUnit.model.IsDead && (int)MovedUnit.model.Hp > 0)
		{
			GridEffectCheck.TriggerGridEffect(MovedUnit, performData);
			if (!DamageCheck.CheckTargetDefeat(performData, MovedUnit))
			{
			}
		}
	}
}
