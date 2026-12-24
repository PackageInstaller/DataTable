namespace VGame.UniScript.Impl
{
	public class AT_SetPuppetFollowHandler : ASimpleTaskHandler<AT_SetPuppetFollow>
	{
		protected override void OnExecute(AT_SetPuppetFollow task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((PuppetOwnerComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<PuppetOwnerComponent>())).SetPuppetFollowState((string)(task.key), (EPuppetFollowMode)((int)task.mode));
				return;
			}
			TraceRt.E0((ExprUtility.Multiply((459150697), (-826827113))));
			goto IL_0038;
		}
	}
}
