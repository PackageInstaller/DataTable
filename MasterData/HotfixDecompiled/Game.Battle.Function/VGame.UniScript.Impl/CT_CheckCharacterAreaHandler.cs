namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckCharacterAreaHandler : AConditionTaskHandler<CT_CheckCharacterArea>
	{
		protected override bool OnCheck(CT_CheckCharacterArea task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_006e;
			IL_006e:
			num = 0;
			goto IL_0009;
			IL_0009:
			DetailBoard detailBoard = default;
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailBoard != null)
					{
						goto IL_005c;
					}
					num = 2;
					goto IL_0130;
				case 1:
					{
						List<DetailChess>.Enumerator enumerator = detailBoard.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a1:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_008c;
									}
									DetailChess current = enumerator.Current;
									if (((CT_CheckCharacterAreaHandler)(this)).CheckChess((CT_CheckCharacterArea)(task), (DetailChess)(current)))
									{
										num = 0;
										continue;
									}
									goto IL_00a1;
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
						goto IL_016d;
					}
					IL_016d:
					num = 1;
					goto IL_0130;
					IL_0130:
					while (true)
					{
						switch (num)
						{
						case 1:
							return (byte)(0) != 0;
						case 0:
							return ((CT_CheckCharacterAreaHandler)(this)).CheckChess((CT_CheckCharacterArea)(task), (DetailChess)(detailChess));
						}
						detailChess = ((Task)(task)).Agent<DetailChess>();
						if (detailChess == null)
						{
							break;
						}
						num = 0;
					}
					goto IL_016d;
				}
				break;
				IL_005c:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Multiply((1227255497), (-1691061754))));
			goto IL_006e;
		}

		protected bool CheckChess(CT_CheckCharacterArea task, DetailChess chess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_0107;
			IL_0107:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					if (!((DetailChess)(chess)).CheckIpid((IPCharacterEnum)((int)task.Ipid)))
					{
						goto IL_011e;
					}
					num = 3;
					continue;
				case 6:
					num = (((DetailChess)(chess)).CheckBoardArea((EBoardArea)((int)task.Type)) ? 5 : 2);
					continue;
				case 4:
					if (((DetailChess)(chess)).type == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 1;
						continue;
					}
					goto IL_011e;
				case 3:
					num = (((DetailChess)(chess)).HasCellBuff((ECellBuff)((int)task.BuffType)) ? 6 : 0);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_011e:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((478362145));
			goto IL_0107;
		}
	}
}
