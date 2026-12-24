namespace VGame.Battle.Function
{
	public class CT_CheckChessHandler : AConditionTaskHandler<CT_CheckChess>
	{
		protected override bool OnCheck(CT_CheckChess task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_00cd;
			IL_00cd:
			num = 5;
			goto IL_000b;
			IL_000b:
			bool flag = default;
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					flag = (byte)ExprUtility.And((flag ? 1 : 0), (((DetailChess)(detailChess)).HasAllTag((List<EChessTag>)(task.tags)) ? 1 : 0)) != 0;
					goto IL_0078;
				case 3:
					if (task.checkType)
					{
						num = 4;
						continue;
					}
					goto IL_00ee;
				case 0:
					if (task.tagMatch == CT_CheckChess.CheckTagType.AnyMatch)
					{
						num = 7;
						continue;
					}
					goto IL_0078;
				case 7:
					flag = (byte)ExprUtility.And((flag ? 1 : 0), (((DetailChess)(detailChess)).HasAnyTag((List<EChessTag>)(task.tags)) ? 1 : 0)) != 0;
					goto IL_0078;
				case 5:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					num = ((detailChess == null) ? 2 : 8);
					continue;
				case 8:
					flag = (byte)(1) != 0;
					num = ((task.tagMatch == (CT_CheckChess.CheckTagType)(1)) ? 1 : 0);
					continue;
				case 4:
					flag = (byte)ExprUtility.And((flag ? 1 : 0), ((((DetailChess)(detailChess)).type == task.type) ? 1 : 0)) != 0;
					goto IL_00ee;
				case 2:
					{
						Log.Error((string)("Chess Skill Owner is not chess!"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0078:
					num = 3;
					continue;
					IL_00ee:
					return flag;
				}
				break;
			}
			TraceRt.E0((387764353));
			goto IL_00cd;
		}
	}
}
