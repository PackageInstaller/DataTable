namespace VGame.UniScript.Impl
{
	public class CT_CheckFSMEventHandler : AConditionTaskHandler<CT_CheckFSMEvent>
	{
		protected override bool OnCheck(CT_CheckFSMEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_00f8;
			IL_00f8:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			CT_CheckFSMEvent cT_CheckFSMEvent2 = default;
			Unit unit = default;
			while (true)
			{
				CT_CheckFSMEvent cT_CheckFSMEvent;
				int num2;
				switch (num)
				{
				case 3:
					cT_CheckFSMEvent = task;
					num2 = (int)FSMComponent.GetKeyByStr((string)(task.Key));
					if (TraceRt.On)
					{
						num3 = num2;
						cT_CheckFSMEvent2 = cT_CheckFSMEvent;
						num = 7;
						continue;
					}
					goto IL_0124;
				case 2:
					cT_CheckFSMEvent2.vKey = (EInputKey)num3;
					goto IL_0053;
				case 7:
					cT_CheckFSMEvent = cT_CheckFSMEvent2;
					num2 = TraceRt.WI((num3), (13231665));
					goto IL_0124;
				case 5:
					return ((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).HasManualCondition((EInputKey)((int)task.vKey));
				case 1:
					if (task.vKey == (EInputKey)(20000))
					{
						num = 3;
						continue;
					}
					goto IL_0053;
				case 6:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit != null) ? 5 : 0);
					continue;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0053:
					num = 6;
					continue;
					IL_0124:
					num3 = num2;
					cT_CheckFSMEvent2 = cT_CheckFSMEvent;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((50959548));
			goto IL_00f8;
		}

		protected override void OnCheckTrue(CT_CheckFSMEvent task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 1;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					unit = ((Task)(task)).Agent<Unit>();
					if (unit != null)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					if (((Task)(task)).ownerSystem is UniFSM)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).ClearManualCondition((EInputKey)((int)task.vKey));
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1021851801), (-842308531))));
			goto IL_0037;
		}
	}
}
