namespace VGame.UniScript.Impl
{
	public class CT_CheckEventStateHandler : AConditionTaskHandler<CT_CheckEventState>
	{
		protected override bool OnCheck(CT_CheckEventState task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005b;
			IL_005b:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((BattleScriptComponent)(((Entity)(((Entity)(unit)).Domain)).GetComponent<BattleScriptComponent>())).IsInState((Unit)(unit), (List<EStateTag>)(task.State));
				case 1:
					unit = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, ((task.BEnemy ? ((byte)1) : ((byte)0))) != 0) as Unit;
					num = ((unit == null) ? 3 : 2);
					continue;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((170067370));
			goto IL_005b;
		}
	}
}
