using System.Collections.Generic;

public class SkillStatus172 : BaseSkillStatus
{
	private int _buff24 = 24;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(22, OnUnitLeave, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(57, OnBeforeSearchTarget, this);
		InitEventListenerInfo(67, OnStatusAdd, this);
		InitEventListenerInfo(68, OnStatusEnd, this);
		InitEventListenerInfo(134, OnBeforeTeamWork, this);
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 22);
		AddEventListener(performData, 43);
		AddEventListener(performData, 57);
		AddEventListener(performData, 67);
		AddEventListener(performData, 68);
		AddEventListener(performData, 134);
		AddEventListener(performData, 4);
		if (CheckCurrentGridUnit(out var unit))
		{
			RawShowEffectCommand.CreateAndExcute(performData, unit);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 22);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 57);
		RemoveEventListener(performData, 67);
		RemoveEventListener(performData, 68);
		RemoveEventListener(performData, 134);
		RemoveEventListener(performData, 4);
		if (CheckCurrentGridUnit(out var unit))
		{
			HideCoverEff(unit, performData);
		}
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (!battleReachGridEvtParam.isChangePos)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (!IsLandUnit(unitCtrl.model) || unitCtrl.BuffContainer.CheckHadBuff(_buff24))
		{
			return;
		}
		if (unitCtrl.model.isBigUnit)
		{
			if (CheckBigUnit(battleReachGridEvtParam.grids))
			{
				RawShowEffectCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, unitCtrl);
			}
		}
		else if (GridTarget.gridPos == battleReachGridEvtParam.toPos)
		{
			RawShowEffectCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, unitCtrl);
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitLeaveEvtParam.dynamicId);
		if (!IsLandUnit(unitCtrl.model))
		{
			return;
		}
		if (unitCtrl.model.isBigUnit)
		{
			List<GridVector> curViewOccupyGrids = unitCtrl.model.GetCurViewOccupyGrids(battleUnitLeaveEvtParam.leavePos);
			if (CheckBigUnit(curViewOccupyGrids))
			{
				HideCoverEff(unitCtrl, battleUnitLeaveEvtParam.PerformData);
			}
		}
		else if (GridTarget.gridPos == battleUnitLeaveEvtParam.leavePos)
		{
			HideCoverEff(unitCtrl, battleUnitLeaveEvtParam.PerformData);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (GridTarget.curUnit == null || GridTarget.curUnit.dynamicId != beforeDamageParam.Target.model.dynamicId)
		{
			return;
		}
		if (GridTarget.curUnit.isBigUnit)
		{
			List<GridVector> curOccupyGrids = GridTarget.curUnit.curOccupyGrids;
			if (!CheckBigUnit(curOccupyGrids))
			{
				return;
			}
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.IgnoreIntervene = true;
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (!GridTarget.hasUnit || !IsLandUnit(GridTarget.curUnit) || !GridTarget.curUnit.IsEnemyForce(beforeSearchPararm.Attacker) || beforeSearchPararm.IgnoreTarget.ContainsKey(GridTarget.curUnit.dynamicId))
		{
			return;
		}
		if (GridTarget.curUnit.isBigUnit)
		{
			List<GridVector> curOccupyGrids = GridTarget.curUnit.curOccupyGrids;
			if (!CheckBigUnit(curOccupyGrids))
			{
				return;
			}
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		if (!unitCtrl.BuffContainer.CheckHadBuff(_buff24))
		{
			beforeSearchPararm.IgnoreTarget.Add(GridTarget.curUnit.dynamicId, 1);
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (_buff24 != onStatusAddParam.StatusId || onStatusAddParam.Target == null || !GridTarget.hasUnit || GridTarget.curUnit.isBlock || onStatusAddParam.Target.model.IsDead || onStatusAddParam.Target.model.dynamicId != GridTarget.curUnit.dynamicId || !IsLandUnit(GridTarget.curUnit))
		{
			return;
		}
		if (GridTarget.curUnit.isBigUnit)
		{
			List<GridVector> curOccupyGrids = GridTarget.curUnit.curOccupyGrids;
			if (!CheckBigUnit(curOccupyGrids))
			{
				return;
			}
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		HideCoverEff(unitCtrl, onStatusAddParam.PerformData);
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (_buff24 != onStatusEndParam.StatusId || onStatusEndParam.Target == null || !GridTarget.hasUnit || GridTarget.curUnit.isBlock || onStatusEndParam.Target.model.IsDead || onStatusEndParam.Target.model.dynamicId != GridTarget.curUnit.dynamicId || !IsLandUnit(GridTarget.curUnit))
		{
			return;
		}
		if (GridTarget.curUnit.isBigUnit)
		{
			List<GridVector> curOccupyGrids = GridTarget.curUnit.curOccupyGrids;
			if (!CheckBigUnit(curOccupyGrids))
			{
				return;
			}
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		RawShowEffectCommand.CreateAndExcute(onStatusEndParam.PerformData, unitCtrl);
	}

	private void OnBeforeTeamWork(int id, IParam param)
	{
		OnBeforeTeamWorkParam onBeforeTeamWorkParam = param as OnBeforeTeamWorkParam;
		if (onBeforeTeamWorkParam.Attacker == null || GridTarget.curUnit == null || onBeforeTeamWorkParam.Attacker.model.dynamicId != GridTarget.curUnit.dynamicId || !IsLandUnit(GridTarget.curUnit))
		{
			return;
		}
		if (GridTarget.curUnit.isBigUnit)
		{
			List<GridVector> curOccupyGrids = GridTarget.curUnit.curOccupyGrids;
			if (!CheckBigUnit(curOccupyGrids))
			{
				return;
			}
		}
		onBeforeTeamWorkParam.Ignore = true;
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl.model.isBigUnit)
		{
			List<GridVector> occupyGrids = unitCtrl.model.GetOccupyGrids();
			for (int i = 0; i < occupyGrids.Count; i++)
			{
				if (occupyGrids.get_Item(i) == GridTarget.gridPos)
				{
					HideCoverEff(unitCtrl, battleUnitDeadEvtParam.PerformData);
					break;
				}
			}
		}
		else if (GridTarget.gridPos == unitCtrl.model.pos)
		{
			HideCoverEff(unitCtrl, battleUnitDeadEvtParam.PerformData);
		}
	}

	private bool CheckCurrentGridUnit(out BaseUnitCtrl unit)
	{
		unit = null;
		if (GridTarget.curUnit == null)
		{
			return false;
		}
		if (!IsLandUnit(GridTarget.curUnit))
		{
			return false;
		}
		unit = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId);
		if (unit.BuffContainer.CheckHadBuff(_buff24))
		{
			return false;
		}
		List<GridVector> curOccupyGrids = GridTarget.curUnit.curOccupyGrids;
		if (unit.model.isBigUnit)
		{
			if (CheckBigUnit(curOccupyGrids))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private bool CheckBigUnit(List<GridVector> gridsPos)
	{
		bool flag = false;
		for (int i = 0; i < gridsPos.Count; i++)
		{
			if (GridTarget.gridPos == gridsPos.get_Item(i))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			for (int j = 0; j < gridsPos.Count; j++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridsPos.get_Item(j));
				if (byPos != null && !byPos.BuffContainer.CheckHadBuff(StatusId))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private void HideCoverEff(BaseUnitCtrl unit, PerformData performData)
	{
		if (!performData.PreviewUnits.ContainsKey(unit.model.dynamicId) || !performData.PreviewUnits.get_Item(unit.model.dynamicId).IsDead)
		{
			RemoveEffectData battleData = BattleDataPool.Inst.GetBattleData<RemoveEffectData>();
			battleData.Init(unit, coverEffect: true);
			battleData.PreExcute();
			performData.AppendPerform(battleData);
		}
	}

	private bool IsLandUnit(BaseUnitModel model)
	{
		return model.ArmyTypes.Contains(ArmyType.Land);
	}
}
