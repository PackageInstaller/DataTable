namespace VGame.Battle.Function
{
	public class AT_AddStarByCharacterRangeHandler : ASimpleTaskHandler<AT_AddStarByCharacterRange>
	{
		protected override void OnExecute(AT_AddStarByCharacterRange task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					if (detailChess != null)
					{
						goto IL_003e;
					}
					return;
				case 2:
					((DetailChess)(detailChess)).AddStar((task.AddStar), (EChessCheckRange)((int)task.CheckRange), (EChessTag)(ExprUtility.Multiply((-1691519837), (0))), (-1));
					return;
				}
				break;
				IL_003e:
				num = 2;
			}
			TraceRt.E0((364033306));
			goto IL_001c;
		}
	}
}
