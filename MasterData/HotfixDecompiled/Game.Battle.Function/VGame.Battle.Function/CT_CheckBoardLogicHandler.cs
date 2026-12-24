namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckBoardLogicHandler : AConditionTaskHandler<CT_CheckBoardLogic>
	{
		protected override bool OnCheck(CT_CheckBoardLogic task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0065;
			IL_0065:
			num = 6;
			goto IL_000b;
			IL_000b:
			BattleBuildConf battleBuildConf = default;
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			object obj3 = default;
			object obj2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				object obj;
				object obj4;
				switch (num)
				{
				case 11:
					num3 = battleBuildConf.TotalCost;
					goto IL_0176;
				case 0:
					obj = ((Task)(task)).Agent<DetailBoard>();
					goto IL_014f;
				case 9:
					obj4 = ((Entity)(detailChess)).GetParent<DetailBoard>();
					goto IL_0136;
				case 6:
				{
					DetailChess detailChess2 = ((Task)(task)).Agent<DetailChess>();
					if (detailChess2 == null)
					{
						detailChess = detailChess2;
						num = 7;
					}
					else
					{
						detailChess = detailChess2;
						num = 9;
					}
					continue;
				}
				case 3:
					num3 = 0;
					goto IL_0176;
				case 1:
					detailBoard = (DetailBoard)obj3;
					num = ((detailBoard == null) ? 10 : 2);
					continue;
				case 2:
				{
					BattleBuildConf curData = detailBoard.curData;
					if (curData == null)
					{
						battleBuildConf = curData;
						num = 3;
					}
					else
					{
						battleBuildConf = curData;
						num = 11;
					}
					continue;
				}
				case 7:
					obj4 = null;
					goto IL_0136;
				case 10:
					Log.Error((string)("Chess Skill Owner is not chess or board!"));
					return (byte)(0) != 0;
				case 8:
					obj = obj2;
					if (obj == null)
					{
						obj3 = obj;
						num = 0;
						continue;
					}
					goto IL_014f;
				case 5:
					{
						return BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType));
					}
					IL_0176:
					num2 = num3;
					num = 5;
					continue;
					IL_0136:
					obj2 = obj4;
					num = 8;
					continue;
					IL_014f:
					obj3 = obj;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((431818429));
			goto IL_0065;
		}
	}
}
