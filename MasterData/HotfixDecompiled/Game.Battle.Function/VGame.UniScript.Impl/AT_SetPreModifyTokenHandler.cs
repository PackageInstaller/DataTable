namespace VGame.UniScript.Impl
{
	public class AT_SetPreModifyTokenHandler : ASimpleTaskHandler<AT_SetPreModifyToken>
	{
		protected override void OnExecute(AT_SetPreModifyToken task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((BuffViewComponent)(((Entity)(((Task)(task)).Agent<Entity>())).GetComponent<BuffViewComponent>())).ResetPreModifyToken((ETokenType)((int)task.type), (task.num));
				return;
			}
			TraceRt.E0((285274631));
			goto IL_0018;
		}
	}
}
