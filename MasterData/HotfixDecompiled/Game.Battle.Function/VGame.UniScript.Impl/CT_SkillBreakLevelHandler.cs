namespace VGame.UniScript.Impl
{
	public class CT_SkillBreakLevelHandler : AConditionTaskHandler<CT_SkillBreakLevel>
	{
		protected override bool OnCheck(CT_SkillBreakLevel task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0034;
			IL_0034:
			num = 3;
			goto IL_000b;
			IL_000b:
			cfg.action.Action action2 = default;
			cfg.action.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					cfg.action.EActionType eActionType = ((FSMComponent)(((Entity)(((Task)(task)).Agent<Unit>())).GetComponent<FSMComponent>())).CurrentRootStateTag();
					action2 = ((TbAction)(((Tables)(CfgManager.tables)).TbAction)).GetOrDefault((cfg.action.EActionType)((int)eActionType));
					action = ((TbAction)(((Tables)(CfgManager.tables)).TbAction)).GetOrDefault((cfg.action.EActionType)((int)task.checkActionType));
					num = ((action2 != null && action != null) ? 0 : 1);
					continue;
				}
				case 0:
					return ((cfg.action.Action)(action)).BreakLevel > ((cfg.action.Action)(action2)).BreakLevel;
				}
				break;
			}
			TraceRt.E0((4064188));
			goto IL_0034;
		}
	}
}
