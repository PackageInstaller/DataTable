namespace VGame.UniScript.Impl
{
	public class AT_TimeScaleHandler : ASimpleTaskHandler<AT_TimeScale>
	{
		protected override void OnExecute(AT_TimeScale task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TimeScaleComponent)(((Entity)(((Entity)(((Task)(task)).Agent<Entity>())).DomainScene())).GetComponent<TimeScaleComponent>())).AddTask((List<FP>)(task.serializeTimeScale), (task.priority));
				return;
			}
			TraceRt.E0((279674975));
			goto IL_002f;
		}
	}
}
