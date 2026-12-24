namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailBoard))]
	[FriendOf(typeof(DetailChess))]
	public class CT_CheckBuffChessValueCheckHandler : AConditionTaskHandler<CT_CheckBuffChessValueCheck>
	{
		protected override bool OnCheck(CT_CheckBuffChessValueCheck task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 2;
			goto IL_0009;
			IL_0009:
			DetailBoard detailBoard = default;
			int num2 = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailBoard != null)
					{
						goto IL_0030;
					}
					num = 0;
					goto IL_0271;
				case 1:
					{
						num2 = 0;
						List<DetailChess>.Enumerator enumerator = detailBoard.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00fc:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 5:
										num2 = Math.Max(num2, ((DetailChess)(current)).Level);
										break;
									case 9:
										num2 = ExprUtility.Add((num2), (current.star));
										break;
									case 3:
										if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) != (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 6;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_008c;
									default:
										current = enumerator.Current;
										if (((DetailChess)(current)).CheckBoardArea((EBoardArea)((int)task.CheckRange)))
										{
											num = 7;
											continue;
										}
										break;
									case 8:
										num2 = ExprUtility.Add((num2), (1));
										break;
									case 1:
										num2 = Math.Max(num2, current.star);
										break;
									case 6:
										switch (task.CheckType)
										{
										case EChessCheckType.TotalLevel:
											num = 0;
											continue;
										case EChessCheckType.TotalStar:
											num = 9;
											continue;
										case EChessCheckType.MaxStar:
											num = 1;
											continue;
										case EChessCheckType.MaxLevel:
											num = 5;
											continue;
										case EChessCheckType.Cnt:
											num = 8;
											continue;
										}
										break;
									case 7:
										if (((DetailChess)(current)).HasCellBuff((ECellBuff)((int)task.BuffType)))
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										num2 += ((DetailChess)(current)).Level;
										break;
									}
									goto IL_00fc;
									continue;
									end_IL_008c:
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
						goto IL_0271;
					}
					IL_0271:
					return num switch
					{
						0 => (byte)(0) != 0, 
						_ => BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType)), 
					};
				}
				break;
				IL_0030:
				num = 1;
			}
			TraceRt.E0((143801542));
			goto IL_001e;
		}
	}
}
