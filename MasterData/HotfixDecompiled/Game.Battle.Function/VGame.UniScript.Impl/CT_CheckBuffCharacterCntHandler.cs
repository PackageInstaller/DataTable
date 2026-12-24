namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckBuffCharacterCntHandler : AConditionTaskHandler<CT_CheckBuffCharacterCnt>
	{
		protected override bool OnCheck(CT_CheckBuffCharacterCnt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0047;
			IL_0047:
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
						goto IL_001e;
					}
					num = 1;
					goto IL_017c;
				case 0:
					{
						num2 = 0;
						List<DetailChess>.Enumerator enumerator = detailBoard.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00cd:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (((DetailChess)(current)).HasCellBuff((ECellBuff)((int)task.BuffType)))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										num2 += 1;
										break;
									case 3:
										if (((DetailChess)(current)).CheckIpid((IPCharacterEnum)((int)task.Ipid)))
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (((DetailChess)(current)).type == (ECellType)(1))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_0092;
									}
									goto IL_00cd;
									continue;
									end_IL_0092:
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
						num = 0;
						goto IL_017c;
					}
					IL_017c:
					return num switch
					{
						1 => (byte)(0) != 0, 
						_ => BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType)), 
					};
				}
				break;
				IL_001e:
				num = 0;
			}
			TraceRt.E0((287363650));
			goto IL_0047;
		}
	}
}
