namespace VGame.Battle.Function
{
	public class CT_CheckCharacterChessNumericHandler : AConditionTaskHandler<CT_CheckCharacterChessNumeric>
	{
		protected unsafe override bool OnCheck(CT_CheckCharacterChessNumeric task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 1;
			goto IL_0009;
			IL_0009:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			List<DetailChess> list = default;
			EChessCheckRange eChessCheckRange = default;
			DetailChess current = default;
			bool flag = default;
			ECheckLogicType logicType = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null || detailBoard != null)
					{
						goto IL_0030;
					}
					switch (0)
					{
					default:
						Log.Error((string)("Chess Skill Owner is not chess or board!"));
						return (byte)(0) != 0;
					}
				case 2:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (eChessCheckRange != (EChessCheckRange)5)
								{
									num = 2;
									break;
								}
								goto IL_00cb;
							default:
								eChessCheckRange = task.CheckRange;
								num = ((detailChess != null) ? 1 : 4);
								break;
							case 1:
								detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
								goto IL_00cb;
							case 2:
								eChessCheckRange = (EChessCheckRange)(4);
								goto IL_00cb;
							case 3:
								{
									((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(detailChess), (EChessCheckRange)((int)eChessCheckRange), (List<DetailChess>)(list));
									int num2 = 0;
									List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01db:
											num = 0;
											while (true)
											{
												switch (num)
												{
												default:
													current = enumerator.Current;
													if (((DetailChess)(current)).type == (ECellType)(1))
													{
														num = 2;
														continue;
													}
													break;
												case 6:
													return (byte)(0) != 0;
												case 4:
													num2 += ExprUtility.Xor((-2097817526), (-2097817525));
													break;
												case 3:
													return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
												case 2:
													flag = ((CT_CheckCharacterChessNumericHandler)(this)).CheckNumeric((DetailChess)(current), (CT_CheckCharacterChessNumeric)(task));
													logicType = task.LogicType;
													if (logicType == ECheckLogicType.Any)
													{
														if (flag)
														{
															num = 3;
															continue;
														}
														goto IL_024c;
													}
													num = 1;
													continue;
												case 1:
													if (logicType == (ECheckLogicType)ExprUtility.Xor((-2097817526), (-2097817525)) && !flag)
													{
														num = 6;
														continue;
													}
													goto IL_024c;
												case 0:
													{
														if (enumerator.MoveNext())
														{
															num = 5;
															continue;
														}
														goto end_IL_0139;
													}
													IL_024c:
													num = 4;
													continue;
												}
												goto IL_01db;
												continue;
												end_IL_0139:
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
									while (true)
									{
										int num3;
										switch (num)
										{
										case 0:
											num3 = ExprUtility.Multiply((-1691519837), (0));
											goto IL_031f;
										default:
											num = ((task.LogicType == (ECheckLogicType)(1)) ? 2 : 0);
											break;
										case 2:
											num3 = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
											goto IL_031f;
										case 3:
											{
												return (byte)result != 0;
											}
											IL_031f:
											result = num3;
											num = 3;
											break;
										}
									}
								}
								IL_00cb:
								num = 3;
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
				IL_0030:
				num = 2;
			}
			TraceRt.E0((53983841));
			goto IL_001e;
		}

		protected bool CheckNumeric(DetailChess chess, CT_CheckCharacterChessNumeric task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_006b;
			IL_006b:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					return BattleUtil.NumericCheck((NumericComponent)(((Entity)(chess)).GetComponent<NumericComponent>()), (ENumericId)((int)task.Nid), ((task.Value)), (ENumericCmpType)((int)task.CmpType));
				case 3:
					num = ((chess == null) ? 1 : 2);
					continue;
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((446726261));
			goto IL_006b;
		}
	}
}
