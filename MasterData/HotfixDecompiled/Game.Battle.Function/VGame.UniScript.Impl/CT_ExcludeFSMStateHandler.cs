namespace VGame.UniScript.Impl
{
	public class CT_ExcludeFSMStateHandler : AConditionTaskHandler<CT_ExcludeFSMState>
	{
		protected override bool OnCheck(CT_ExcludeFSMState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0063;
			IL_0063:
			num = 1;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			cfg.action.EActionType item2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
				{
					FSMComponent fSMComponent = ((Entity)(entity)).GetComponent<FSMComponent>();
					cfg.action.EActionType item = ((FSMComponent)(fSMComponent)).CurrentRootStateTag();
					item2 = ((FSMComponent)(fSMComponent)).CurrentLeafStateTag();
					num = ((!task.excludeStates.Contains(item)) ? 3 : 2);
					continue;
				}
				case 3:
					return (task.excludeStates.Contains(item2) ? 1 : 0) == 0;
				case 1:
					entity = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, ((task.isEnemy ? ((byte)1) : ((byte)0))) != 0);
					num = ((entity != null) ? 0 : 4);
					continue;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((170393308));
			goto IL_0063;
		}
	}
}
