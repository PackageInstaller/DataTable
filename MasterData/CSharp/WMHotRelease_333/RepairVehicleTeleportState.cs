public class RepairVehicleTeleportState : AITeleportState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_ai.FindVirtualTargets();
		BeginProcess();
		ShowSelectUIOrAutoSelectTarget();
		_unit.view.SetBottomBarState(show: false);
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.SelectUnit)
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			OnSelectUnit(selectUnitEventParam.SelectUnit, selectUnitEventParam.ClickGrid);
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}

	protected override void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId != _unit.model.dynamicId)
		{
			if (_movePerformData != null)
			{
				_movePerformData.Cancel();
			}
			if (_movePerformData != null)
			{
				_movePerformData.Clear();
			}
			if (!UnitForcesManager.Inst.IsFriend(temp.model.unitForce, _unit.model.unitForce) || temp.model.isBlock)
			{
				_unit.RevertPosAndFaceToOrigin();
				OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
				oneUnitEventParam.Unit = temp;
				OneUnitEventParam param = oneUnitEventParam;
				GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param);
			}
			else if (temp.CanBeAttackedRightNow(clickPos))
			{
				AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIReadyAttackState, temp);
				setAIStateParam.ReturnState = _currentState;
				setAIStateParam.clickPos = clickPos;
				_ai.SetNextState(setAIStateParam);
				BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			}
			else if (temp.CanBeAttacked(clickPos))
			{
				AIStateParam setAIStateParam2 = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, temp, AIState.AIReadyAttackState, temp);
				setAIStateParam2.isGridVector = false;
				setAIStateParam2.ReturnState = _currentState;
				setAIStateParam2.clickPos = clickPos;
				_ai.SetNextState(setAIStateParam2);
				BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			}
			else
			{
				_unit.RevertPosAndFaceToOrigin();
				OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
				oneUnitEventParam.Unit = temp;
				OneUnitEventParam param2 = oneUnitEventParam;
				GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param2);
			}
		}
	}
}
