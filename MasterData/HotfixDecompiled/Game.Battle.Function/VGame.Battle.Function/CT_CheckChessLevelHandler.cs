namespace VGame.Battle.Function
{
	public class CT_CheckChessLevelHandler : AConditionTaskHandler<CT_CheckChessLevel>
	{
		protected unsafe override bool OnCheck(CT_CheckChessLevel task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0038;
			IL_0038:
			num = 2;
			goto IL_0009;
			IL_0009:
			DetailChess detailChess = default;
			DetailBoard detailBoard = default;
			List<DetailChess> list = default;
			EChessCheckRange eChessCheckRange = default;
			bool flag = default;
			ECheckLogicType logicType = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					detailChess = ((Task)(task)).Agent<DetailChess>();
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailChess != null || detailBoard != null)
					{
						goto IL_0026;
					}
					switch (0)
					{
					default:
						Log.Error((string)("Chess Skill Owner is not chess or board!"));
						return (byte)(0) != 0;
					}
				case 0:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								eChessCheckRange = task.CheckRange;
								num = ((detailChess != null) ? 4 : 0);
								break;
							case 4:
								detailBoard = ((Entity)(detailChess)).GetParent<DetailBoard>();
								goto IL_00e0;
							case 3:
								eChessCheckRange = (EChessCheckRange)(4);
								goto IL_00e0;
							case 0:
								if (eChessCheckRange != (EChessCheckRange)5)
								{
									num = 3;
									break;
								}
								goto IL_00e0;
							case 2:
								{
									((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(detailChess), (EChessCheckRange)((int)eChessCheckRange), (List<DetailChess>)(list));
									List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_018c:
											num = 1;
											while (true)
											{
												switch (num)
												{
												default:
													flag = BattleUtil.ValueCheck((((DetailChess)(enumerator.Current)).Level), (task.Value), (ENumericCmpType)((int)task.CmpType));
													logicType = task.LogicType;
													if (logicType != ECheckLogicType.Any)
													{
														num = 0;
														continue;
													}
													if (flag)
													{
														num = 4;
														continue;
													}
													break;
												case 4:
													return (byte)(1) != 0;
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_012f;
													}
													num = 3;
													continue;
												case 2:
													return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
												case 0:
													if (logicType == (ECheckLogicType)(1) && !flag)
													{
														num = 2;
														continue;
													}
													break;
												}
												goto IL_018c;
												continue;
												end_IL_012f:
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
									num = 3;
									while (true)
									{
										int num2;
										switch (num)
										{
										case 0:
											num2 = 0;
											goto IL_02bb;
										case 2:
											num2 = ((list.Count > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
											goto IL_02bb;
										default:
											num = ((task.LogicType != (ECheckLogicType)(1)) ? 0 : 2);
											break;
										case 1:
											{
												return (byte)result != 0;
											}
											IL_02bb:
											result = num2;
											num = 1;
											break;
										}
									}
								}
								IL_00e0:
								num = 2;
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
				IL_0026:
				num = 0;
			}
			TraceRt.E0((231541925));
			goto IL_0038;
		}
	}
}
