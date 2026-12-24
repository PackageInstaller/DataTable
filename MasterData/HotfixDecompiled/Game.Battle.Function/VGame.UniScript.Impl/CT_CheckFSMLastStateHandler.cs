namespace VGame.UniScript.Impl
{
	public class CT_CheckFSMLastStateHandler : AConditionTaskHandler<CT_CheckFSMLastState>
	{
		protected override bool OnCheck(CT_CheckFSMLastState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_006e;
			IL_006e:
			num = 0;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).PreviousLeafStateTag() == task.actionType;
				case 0:
					unit = ((Task)(task)).Agent<Unit>();
					num = ((unit == null) ? 2 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((507219592));
			goto IL_006e;
		}
	}
}
