namespace VGame.UniScript.Impl
{
	[FriendOf(typeof(DetailBoard))]
	public class CT_CheckCharacterRangeChessCntHandler : AConditionTaskHandler<CT_CheckCharacterRangeChessCnt>
	{
		protected unsafe override bool OnCheck(CT_CheckCharacterRangeChessCnt task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<DetailChess> list = default;
				PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
				try
				{
					num = 1;
					DetailBoard detailBoard = default;
					DetailChess detailChess = default;
					while (true)
					{
						switch (num)
						{
						default:
							detailBoard = ((Task)(task)).Agent<DetailBoard>();
							if (detailBoard != null)
							{
								num = 0;
								break;
							}
							num = 2;
							goto IL_0125;
						case 0:
							{
								List<DetailChess>.Enumerator enumerator = detailBoard.ChessData.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00df:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00a7;
												}
												num = 0;
												continue;
											}
											DetailChess current = enumerator.Current;
											((CT_CheckCharacterRangeChessCntHandler)(this)).CalcChess((CT_CheckCharacterRangeChessCnt)(task), (DetailChess)(current), (List<DetailChess>)(list));
											goto IL_00df;
											continue;
											end_IL_00a7:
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
								goto IL_0170;
							}
							IL_0125:
							while (true)
							{
								switch (num)
								{
								case 1:
									((CT_CheckCharacterRangeChessCntHandler)(this)).CalcChess((CT_CheckCharacterRangeChessCnt)(task), (DetailChess)(detailChess), (List<DetailChess>)(list));
									break;
								default:
									detailChess = ((Task)(task)).Agent<DetailChess>();
									if (detailChess != null)
									{
										goto IL_013a;
									}
									break;
								case 0:
									return BattleUtil.ValueCheck((list.Count), (task.Value), (ENumericCmpType)((int)task.CmpType));
								}
								break;
								IL_013a:
								num = 1;
							}
							goto IL_0170;
							IL_0170:
							num = 0;
							goto IL_0125;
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
			TraceRt.E0((311445594));
			goto IL_0023;
		}

		protected unsafe void CalcChess(CT_CheckCharacterRangeChessCnt task, DetailChess chess, List<DetailChess> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_002f;
			IL_002f:
			num = 2;
			goto IL_000c;
			IL_000c:
			List<DetailChess> list = default;
			DetailChess current = default;
			List<DetailChess> list2 = default;
			DetailChess detailChess = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((DetailChess)(chess)).CheckIpid((IPCharacterEnum)((int)task.Ipid)))
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					if (((DetailChess)(chess)).type != (ECellType)(1))
					{
						return;
					}
					num = 3;
					continue;
				case 1:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							((DetailBoard)(((Entity)(chess)).GetParent<DetailBoard>())).GetChessInRange((DetailChess)(chess), (EChessCheckRange)((int)task.CheckRange), (List<DetailChess>)(list));
							List<DetailChess>.Enumerator enumerator = list.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										List<DetailChess> list3;
										DetailChess detailChess2;
										switch (num)
										{
										case 7:
											if (((DetailChess)(current)).Level <= task.LevelMax)
											{
												num = 9;
												continue;
											}
											break;
										case 2:
											list3 = list2;
											detailChess2 = detailChess;
											TraceRt.WS((36408611));
											goto IL_0260;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 8;
												continue;
											}
											return;
										case 6:
											list3 = ret;
											detailChess2 = current;
											if (TraceRt.On)
											{
												detailChess = detailChess2;
												list2 = list3;
												num = 2;
												continue;
											}
											goto IL_0260;
										case 5:
											if (((DetailChess)(current)).Level >= task.LevelMin)
											{
												num = 7;
												continue;
											}
											break;
										case 9:
											if (TeamSaveData.CheckChessAgainstType((((DetailChess)(chess)).Info), (List<EChessTag>)(task.TargetTags)))
											{
												num = 6;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) == ECellType.Feature)
											{
												num = 3;
												continue;
											}
											break;
										case 4:
											if (((DetailChess)(current)).HasCellBuff((ECellBuff)((int)task.BuffType)))
											{
												num = 5;
												continue;
											}
											break;
										case 3:
											if (!ret.Contains(current))
											{
												num = 4;
												continue;
											}
											break;
										case 1:
											{
												list2.Add(detailChess);
												break;
											}
											IL_0260:
											detailChess = detailChess2;
											list2 = list3;
											num = 1;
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
			}
			TraceRt.E0((7853594));
			goto IL_002f;
		}
	}
}
