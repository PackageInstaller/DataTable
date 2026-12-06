public class RepairVehicleReadyIssueState : SkillNeedTargetReadyState
{
	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.CancelReadyIssue)
		{
			_ai.PlaySelectAnimation();
			SelectGridManager.inst.RecycleAll();
			_unit.ShowRepairSelectGrids();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}
}
