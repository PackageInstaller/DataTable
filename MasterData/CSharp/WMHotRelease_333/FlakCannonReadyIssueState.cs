public class FlakCannonReadyIssueState : SkillNeedTargetReadyState
{
	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.ClickNormalGrid || eventType == AIStateEventType.ClickBlank || eventType == AIStateEventType.CancelReadyIssue)
		{
			_ai.PlaySelectAnimation();
			SelectGridManager.inst.RecycleAll();
			_ai.ShowSelectGrid();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}
}
