namespace VGame.Battle.Function
{
	public class AT_FeatureAddStarIntervalHandler : ASimpleTaskHandler<AT_FeatureAddStarInterval>
	{
		protected unsafe override void OnExecute(AT_FeatureAddStarInterval task)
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
			List<DetailChess> list = default;
			int num2 = default;
			FP fP = default;
			DetailChess current = default;
			List<DetailChess> list3 = default;
			FP fP2 = default;
			DetailChess current2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailBoard != null)
					{
						goto IL_0065;
					}
					return;
				case 1:
				{
					PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list)));
					try
					{
						switch (0)
						{
						default:
						{
							List<DetailChess>.Enumerator enumerator = ((DetailBoard)(detailBoard)).GetAllChess().GetEnumerator();
							try
							{
								while (true)
								{
									num = 2;
									while (true)
									{
										List<DetailChess>.Enumerator enumerator2;
										switch (num)
										{
										default:
											num2 = ExprUtility.Multiply((TSMath.FloorToInt(((fP) / ((task.Interval))))), (task.AddStar));
											if (task.MaxAddStar > 0)
											{
												num = 3;
												continue;
											}
											goto IL_0520;
										case 2:
											if (!enumerator.MoveNext())
											{
												return;
											}
											num = 4;
											while (true)
											{
												switch (num)
												{
												case 1:
													goto IL_0129;
												case 3:
													goto IL_014c;
												case 0:
													goto IL_016e;
												case 2:
													goto IL_0184;
												case 5:
													goto IL_0199;
												}
												current = enumerator.Current;
												if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) != ECellType.Feature)
												{
													break;
												}
												num = 1;
												continue;
												IL_0199:
												((DetailBoard)(detailBoard)).GetAllLinkedChess((DetailChess)(current), (List<DetailChess>)(list));
												bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
												enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0248:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_01d1;
																}
																num = 1;
																continue;
															case 2:
																flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																goto end_IL_01d1;
															}
															if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(enumerator2.Current)).type)) == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
															{
																num = 2;
																continue;
															}
															goto IL_0248;
															continue;
															end_IL_01d1:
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
												if (flag)
												{
													break;
												}
												goto IL_02df;
												IL_0129:
												if (!TeamSaveData.CheckChessAgainstType((((DetailChess)(current)).Info), (List<EChessTag>)(task.TargetTags)))
												{
													break;
												}
												num = 3;
												continue;
												IL_0184:
												if (task.BOnlyUnlinkedToCharacter)
												{
													num = 5;
													continue;
												}
												goto IL_02df;
												IL_00fa:
												num = 2;
												continue;
												IL_02df:
												num = 1;
												goto IL_0295;
												IL_016e:
												if (!((DetailChess)(current)).IsOnBuffCell())
												{
													break;
												}
												goto IL_00fa;
												IL_014c:
												if (task.BOnlyOnBuffCell)
												{
													num = 0;
													continue;
												}
												goto IL_00fa;
											}
											break;
										case 3:
											num2 = Math.Min(num2, task.MaxAddStar);
											goto IL_0520;
										case 0:
											{
												((DetailChess)(current)).AddStar((num2), (EChessCheckRange)(ExprUtility.Multiply((-1691519837), (0))), (EChessTag)(ExprUtility.Multiply((-1691519837), (0))), (-1));
												break;
											}
											IL_0520:
											num = 0;
											continue;
											IL_0295:
											while (true)
											{
												List<DetailChess> list2;
												switch (num)
												{
												case 2:
													list2 = list3;
													TraceRt.WS((ExprUtility.Multiply((-128591881), (1318615163))));
													goto IL_02f3;
												default:
													list2 = list;
													if (TraceRt.On)
													{
														list3 = list2;
														num = 2;
														continue;
													}
													goto IL_02f3;
												case 0:
													break;
													IL_02f3:
													list3 = list2;
													num = 0;
													continue;
												}
												break;
											}
											list3.Clear();
											fP = (0);
											((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(current), (EChessCheckRange)((int)task.CheckRange), (List<DetailChess>)(list));
											enumerator2 = list.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0462:
													num = 8;
													while (true)
													{
														switch (num)
														{
														case 1:
															fP2 = (((DetailChess)(current2)).willpower);
															goto IL_0397;
														case 5:
															fP2 = (0);
															switch (task.Attribute)
															{
															case EAttributeType.Willpower:
																num = 1;
																continue;
															case EAttributeType.Perception:
																num = 6;
																continue;
															case EAttributeType.Logic:
																num = 2;
																continue;
															}
															goto IL_0397;
														case 6:
															fP2 = (((DetailChess)(current2)).perception);
															goto IL_0397;
														case 4:
															fP = TSMath.Max((fP), (fP2));
															break;
														case 8:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_0344;
															}
															num = 0;
															continue;
														case 2:
															fP2 = (((DetailChess)(current2)).logic);
															goto IL_0397;
														case 7:
															fP = (fP) + (fP2);
															break;
														default:
															current2 = enumerator2.Current;
															if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current2)).type)) == (ECellType)(1))
															{
																num = 5;
																continue;
															}
															break;
														case 3:
															{
																num = (task.BTotal ? 7 : 4);
																continue;
															}
															IL_0397:
															num = 3;
															continue;
														}
														goto IL_0462;
														continue;
														end_IL_0344:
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
				IL_0065:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Xor((-251402945), (-190595037))));
			goto IL_006e;
		}
	}
}
