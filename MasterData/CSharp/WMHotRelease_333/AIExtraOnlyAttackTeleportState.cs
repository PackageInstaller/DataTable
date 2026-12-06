public class AIExtraOnlyAttackTeleportState : AITeleportState
{
	public override void InitState(BaseAI ai, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(ai, unit, state);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BeginProcess();
		_unit.model.RefreshAllWalkAndAttackPos();
		ShowSelectUIOrAutoSelectTarget();
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.SelectOptionGrid:
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			OnSelectUnit(selectUnitEventParam.SelectUnit, selectUnitEventParam.ClickGrid);
			break;
		}
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}

	protected override void OnSelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.model.dynamicId == _unit.model.dynamicId)
		{
			PlayVoice();
		}
		else if (UnitForcesManager.Inst.IsEnemy(temp.model.unitForce, _unit.model.unitForce) && temp.CanBeAttackedRightNow(clickPos))
		{
			if (_movePerformData != null)
			{
				_movePerformData.Cancel();
			}
			if (_movePerformData != null)
			{
				_movePerformData.Clear();
			}
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIReadyAttackState, temp);
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
	}
}
