namespace VGame.UniScript.Impl
{
	public class AT_SetPuppetShowStateHandler : ASimpleTaskHandler<AT_SetPuppetShowState>
	{
		protected override void OnExecute(AT_SetPuppetShowState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_00ac;
			IL_00ac:
			num = 6;
			goto IL_000c;
			IL_000c:
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			Unit unit = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PuppetOwnerComponent)(puppetOwnerComponent2)).SetPuppetAliveState((string)(task.key), ((task.bShow ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 1:
					unit = ((Task)(task)).Agent<Unit>();
					puppetOwnerComponent = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					num = (task.bSelf ? 1 : 5);
					continue;
				case 5:
					puppetOwnerComponent2 = ((Entity)(((Unit)(((Task)(task)).Agent<Unit>())).RootUnit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent2 != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					((PuppetOwnerComponent)(puppetOwnerComponent)).SetPuppetAliveState((string)(text), ((task.bShow ? ((byte)1) : ((byte)0))) != 0);
					return;
				case 0:
					text = ((PuppetOwnerComponent)(puppetOwnerComponent)).GetPuppetKey((Unit)(unit));
					if (text != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1550049058), (-1427495433))));
			goto IL_00ac;
		}
	}
}
