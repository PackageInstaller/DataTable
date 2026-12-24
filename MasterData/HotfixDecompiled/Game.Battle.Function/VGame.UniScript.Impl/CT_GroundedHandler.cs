namespace VGame.UniScript.Impl
{
	public class CT_GroundedHandler : AConditionTaskHandler<CT_Grounded>
	{
		protected override bool OnCheck(CT_Grounded task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((PhysicsComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<PhysicsComponent>())).Grounded();
			}
			TraceRt.E0((77328404));
			goto IL_0040;
		}
	}
}
