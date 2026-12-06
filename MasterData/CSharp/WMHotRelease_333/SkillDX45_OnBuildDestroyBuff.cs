public class SkillDX45_OnBuildDestroyBuff : BaseSkillStatus, ITrigger
{
	private int _decorationId = -1;

	public SkillDX45_OnBuildDestroyBuff(MapGridItemCtrl gridTarget)
	{
		GridTarget = gridTarget;
		StatusId = 10045;
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_decorationId = GridTarget.curUnit.dynamicId;
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		RemoveEventListener(performData, 4);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		int victimDynamicId = battleUnitDeadEvtParam.victimDynamicId;
		if (_decorationId == victimDynamicId)
		{
			ActiveUnitAI(battleUnitDeadEvtParam.PerformData);
			GridTarget.ClearAndUpdateGridEffect("DX01", "DX02", "DX03");
			RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, GridTarget, StatusId);
		}
	}

	private void ActiveUnitAI(PerformData performData)
	{
		GridVector gridPos = GridTarget.gridPos;
		CheckActiveAI(performData, gridPos.x, gridPos.y + 1);
		CheckActiveAI(performData, gridPos.x, gridPos.y - 1);
		CheckActiveAI(performData, gridPos.x - 1, gridPos.y);
		CheckActiveAI(performData, gridPos.x + 1, gridPos.y);
	}

	private void CheckActiveAI(PerformData performData, int x, int y)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(x, y);
		if (byPos != null && byPos.hasUnit)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
			if (!unitCtrl.UnitAI.enable)
			{
				RawTriggerCommand.CreateAndExcuteForGrid(performData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		unitCtrl.UnitAI.SetAIEnable(isEnable: true);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		unitCtrl.UnitAI.SetAIEnable(isEnable: false);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
