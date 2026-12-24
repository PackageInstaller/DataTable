namespace VGame.UniScript.Impl
{
	public class AT_RemoveBuffHandler : ASimpleTaskHandler<AT_RemoveBuff>
	{
		protected override void OnExecute(AT_RemoveBuff task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BuffComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<BuffComponent>())).RemoveBuff((task.BuffId));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((-1083739465), (1510965243))));
			goto IL_0040;
		}
	}
}
