namespace VGame.UniScript.Impl
{
	public class CT_CheckCDHandler : AConditionTaskHandler<CT_CheckCD>
	{
		protected override bool OnCheck(CT_CheckCD task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((((ITaskSystem)(((Task)(task)).ownerSystem)).BattleMainFixedTime()) - (((BBParameter<FP>)(task.RefTime)).value)) >= (((BBParameter<FP>)(task.CD)).value);
			}
			TraceRt.E0((497818136));
			goto IL_002f;
		}
	}
}
