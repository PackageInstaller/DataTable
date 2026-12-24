namespace VGame.UniScript.Impl
{
	public class AT_InputPuppetKeyHandler : ASimpleTaskHandler<AT_InputPuppetKey>
	{
		protected override void OnExecute(AT_InputPuppetKey task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0074;
			IL_0074:
			num = 0;
			goto IL_0008;
			IL_0008:
			PuppetOwnerComponent puppetOwnerComponent = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PuppetOwnerComponent)(puppetOwnerComponent)).InputKey((Unit)(unit), (string)(task.key), (EInputKey)((int)task.vKey));
					return;
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						goto IL_0084;
					}
					return;
				}
				break;
				IL_0084:
				num = 2;
			}
			TraceRt.E0((262458583));
			goto IL_0074;
		}
	}
}
