namespace VGame.UniScript.Impl
{
	public class AT_SetFrictionAccelerationHandler : ASimpleTaskHandler<AT_SetFrictionAcceleration>
	{
		protected override void OnExecute(AT_SetFrictionAcceleration task)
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
				((SimpleMoveComponent)(((Entity)(((Task)(task)).Agent<Entity>())).GetComponent<SimpleMoveComponent>())).FrictionAcceleration = (task.FrictionAcceleration);
				return;
			}
			TraceRt.E0((65628715));
			goto IL_0040;
		}
	}
}
