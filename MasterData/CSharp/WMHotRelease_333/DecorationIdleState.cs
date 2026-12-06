public class DecorationIdleState : AIIdleState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}
}
