namespace VGame.Battle.Function
{
	public class AT_FeatureAddStarHandler : ASimpleTaskHandler<AT_FeatureAddStar>
	{
		protected unsafe override void OnExecute(AT_FeatureAddStar task)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003c;
			IL_003c:
			num = 2;
			goto IL_0009;
			IL_0009:
			DetailBoard detailBoard = default;
			List<DetailChess> list = default;
			DetailChess current = default;
			FP fP = default;
			List<DetailChess> list3 = default;
			FP fP2 = default;
			DetailChess current2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					detailBoard = ((Task)(task)).Agent<DetailBoard>();
					if (detailBoard != null)
					{
						goto IL_005c;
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
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											((DetailChess)(current)).AddStar((task.AddStar), (EChessCheckRange)(0), (EChessTag)(0), (-1));
											break;
										default:
											if ((fP) > ((task.Threshold)))
											{
												num = 1;
												continue;
											}
											break;
										case 0:
											{
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 2;
												while (true)
												{
													List<DetailChess> list2;
													switch (num)
													{
													case 3:
														break;
													default:
														goto IL_0100;
													case 4:
														list2 = list;
														if (TraceRt.On)
														{
															list3 = list2;
															num = 0;
															continue;
														}
														goto IL_0166;
													case 0:
														list2 = list3;
														TraceRt.WS((7637108));
														goto IL_0166;
													case 1:
														goto end_IL_00b2;
														IL_0166:
														list3 = list2;
														num = 1;
														continue;
													}
													if (!TeamSaveData.CheckChessAgainstType((((DetailChess)(current)).Info), (List<EChessTag>)(task.TargetTags)))
													{
														goto end_IL_0389;
													}
													num = 4;
													continue;
													IL_0100:
													current = enumerator.Current;
													if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) != ECellType.Feature)
													{
														goto end_IL_0389;
													}
													num = 3;
													continue;
													end_IL_00b2:
													break;
												}
												list3.Clear();
												fP = (0);
												((DetailBoard)(detailBoard)).GetChessInRange((DetailChess)(current), (EChessCheckRange)(3), (List<DetailChess>)(list));
												List<DetailChess>.Enumerator enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_031f:
														num = 5;
														while (true)
														{
															switch (num)
															{
															case 3:
																fP2 = (((DetailChess)(current2)).willpower);
																goto IL_0347;
															case 4:
																fP = TSMath.Max((fP), (fP2));
																break;
															case 5:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_01b9;
																}
																num = 2;
																continue;
															case 6:
																fP2 = (((DetailChess)(current2)).perception);
																goto IL_0347;
															case 7:
																fP = (fP) + (fP2);
																break;
															case 8:
																num = ((!task.BTotal) ? 4 : 7);
																continue;
															case 0:
																fP2 = (ExprUtility.Multiply((-1691519837), (0)));
																switch (task.Attribute)
																{
																case EAttributeType.Logic:
																	num = 1;
																	continue;
																case EAttributeType.Perception:
																	num = 6;
																	continue;
																case EAttributeType.Willpower:
																	num = 3;
																	continue;
																}
																goto IL_0347;
															default:
																current2 = enumerator2.Current;
																if (((DetailChess)(current2)).type == (ECellType)(1))
																{
																	num = 0;
																	continue;
																}
																break;
															case 1:
																{
																	fP2 = (((DetailChess)(current2)).logic);
																	goto IL_0347;
																}
																IL_0347:
																num = 8;
																continue;
															}
															goto IL_031f;
															continue;
															end_IL_01b9:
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
												num = 2;
												continue;
											}
											end_IL_0389:
											break;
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
				IL_005c:
				num = 1;
			}
			TraceRt.E0((13969002));
			goto IL_003c;
		}
	}
}
