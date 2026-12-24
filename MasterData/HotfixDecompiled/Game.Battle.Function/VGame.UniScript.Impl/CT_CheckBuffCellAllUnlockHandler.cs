namespace VGame.UniScript.Impl
{
	public class CT_CheckBuffCellAllUnlockHandler : AConditionTaskHandler<CT_CheckBuffCellAllUnlock>
	{
		protected override bool OnCheck(CT_CheckBuffCellAllUnlock task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007d;
			IL_007d:
			num = 2;
			goto IL_0008;
			IL_0008:
			DetailBoard detailBoard = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((DetailBoard)(detailBoard)).CheckAllBuffCellUnlock((ECellBuff)((int)task.BuffType));
				case 2:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					num = ((detailBoard == null) ? 1 : 0);
					continue;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1814155465), (926547974))));
			goto IL_007d;
		}
	}
}
