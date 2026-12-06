public class B4AIActionState : AIIdleState
{
	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.VirtualMoveEnd)
		{
			_unit.view.PlayAnim(AnimState.deformed_off, () =>
			{
			});
		}
	}
}
