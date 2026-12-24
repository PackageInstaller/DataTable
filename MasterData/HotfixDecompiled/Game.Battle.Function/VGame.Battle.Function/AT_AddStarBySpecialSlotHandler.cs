namespace VGame.Battle.Function
{
	public class AT_AddStarBySpecialSlotHandler : ASimpleTaskHandler<AT_AddStarBySpecialSlot>
	{
		protected override void OnExecute(AT_AddStarBySpecialSlot task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((DetailChess)(detailChess)).AddStar((task.AddStar), (EChessCheckRange)(0), (EChessTag)(0), (-1));
					return;
				case 0:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					if (detailChess != null)
					{
						goto IL_007a;
					}
					return;
				}
				break;
				IL_007a:
				num = 2;
			}
			TraceRt.E0((0x553E207D ^ 1471191383));
			goto IL_001c;
		}
	}
}
