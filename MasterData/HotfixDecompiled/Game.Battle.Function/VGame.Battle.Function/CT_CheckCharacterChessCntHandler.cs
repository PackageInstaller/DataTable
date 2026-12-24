namespace VGame.Battle.Function
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckCharacterChessCntHandler : AConditionTaskHandler<CT_CheckCharacterChessCnt>
	{
		protected unsafe override bool OnCheck(CT_CheckCharacterChessCnt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0076;
			IL_0076:
			num = 2;
			goto IL_0009;
			IL_0009:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			List<DetailChess> list = default;
			EChessCheckRange eChessCheckRange = default;
			DetailChess current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null || detailBoard != null)
					{
						goto IL_003d;
					}
					switch (0)
					{
					default:
						Log.Error((string)("Chess Skill Owner is not chess or board!"));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				case 1:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 4:
								detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
								goto IL_0109;
							case 0:
								if (eChessCheckRange != (EChessCheckRange)5)
								{
									num = 2;
									break;
								}
								goto IL_0109;
							case 2:
								eChessCheckRange = (EChessCheckRange)(4);
								goto IL_0109;
							default:
								eChessCheckRange = task.CheckRange;
								num = ((detailChess == null) ? 0 : 4);
								break;
							case 1:
								{
									((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(detailChess), (EChessCheckRange)((int)eChessCheckRange), (List<DetailChess>)(list));
									int num2 = 0;
									List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0207:
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 2:
													if (!task.IpList.Contains(((DetailChess)(current)).GetIpid()))
													{
														break;
													}
													goto IL_01ef;
												case 1:
													if (((DetailChess)(current)).type == (ECellType)6)
													{
														num = 8;
														continue;
													}
													break;
												case 0:
													num2 += 1;
													break;
												default:
													current = enumerator.Current;
													num = ((((DetailChess)(current)).type != (ECellType)(1)) ? 1 : 6);
													continue;
												case 5:
													num2 += 1;
													break;
												case 7:
													if (CT_CheckCharacterChessCntHandler.CountsMercenary((CT_CheckCharacterChessCnt)(task), (DetailChess)(detailChess), (DetailBoard)(detailBoard)))
													{
														num = 5;
														continue;
													}
													break;
												case 6:
													if (task.IpList.Count != 0)
													{
														num = 2;
														continue;
													}
													goto IL_01ef;
												case 8:
													if (task.IpList.Count == 0)
													{
														num = 7;
														continue;
													}
													break;
												case 3:
													{
														if (enumerator.MoveNext())
														{
															num = 4;
															continue;
														}
														goto end_IL_013f;
													}
													IL_01ef:
													num = 0;
													continue;
												}
												goto IL_0207;
												continue;
												end_IL_013f:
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
									return 0 switch
									{
										_ => BattleUtil.ValueCheck((num2), (task.Value), (ENumericCmpType)((int)task.CmpType)), 
									};
								}
								IL_0109:
								num = 1;
								break;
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
				break;
				IL_003d:
				num = 1;
			}
			TraceRt.E0((78890673));
			goto IL_0076;
		}

		private static bool CountsMercenary(CT_CheckCharacterChessCnt task, DetailChess chess, DetailBoard board)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_0008;
			}
			goto IL_00fb;
			IL_00fb:
			num = 1;
			goto IL_0008;
			IL_0008:
			int current = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 4:
					num = ((((DetailChess)(chess)).type != ECellType.Feature) ? 5 : 3);
					continue;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return task.CheckRange == (EChessCheckRange)2;
				case 3:
					if (task.CheckRange != (EChessCheckRange)3)
					{
						num = 0;
						continue;
					}
					goto IL_0081;
				case 6:
					return (byte)(1) != 0;
				case 0:
					if (task.CheckRange != (EChessCheckRange)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 1:
					num = ((chess != null) ? 4 : 7);
					continue;
				case 7:
					num = ((task.CheckRange != (EChessCheckRange)ExprUtility.Add((2018297415), (-2018297411))) ? 10 : 8);
					continue;
				case 8:
					{
						List<int>.Enumerator enumerator = ((CBoard)(((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).Get((board.boardID)))).BoardFeatures.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0243:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 3:
										return (byte)(1) != 0;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01b5;
									default:
										current = enumerator.Current;
										if (current != 0)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										if (((CFeature)(((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).Get((current)))).ConditionList.Contains(task))
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0243;
									continue;
									end_IL_01b5:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_0081:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((335422746));
			goto IL_00fb;
		}
	}
}
