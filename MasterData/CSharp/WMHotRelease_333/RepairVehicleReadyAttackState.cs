public class RepairVehicleReadyAttackState : AIReadyAttackState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_currentTarget = param.TargetStateParam as BaseUnitCtrl;
		_returnState = param.ReturnState;
		ShowAttackRightNow(_currentTarget, param.clickPos);
		_unit.view.PlayReady(_currentTarget);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyRepairUI(_unit);
		_unit.view.FaceToTarget(_currentTarget);
	}

	public override void End()
	{
		BattleUI.inst.SelectUnitUIAnim.HideReadyAttackBtnUI();
		BattleUI.inst.SelectUnitUIAnim.HideReadyRepairUI();
		if ((object)_currentTarget != null)
		{
			_currentTarget.SetAttackSelectState(select: false, _unit, attackBack: false, GridVector.zero);
		}
		_currentTarget = null;
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.CancelReadyAttack:
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
			break;
		case AIStateEventType.ConfirmRepair:
			ToRepairPerform();
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			BaseUnitCtrl selectUnit = selectUnitEventParam.SelectUnit;
			if (RepairCheck.CanRepairByAttack(_unit.model, selectUnit.model))
			{
				SelectUnit(selectUnit, selectUnitEventParam.ClickGrid);
			}
			break;
		}
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}

	private void ToRepairPerform()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		_unit.SetPosTeleportEnd();
		AIEventParam.SetPerformProcessParam(_unit, _performParam, PerformProcessType.Reapir);
	}
}
