namespace VGame.UniScript.Impl
{
	public class AT_TriggerPuppetEventHandler : ASimpleTaskHandler<AT_TriggerPuppetEvent>
	{
		protected override void OnExecute(AT_TriggerPuppetEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0081;
			IL_0081:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					puppetOwnerComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						goto IL_008c;
					}
					return;
				case 2:
					((PuppetOwnerComponent)(puppetOwnerComponent)).RecordPuppetEvent((Unit)(unit), (string)(task.eventStr));
					return;
				}
				break;
				IL_008c:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Xor((2621118), (36121995))));
			goto IL_0081;
		}
	}
}
