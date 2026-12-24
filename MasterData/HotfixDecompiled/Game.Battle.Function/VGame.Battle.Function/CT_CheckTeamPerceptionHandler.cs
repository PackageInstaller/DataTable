namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckTeamPerceptionHandler : AConditionTaskHandler<CT_CheckTeamPerception>
	{
		protected override bool OnCheck(CT_CheckTeamPerception task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_00c3;
			IL_00c3:
			num = 3;
			goto IL_000b;
			IL_000b:
			BattleBuildConf battleBuildConf = default;
			DetailChess detailChess = default;
			object obj3 = default;
			object obj = default;
			DetailBoard detailBoard = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj2;
				object obj4;
				switch (num)
				{
				case 10:
					num3 = battleBuildConf.TotalPerception;
					goto IL_017c;
				case 2:
					Log.Error((string)("Chess Skill Owner is not chess or board!"));
					return (byte)(0) != 0;
				case 9:
					obj2 = ((Entity)(detailChess)).GetParent<DetailBoard>();
					goto IL_013c;
				case 4:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017c;
				case 5:
					obj2 = null;
					goto IL_013c;
				case 11:
					obj4 = obj3;
					if (obj4 == null)
					{
						obj = obj4;
						num = 8;
						continue;
					}
					goto IL_0155;
				case 8:
					obj4 = ((Task)(task)).Agent<DetailBoard>();
					goto IL_0155;
				case 3:
				{
					DetailChess detailChess2 = ((Task)(task)).Agent<DetailChess>();
					if (detailChess2 == null)
					{
						detailChess = detailChess2;
						num = 5;
					}
					else
					{
						detailChess = detailChess2;
						num = 9;
					}
					continue;
				}
				case 0:
				{
					BattleBuildConf curData = detailBoard.curData;
					if (curData == null)
					{
						battleBuildConf = curData;
						num = 4;
					}
					else
					{
						battleBuildConf = curData;
						num = 10;
					}
					continue;
				}
				case 1:
					detailBoard = (DetailBoard)obj;
					num = ((detailBoard != null) ? 0 : 2);
					continue;
				case 6:
					{
						return BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType));
					}
					IL_013c:
					obj3 = obj2;
					num = 11;
					continue;
					IL_017c:
					num2 = num3;
					num = 6;
					continue;
					IL_0155:
					obj = obj4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((65913253));
			goto IL_00c3;
		}
	}
}
