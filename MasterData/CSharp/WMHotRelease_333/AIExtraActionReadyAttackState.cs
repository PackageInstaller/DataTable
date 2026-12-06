public class AIExtraActionReadyAttackState : AIReadyAttackState
{
	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.ClickNormalGrid || eventType == AIStateEventType.ClickBlank)
		{
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			BattleUI.inst.SelectUnitUIAnim.HideReadyAttackUI();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}

	protected override void SelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		if (temp.CanBeAttackedRightNow(clickPos))
		{
			_unit.view.PlayReady(temp);
			_unit.view.FaceToTarget(temp);
			OnCancelPerform();
			ShowAttackRightNow(temp, clickPos);
		}
		else if (temp.CanBeAttacked(clickPos))
		{
			_unit.view.PlayReady(temp);
			_unit.view.FaceToTarget(temp);
			OnCancelPerform();
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, temp, AIState.AIExtraActionReadyAttackState, temp);
			setAIStateParam.ReturnState = _returnState;
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
		else
		{
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			BattleUI.inst.SelectUnitUIAnim.HideReadyAttackUI();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
		}
	}
}
