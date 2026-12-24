namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailChess))]
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckBoardTotalStarHandler : AConditionTaskHandler<CT_CheckBoardTotalStar>
	{
		protected override bool OnCheck(CT_CheckBoardTotalStar task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0025;
			IL_0025:
			num = 0;
			goto IL_000c;
			IL_000c:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			int num2 = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null || detailBoard != null)
					{
						if (detailChess != null)
						{
							num = 1;
							continue;
						}
						goto IL_0079;
					}
					num = 0;
					goto IL_017c;
				case 1:
					detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
					goto IL_0079;
				case 3:
					{
						num2 = detailBoard.curData.BoardStarBonus;
						List<DetailChess>.Enumerator enumerator = ((DetailBoard)(detailBoard)).GetAllChess().GetEnumerator();
						try
						{
							while (true)
							{
								IL_012a:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c8;
										}
										num = 0;
										continue;
									default:
										current = enumerator.Current;
										if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) != (ECellType)(1))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										num2 = ExprUtility.Add((num2), (current.star));
										break;
									}
									goto IL_012a;
									continue;
									end_IL_00c8:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						num = 1;
						goto IL_017c;
					}
					IL_0079:
					num = 3;
					continue;
					IL_017c:
					switch (num)
					{
					default:
						return BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType));
					case 0:
						Log.Error((string)("Chess Skill Owner is not chess or board!"));
						return (byte)(0) != 0;
					}
				}
				break;
			}
			TraceRt.E0((64399197));
			goto IL_0025;
		}
	}
}
