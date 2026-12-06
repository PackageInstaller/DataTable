public class AirBomberReadyAttackState : AIReadyAttackState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
	}

	public override void End()
	{
		_performParam = null;
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.CancelReadyIssue)
		{
			PathIndicator.inst.Refresh();
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			SelectGridManager.inst.RecycleAll();
			_unit.ShowWalkableGrids();
			BattleUI.inst.SelectUnitUIAnim.ShowSelectUnitUI(_unit);
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AITeleportState));
		}
	}
}
