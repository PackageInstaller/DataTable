using System.Collections.Generic;

public class SkillDX62_IceMoveBuff : BaseSkillStatus
{
	private bool _isChangePos;

	public SkillDX62_IceMoveBuff(MapGridItemCtrl gridTarget)
	{
		StatusId = 10062;
		GridTarget = gridTarget;
		InitEventListenerInfo(97, OnBeforeProcessEnd, this);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 97);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 97);
		RemoveEventListener(performData, 3);
	}

	public void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		if (!(unitCtrl.model.pos != GridTarget.gridPos) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
		{
			_isChangePos = battleReachGridEvtParam.isChangePos;
		}
	}

	private void OnBeforeProcessEnd(int eventId, IParam param)
	{
		BeforeProcessEndParam beforeProcessEndParam = param as BeforeProcessEndParam;
		BaseUnitCtrl actor = beforeProcessEndParam.actor;
		if (!actor.model.ArmyTypes.Contains(ArmyType.Land) || actor.model.IsDead || !_isChangePos)
		{
			return;
		}
		_isChangePos = false;
		if (actor.model.isForceMoveByIce || actor.model.pos != GridTarget.gridPos)
		{
			return;
		}
		List<GridVector> path = GridPathHelper.inst.GetPath(GridTarget.gridPos, actor.model.dynamicId);
		path.Insert(0, actor.model.lastPos);
		int count = path.Count;
		if (count < 2)
		{
			return;
		}
		GridVector gridVector = path.get_Item(count - 1);
		GridVector gridVector2 = path.get_Item(count - 2);
		GridVector rIGHT = GridVector.RIGHT;
		if (gridVector.x > gridVector2.x)
		{
			rIGHT = GridVector.RIGHT;
		}
		else if (gridVector.x < gridVector2.x)
		{
			rIGHT = GridVector.LEFT;
		}
		else
		{
			rIGHT = ((gridVector.y <= gridVector2.y) ? GridVector.BOTTOM : GridVector.TOP);
		}
		actor.model.isForceMoveByIce = true;
		GridVector gridVector3 = GridTarget.gridPos + rIGHT;
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector3);
		if (byPos != null && !byPos.hasUnit && byPos.data.isWalkablePoint)
		{
			ReadyEnemyMoveComponent.TriggerMove(beforeProcessEndParam.PerformData, actor, gridVector3, setActed: false);
			actor.SetPosTeleportEnd();
			if (GridTarget.data.IsCannotStay(actor.model))
			{
				RawUnitDeadCommand.CreateAndExcute(beforeProcessEndParam.PerformData, actor, -1, DamageType.None, forceDead: true);
			}
		}
	}
}
