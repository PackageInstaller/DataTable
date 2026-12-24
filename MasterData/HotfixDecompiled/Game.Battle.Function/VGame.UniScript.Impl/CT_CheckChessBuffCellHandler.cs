namespace VGame.UniScript.Impl
{
	public class CT_CheckChessBuffCellHandler : AConditionTaskHandler<CT_CheckChessBuffCell>
	{
		protected override bool OnCheck(CT_CheckChessBuffCell task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_005e;
			IL_005e:
			num = 0;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((DetailChess)(detailChess)).HasCellBuff((ECellBuff)((int)task.BuffType));
				case 0:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					num = ((detailChess == null) ? 2 : 1);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((348346484));
			goto IL_005e;
		}
	}
}
