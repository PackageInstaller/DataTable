namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckCharacterMaxOrMinHandler : AConditionTaskHandler<CT_CheckCharacterMaxOrMin>
	{
		protected unsafe override bool OnCheck(CT_CheckCharacterMaxOrMin task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				DetailBoard detailBoard = ((Task)(task)).Agent<DetailBoard>();
				List<DetailChess> list = default;
				PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
				try
				{
					if (detailBoard != null)
					{
						switch (0)
						{
						}
						((CT_CheckCharacterMaxOrMinHandler)(this)).CollectChess((CT_CheckCharacterMaxOrMin)(task), (DetailBoard)(detailBoard), (List<DetailChess>)(list));
						List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f1:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00ab;
										}
										num = 2;
										continue;
									case 1:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									if (((DetailChess)(enumerator.Current)).CheckIpid((IPCharacterEnum)((int)task.Ipid)))
									{
										num = 1;
										continue;
									}
									goto IL_00f1;
									continue;
									end_IL_00ab:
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
					}
					else
					{
						num = 2;
					}
					DetailChess detailChess = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							detailChess = ((Task)(task)).Agent<DetailChess>();
							num = ((detailChess == null) ? 3 : 4);
							break;
						case 5:
							detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
							((CT_CheckCharacterMaxOrMinHandler)(this)).CollectChess((CT_CheckCharacterMaxOrMin)(task), (DetailBoard)(detailBoard), (List<DetailChess>)(list));
							return list.Contains(detailChess);
						case 4:
							num = (((DetailChess)(detailChess)).CheckIpid((IPCharacterEnum)((int)task.Ipid)) ? 5 : 1);
							break;
						default:
							return (byte)(0) != 0;
						case 1:
							return (byte)(0) != 0;
						case 3:
							return (byte)(0) != 0;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((371496542));
			goto IL_002c;
		}

		protected void CollectChess(CT_CheckCharacterMaxOrMin task, DetailBoard board, List<DetailChess> allChess)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0034;
			IL_0034:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				int num2 = 0;
				bool flag = (byte)(0) != 0;
				List<DetailChess>.Enumerator enumerator = board.ChessData.GetEnumerator();
				try
				{
					List<DetailChess> list4 = default;
					DetailChess detailChess = default;
					DetailChess current = default;
					int num3 = default;
					List<DetailChess> list3 = default;
					List<DetailChess> list2 = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							List<DetailChess> list6;
							DetailChess detailChess2;
							List<DetailChess> list5;
							List<DetailChess> list;
							switch (num)
							{
							case 11:
								num = ((!task.BMax) ? 5 : 14);
								continue;
							case 19:
								list6 = list4;
								detailChess2 = detailChess;
								TraceRt.WS((436299025));
								goto IL_0375;
							case 3:
								list6 = allChess;
								detailChess2 = current;
								if (TraceRt.On)
								{
									detailChess = detailChess2;
									list4 = list6;
									num = 19;
									continue;
								}
								goto IL_0375;
							case 10:
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								num2 = num3;
								list5 = allChess;
								if (TraceRt.On)
								{
									list3 = list5;
									num = 17;
									continue;
								}
								goto IL_033b;
							case 13:
								if (((DetailChess)(current)).HasCellBuff((ECellBuff)((int)task.BuffType)))
								{
									num = 7;
									continue;
								}
								break;
							case 12:
								num3 = ((DetailChess)(current)).logic;
								goto IL_01bd;
							case 0:
								if (num3 == num2)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								if (((DetailChess)(current)).type == (ECellType)(1))
								{
									num = 13;
									continue;
								}
								break;
							case 9:
								list = list2;
								TraceRt.WS((383849689));
								goto IL_0357;
							case 14:
								if (num3 > num2 || !flag)
								{
									num = 10;
									continue;
								}
								goto IL_0291;
							case 7:
								switch (task.Attribute)
								{
								case EAttributeType.Perception:
									num = 6;
									continue;
								case EAttributeType.Logic:
									num = 12;
									continue;
								case EAttributeType.Willpower:
									num = 1;
									continue;
								}
								goto IL_01bd;
							case 17:
								list5 = list3;
								TraceRt.WS((133218569));
								goto IL_033b;
							case 5:
								if (num3 < num2 || !flag)
								{
									num = 8;
									continue;
								}
								goto IL_0291;
							case 15:
								list4.Add(detailChess);
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 18;
									continue;
								}
								return;
							case 2:
								list2.Clear();
								goto IL_0291;
							case 16:
								list3.Clear();
								goto IL_0291;
							case 6:
								num3 = ((DetailChess)(current)).perception;
								goto IL_01bd;
							case 8:
								flag = (byte)(1) != 0;
								num2 = num3;
								list = allChess;
								if (TraceRt.On)
								{
									list2 = list;
									num = 9;
									continue;
								}
								goto IL_0357;
							case 1:
								{
									num3 = ((DetailChess)(current)).willpower;
									goto IL_01bd;
								}
								IL_01bd:
								num = 11;
								continue;
								IL_033b:
								list3 = list5;
								num = 16;
								continue;
								IL_0291:
								num = 0;
								continue;
								IL_0375:
								detailChess = detailChess2;
								list4 = list6;
								num = 15;
								continue;
								IL_0357:
								list2 = list;
								num = 2;
								continue;
							}
							break;
						}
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
			}
			}
			TraceRt.E0((165786447));
			goto IL_0034;
		}
	}
}
