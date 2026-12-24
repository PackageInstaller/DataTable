namespace VGame.UniScript.Impl
{
	public class AT_SetAnchorLineMaxDisHandler : ASimpleTaskHandler<AT_SetAnchorLineMaxDis>
	{
		protected override void OnExecute(AT_SetAnchorLineMaxDis task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_SetAnchorLineMaxDis
				{
					dis = task.dis
				}));
				return;
			}
			TraceRt.E0((501547651));
			goto IL_0020;
		}
	}
}
