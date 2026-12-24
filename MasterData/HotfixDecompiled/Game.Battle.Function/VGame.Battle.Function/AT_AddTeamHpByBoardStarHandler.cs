namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class AT_AddTeamHpByBoardStarHandler : ASimpleTaskHandler<AT_AddTeamHpByBoardStar>
	{
		protected override void OnExecute(AT_AddTeamHpByBoardStar task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 4:
					num4 = task.StarInterval;
					goto IL_0087;
				case 2:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0087;
				case 1:
					num = ((task.StarInterval == 0) ? 2 : 4);
					continue;
				case 3:
					{
						int num2 = num3;
						((BattleBuildConf)(((Task)(task)).Agent<DetailBoard>().curData)).AddTeamHpByBoardStar((num2), (task.TeamHpPerStar), (task.StartStar));
						return;
					}
					IL_0087:
					num3 = num4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((91031418));
			goto IL_0035;
		}
	}
}
