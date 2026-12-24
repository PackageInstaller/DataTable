namespace VGame.UniScript.Impl
{
	public class AT_ChangeTokenCostHandler : ASimpleTaskHandler<AT_ChangeTokenCost>
	{
		protected override void OnExecute(AT_ChangeTokenCost task)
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
				((BuffViewComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<BuffViewComponent>())).ChangeTokenCost((ETokenType)((int)task.type), (task.num));
				return;
			}
			TraceRt.E0((24937015));
			goto IL_0040;
		}
	}
}
