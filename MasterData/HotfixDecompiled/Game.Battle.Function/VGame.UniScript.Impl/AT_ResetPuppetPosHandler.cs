namespace VGame.UniScript.Impl
{
	public class AT_ResetPuppetPosHandler : ASimpleTaskHandler<AT_ResetPuppetPos>
	{
		protected override void OnExecute(AT_ResetPuppetPos task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_010a;
			IL_010a:
			num = 2;
			goto IL_000c;
			IL_000c:
			PuppetOwnerComponent puppetOwnerComponent = default;
			string text = default;
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((PuppetOwnerComponent)(puppetOwnerComponent)).ResetPuppetPos((string)(task.key));
					return;
				case 3:
					text = ((PuppetOwnerComponent)(puppetOwnerComponent2)).GetPuppetKey((Unit)(unit));
					if (text != null)
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					num = ((!task.bSelf) ? 1 : 4);
					continue;
				case 6:
					((PuppetOwnerComponent)(puppetOwnerComponent2)).ResetPuppetPos((string)(text));
					return;
				case 4:
					unit = ((Task)(task)).Agent<Unit>();
					puppetOwnerComponent2 = ((Entity)(((Unit)(unit)).RootUnit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent2 != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					puppetOwnerComponent = ((Entity)(((Unit)(((Task)(task)).Agent<Unit>())).RootUnit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((420893751));
			goto IL_010a;
		}
	}
}
