namespace VGame.Battle.Function
{
	public class CT_CheckChessTagHandler : AConditionTaskHandler<CT_CheckChessTag>
	{
		protected unsafe override bool OnCheck(CT_CheckChessTag task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0070;
			IL_0070:
			num = 2;
			goto IL_0009;
			IL_0009:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			List<DetailChess> list = default;
			EChessCheckRange eChessCheckRange = default;
			DetailChess current = default;
			EChessTag eChessTag = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null || detailBoard != null)
					{
						goto IL_001e;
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
						num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (eChessCheckRange != (EChessCheckRange)5)
								{
									num = 1;
									break;
								}
								goto IL_00fe;
							default:
								eChessCheckRange = task.CheckRange;
								num = ((detailChess == null) ? 3 : 2);
								break;
							case 1:
								eChessCheckRange = (EChessCheckRange)ExprUtility.Add((2018297415), (-2018297411));
								goto IL_00fe;
							case 2:
								detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
								goto IL_00fe;
							case 0:
								{
									((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(detailChess), (EChessCheckRange)((int)eChessCheckRange), (List<DetailChess>)(list));
									int num2 = ExprUtility.Multiply((-1691519837), (0));
									List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											switch (0)
											{
											default:
												if (!enumerator.MoveNext())
												{
													break;
												}
												num = 1;
												while (true)
												{
													switch (num)
													{
													default:
														current = enumerator.Current;
														if (((DetailChess)(current)).HasCellBuff((ECellBuff)((int)task.Buff)))
														{
															goto IL_015c;
														}
														break;
													case 0:
													{
														List<CChessTag>.Enumerator enumerator2 = ((CChess)(((DetailChess)(current)).GetCfg())).Tags.GetEnumerator();
														try
														{
															while (true)
															{
																IL_01e3:
																num = 2;
																while (true)
																{
																	switch (num)
																	{
																	case 0:
																		if (task.Tag != eChessTag)
																		{
																			break;
																		}
																		goto IL_01f7;
																	case 2:
																		if (!enumerator2.MoveNext())
																		{
																			goto end_IL_01be;
																		}
																		num = 1;
																		continue;
																	default:
																		eChessTag = ((CChessTag)(enumerator2.Current)).Tag;
																		if (task.Tag != EChessTag.AllTag)
																		{
																			num = 0;
																			continue;
																		}
																		goto IL_01f7;
																	case 3:
																		{
																			num2 = ExprUtility.Add((num2), (1));
																			break;
																		}
																		IL_01f7:
																		num = 3;
																		continue;
																	}
																	goto IL_01e3;
																	continue;
																	end_IL_01be:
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
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
													IL_015c:
													num = 0;
												}
												continue;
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
								IL_00fe:
								num = 0;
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
				IL_001e:
				num = 1;
			}
			TraceRt.E0((192937281));
			goto IL_0070;
		}
	}
}
