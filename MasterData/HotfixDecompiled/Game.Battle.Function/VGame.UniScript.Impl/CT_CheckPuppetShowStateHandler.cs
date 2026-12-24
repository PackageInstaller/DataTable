namespace VGame.UniScript.Impl
{
	public class CT_CheckPuppetShowStateHandler : AConditionTaskHandler<CT_CheckPuppetShowState>
	{
		protected override bool OnCheck(CT_CheckPuppetShowState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_005a;
			IL_005a:
			num = 2;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			object obj = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 2:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a3;
				case 1:
					return (byte)(1) != 0;
				case 5:
					text = task.Key;
					goto IL_0115;
				case 6:
				{
					string text2 = (string)obj;
					if (((PuppetOwnerComponent)(puppetOwnerComponent)).IsPuppetAlive((string)(text2)) == task.BShow)
					{
						num = 1;
						continue;
					}
					goto IL_00a3;
				}
				case 4:
					puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_00a3;
				case 7:
					if (!string.IsNullOrEmpty(task.Key))
					{
						num = 5;
						continue;
					}
					text = "Def";
					goto IL_0115;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0115:
					obj = text;
					num = 6;
					continue;
					IL_00a3:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((517740366));
			goto IL_005a;
		}
	}
}
