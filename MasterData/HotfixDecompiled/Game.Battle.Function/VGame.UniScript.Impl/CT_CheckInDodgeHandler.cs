namespace VGame.UniScript.Impl
{
	public class CT_CheckInDodgeHandler : AConditionTaskHandler<CT_CheckInDodge>
	{
		protected override bool OnCheck(CT_CheckInDodge task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00af;
			IL_00af:
			num = 0;
			goto IL_0008;
			IL_0008:
			Entity entity = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					entity = ((Entity)(((Task)(task)).Agent<Entity>())).GetRelativeEntity((((byte)(0))) != 0, ((task.isEnemy ? ((byte)1) : ((byte)0))) != 0);
					num = ((entity == null) ? 2 : 1);
					continue;
				case 1:
					return ((SkillComponent)(((Entity)(entity)).GetComponent<SkillComponent>())).bInDodge == task.value;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-657474105), (-1024537277))));
			goto IL_00af;
		}
	}
}
