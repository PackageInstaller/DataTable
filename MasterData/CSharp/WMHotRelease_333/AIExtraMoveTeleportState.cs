public class AIExtraMoveTeleportState : AIBaseState
{
	protected PerformData _movePerformData;

	private BaseUnitCtrl _currentShowInfoUnit;

	public override void InitState(BaseAI ai, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(ai, unit, state);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit, hideSkillIcon: true);
		_unit.view.PlayAnim(AnimState.run);
		MapCtrl.inst.selectGrids.GetByPos(_unit.model.pos)?.SetGridStyle(MapGridType.VirtualMoveOrigin);
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = new OnlyUnitIdEvtParam();
		onlyUnitIdEvtParam.dynamicId = _unit.model.dynamicId;
		OnlyUnitIdEvtParam param2 = onlyUnitIdEvtParam;
		BattleEventSystem.Inst.DispatchEvent(60, param2);
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
			HideOtherUnitUI();
			break;
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
		case AIStateEventType.ClickSpecialSkillBtn:
			break;
		case AIStateEventType.SelectOptionGrid:
			HideOtherUnitUI();
			OnClickOptionGrid((param as SelectOptionGridEventParam).SelectGrid);
			break;
		case AIStateEventType.ClickIdleBtn:
			OnClickIdleBtn();
			break;
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.CancelReadyIssue:
		case AIStateEventType.CancelReadyAttack:
		case AIStateEventType.ConfirmIssue:
		case AIStateEventType.ConfirmAttack:
		case AIStateEventType.ConfirmRepair:
			break;
		}
	}

	private void HideOtherUnitUI()
	{
		if (_currentShowInfoUnit != null)
		{
			if (!UnitForcesManager.Inst.IsPlayerFriend(_currentShowInfoUnit.model.unitForce))
			{
				BattleUI.inst.SelectUnitUIAnim.HideSelectEnemyUnitUI();
				BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
			}
			else
			{
				BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
			}
			_currentShowInfoUnit = null;
		}
	}

	private void OnClickOptionGrid(BaseSelectGrid selectGridCtrl)
	{
		if (selectGridCtrl.gridType == MapGridType.Walkable || selectGridCtrl.gridType == MapGridType.VirtualMoveOrigin)
		{
			if (_movePerformData != null)
			{
				_movePerformData.Cancel();
			}
			if (_movePerformData != null)
			{
				_movePerformData.Clear();
			}
			GridVector pos = selectGridCtrl.pos;
			_unit.view.SkillTimelineEnd();
			MoveToGrid(pos);
		}
	}

	private void OnClickIdleBtn()
	{
		if (_movePerformData != null)
		{
			_movePerformData.Cancel();
		}
		if (_movePerformData != null)
		{
			_movePerformData.Clear();
		}
		_movePerformData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		bool flag = _unit.model.pos != _unit.model.OriginPos;
		_unit.SetPosTeleportEnd();
		if ((_movePerformData == null || _movePerformData.GetPerformList().Count == 0) && !flag)
		{
			AIEventParam.SetIdlePerformProcessParam(_unit);
		}
		else
		{
			AIEventParam.SetPerformProcessParam(_unit, _movePerformData, PerformProcessType.Move);
		}
	}

	private void MoveToGrid(GridVector pos)
	{
		AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, pos, AIState.AIExtraMoveTeleportState);
		setAIStateParam.isGridVector = true;
		setAIStateParam.needFindTargetWhenMoveEnd = false;
		setAIStateParam.clickPos = pos;
		_ai.SetNextState(setAIStateParam);
	}
}
