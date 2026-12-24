namespace VGame.Battle.Function
{
	[FriendOf(typeof(TeamPresetComponent))]
	[FriendOf(typeof(DetailChess))]
	[FriendOf(typeof(DetailBoard))]
	public static class TeamPresetComponentSystem
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public struct CompareNumericSkillLogic : IComparer<CNumericSkill>
		{
			public int Compare(CNumericSkill a, CNumericSkill b)
			{
				return ((CNumericSkill)(a)).UnlockValue.CompareTo(((CNumericSkill)(b)).UnlockValue);
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct CompareFeatureRarity : IComparer<int>
		{
			public int Compare(int a, int b)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0034;
				IL_0034:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
				{
					CFeature cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((a));
					return ((CFeature)(((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((b)))).Rarity.CompareTo(((CFeature)(cFeature)).Rarity);
				}
				}
				TraceRt.E2((382976587), (a), (b));
				goto IL_0034;
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_TeamPresetComponent_AwakeSystem : AwakeSystem<TeamPresetComponent>
		{
			protected override void Awake(TeamPresetComponent self)
			{
				TeamPresetComponentSystem.Awake((TeamPresetComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_TeamPresetComponent_DestroySystem : DestroySystem<TeamPresetComponent>
		{
			protected override void Destroy(TeamPresetComponent self)
			{
				TeamPresetComponentSystem.Destroy((TeamPresetComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this TeamPresetComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0064;
			IL_0064:
			num = 2;
			goto IL_0008;
			IL_0008:
			DetailBoard detailBoard = default;
			TeamPresetComponent teamPresetComponent = default;
			while (true)
			{
				TeamPresetComponent teamPresetComponent2;
				DetailBoard detailBoard2;
				switch (num)
				{
				case 2:
					teamPresetComponent2 = self;
					detailBoard2 = ((Entity)(self)).AddChild<DetailBoard>((((byte)(0))) != 0);
					if (TraceRt.On)
					{
						detailBoard = detailBoard2;
						teamPresetComponent = teamPresetComponent2;
						num = 0;
						continue;
					}
					goto IL_0092;
				case 0:
					teamPresetComponent2 = teamPresetComponent;
					detailBoard2 = detailBoard;
					TraceRt.WO((detailBoard2), (667551455 ^ 0x3121B063));
					goto IL_0092;
				case 1:
					{
						teamPresetComponent.boardEntity = detailBoard;
						((TeamPresetComponent)(self)).FreshCfgConfig();
						return;
					}
					IL_0092:
					detailBoard = detailBoard2;
					teamPresetComponent = teamPresetComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((172828848));
			goto IL_0064;
		}

		[EntitySystem]
		private static void Destroy(this TeamPresetComponent self)
		{
		}

		public static void BuildBoardData(this TeamPresetComponent self, BattleBuildConf BattleConf, BoardData data, TeamExtraBuildData extraData, List<ChessBuildResult> chessResults)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamPresetComponent)(self)).Build((BattleBuildConf)(BattleConf), (TeamSaveData)(data.parent), (BoardData)(data), (TeamExtraBuildData)(extraData), (List<ChessBuildResult>)(chessResults));
				return;
			}
			TraceRt.E0((310976415));
			goto IL_0040;
		}

		public static void GetAllCharactersInBattleConf(this BattleBuildConf self, List<int> CharacterIdList, bool bClear, bool bHasBackUp = false)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E2((0x6FF2BBE2 ^ 1916688699), (bClear ? 1 : 0), (bHasBackUp ? 1 : 0));
			}
			try
			{
				int num;
				if (bClear)
				{
					num = 3;
					goto IL_0047;
				}
				goto IL_0090;
				IL_0090:
				num = 1;
				goto IL_0047;
				IL_0047:
				List<int> list5 = default;
				BattleCharacterConf current = default;
				int num3 = default;
				List<int> list2 = default;
				BattleCharacterConf current2 = default;
				List<int> list4 = default;
				int num5 = default;
				while (true)
				{
					List<int> list6;
					switch (num)
					{
					case 0:
						break;
					case 2:
						list6 = list5;
						TraceRt.WS((83784668));
						goto IL_00aa;
					default:
						list6 = CharacterIdList;
						if (TraceRt.On)
						{
							list5 = list6;
							num = 2;
							continue;
						}
						goto IL_00aa;
					case 1:
						{
							List<BattleCharacterConf>.Enumerator enumerator = self.CharacterConfs.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0114:
									num = 2;
									while (true)
									{
										List<int> list;
										int num2;
										switch (num)
										{
										case 4:
											list = CharacterIdList;
											num2 = ((BattleCharacterConf)(current)).ID;
											if (TraceRt.On)
											{
												num3 = num2;
												list2 = list;
												num = 3;
												continue;
											}
											goto IL_015a;
										case 0:
											list2.Add(num3);
											break;
										case 2:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_00c8;
										case 3:
											list = list2;
											num2 = num3;
											TraceRt.WS((101558778));
											goto IL_015a;
										default:
											{
												current = enumerator.Current;
												if (current != null)
												{
													num = 4;
													continue;
												}
												break;
											}
											IL_015a:
											num3 = num2;
											list2 = list;
											num = 0;
											continue;
										}
										goto IL_0114;
										continue;
										end_IL_00c8:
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
							if (!bHasBackUp)
							{
								return;
							}
							switch (0)
							{
							default:
								enumerator = self.BackUpCharacterConfs.GetEnumerator();
								try
								{
									while (true)
									{
										num = 2;
										while (true)
										{
											List<int> list3;
											int num4;
											switch (num)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 0;
												continue;
											default:
												current2 = enumerator.Current;
												if (current2 != null)
												{
													num = 3;
													continue;
												}
												break;
											case 4:
												list4.Add(num5);
												break;
											case 3:
												list3 = CharacterIdList;
												num4 = ((BattleCharacterConf)(current2)).ID;
												if (TraceRt.On)
												{
													num5 = num4;
													list4 = list3;
													num = 1;
													continue;
												}
												goto IL_0260;
											case 1:
												{
													list3 = list4;
													num4 = num5;
													TraceRt.WS((366379461));
													goto IL_0260;
												}
												IL_0260:
												num5 = num4;
												list4 = list3;
												num = 4;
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
						IL_00aa:
						list5 = list6;
						num = 0;
						continue;
					}
					break;
				}
				list5.Clear();
				goto IL_0090;
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
			}
		}

		public static void GetAllPSkillGraphPathInBattleConf(this BattleBuildConf self, List<int> PSkillGraphIDList, bool bClear)
		{
			if (TraceRt.On)
			{
				switch (0)
				{
				}
				TraceRt.E1((ExprUtility.Add((268493515), (77132573))), (bClear ? 1 : 0));
			}
			try
			{
				int num;
				if (bClear)
				{
					num = 2;
					goto IL_0053;
				}
				goto IL_006c;
				IL_006c:
				num = 1;
				goto IL_0053;
				IL_0053:
				List<int> list9 = default;
				BattleCharacterConf current = default;
				PassiveSkill passiveSkill = default;
				BattleElementConf battleElementConf4 = default;
				BattleElementConf battleElementConf2 = default;
				List<int> list = default;
				int num2 = default;
				PassiveSkill passiveSkill2 = default;
				int num4 = default;
				List<int> list3 = default;
				Variable current2 = default;
				List<int> list8 = default;
				int num9 = default;
				BattleElementConf current3 = default;
				PassiveSkill passiveSkill4 = default;
				Variable current4 = default;
				PassiveSkill passiveSkill3 = default;
				int num7 = default;
				List<int> list6 = default;
				while (true)
				{
					List<int> list10;
					switch (num)
					{
					case 0:
						break;
					default:
						list10 = PSkillGraphIDList;
						if (TraceRt.On)
						{
							list9 = list10;
							num = 3;
							continue;
						}
						goto IL_00ba;
					case 3:
						list10 = list9;
						TraceRt.WS((441221439));
						goto IL_00ba;
					case 1:
						{
							List<BattleCharacterConf>.Enumerator enumerator = self.CharacterConfs.GetEnumerator();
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
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
												current = enumerator.Current;
												if (current != null)
												{
													goto IL_00fb;
												}
												break;
											case 1:
											{
												List<BattleElementConf>.Enumerator enumerator2 = current.SkillList.GetEnumerator();
												try
												{
													while (true)
													{
														switch (0)
														{
														default:
														{
															if (!enumerator2.MoveNext())
															{
																break;
															}
															num = 1;
															while (true)
															{
																BattleElementConf battleElementConf;
																BattleElementConf battleElementConf3;
																List<int> list2;
																int num3;
																switch (num)
																{
																default:
																{
																	battleElementConf = enumerator2.Current;
																	PassiveSkillInfo skill = battleElementConf.skill;
																	passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((skill.skillID), (skill.level));
																	if (passiveSkill != null)
																	{
																		battleElementConf4 = battleElementConf;
																		num = 4;
																		continue;
																	}
																	goto IL_021c;
																}
																case 0:
																	battleElementConf3 = battleElementConf2;
																	list2 = list;
																	num3 = num2;
																	TraceRt.WS((ExprUtility.Multiply((-1371357127), (-1010086121))));
																	goto IL_020a;
																case 4:
																	battleElementConf3 = battleElementConf4;
																	list2 = PSkillGraphIDList;
																	num3 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill)).GraphId)).GraphId;
																	if (TraceRt.On)
																	{
																		num2 = num3;
																		list = list2;
																		battleElementConf2 = battleElementConf3;
																		num = 0;
																		continue;
																	}
																	goto IL_020a;
																case 2:
																	battleElementConf = battleElementConf2;
																	list.Add(num2);
																	goto IL_021c;
																case 3:
																	break;
																	IL_021c:
																	battleElementConf4 = battleElementConf;
																	num = 3;
																	continue;
																	IL_020a:
																	num2 = num3;
																	list = list2;
																	battleElementConf2 = battleElementConf3;
																	num = 2;
																	continue;
																}
																break;
															}
															Dictionary<string, Variable>.ValueCollection.Enumerator enumerator3 = ((BlackboardSource)(battleElementConf4.extraArgs)).variables.Values.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_0297:
																	num = 3;
																	while (true)
																	{
																		List<int> list4;
																		int num5;
																		switch (num)
																		{
																		case 0:
																			list4 = PSkillGraphIDList;
																			num5 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill2)).GraphId)).GraphId;
																			if (TraceRt.On)
																			{
																				num4 = num5;
																				list3 = list4;
																				num = 2;
																				continue;
																			}
																			goto IL_0363;
																		case 3:
																			if (!enumerator3.MoveNext())
																			{
																				goto end_IL_0250;
																			}
																			num = 4;
																			continue;
																		case 2:
																			list4 = list3;
																			num5 = num4;
																			TraceRt.WS((439271416));
																			goto IL_0363;
																		default:
																			current2 = enumerator3.Current;
																			if (current2.isSkillID)
																			{
																				num = 5;
																				continue;
																			}
																			break;
																		case 1:
																			list3.Add(num4);
																			break;
																		case 5:
																			{
																				passiveSkill2 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((Variable<int>)(current2 as Variable<int>)).value), (1));
																				if (passiveSkill2 != null)
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			}
																			IL_0363:
																			num4 = num5;
																			list3 = list4;
																			num = 1;
																			continue;
																		}
																		goto IL_0297;
																		continue;
																		end_IL_0250:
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
																	((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															continue;
														}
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
											IL_00fb:
											num = 1;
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
							switch (0)
							{
							default:
							{
								List<BattleElementConf>.Enumerator enumerator2 = self.TeamPSkillConfs.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										}
										if (!enumerator2.MoveNext())
										{
											return;
										}
										num = 1;
										while (true)
										{
											List<int> list7;
											int num8;
											switch (num)
											{
											case 4:
												list7 = list8;
												num8 = num9;
												TraceRt.WS((ExprUtility.Xor((-963567925), (-590108893))));
												goto IL_058f;
											case 3:
											{
												PassiveSkillInfo skill2 = current3.skill;
												passiveSkill4 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((skill2.skillID), (skill2.level));
												if (passiveSkill4 != null)
												{
													num = 2;
													continue;
												}
												goto IL_050d;
											}
											case 5:
												list8.Add(num9);
												goto IL_050d;
											case 2:
												list7 = PSkillGraphIDList;
												num8 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill4)).GraphId)).GraphId;
												if (TraceRt.On)
												{
													num9 = num8;
													list8 = list7;
													num = 4;
													continue;
												}
												goto IL_058f;
											default:
												current3 = enumerator2.Current;
												if (current3 != null)
												{
													num = 3;
													continue;
												}
												break;
											case 0:
												{
													Dictionary<string, Variable>.ValueCollection.Enumerator enumerator3 = ((BlackboardSource)(current3.extraArgs)).variables.Values.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0685:
															num = 1;
															while (true)
															{
																List<int> list5;
																int num6;
																switch (num)
																{
																default:
																	current4 = enumerator3.Current;
																	if (current4.isSkillID)
																	{
																		num = 4;
																		continue;
																	}
																	break;
																case 5:
																	list5 = PSkillGraphIDList;
																	num6 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill3)).GraphId)).GraphId;
																	if (TraceRt.On)
																	{
																		num7 = num6;
																		list6 = list5;
																		num = 3;
																		continue;
																	}
																	goto IL_06d5;
																case 4:
																	passiveSkill3 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((Variable<int>)(current4 as Variable<int>)).value), (1));
																	if (passiveSkill3 != null)
																	{
																		num = 5;
																		continue;
																	}
																	break;
																case 2:
																	list6.Add(num7);
																	break;
																case 3:
																	list5 = list6;
																	num6 = num7;
																	TraceRt.WS((214071619));
																	goto IL_06d5;
																case 1:
																	{
																		if (enumerator3.MoveNext())
																		{
																			num = 0;
																			continue;
																		}
																		goto end_IL_05c5;
																	}
																	IL_06d5:
																	num7 = num6;
																	list6 = list5;
																	num = 2;
																	continue;
																}
																goto IL_0685;
																continue;
																end_IL_05c5:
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
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													break;
												}
												IL_050d:
												num = 0;
												continue;
												IL_058f:
												num9 = num8;
												list8 = list7;
												num = 5;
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
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						IL_00ba:
						list9 = list10;
						num = 0;
						continue;
					}
					break;
				}
				list9.Clear();
				goto IL_006c;
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
			}
		}

		public unsafe static void Build(this TeamPresetComponent self, BattleBuildConf BattleConf, TeamSaveData saveData, BoardData boardData = null, TeamExtraBuildData extraData = null, List<ChessBuildResult> chessResults = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_0009;
			}
			goto IL_018e;
			IL_018e:
			num = 6;
			goto IL_0009;
			IL_0009:
			BattleBuildConf battleBuildConf2 = default;
			TeamSaveData teamSaveData2 = default;
			int num3 = default;
			BattleBuildConf battleBuildConf4 = default;
			BoardStarTrace starTrace = default;
			DetailChess current = default;
			BattleBuildConf battleBuildConf5 = default;
			int num4 = default;
			CBoard cBoard = default;
			int current2 = default;
			List<TacticInfo> list2 = default;
			TacticInfo tacticInfo2 = default;
			int num54 = default;
			TacticInfo tacticInfo4 = default;
			List<TacticInfo> list46 = default;
			List<BattleElementConf> list6 = default;
			List<BattleCharacterConf> list7 = default;
			object obj = default;
			int num5 = default;
			CChess cChess2 = default;
			CharacterBuildData characterBuildData3 = default;
			BattleCharacterConf battleCharacterConf13 = default;
			BattleCharacterConf battleCharacterConf6 = default;
			int num10 = default;
			List<BattleElementConf> list15 = default;
			List<BattleCharacterConf> list12 = default;
			int num15 = default;
			BattleCharacterConf battleCharacterConf11 = default;
			List<(ENumericId, FP, ENumericPart, bool)> list17 = default;
			BattleCharacterConf battleCharacterConf8 = default;
			int num12 = default;
			List<BattleCharacterConf> list10 = default;
			List<BattleCharacterConf> list8 = default;
			object obj2 = default;
			BattleCharacterConf battleCharacterConf = default;
			int num6 = default;
			List<(ENumericId, FP, ENumericPart, bool)> list3 = default;
			DetailChess current3 = default;
			BattleCharacterConf battleCharacterConf16 = default;
			int num17 = default;
			BattleCharacterConf battleCharacterConf4 = default;
			int num8 = default;
			CharacterBuildData characterBuildData = default;
			BattleCharacterConf battleCharacterConf2 = default;
			DetailChess detailChess5 = default;
			BattleCharacterConf battleCharacterConf21 = default;
			CharacterBuildData characterBuildData8 = default;
			DetailChess detailChess6 = default;
			BattleCharacterConf battleCharacterConf22 = default;
			int num20 = default;
			ChessSaveInfo chessInfo = default;
			BattleCharacterConf battleCharacterConf18 = default;
			int num19 = default;
			DetailChess detailChess2 = default;
			DetailChess detailChess3 = default;
			BattleCharacterConf battleCharacterConf19 = default;
			CharacterBuildData characterBuildData6 = default;
			DetailChess detailChess11 = default;
			BattleCharacterConf battleCharacterConf27 = default;
			int num23 = default;
			DetailChess detailChess9 = default;
			BattleCharacterConf battleCharacterConf25 = default;
			List<BattleElementConf> list20 = default;
			BattleCharacterConf battleCharacterConf29 = default;
			List<BattleCharacterConf> list22 = default;
			DetailChess detailChess14 = default;
			DetailChess detailChess15 = default;
			int num42 = default;
			int num24 = default;
			BattleBuildConf battleBuildConf6 = default;
			BattleCharacterConf battleCharacterConf31 = default;
			int num52 = default;
			List<BattleCharacterConf> list43 = default;
			int num49 = default;
			BattleBuildConf battleBuildConf8 = default;
			int num26 = default;
			Dictionary<int, int> dictionary = default;
			BattleBuildConf battleBuildConf11 = default;
			int num31 = default;
			BattleBuildConf battleBuildConf10 = default;
			int num29 = default;
			int num30 = default;
			DetailChess current6 = default;
			DetailChess current7 = default;
			DetailChess current8 = default;
			List<DetailChess> list23 = default;
			List<DetailChess> list41 = default;
			List<DetailChess> list40 = default;
			List<DetailChess> list37 = default;
			CFeature cFeature = default;
			int current12 = default;
			BattleBuildConf battleBuildConf13 = default;
			int num36 = default;
			FeatureBuildConf featureBuildConf2 = default;
			int num33 = default;
			int num34 = default;
			List<int> list24 = default;
			int num38 = default;
			FeatureBuildConf featureBuildConf4 = default;
			BoardStarTrace.SourceScope? sourceScope2 = default;
			DetailChess current11 = default;
			List<ChessBuildResult> list27 = default;
			DetailChess detailChess17 = default;
			int num40 = default;
			List<DetailChess> list31 = default;
			List<ChessBuildResult> list29 = default;
			ChessBuildResult chessBuildResult2 = default;
			int num43 = default;
			BattleBuildConf battleBuildConf14 = default;
			BattleBuildConf battleBuildConf16 = default;
			int num45 = default;
			DetailChess current14 = default;
			DetailChess current15 = default;
			DetailChess current16 = default;
			List<int> list33 = default;
			int current17 = default;
			int num47 = default;
			List<int> list35 = default;
			DetailChess current18 = default;
			while (true)
			{
				BattleBuildConf battleBuildConf3;
				int num2;
				BattleBuildConf battleBuildConf;
				TeamSaveData teamSaveData;
				switch (num)
				{
				case 9:
					Log.Warning((string)("[TeamPreset] Build skipped: boardData is null"));
					return;
				case 1:
					boardData = ((TeamSaveData)(saveData)).GetCurBoardData((TeamExtraBuildData)(extraData), (BoardData)(null));
					goto IL_0159;
				case 5:
					battleBuildConf2.dataSource = teamSaveData2;
					battleBuildConf3 = BattleConf;
					num2 = boardData.BoardID;
					if (TraceRt.On)
					{
						num3 = num2;
						battleBuildConf4 = battleBuildConf3;
						num = 10;
						continue;
					}
					goto IL_01ca;
				case 6:
					if (extraData == null)
					{
						extraData = new TeamExtraBuildData();
					}
					num = 0;
					continue;
				case 0:
					((BattleBuildConf)(BattleConf)).Clear();
					if (boardData == null && saveData != null)
					{
						num = 1;
						continue;
					}
					goto IL_0159;
				case 4:
					battleBuildConf4.boardID = num3;
					((DetailBoard)(self.boardEntity)).LoadData((BoardData)(boardData), (boardData.BoardID), (TeamExtraBuildData)(extraData), (BattleBuildConf)(BattleConf));
					starTrace = BattleConf.StarTrace;
					if (starTrace != null)
					{
						num = 3;
						continue;
					}
					goto IL_0355;
				case 10:
					battleBuildConf3 = battleBuildConf4;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((420562839), (-170429667))));
					goto IL_01ca;
				case 2:
					battleBuildConf = battleBuildConf2;
					teamSaveData = teamSaveData2;
					TraceRt.WO((teamSaveData), (455023515));
					goto IL_01aa;
				case 7:
					battleBuildConf = BattleConf;
					teamSaveData = saveData;
					if (TraceRt.On)
					{
						teamSaveData2 = teamSaveData;
						battleBuildConf2 = battleBuildConf;
						num = 2;
						continue;
					}
					goto IL_01aa;
				case 3:
					{
						List<DetailChess>.Enumerator enumerator = self.boardEntity.ChessData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0210:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
									{
										CChess cChess = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(current)).ChessID));
										CRarityColor cRarityColor = ((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((ERarityType)((int)((CChess)(cChess)).Rarity));
										((BoardStarTrace)(starTrace)).RegisterCard((((Entity)(current)).Id), (((DetailChess)(current)).ChessID), (current.pos), (current.star), (((CRarityColor)(cRarityColor)).MaxStar));
										break;
									}
									default:
										current = enumerator.Current;
										if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current)).type)) != (ECellType)(1))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01f8;
										}
										num = 2;
										continue;
									}
									goto IL_0210;
									continue;
									end_IL_01f8:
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
						goto IL_0355;
					}
					IL_0159:
					num = ((boardData != null) ? 7 : 9);
					continue;
					IL_01aa:
					teamSaveData2 = teamSaveData;
					battleBuildConf2 = battleBuildConf;
					num = 5;
					continue;
					IL_0355:
					num = 1;
					while (true)
					{
						BattleBuildConf battleBuildConf19;
						int num55;
						switch (num)
						{
						case 2:
							battleBuildConf19 = battleBuildConf5;
							num55 = TraceRt.WI((num4), (278224816));
							goto IL_03ba;
						default:
							cBoard = ((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardData.BoardID));
							battleBuildConf19 = BattleConf;
							num55 = ((CBoard)(cBoard)).MaxMember;
							if (TraceRt.On)
							{
								num4 = num55;
								battleBuildConf5 = battleBuildConf19;
								num = 2;
								break;
							}
							goto IL_03ba;
						case 0:
							{
								battleBuildConf5.boardSize = num4;
								List<int>.Enumerator enumerator2 = boardData.TacticList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_043f:
										num = 3;
										while (true)
										{
											List<TacticInfo> list;
											TacticInfo tacticInfo;
											switch (num)
											{
											default:
												current2 = enumerator2.Current;
												if (((CBoard)(cBoard)).Tactics.Count > current2)
												{
													num = 2;
													continue;
												}
												break;
											case 3:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_03ec;
												}
												num = 0;
												continue;
											case 1:
												list2.Add(tacticInfo2);
												break;
											case 4:
												list = list2;
												tacticInfo = tacticInfo2;
												TraceRt.WS((ExprUtility.Xor((-960798173), (-695496541))));
												goto IL_04bd;
											case 2:
												{
													list = BattleConf.Tactic;
													tacticInfo = new TacticInfo(((CBoard)(cBoard)).Tactics[current2], current2);
													if (TraceRt.On)
													{
														tacticInfo2 = tacticInfo;
														list2 = list;
														num = 4;
														continue;
													}
													goto IL_04bd;
												}
												IL_04bd:
												tacticInfo2 = tacticInfo;
												list2 = list;
												num = 1;
												continue;
											}
											goto IL_043f;
											continue;
											end_IL_03ec:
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
								while (true)
								{
									List<TacticInfo> list45;
									TacticInfo tacticInfo3;
									switch (num)
									{
									case 2:
										num54 += ExprUtility.Xor((-2097817526), (-2097817525));
										goto IL_05ba;
									case 4:
										list45 = BattleConf.BackUpTactic;
										tacticInfo3 = new TacticInfo(((CBoard)(cBoard)).Tactics[num54], num54);
										if (TraceRt.On)
										{
											tacticInfo4 = tacticInfo3;
											list46 = list45;
											num = 6;
											break;
										}
										goto IL_062d;
									case 6:
										list45 = list46;
										tacticInfo3 = tacticInfo4;
										TraceRt.WS((321972490));
										goto IL_062d;
									case 5:
										list46.Add(tacticInfo4);
										goto IL_059f;
									default:
										num54 = 0;
										goto IL_05ba;
									case 7:
										num = ((num54 < ((CBoard)(cBoard)).Tactics.Count) ? 0 : 3);
										break;
									case 0:
										if (!boardData.TacticList.Contains(num54))
										{
											num = 4;
											break;
										}
										goto IL_059f;
									case 3:
										{
											List<DetailChess>.Enumerator enumerator = self.boardEntity.ChessData.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0ccb:
													num = 4;
													while (true)
													{
														List<BattleElementConf> list5;
														List<BattleCharacterConf> list13;
														object obj3;
														BattleCharacterConf battleCharacterConf12;
														CharacterBuildData characterBuildData2;
														List<BattleElementConf> list14;
														List<(ENumericId, FP, ENumericPart, bool)> list16;
														List<BattleCharacterConf> list9;
														int num11;
														BattleCharacterConf battleCharacterConf7;
														BattleCharacterConf battleCharacterConf5;
														int num9;
														List<(ENumericId, FP, ENumericPart, bool)> list4;
														List<BattleCharacterConf> list18;
														object obj4;
														BattleCharacterConf battleCharacterConf15;
														int num16;
														BattleCharacterConf battleCharacterConf3;
														int num7;
														List<BattleCharacterConf> list11;
														int num14;
														BattleCharacterConf battleCharacterConf10;
														BattleCharacterConf battleCharacterConf9;
														int num13;
														BattleCharacterConf battleCharacterConf14;
														CharacterBuildData characterBuildData4;
														switch (num)
														{
														case 7:
															list5 = list6;
															TraceRt.WS((263213855));
															goto IL_0fa7;
														case 18:
															list13 = list7;
															obj3 = obj;
															TraceRt.WS((387514654));
															goto IL_0f05;
														case 4:
															if (!enumerator.MoveNext())
															{
																goto end_IL_065b;
															}
															num = 28;
															continue;
														case 3:
															battleCharacterConf12 = BattleConf.CharacterConfs[num5];
															characterBuildData2 = ((TeamSaveData)(saveData)).GetCharacterVTypeInfo((((CChessInfo)(((CChessLevel)(((CChess)(cChess2)).DefaultLevel)).BaseInfo)).CharacterID), (num5), (TeamExtraBuildData)(extraData));
															if (TraceRt.On)
															{
																characterBuildData3 = characterBuildData2;
																battleCharacterConf13 = battleCharacterConf12;
																num = 27;
																continue;
															}
															goto IL_0e6d;
														case 10:
															battleCharacterConf6.TeamCode = num10;
															list14 = BattleConf.CharacterConfs[num5].SkillList;
															if (TraceRt.On)
															{
																list15 = list14;
																num = 32;
																continue;
															}
															goto IL_0ecb;
														case 42:
															list12[num15] = battleCharacterConf11;
															goto IL_0987;
														case 46:
															list16 = list17;
															TraceRt.WS((315733456));
															goto IL_0ee7;
														case 1:
															list9 = BattleConf.CharacterConfs;
															num11 = num5;
															battleCharacterConf7 = new BattleCharacterConf();
															if (TraceRt.On)
															{
																battleCharacterConf8 = battleCharacterConf7;
																num12 = num11;
																list10 = list9;
																num = 41;
																continue;
															}
															goto IL_0e4b;
														case 21:
															list8.Add((BattleCharacterConf)obj2);
															goto IL_0adf;
														case 13:
															battleCharacterConf5 = battleCharacterConf6;
															num9 = TraceRt.WI((num10), (174559088));
															goto IL_0ead;
														case 44:
															battleCharacterConf.TeamCode = num6;
															list5 = BattleConf.CharacterConfs[num5].SkillList;
															if (TraceRt.On)
															{
																list6 = list5;
																num = 7;
																continue;
															}
															goto IL_0fa7;
														case 23:
															list4 = list3;
															TraceRt.WS((393094606));
															goto IL_0fc3;
														case 34:
															list17.Clear();
															((DetailChess)(current3)).SetChrData((BattleBuildConf)(BattleConf), (BattleCharacterConf)(BattleConf.CharacterConfs[num5]));
															break;
														case 22:
															list18 = list8;
															obj4 = obj2;
															TraceRt.WS((212655460));
															goto IL_0e29;
														case 29:
															battleCharacterConf15 = battleCharacterConf16;
															num16 = TraceRt.WI((num17), (250906047));
															goto IL_0e8d;
														case 45:
															list18 = BattleConf.CharacterConfs;
															obj4 = null;
															if (TraceRt.On)
															{
																obj2 = obj4;
																list8 = list18;
																num = 22;
																continue;
															}
															goto IL_0e29;
														case 30:
															battleCharacterConf16.ChessID = num17;
															battleCharacterConf5 = BattleConf.CharacterConfs[num5];
															num9 = num5;
															if (TraceRt.On)
															{
																num10 = num9;
																battleCharacterConf6 = battleCharacterConf5;
																num = 13;
																continue;
															}
															goto IL_0ead;
														case 38:
															if (BattleConf.CharacterConfs[num5] == null)
															{
																num = 1;
																continue;
															}
															goto IL_09a4;
														case 20:
															list15.Clear();
															list16 = BattleConf.CharacterConfs[num5].NumericChanges;
															if (TraceRt.On)
															{
																list17 = list16;
																num = 46;
																continue;
															}
															goto IL_0ee7;
														case 31:
															battleCharacterConf13.Info = characterBuildData3;
															battleCharacterConf15 = BattleConf.CharacterConfs[num5];
															num16 = ((DetailChess)(current3)).ChessID;
															if (TraceRt.On)
															{
																num17 = num16;
																battleCharacterConf16 = battleCharacterConf15;
																num = 29;
																continue;
															}
															goto IL_0e8d;
														case 47:
															num5 = TSMath.Max((10), (BattleConf.CharacterConfs.Count));
															goto IL_0adf;
														default:
															current3 = enumerator.Current;
															cChess2 = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((((DetailChess)(current3)).ChessID));
															if (cChess2 != null)
															{
																num = 8;
																continue;
															}
															break;
														case 5:
															num5 = TSMath.Max((10), (BattleConf.CharacterConfs.Count));
															goto IL_08f0;
														case 17:
															num = ((num5 > ExprUtility.Multiply((-1691519837), (0))) ? 9 : 5);
															continue;
														case 35:
															list13 = BattleConf.CharacterConfs;
															obj3 = null;
															if (TraceRt.On)
															{
																obj = obj3;
																list7 = list13;
																num = 18;
																continue;
															}
															goto IL_0f05;
														case 14:
															list6.Clear();
															list4 = BattleConf.CharacterConfs[num5].NumericChanges;
															if (TraceRt.On)
															{
																list3 = list4;
																num = 23;
																continue;
															}
															goto IL_0fc3;
														case 36:
															battleCharacterConf3 = battleCharacterConf4;
															num7 = TraceRt.WI((num8), (36879429));
															goto IL_0f69;
														case 6:
															list10[num12] = battleCharacterConf8;
															goto IL_09a4;
														case 25:
															list11 = BattleConf.CharacterConfs;
															num14 = num5;
															battleCharacterConf10 = new BattleCharacterConf();
															if (TraceRt.On)
															{
																battleCharacterConf11 = battleCharacterConf10;
																num15 = num14;
																list12 = list11;
																num = 19;
																continue;
															}
															goto IL_0f27;
														case 37:
															((DetailChess)(current3)).SetData((BattleBuildConf)(BattleConf));
															break;
														case 11:
															battleCharacterConf4.ChessID = num8;
															battleCharacterConf9 = BattleConf.CharacterConfs[num5];
															num13 = num5;
															if (TraceRt.On)
															{
																num6 = num13;
																battleCharacterConf = battleCharacterConf9;
																num = 15;
																continue;
															}
															goto IL_0f89;
														case 32:
															list14 = list15;
															TraceRt.WS((241203767));
															goto IL_0ecb;
														case 26:
															list3.Clear();
															((DetailChess)(current3)).SetChrData((BattleBuildConf)(BattleConf), (BattleCharacterConf)(BattleConf.CharacterConfs[num5]));
															break;
														case 0:
															battleCharacterConf14 = BattleConf.CharacterConfs[num5];
															characterBuildData4 = TeamBuildUtil.GetMercenaryBuildData((((CChessInfo)(((CChessLevel)(((CChess)(cChess2)).DefaultLevel)).BaseInfo)).CharacterID));
															if (TraceRt.On)
															{
																characterBuildData = characterBuildData4;
																battleCharacterConf2 = battleCharacterConf14;
																num = 40;
																continue;
															}
															goto IL_0f49;
														case 40:
															battleCharacterConf14 = battleCharacterConf2;
															characterBuildData4 = characterBuildData;
															TraceRt.WS((68882673));
															goto IL_0f49;
														case 27:
															battleCharacterConf12 = battleCharacterConf13;
															characterBuildData2 = characterBuildData3;
															TraceRt.WS((176674353));
															goto IL_0e6d;
														case 41:
															list9 = list10;
															num11 = num12;
															battleCharacterConf7 = battleCharacterConf8;
															TraceRt.WS((496498800));
															goto IL_0e4b;
														case 9:
															num5 -= 1;
															goto IL_08f0;
														case 19:
															list11 = list12;
															num14 = num15;
															battleCharacterConf10 = battleCharacterConf11;
															TraceRt.WS((210946703));
															goto IL_0f27;
														case 15:
															battleCharacterConf9 = battleCharacterConf;
															num13 = TraceRt.WI((num6), (510634571));
															goto IL_0f89;
														case 12:
															num = ((BattleConf.CharacterConfs.Count > num5) ? 38 : 45);
															continue;
														case 33:
															num = ((BattleConf.CharacterConfs.Count > num5) ? 39 : 35);
															continue;
														case 24:
															battleCharacterConf2.Info = characterBuildData;
															battleCharacterConf3 = BattleConf.CharacterConfs[num5];
															num7 = ((DetailChess)(current3)).ChessID;
															if (TraceRt.On)
															{
																num8 = num7;
																battleCharacterConf4 = battleCharacterConf3;
																num = 36;
																continue;
															}
															goto IL_0f69;
														case 39:
															if (BattleConf.CharacterConfs[num5] == null)
															{
																num = 25;
																continue;
															}
															goto IL_0987;
														case 2:
															list7.Add((BattleCharacterConf)obj);
															goto IL_08f0;
														case 43:
															num = ((num5 <= 0) ? 47 : 16);
															continue;
														case 16:
															num5 -= 1;
															goto IL_0adf;
														case 8:
															{
																num5 = current3.idx;
																switch (((DetailChess)(current3)).type)
																{
																case ECellType.Feature:
																case ECellType.Tactic:
																case ECellType.CharacterFeature:
																	num = 37;
																	continue;
																case ECellType.Character:
																	num = 43;
																	continue;
																case ECellType.FakeCharacter:
																	num = 17;
																	continue;
																}
																break;
															}
															IL_0fc3:
															list3 = list4;
															num = 26;
															continue;
															IL_0fa7:
															list6 = list5;
															num = 14;
															continue;
															IL_0ead:
															num10 = num9;
															battleCharacterConf6 = battleCharacterConf5;
															num = 10;
															continue;
															IL_0adf:
															num = 12;
															continue;
															IL_0f49:
															characterBuildData = characterBuildData4;
															battleCharacterConf2 = battleCharacterConf14;
															num = 24;
															continue;
															IL_0e4b:
															battleCharacterConf8 = battleCharacterConf7;
															num12 = num11;
															list10 = list9;
															num = 6;
															continue;
															IL_0f89:
															num6 = num13;
															battleCharacterConf = battleCharacterConf9;
															num = 44;
															continue;
															IL_0f27:
															battleCharacterConf11 = battleCharacterConf10;
															num15 = num14;
															list12 = list11;
															num = 42;
															continue;
															IL_0f69:
															num8 = num7;
															battleCharacterConf4 = battleCharacterConf3;
															num = 11;
															continue;
															IL_0ee7:
															list17 = list16;
															num = 34;
															continue;
															IL_0987:
															num = 0;
															continue;
															IL_08f0:
															num = 33;
															continue;
															IL_0f05:
															obj = obj3;
															list7 = list13;
															num = 2;
															continue;
															IL_0ecb:
															list15 = list14;
															num = 20;
															continue;
															IL_09a4:
															num = 3;
															continue;
															IL_0e6d:
															characterBuildData3 = characterBuildData2;
															battleCharacterConf13 = battleCharacterConf12;
															num = 31;
															continue;
															IL_0e8d:
															num17 = num16;
															battleCharacterConf16 = battleCharacterConf15;
															num = 30;
															continue;
															IL_0e29:
															obj2 = obj4;
															list8 = list18;
															num = 21;
															continue;
														}
														goto IL_0ccb;
														continue;
														end_IL_065b:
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
											switch (0)
											{
											default:
											{
												int num18 = 1;
												enumerator = self.boardEntity.BacukUpCharacter.GetEnumerator();
												try
												{
													while (true)
													{
														IL_1250:
														num = 15;
														while (true)
														{
															DetailChess detailChess12;
															DetailChess detailChess7;
															BattleCharacterConf battleCharacterConf23;
															int num21;
															DetailChess detailChess4;
															BattleCharacterConf battleCharacterConf20;
															CharacterBuildData characterBuildData7;
															DetailChess detailChess;
															BattleCharacterConf battleCharacterConf17;
															CharacterBuildData characterBuildData5;
															DetailChess detailChess13;
															List<BattleCharacterConf> list21;
															BattleCharacterConf battleCharacterConf28;
															DetailChess detailChess10;
															BattleCharacterConf battleCharacterConf26;
															int num22;
															DetailChess detailChess8;
															BattleCharacterConf battleCharacterConf24;
															List<BattleElementConf> list19;
															switch (num)
															{
															case 2:
																detailChess12 = detailChess5;
																battleCharacterConf21.Info = characterBuildData8;
																goto IL_136c;
															case 4:
																detailChess7 = detailChess6;
																battleCharacterConf23 = battleCharacterConf22;
																num21 = TraceRt.WI((num20), (424246785));
																goto IL_13b0;
															default:
															{
																DetailChess current4 = enumerator.Current;
																chessInfo = current4.ChessInfo;
																CChess cChess3 = ((TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((chessInfo.id));
																battleCharacterConf18 = new BattleCharacterConf();
																num19 = ((CChessInfo)(((CChessLevel)(((CChess)(cChess3)).LevelList[0])).BaseInfo)).CharacterID;
																if (((CChess)(cChess3)).Type == (ECellType)(1))
																{
																	detailChess2 = current4;
																	num = 8;
																}
																else
																{
																	detailChess2 = current4;
																	num = 13;
																}
																continue;
															}
															case 15:
																if (!enumerator.MoveNext())
																{
																	goto end_IL_1045;
																}
																num = 7;
																continue;
															case 9:
																detailChess4 = detailChess5;
																battleCharacterConf20 = battleCharacterConf21;
																characterBuildData7 = characterBuildData8;
																TraceRt.WS((395761353));
																goto IL_135a;
															case 1:
																detailChess = detailChess3;
																battleCharacterConf17 = battleCharacterConf19;
																characterBuildData5 = characterBuildData6;
																TraceRt.WS((160542505));
																goto IL_1328;
															case 5:
																detailChess7 = detailChess11;
																battleCharacterConf27.ChessID = num23;
																battleCharacterConf23 = battleCharacterConf18;
																num21 = -1 * num18;
																if (TraceRt.On)
																{
																	num20 = num21;
																	battleCharacterConf22 = battleCharacterConf23;
																	detailChess6 = detailChess7;
																	num = 4;
																	continue;
																}
																goto IL_13b0;
															case 16:
																detailChess13 = detailChess9;
																battleCharacterConf25.SkillList = list20;
																list21 = BattleConf.BackUpCharacterConfs;
																battleCharacterConf28 = battleCharacterConf18;
																if (TraceRt.On)
																{
																	battleCharacterConf29 = battleCharacterConf28;
																	list22 = list21;
																	detailChess14 = detailChess13;
																	num = 12;
																	continue;
																}
																break;
															case 6:
																detailChess10 = detailChess15;
																battleCharacterConf26 = battleCharacterConf18;
																num22 = chessInfo.id;
																if (TraceRt.On)
																{
																	num23 = num22;
																	battleCharacterConf27 = battleCharacterConf26;
																	detailChess11 = detailChess10;
																	num = 14;
																	continue;
																}
																goto IL_138c;
															case 12:
																detailChess13 = detailChess14;
																list21 = list22;
																battleCharacterConf28 = battleCharacterConf29;
																TraceRt.WS((91810881));
																break;
															case 3:
																detailChess8 = detailChess9;
																battleCharacterConf24 = battleCharacterConf25;
																list19 = list20;
																TraceRt.WO((list19), (424944174));
																goto IL_13d4;
															case 0:
																detailChess12 = detailChess3;
																battleCharacterConf19.Info = characterBuildData6;
																goto IL_136c;
															case 11:
																goto IL_125c;
															case 14:
																detailChess10 = detailChess11;
																battleCharacterConf26 = battleCharacterConf27;
																num22 = TraceRt.WI((num23), (166615065));
																goto IL_138c;
															case 10:
																detailChess8 = detailChess6;
																battleCharacterConf22.TeamCode = num20;
																num18 = ExprUtility.Add((num18), (1));
																battleCharacterConf24 = battleCharacterConf18;
																list19 = new List<BattleElementConf>();
																if (TraceRt.On)
																{
																	list20 = list19;
																	battleCharacterConf25 = battleCharacterConf24;
																	detailChess9 = detailChess8;
																	num = 3;
																	continue;
																}
																goto IL_13d4;
															case 13:
																detailChess4 = detailChess2;
																battleCharacterConf20 = battleCharacterConf18;
																characterBuildData7 = TeamBuildUtil.GetMercenaryBuildData((num19));
																if (TraceRt.On)
																{
																	characterBuildData8 = characterBuildData7;
																	battleCharacterConf21 = battleCharacterConf20;
																	detailChess5 = detailChess4;
																	num = 9;
																	continue;
																}
																goto IL_135a;
															case 8:
																{
																	detailChess = detailChess2;
																	battleCharacterConf17 = battleCharacterConf18;
																	characterBuildData5 = ((TeamSaveData)(saveData)).GetCharacterVTypeInfo((num19), (0), (TeamExtraBuildData)(extraData));
																	if (TraceRt.On)
																	{
																		characterBuildData6 = characterBuildData5;
																		battleCharacterConf19 = battleCharacterConf17;
																		detailChess3 = detailChess;
																		num = 1;
																		continue;
																	}
																	goto IL_1328;
																}
																IL_13b0:
																num20 = num21;
																battleCharacterConf22 = battleCharacterConf23;
																detailChess6 = detailChess7;
																num = 10;
																continue;
																IL_13d4:
																list20 = list19;
																battleCharacterConf25 = battleCharacterConf24;
																detailChess9 = detailChess8;
																num = 16;
																continue;
																IL_138c:
																num23 = num22;
																battleCharacterConf27 = battleCharacterConf26;
																detailChess11 = detailChess10;
																num = 5;
																continue;
																IL_136c:
																detailChess15 = detailChess12;
																num = 6;
																continue;
																IL_1328:
																characterBuildData6 = characterBuildData5;
																battleCharacterConf19 = battleCharacterConf17;
																detailChess3 = detailChess;
																num = 0;
																continue;
																IL_135a:
																characterBuildData8 = characterBuildData7;
																battleCharacterConf21 = battleCharacterConf20;
																detailChess5 = detailChess4;
																num = 2;
																continue;
															}
															battleCharacterConf29 = battleCharacterConf28;
															list22 = list21;
															detailChess14 = detailChess13;
															num = 11;
															continue;
															IL_125c:
															DetailChess detailChess16 = detailChess14;
															list22.Add(battleCharacterConf29);
															((DetailChess)(detailChess16)).SetChrData((BattleBuildConf)(BattleConf), (BattleCharacterConf)(battleCharacterConf18));
															goto IL_1250;
															continue;
															end_IL_1045:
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
												num = 11;
												while (true)
												{
													BattleBuildConf battleBuildConf18;
													int num53;
													BattleCharacterConf battleCharacterConf30;
													int num51;
													List<BattleCharacterConf> list44;
													int num50;
													switch (num)
													{
													default:
														num42 = 0;
														goto IL_152f;
													case 0:
														num = ((num42 < BattleConf.CharacterConfs.Count) ? 2 : 3);
														break;
													case 2:
														num = ((BattleConf.CharacterConfs[num42] == null) ? 7 : 1);
														break;
													case 3:
														((DetailBoard)(self.boardEntity)).CollectFeature();
														((DetailBoard)(self.boardEntity)).BuildBuffCell();
														battleBuildConf18 = BattleConf;
														num53 = 0;
														if (TraceRt.On)
														{
															num24 = num53;
															battleBuildConf6 = battleBuildConf18;
															num = 9;
															break;
														}
														goto IL_1637;
													case 4:
														battleCharacterConf31.TeamCode = num52;
														num42 = ExprUtility.Add((num42), (ExprUtility.Xor((-2097817526), (-2097817525))));
														goto IL_152f;
													case 5:
														battleCharacterConf30 = battleCharacterConf31;
														num51 = TraceRt.WI((num52), (483266362));
														goto IL_1617;
													case 6:
														list44 = list43;
														num50 = num49;
														TraceRt.WS((115924417));
														goto IL_15f7;
													case 9:
														battleBuildConf18 = battleBuildConf6;
														num53 = TraceRt.WI((num24), (ExprUtility.Multiply((1777906267), (728291875))));
														goto IL_1637;
													case 1:
														battleCharacterConf30 = BattleConf.CharacterConfs[num42];
														num51 = num42;
														if (TraceRt.On)
														{
															num52 = num51;
															battleCharacterConf31 = battleCharacterConf30;
															num = 5;
															break;
														}
														goto IL_1617;
													case 7:
														list44 = BattleConf.CharacterConfs;
														num50 = num42;
														if (TraceRt.On)
														{
															num49 = num50;
															list43 = list44;
															num = 6;
															break;
														}
														goto IL_15f7;
													case 10:
														list43.RemoveAt(num49);
														goto IL_152f;
													case 8:
														{
															battleBuildConf6.TotalPerception = num24;
															Dictionary<int, CharacterExtraBuildData>.ValueCollection.Enumerator enumerator3 = extraData.data.Values.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_172e:
																	num = 0;
																	while (true)
																	{
																		BattleBuildConf battleBuildConf7;
																		int num25;
																		int num27;
																		BattleBuildConf battleBuildConf9;
																		int num28;
																		switch (num)
																		{
																		case 4:
																			goto IL_1694;
																		case 3:
																			battleBuildConf7 = battleBuildConf8;
																			num25 = num26;
																			num27 = dictionary.GetValueOrDefault(2);
																			goto IL_175e;
																		default:
																		{
																			CharacterExtraBuildData current5 = enumerator3.Current;
																			int totalPerception = BattleConf.TotalPerception;
																			Dictionary<int, int> attributes = current5.Attributes;
																			if (attributes == null)
																			{
																				dictionary = attributes;
																				num26 = totalPerception;
																				battleBuildConf8 = BattleConf;
																				num = 6;
																			}
																			else
																			{
																				dictionary = attributes;
																				num26 = totalPerception;
																				battleBuildConf8 = BattleConf;
																				num = 3;
																			}
																			continue;
																		}
																		case 5:
																			battleBuildConf9 = battleBuildConf11;
																			num28 = TraceRt.WI((num31), (416289422));
																			break;
																		case 2:
																			battleBuildConf9 = battleBuildConf10;
																			num28 = num29 + num30;
																			if (TraceRt.On)
																			{
																				num31 = num28;
																				battleBuildConf11 = battleBuildConf9;
																				num = 5;
																				continue;
																			}
																			break;
																		case 0:
																			if (enumerator3.MoveNext())
																			{
																				num = 1;
																				continue;
																			}
																			goto end_IL_166f;
																		case 6:
																			{
																				battleBuildConf7 = battleBuildConf8;
																				num25 = num26;
																				num27 = 0;
																				goto IL_175e;
																			}
																			IL_175e:
																			num30 = num27;
																			num29 = num25;
																			battleBuildConf10 = battleBuildConf7;
																			num = 2;
																			continue;
																		}
																		num31 = num28;
																		battleBuildConf11 = battleBuildConf9;
																		num = 4;
																		continue;
																		IL_1694:
																		battleBuildConf11.TotalPerception = num31;
																		goto IL_172e;
																		continue;
																		end_IL_166f:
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
																	((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
																	break;
																}
															}
															switch (0)
															{
															default:
																enumerator = self.boardEntity.ChessData.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_180a:
																		num = 0;
																		while (true)
																		{
																			switch (num)
																			{
																			case 1:
																				((DetailChess)(current6)).BuildCharacter((TeamExtraBuildData)(extraData), (((byte)(1))) != 0);
																				break;
																			case 0:
																				if (!enumerator.MoveNext())
																				{
																					goto end_IL_17f5;
																				}
																				num = 2;
																				continue;
																			default:
																				current6 = enumerator.Current;
																				if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current6)).type)) == (ECellType)(1))
																				{
																					num = 1;
																					continue;
																				}
																				break;
																			}
																			goto IL_180a;
																			continue;
																			end_IL_17f5:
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
																switch (0)
																{
																default:
																	enumerator = self.boardEntity.BacukUpCharacter.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_1930:
																			num = 1;
																			while (true)
																			{
																				switch (num)
																				{
																				case 2:
																					((DetailChess)(current7)).BuildCharacter((TeamExtraBuildData)(extraData), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
																					break;
																				default:
																					current7 = enumerator.Current;
																					if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current7)).type)) == (ECellType)(1))
																					{
																						num = 2;
																						continue;
																					}
																					break;
																				case 1:
																					if (enumerator.MoveNext())
																					{
																						num = 0;
																						continue;
																					}
																					goto end_IL_18e3;
																				}
																				goto IL_1930;
																				continue;
																				end_IL_18e3:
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
																	switch (0)
																	{
																	default:
																		enumerator = self.boardEntity.ChessData.GetEnumerator();
																		try
																		{
																			while (true)
																			{
																				IL_19ec:
																				num = 0;
																				while (true)
																				{
																					switch (num)
																					{
																					case 2:
																						((DetailChess)(current8)).BuildNormal();
																						break;
																					default:
																						current8 = enumerator.Current;
																						if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current8)).type)) != (ECellType)(1))
																						{
																							num = 2;
																							continue;
																						}
																						break;
																					case 0:
																						if (enumerator.MoveNext())
																						{
																							num = 1;
																							continue;
																						}
																						goto end_IL_19d7;
																					}
																					goto IL_19ec;
																					continue;
																					end_IL_19d7:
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
																		switch (0)
																		{
																		default:
																		{
																			bool flag = (byte)(0) != 0;
																			PooledObject<List<DetailChess>> pooledObject = ListPool<DetailChess>.Get(out *(List<DetailChess>*)((UIntPtr)(&list23)));
																			try
																			{
																				num = 3;
																				while (true)
																				{
																					List<DetailChess> list38;
																					List<DetailChess> list39;
																					List<DetailChess> list42;
																					switch (num)
																					{
																					case 5:
																						list41.AddRange(list40);
																						goto IL_1b18;
																					case 0:
																						list37.Clear();
																						list38 = list23;
																						list39 = self.boardEntity.ChessData;
																						if (TraceRt.On)
																						{
																							list40 = list39;
																							list41 = list38;
																							num = 2;
																							continue;
																						}
																						break;
																					case 4:
																						list42 = list37;
																						TraceRt.WS((137021128));
																						goto IL_1b5b;
																					case 2:
																						list38 = list41;
																						list39 = list40;
																						TraceRt.WS((55880332));
																						break;
																					default:
																						list42 = list23;
																						if (TraceRt.On)
																						{
																							list37 = list42;
																							num = 4;
																							continue;
																						}
																						goto IL_1b5b;
																					case 1:
																						{
																							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
																							enumerator2 = BattleConf.FeatureList.GetEnumerator();
																							try
																							{
																								while (true)
																								{
																									switch (0)
																									{
																									default:
																										if (!enumerator2.MoveNext())
																										{
																											break;
																										}
																										num = 4;
																										while (true)
																										{
																											BattleBuildConf battleBuildConf12;
																											int num35;
																											List<int> list25;
																											int num39;
																											FeatureBuildConf featureBuildConf;
																											int num32;
																											FeatureBuildConf featureBuildConf3;
																											int num37;
																											BoardStarTrace.SourceScope? sourceScope3;
																											switch (num)
																											{
																											case 12:
																												if (((CFeature)(cFeature)).Cost != 0)
																												{
																													break;
																												}
																												goto IL_1dc8;
																											case 6:
																												if (!BattleConf.Features[current12].bVaild)
																												{
																													num = 10;
																													continue;
																												}
																												goto IL_1c21;
																											case 5:
																												battleBuildConf12 = battleBuildConf13;
																												num35 = TraceRt.WI((num36), (ExprUtility.Xor((485530386), (400074619))));
																												goto IL_1fde;
																											case 3:
																												featureBuildConf2.bSelected = (byte)num33 != 0;
																												list25 = BattleConf.TacticFeatureDic[((CFeature)(cFeature)).AgainstTag];
																												num39 = current12;
																												if (TraceRt.On)
																												{
																													num34 = num39;
																													list24 = list25;
																													num = 16;
																													continue;
																												}
																												goto IL_1fbe;
																											case 15:
																												featureBuildConf = BattleConf.Features[current12];
																												num32 = ExprUtility.Xor((-2097817526), (-2097817525));
																												if (TraceRt.On)
																												{
																													num33 = num32;
																													featureBuildConf2 = featureBuildConf;
																													num = 11;
																													continue;
																												}
																												goto IL_1f9e;
																											case 13:
																												battleBuildConf13.Cost = num36;
																												flag = (byte)(1) != 0;
																												num = ((starTrace != null) ? 17 : 14);
																												continue;
																											case 10:
																											{
																												List<CConditionTask> list26 = ((CFeature)(cFeature)).ConditionList;
																												featureBuildConf3 = BattleConf.Features[current12];
																												num37 = (BattleConditionEvaluator.EvaulteConditionTaskList((IUniAgent)(self.boardEntity), (List<CConditionTask>)(list26)) ? 1 : 0);
																												if (TraceRt.On)
																												{
																													num38 = num37;
																													featureBuildConf4 = featureBuildConf3;
																													num = 9;
																													continue;
																												}
																												goto IL_1f7e;
																											}
																											case 11:
																												featureBuildConf = featureBuildConf2;
																												num32 = TraceRt.WI((num33), (295426788));
																												goto IL_1f9e;
																											case 16:
																												list25 = list24;
																												num39 = num34;
																												TraceRt.WS((ExprUtility.Add((1618947481), (-1582497203))));
																												goto IL_1fbe;
																											case 1:
																												featureBuildConf4.bVaild = (byte)num38 != 0;
																												if (BattleConf.Features[current12].bVaild)
																												{
																													num = 8;
																													continue;
																												}
																												goto IL_1c21;
																											case 7:
																												if (!BattleConf.Features[current12].bSelected)
																												{
																													num = 19;
																													continue;
																												}
																												break;
																											case 8:
																												flag = (byte)(1) != 0;
																												goto IL_1c21;
																											case 19:
																												if (!boardData.FeatureList.Contains(current12))
																												{
																													num = 12;
																													continue;
																												}
																												goto IL_1dc8;
																											default:
																												current12 = enumerator2.Current;
																												cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current12));
																												if (cFeature != null)
																												{
																													num = 6;
																													continue;
																												}
																												break;
																											case 9:
																												featureBuildConf3 = featureBuildConf4;
																												num37 = TraceRt.WI((num38), (300466293));
																												goto IL_1f7e;
																											case 2:
																												if (BattleConf.Features[current12].bVaild)
																												{
																													num = 7;
																													continue;
																												}
																												break;
																											case 14:
																												sourceScope3 = null;
																												goto IL_1fee;
																											case 17:
																												sourceScope3 = ((BoardStarTrace)(starTrace)).BeginSource((StarSourceKind)(ExprUtility.Xor((-2097817526), (-2097817525))), (current12), (default));
																												goto IL_1fee;
																											case 18:
																												list24.Add(num34);
																												battleBuildConf12 = BattleConf;
																												num35 = battleBuildConf12.Cost + ((CFeature)(cFeature)).Cost;
																												if (TraceRt.On)
																												{
																													num36 = num35;
																													battleBuildConf13 = battleBuildConf12;
																													num = 5;
																													continue;
																												}
																												goto IL_1fde;
																											case 0:
																												if (ExprUtility.Add((BattleConf.Cost), (((CFeature)(cFeature)).Cost)) <= BattleConf.TotalCost)
																												{
																													num = 15;
																													continue;
																												}
																												break;
																											case 20:
																												{
																													BoardStarTrace.SourceScope? sourceScope = sourceScope2;
																													try
																													{
																														num = 1;
																														while (true)
																														{
																															switch (num)
																															{
																															default:
																																if (((CFeature)(cFeature)).BuildATTarget == EATTarget.Board)
																																{
																																	goto IL_2034;
																																}
																																switch (0)
																																{
																																default:
																																	enumerator = self.boardEntity.ChessData.GetEnumerator();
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
																																				num = 0;
																																				while (true)
																																				{
																																					switch (num)
																																					{
																																					default:
																																						current11 = enumerator.Current;
																																						if (TaskExtension.EvaulteConditionTaskList((IUniAgent)(current11), (List<CConditionTask>)(((CFeature)(cFeature)).BuildTargetCT)))
																																						{
																																							goto IL_212d;
																																						}
																																						break;
																																					case 1:
																																					{
																																						List<CActionTask>.Enumerator enumerator4 = ((CFeature)(cFeature)).BuildAT.GetEnumerator();
																																						try
																																						{
																																							while (true)
																																							{
																																								IL_21ba:
																																								num = 0;
																																								while (true)
																																								{
																																									switch (num)
																																									{
																																									case 0:
																																										if (enumerator4.MoveNext())
																																										{
																																											num = 1;
																																											continue;
																																										}
																																										goto end_IL_217a;
																																									}
																																									CActionTask current10 = enumerator4.Current;
																																									TaskExtension.ExecuteActionTask((IUniAgent)(current11), (CActionTask)(current10));
																																									goto IL_21ba;
																																									continue;
																																									end_IL_217a:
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
																																								((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																																								break;
																																							}
																																						}
																																						break;
																																					}
																																					}
																																					break;
																																					IL_212d:
																																					num = 1;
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
																																	break;
																																}
																																break;
																															case 0:
																															{
																																List<CActionTask>.Enumerator enumerator4 = ((CFeature)(cFeature)).BuildAT.GetEnumerator();
																																try
																																{
																																	while (true)
																																	{
																																		IL_2092:
																																		num = 1;
																																		while (true)
																																		{
																																			switch (num)
																																			{
																																			case 1:
																																				if (enumerator4.MoveNext())
																																				{
																																					num = 0;
																																					continue;
																																				}
																																				goto end_IL_2059;
																																			}
																																			CActionTask current9 = enumerator4.Current;
																																			TaskExtension.ExecuteActionTask((IUniAgent)(self.boardEntity), (CActionTask)(current9));
																																			goto IL_2092;
																																			continue;
																																			end_IL_2059:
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
																																		((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																																		break;
																																	}
																																}
																																break;
																															}
																															}
																															break;
																															IL_2034:
																															num = 0;
																														}
																													}
																													finally
																													{
																														num = 1;
																														while (true)
																														{
																															switch (num)
																															{
																															case 0:
																																((IDisposable)sourceScope.GetValueOrDefault()/*cast due to constrained. prefix*/).Dispose();
																																break;
																															default:
																																if (sourceScope.HasValue)
																																{
																																	num = 0;
																																	continue;
																																}
																																break;
																															}
																															break;
																														}
																													}
																													break;
																												}
																												IL_1c21:
																												num = 2;
																												continue;
																												IL_1fee:
																												sourceScope2 = sourceScope3;
																												num = 20;
																												continue;
																												IL_1f9e:
																												num33 = num32;
																												featureBuildConf2 = featureBuildConf;
																												num = 3;
																												continue;
																												IL_1fbe:
																												num34 = num39;
																												list24 = list25;
																												num = 18;
																												continue;
																												IL_1fde:
																												num36 = num35;
																												battleBuildConf13 = battleBuildConf12;
																												num = 13;
																												continue;
																												IL_1f7e:
																												num38 = num37;
																												featureBuildConf4 = featureBuildConf3;
																												num = 1;
																												continue;
																												IL_1dc8:
																												num = 0;
																												continue;
																											}
																											break;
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
																									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																									break;
																								}
																							}
																							num = 4;
																							while (true)
																							{
																								List<ChessBuildResult> list30;
																								List<DetailChess> list32;
																								int num41;
																								switch (num)
																								{
																								case 3:
																									num42 -= 1;
																									goto IL_2426;
																								case 7:
																									list30 = chessResults;
																									if (TraceRt.On)
																									{
																										list27 = list30;
																										num = 10;
																										continue;
																									}
																									goto IL_24cc;
																								case 5:
																									if (((DetailChess)(detailChess17)).FreshStarNum())
																									{
																										num = 2;
																										continue;
																									}
																									goto IL_23e8;
																								case 1:
																									if (num42 >= 0)
																									{
																										num = 9;
																										continue;
																									}
																									if (flag)
																									{
																										break;
																									}
																									if (chessResults != null)
																									{
																										num = 7;
																										continue;
																									}
																									goto IL_25e3;
																								default:
																									num42 = ExprUtility.Subtract((list23.Count), (1));
																									goto IL_2426;
																								case 0:
																									list32 = list23;
																									num41 = num42;
																									if (TraceRt.On)
																									{
																										num40 = num41;
																										list31 = list32;
																										num = 6;
																										continue;
																									}
																									goto IL_24ae;
																								case 9:
																									detailChess17 = list23[num42];
																									num = ((TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(detailChess17)).type)) == (ECellType)(1)) ? 0 : 5);
																									continue;
																								case 6:
																									list32 = list31;
																									num41 = num40;
																									TraceRt.WS((187101773));
																									goto IL_24ae;
																								case 2:
																									flag = (byte)(1) != 0;
																									goto IL_23e8;
																								case 11:
																									list31.RemoveAt(num40);
																									goto IL_23e8;
																								case 10:
																									list30 = list27;
																									TraceRt.WS((ExprUtility.Add((-63446258), (344548887))));
																									goto IL_24cc;
																								case 8:
																									{
																										list27.Clear();
																										enumerator = self.boardEntity.ChessData.GetEnumerator();
																										try
																										{
																											while (true)
																											{
																												IL_2515:
																												num = 0;
																												while (true)
																												{
																													List<ChessBuildResult> list28;
																													ChessBuildResult chessBuildResult;
																													switch (num)
																													{
																													case 1:
																														goto IL_2529;
																													case 2:
																														list28 = list29;
																														chessBuildResult = chessBuildResult2;
																														TraceRt.WS((437396306));
																														break;
																													case 0:
																														if (enumerator.MoveNext())
																														{
																															num = 3;
																															continue;
																														}
																														goto end_IL_24fc;
																													default:
																													{
																														DetailChess current13 = enumerator.Current;
																														list28 = chessResults;
																														chessBuildResult = ((DetailChess)(current13)).GetBuildResult();
																														if (TraceRt.On)
																														{
																															chessBuildResult2 = chessBuildResult;
																															list29 = list28;
																															num = 2;
																															continue;
																														}
																														break;
																													}
																													}
																													chessBuildResult2 = chessBuildResult;
																													list29 = list28;
																													num = 1;
																													continue;
																													IL_2529:
																													list29.Add(chessBuildResult2);
																													goto IL_2515;
																													continue;
																													end_IL_24fc:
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
																										goto IL_25e3;
																									}
																									IL_24cc:
																									list27 = list30;
																									num = 8;
																									continue;
																									IL_23e8:
																									num = 3;
																									continue;
																									IL_24ae:
																									num40 = num41;
																									list31 = list32;
																									num = 11;
																									continue;
																									IL_2426:
																									num = 1;
																									continue;
																									IL_25e3:
																									num = 0;
																									while (true)
																									{
																										BattleBuildConf battleBuildConf17;
																										int num48;
																										switch (num)
																										{
																										default:
																											battleBuildConf17 = BattleConf;
																											num48 = BattleConf.BoardStarBonus;
																											if (TraceRt.On)
																											{
																												num43 = num48;
																												battleBuildConf14 = battleBuildConf17;
																												num = 1;
																												break;
																											}
																											goto IL_262d;
																										case 1:
																											battleBuildConf17 = battleBuildConf14;
																											num48 = TraceRt.WI((num43), (ExprUtility.Xor((14381711), (53054595))));
																											goto IL_262d;
																										case 2:
																											{
																												battleBuildConf14.TotalStar = num43;
																												enumerator = self.boardEntity.ChessData.GetEnumerator();
																												try
																												{
																													while (true)
																													{
																														IL_26c4:
																														num = 0;
																														while (true)
																														{
																															BattleBuildConf battleBuildConf15;
																															int num44;
																															switch (num)
																															{
																															case 3:
																																battleBuildConf15 = battleBuildConf16;
																																num44 = TraceRt.WI((num45), (ExprUtility.Multiply((735496973), (2056877378))));
																																goto IL_2764;
																															default:
																																current14 = enumerator.Current;
																																if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current14)).type)) != (ECellType)(1))
																																{
																																	num = 4;
																																	continue;
																																}
																																break;
																															case 5:
																																battleBuildConf16.TotalStar = num45;
																																if (starTrace != null)
																																{
																																	num = 1;
																																	continue;
																																}
																																break;
																															case 1:
																																((BoardStarTrace)(starTrace)).SetFinalStar((((Entity)(current14)).Id), (current14.star));
																																break;
																															case 0:
																																if (enumerator.MoveNext())
																																{
																																	num = 2;
																																	continue;
																																}
																																goto end_IL_2661;
																															case 4:
																																{
																																	battleBuildConf15 = BattleConf;
																																	num44 = battleBuildConf15.TotalStar + current14.star;
																																	if (TraceRt.On)
																																	{
																																		num45 = num44;
																																		battleBuildConf16 = battleBuildConf15;
																																		num = 3;
																																		continue;
																																	}
																																	goto IL_2764;
																																}
																																IL_2764:
																																num45 = num44;
																																battleBuildConf16 = battleBuildConf15;
																																num = 5;
																																continue;
																															}
																															goto IL_26c4;
																															continue;
																															end_IL_2661:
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
																												switch (0)
																												{
																												default:
																													enumerator = self.boardEntity.ChessData.GetEnumerator();
																													try
																													{
																														while (true)
																														{
																															IL_2809:
																															num = 0;
																															while (true)
																															{
																																switch (num)
																																{
																																case 0:
																																	if (!enumerator.MoveNext())
																																	{
																																		goto end_IL_27d9;
																																	}
																																	num = 1;
																																	continue;
																																case 2:
																																	((DetailChess)(current15)).CalcCharacterNumericSkill();
																																	break;
																																default:
																																	current15 = enumerator.Current;
																																	if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current15)).type)) == (ECellType)(1))
																																	{
																																		num = 2;
																																		continue;
																																	}
																																	break;
																																}
																																goto IL_2809;
																																continue;
																																end_IL_27d9:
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
																													switch (0)
																													{
																													default:
																														enumerator = self.boardEntity.BacukUpCharacter.GetEnumerator();
																														try
																														{
																															while (true)
																															{
																																IL_28cc:
																																num = 1;
																																while (true)
																																{
																																	switch (num)
																																	{
																																	case 1:
																																		if (enumerator.MoveNext())
																																		{
																																			num = 2;
																																			continue;
																																		}
																																		goto end_IL_28b7;
																																	default:
																																		current16 = enumerator.Current;
																																		if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current16)).type)) == (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
																																		{
																																			num = 0;
																																			continue;
																																		}
																																		break;
																																	case 0:
																																		((DetailChess)(current16)).CalcCharacterNumericSkill();
																																		break;
																																	}
																																	goto IL_28cc;
																																	continue;
																																	end_IL_28b7:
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
																															List<int> list36;
																															switch (num)
																															{
																															case 2:
																																list36 = list33;
																																TraceRt.WS((ExprUtility.Add((-602577020), (760931623))));
																																goto IL_29c7;
																															default:
																																list36 = boardData.FeatureList;
																																if (TraceRt.On)
																																{
																																	list33 = list36;
																																	num = 2;
																																	break;
																																}
																																goto IL_29c7;
																															case 0:
																																{
																																	list33.Clear();
																																	enumerator2 = BattleConf.FeatureList.GetEnumerator();
																																	try
																																	{
																																		while (true)
																																		{
																																			IL_2a29:
																																			num = 4;
																																			while (true)
																																			{
																																				List<int> list34;
																																				int num46;
																																				switch (num)
																																				{
																																				case 2:
																																					list34 = boardData.FeatureList;
																																					num46 = current17;
																																					if (TraceRt.On)
																																					{
																																						num47 = num46;
																																						list35 = list34;
																																						num = 0;
																																						continue;
																																					}
																																					goto IL_2b04;
																																				case 4:
																																					if (!enumerator2.MoveNext())
																																					{
																																						goto end_IL_29f2;
																																					}
																																					num = 3;
																																					continue;
																																				case 1:
																																				{
																																					list35.Add(num47);
																																					CFeature cFeature2 = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((current17));
																																					((DetailBoard)(self.boardEntity)).AddFeaturePSkill((CFeature)(cFeature2));
																																					((DetailBoard)(self.boardEntity)).AddFeatureNumeric((CFeature)(cFeature2));
																																					break;
																																				}
																																				default:
																																					current17 = enumerator2.Current;
																																					if (BattleConf.Features[current17].bSelected)
																																					{
																																						num = 2;
																																						continue;
																																					}
																																					break;
																																				case 0:
																																					{
																																						list34 = list35;
																																						num46 = num47;
																																						TraceRt.WS((ExprUtility.Xor((-1479208085), (-1138614301))));
																																						goto IL_2b04;
																																					}
																																					IL_2b04:
																																					num47 = num46;
																																					list35 = list34;
																																					num = 1;
																																					continue;
																																				}
																																				goto IL_2a29;
																																				continue;
																																				end_IL_29f2:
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
																																	switch (0)
																																	{
																																	default:
																																		enumerator = self.boardEntity.ChessData.GetEnumerator();
																																		try
																																		{
																																			while (true)
																																			{
																																				IL_2be9:
																																				num = 0;
																																				while (true)
																																				{
																																					switch (num)
																																					{
																																					case 0:
																																						if (!enumerator.MoveNext())
																																						{
																																							goto end_IL_2b79;
																																						}
																																						num = 1;
																																						continue;
																																					default:
																																						current18 = enumerator.Current;
																																						if (TeamSaveData.GetBackUpSlotType((ECellType)((int)((DetailChess)(current18)).type)) != (ECellType)ExprUtility.Xor((-2097817526), (-2097817525)))
																																						{
																																							num = 2;
																																							continue;
																																						}
																																						break;
																																					case 2:
																																						((DetailChess)(current18)).BuildNumeric();
																																						break;
																																					}
																																					goto IL_2be9;
																																					continue;
																																					end_IL_2b79:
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
																																		switch (0)
																																		{
																																		default:
																																		{
																																			Dictionary<EAgainstTag, List<int>>.ValueCollection.Enumerator enumerator5 = BattleConf.TacticFeatureDic.Values.GetEnumerator();
																																			try
																																			{
																																				while (true)
																																				{
																																					IL_2c74:
																																					num = 0;
																																					while (true)
																																					{
																																						switch (num)
																																						{
																																						case 0:
																																							if (!enumerator5.MoveNext())
																																							{
																																								goto end_IL_2c63;
																																							}
																																							num = 1;
																																							continue;
																																						}
																																						InsertionSort.Sort<int, TeamPresetComponentSystem.CompareFeatureRarity>((IList<int>)(enumerator5.Current));
																																						goto IL_2c74;
																																						continue;
																																						end_IL_2c63:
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
																																					((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
																																					break;
																																				}
																																			}
																																			switch (0)
																																			{
																																			default:
																																				enumerator = self.boardEntity.ChessData.GetEnumerator();
																																				try
																																				{
																																					while (true)
																																					{
																																						num = 1;
																																						while (true)
																																						{
																																							switch (num)
																																							{
																																							case 1:
																																								if (!enumerator.MoveNext())
																																								{
																																									return;
																																								}
																																								num = 0;
																																								continue;
																																							}
																																							break;
																																						}
																																						((DetailChess)(enumerator.Current)).ClearData();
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
																																	}
																																}
																																IL_29c7:
																																list33 = list36;
																																num = 0;
																																break;
																															}
																														}
																													}
																												}
																											}
																											IL_262d:
																											num43 = num48;
																											battleBuildConf14 = battleBuildConf17;
																											num = 2;
																											break;
																										}
																									}
																								}
																								break;
																							}
																							goto IL_1b18;
																						}
																						IL_1b18:
																						num = 1;
																						continue;
																						IL_1b5b:
																						list37 = list42;
																						num = 0;
																						continue;
																					}
																					list40 = list39;
																					list41 = list38;
																					num = 5;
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
																	}
																}
															}
														}
														IL_152f:
														num = 0;
														break;
														IL_15f7:
														num49 = num50;
														list43 = list44;
														num = 10;
														break;
														IL_1617:
														num52 = num51;
														battleCharacterConf31 = battleCharacterConf30;
														num = 4;
														break;
														IL_1637:
														num24 = num53;
														battleBuildConf6 = battleBuildConf18;
														num = 8;
														break;
													}
												}
											}
											}
										}
										IL_05ba:
										num = 7;
										break;
										IL_062d:
										tacticInfo4 = tacticInfo3;
										list46 = list45;
										num = 5;
										break;
										IL_059f:
										num = 2;
										break;
									}
								}
							}
							IL_03ba:
							num4 = num55;
							battleBuildConf5 = battleBuildConf19;
							num = 0;
							break;
						}
					}
					IL_01ca:
					num3 = num2;
					battleBuildConf4 = battleBuildConf3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((424351502));
			goto IL_018e;
		}

		public static void FreshCfgConfig(this TeamPresetComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((TeamPresetComponent)(self)).FreshStyleAndSkill();
				return;
			}
			TraceRt.E0((377667599));
			goto IL_0037;
		}

		public static void FreshStyleAndSkill(this TeamPresetComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0062;
			IL_0062:
			num = 2;
			goto IL_0009;
			IL_0009:
			Dictionary<int, List<int>> dictionary6 = default;
			Dictionary<Vector2_Int, List<CNumericSkill>> dictionary = default;
			Dictionary<int, List<int>> dictionary2 = default;
			int num2 = default;
			List<int> list3 = default;
			List<int> list5 = default;
			int num4 = default;
			Dictionary<Vector2_Int, List<CNumericSkill>> dictionary5 = default;
			Vector2_Int vector2_Int3 = default;
			List<CNumericSkill> list7 = default;
			CCharacterStyle current = default;
			List<CNumericSkill> list10 = default;
			CNumericSkill cNumericSkill2 = default;
			CNumericSkill current2 = default;
			Vector2_Int key = default;
			while (true)
			{
				Dictionary<Vector2_Int, List<CNumericSkill>> dictionary7;
				Dictionary<int, List<int>> dictionary8;
				switch (num)
				{
				case 0:
					dictionary6.Clear();
					dictionary7 = ((TeamPresetComponent)(self)).numericSkillList;
					if (TraceRt.On)
					{
						dictionary = dictionary7;
						num = 1;
						continue;
					}
					goto IL_00eb;
				case 2:
					dictionary8 = ((TeamPresetComponent)(self)).styleList;
					if (TraceRt.On)
					{
						dictionary6 = dictionary8;
						num = 4;
						continue;
					}
					goto IL_00cf;
				case 1:
					dictionary7 = dictionary;
					TraceRt.WS((317861427));
					goto IL_00eb;
				case 4:
					dictionary8 = dictionary6;
					TraceRt.WS((453778668));
					goto IL_00cf;
				case 3:
					{
						dictionary.Clear();
						List<CCharacterStyle> list = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).DataList;
						List<CNumericSkill> list2 = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).DataList;
						List<CCharacterStyle>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01d1:
								num = 2;
								while (true)
								{
									List<int> list8;
									int num5;
									Dictionary<int, List<int>> dictionary3;
									int num3;
									List<int> list4;
									Dictionary<Vector2_Int, List<CNumericSkill>> dictionary4;
									Vector2_Int vector2_Int2;
									List<CNumericSkill> list6;
									switch (num)
									{
									case 3:
										dictionary2[num2] = list3;
										goto IL_01dd;
									case 9:
										list8 = list5;
										num5 = num4;
										TraceRt.WS((ExprUtility.Xor((866104705), (826511663))));
										goto IL_0341;
									case 5:
										dictionary3 = dictionary2;
										num3 = num2;
										list4 = list3;
										TraceRt.WS((212088303));
										goto IL_031f;
									case 6:
										dictionary4 = dictionary5;
										vector2_Int2 = vector2_Int3;
										list6 = list7;
										TraceRt.WS((245699863));
										break;
									case 4:
										dictionary3 = ((TeamPresetComponent)(self)).styleList;
										num3 = ((CCharacterStyle)(current)).ConfigID;
										list4 = new List<int>();
										if (TraceRt.On)
										{
											list3 = list4;
											num2 = num3;
											dictionary2 = dictionary3;
											num = 5;
											continue;
										}
										goto IL_031f;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_014f;
										}
										num = 0;
										continue;
									case 8:
										list8 = ((TeamPresetComponent)(self)).styleList[((CCharacterStyle)(current)).ConfigID];
										num5 = ((CCharacterStyle)(current)).StyleID;
										if (TraceRt.On)
										{
											num4 = num5;
											list5 = list8;
											num = 9;
											continue;
										}
										goto IL_0341;
									case 1:
									{
										list5.Add(num4);
										Vector2_Int vector2_Int = new Vector2_Int(((CCharacterStyle)(current)).ConfigID, ((CCharacterStyle)(current)).StyleID);
										dictionary4 = ((TeamPresetComponent)(self)).numericSkillList;
										vector2_Int2 = vector2_Int;
										list6 = new List<CNumericSkill>();
										if (TraceRt.On)
										{
											list7 = list6;
											vector2_Int3 = vector2_Int2;
											dictionary5 = dictionary4;
											num = 6;
											continue;
										}
										break;
									}
									case 7:
										goto IL_02d0;
									default:
										{
											current = enumerator.Current;
											if (!((TeamPresetComponent)(self)).styleList.ContainsKey(((CCharacterStyle)(current)).ConfigID))
											{
												num = 4;
												continue;
											}
											goto IL_01dd;
										}
										IL_031f:
										list3 = list4;
										num2 = num3;
										dictionary2 = dictionary3;
										num = 3;
										continue;
										IL_0341:
										num4 = num5;
										list5 = list8;
										num = 1;
										continue;
										IL_01dd:
										num = 8;
										continue;
									}
									list7 = list6;
									vector2_Int3 = vector2_Int2;
									dictionary5 = dictionary4;
									num = 7;
									continue;
									IL_02d0:
									dictionary5[vector2_Int3] = list7;
									goto IL_01d1;
									continue;
									end_IL_014f:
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
						switch (0)
						{
						default:
						{
							List<CNumericSkill>.Enumerator enumerator2 = list2.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0476:
									num = 4;
									while (true)
									{
										List<CNumericSkill> list9;
										CNumericSkill cNumericSkill;
										switch (num)
										{
										case 0:
											list9 = list10;
											cNumericSkill = cNumericSkill2;
											TraceRt.WS((26783301));
											goto IL_04af;
										case 4:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_03d0;
											}
											num = 1;
											continue;
										case 3:
											list10.Add(cNumericSkill2);
											break;
										default:
											current2 = enumerator2.Current;
											key = new Vector2_Int(((CNumericSkill)(current2)).VTypeID, ((CNumericSkill)(current2)).StyleID);
											if (((TeamPresetComponent)(self)).numericSkillList.ContainsKey(key))
											{
												num = 2;
												continue;
											}
											break;
										case 2:
											{
												list9 = ((TeamPresetComponent)(self)).numericSkillList[key];
												cNumericSkill = current2;
												if (TraceRt.On)
												{
													cNumericSkill2 = cNumericSkill;
													list10 = list9;
													num = 0;
													continue;
												}
												goto IL_04af;
											}
											IL_04af:
											cNumericSkill2 = cNumericSkill;
											list10 = list9;
											num = 3;
											continue;
										}
										goto IL_0476;
										continue;
										end_IL_03d0:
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
							switch (0)
							{
							default:
							{
								Dictionary<Vector2_Int, List<CNumericSkill>>.KeyCollection.Enumerator enumerator3 = ((TeamPresetComponent)(self)).numericSkillList.Keys.GetEnumerator();
								try
								{
									while (true)
									{
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator3.MoveNext())
												{
													return;
												}
												num = 1;
												continue;
											}
											break;
										}
										Vector2_Int current3 = enumerator3.Current;
										InsertionSort.Sort<CNumericSkill, TeamPresetComponentSystem.CompareNumericSkillLogic>((IList<CNumericSkill>)(((TeamPresetComponent)(self)).numericSkillList[current3]));
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							}
						}
						}
					}
					IL_00eb:
					dictionary = dictionary7;
					num = 3;
					continue;
					IL_00cf:
					dictionary6 = dictionary8;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((267884816));
			goto IL_0062;
		}

		public static void GetUnlockedNumericSkills(this TeamPresetComponent self, int vTypeID, int styleID, int willpower, List<CNumericSkill> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<CNumericSkill> list4 = default;
			List<CNumericSkill> value = default;
			CNumericSkill current = default;
			CNumericSkill cNumericSkill2 = default;
			List<CNumericSkill> list2 = default;
			while (true)
			{
				List<CNumericSkill> list3;
				switch (num)
				{
				case 4:
					list4.Clear();
					if (!((TeamPresetComponent)(self)).numericSkillList.TryGetValue(new Vector2_Int(vTypeID, styleID), out value))
					{
						return;
					}
					num = 2;
					continue;
				case 0:
					list3 = list4;
					TraceRt.WS((258605859));
					goto IL_00b9;
				case 1:
					list3 = ret;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 0;
						continue;
					}
					goto IL_00b9;
				case 2:
					{
						List<CNumericSkill>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									List<CNumericSkill> list;
									CNumericSkill cNumericSkill;
									switch (num)
									{
									case 3:
										list = ret;
										cNumericSkill = current;
										if (TraceRt.On)
										{
											cNumericSkill2 = cNumericSkill;
											list2 = list;
											num = 1;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										return;
									case 2:
										goto end_IL_00d8;
									default:
										current = enumerator.Current;
										if (((CNumericSkill)(current)).UnlockValue > willpower)
										{
											return;
										}
										num = 3;
										continue;
									case 1:
										list = list2;
										cNumericSkill = cNumericSkill2;
										TraceRt.WS((282309840));
										break;
									}
									cNumericSkill2 = cNumericSkill;
									list2 = list;
									num = 2;
									continue;
									end_IL_00d8:
									break;
								}
								list2.Add(cNumericSkill2);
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
					IL_00b9:
					list4 = list3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E3((532698191), (vTypeID), (styleID), (willpower));
			goto IL_0095;
		}

		public static string GetConditionStr(this CFeature self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				string text = "";
				List<CConditionTask>.Enumerator enumerator = ((CFeature)(self)).ConditionList.GetEnumerator();
				try
				{
					IGetChessBuffCTDesc getChessBuffCTDesc = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							switch (num)
							{
							default:
								getChessBuffCTDesc = enumerator.Current as IGetChessBuffCTDesc;
								if (getChessBuffCTDesc != null)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								num = ((!(text != "")) ? 2 : 3);
								continue;
							case 2:
								text = ZString.Concat((string)(text), (string)(((IGetChessBuffCTDesc)(getChessBuffCTDesc)).GetBuffDesc()));
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return text;
							case 3:
								text = ZString.Concat((string)(text), (string)(","), (string)(((IGetChessBuffCTDesc)(getChessBuffCTDesc)).GetBuffDesc()));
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
			TraceRt.E0((330985503));
			goto IL_0040;
		}

		public static TeamAttrBuildReult GetAttrData(this TeamPresetComponent self, TeamSaveData saveData, TeamExtraBuildData extraData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				BattleBuildConf battleBuildConf = new BattleBuildConf();
				((TeamPresetComponent)(self)).Build((BattleBuildConf)(battleBuildConf), (TeamSaveData)(saveData), (BoardData)(null), (TeamExtraBuildData)(extraData), (List<ChessBuildResult>)(null));
				return ((TeamPresetComponent)(self)).GetAttrData((BattleBuildConf)(battleBuildConf));
			}
			}
			TraceRt.E0((318064103));
			goto IL_0018;
		}

		public static int GetStarCnt(this TeamPresetComponent self, TeamSaveData saveData, TeamExtraBuildData extraData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				BattleBuildConf battleBuildConf = new BattleBuildConf();
				((TeamPresetComponent)(self)).Build((BattleBuildConf)(battleBuildConf), (TeamSaveData)(saveData), (BoardData)(null), (TeamExtraBuildData)(extraData), (List<ChessBuildResult>)(null));
				return battleBuildConf.TotalStar;
			}
			}
			TraceRt.E0((ExprUtility.Xor((815442296), (739797031))));
			goto IL_0029;
		}

		public unsafe static TeamAttrBuildReult GetAttrData(this TeamPresetComponent self, BattleBuildConf BattleConf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
				TeamAttrBuildReult result = default;
				result.baseResult = new Dictionary<int, Dictionary<ENumericId, FP>>();
				result.result = new Dictionary<int, Dictionary<ENumericId, FP>>();
				result.AttrTotalScore = new Dictionary<int, FP>();
				List<BattleCharacterConf>.Enumerator enumerator = BattleConf.CharacterConfs.GetEnumerator();
				NumericInfoArray.Enumerator enumerator2 = default;
				try
				{
					NumericInfo numericInfo = default;
					BattleCharacterConf current = default;
					Dictionary<ENumericId, FP> dictionary8 = default;
					int num8 = default;
					Dictionary<int, Dictionary<ENumericId, FP>> dictionary7 = default;
					FP fP2 = default;
					int num3 = default;
					Dictionary<ENumericId, FP> dictionary2 = default;
					FP fP4 = default;
					int num5 = default;
					Dictionary<int, FP> dictionary4 = default;
					NumericInfo numericInfo2 = default;
					FP fP6 = default;
					int num7 = default;
					Dictionary<ENumericId, FP> dictionary6 = default;
					Dictionary<int, Dictionary<ENumericId, FP>> dictionary12 = default;
					int num10 = default;
					Dictionary<ENumericId, FP> dictionary11 = default;
					while (true)
					{
						IL_01a9:
						num = 5;
						while (true)
						{
							Dictionary<int, Dictionary<ENumericId, FP>> dictionary13;
							int num11;
							Dictionary<ENumericId, FP> dictionary14;
							Dictionary<ENumericId, FP> dictionary;
							int num2;
							FP fP;
							Dictionary<int, FP> dictionary3;
							int num4;
							FP fP3;
							Dictionary<ENumericId, FP> dictionary5;
							int num6;
							FP fP5;
							Dictionary<int, Dictionary<ENumericId, FP>> dictionary9;
							int num9;
							Dictionary<ENumericId, FP> dictionary10;
							switch (num)
							{
							case 4:
								numericInfo = ((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->Current;
								if (numericInfo != null)
								{
									num = 17;
									continue;
								}
								goto IL_0158;
							case 18:
								num = (((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->MoveNext() ? 16 : 11);
								continue;
							default:
								current = enumerator.Current;
								((NumericComponent)(numericComponent)).Reset();
								dictionary13 = result.result;
								num11 = current.Info.VTypeID;
								dictionary14 = new Dictionary<ENumericId, FP>();
								if (TraceRt.On)
								{
									dictionary8 = dictionary14;
									num8 = num11;
									dictionary7 = dictionary13;
									num = 12;
									continue;
								}
								goto IL_03f9;
							case 6:
								goto IL_0164;
							case 17:
								dictionary = result.baseResult[current.Info.VTypeID];
								num2 = numericInfo.nid;
								fP = ((NumericInfo)(numericInfo)).Final;
								if (TraceRt.On)
								{
									fP2 = fP;
									num3 = num2;
									dictionary2 = dictionary;
									num = 13;
									continue;
								}
								goto IL_0441;
							case 19:
								dictionary2[(ENumericId)num3] = fP2;
								goto IL_0158;
							case 11:
								dictionary3 = result.AttrTotalScore;
								num4 = current.Info.VTypeID;
								fP3 = ((NumericComponent)(numericComponent)).综合能力();
								if (TraceRt.On)
								{
									fP4 = fP3;
									num5 = num4;
									dictionary4 = dictionary3;
									num = 10;
									continue;
								}
								break;
							case 12:
								dictionary13 = dictionary7;
								num11 = num8;
								dictionary14 = dictionary8;
								TraceRt.WS((510382502));
								goto IL_03f9;
							case 5:
								if (!enumerator.MoveNext())
								{
									goto end_IL_008f;
								}
								num = 2;
								continue;
							case 7:
								dictionary5 = result.result[current.Info.VTypeID];
								num6 = numericInfo2.nid;
								fP5 = ((NumericInfo)(numericInfo2)).Final;
								if (TraceRt.On)
								{
									fP6 = fP5;
									num7 = num6;
									dictionary6 = dictionary5;
									num = 1;
									continue;
								}
								goto IL_0465;
							case 3:
								dictionary9 = dictionary12;
								num9 = num10;
								dictionary10 = dictionary11;
								TraceRt.WS((484943867));
								goto IL_041d;
							case 0:
								dictionary12[num10] = dictionary11;
								BattleUtil.BuildBaseAttr((BattleCharacterConf)(current), (NumericComponent)(numericComponent));
								enumerator2 = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
								goto IL_0158;
							case 9:
								dictionary7[num8] = dictionary8;
								dictionary9 = result.baseResult;
								num9 = current.Info.VTypeID;
								dictionary10 = new Dictionary<ENumericId, FP>();
								if (TraceRt.On)
								{
									dictionary11 = dictionary10;
									num10 = num9;
									dictionary12 = dictionary9;
									num = 3;
									continue;
								}
								goto IL_041d;
							case 15:
								BattleUtil.AppendCharacterNumeric((BattleCharacterConf)(current), (NumericComponent)(numericComponent));
								enumerator2 = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
								goto IL_01ce;
							case 8:
								dictionary6[(ENumericId)num7] = fP6;
								goto IL_01ce;
							case 1:
								dictionary5 = dictionary6;
								num6 = num7;
								fP5 = fP6;
								TraceRt.WS((330280954));
								goto IL_0465;
							case 16:
								numericInfo2 = ((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->Current;
								if (numericInfo2 != null)
								{
									num = 7;
									continue;
								}
								goto IL_01ce;
							case 10:
								dictionary3 = dictionary4;
								num4 = num5;
								fP3 = fP4;
								TraceRt.WS((131520072));
								break;
							case 14:
								num = (((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->MoveNext() ? 4 : 15);
								continue;
							case 13:
								{
									dictionary = dictionary2;
									num2 = num3;
									fP = fP2;
									TraceRt.WS((ExprUtility.Xor((497364419), (63000547))));
									goto IL_0441;
								}
								IL_0441:
								fP2 = fP;
								num3 = num2;
								dictionary2 = dictionary;
								num = 19;
								continue;
								IL_01ce:
								num = 18;
								continue;
								IL_041d:
								dictionary11 = dictionary10;
								num10 = num9;
								dictionary12 = dictionary9;
								num = 0;
								continue;
								IL_0158:
								num = 14;
								continue;
								IL_0465:
								fP6 = fP5;
								num7 = num6;
								dictionary6 = dictionary5;
								num = 8;
								continue;
								IL_03f9:
								dictionary8 = dictionary14;
								num8 = num11;
								dictionary7 = dictionary13;
								num = 9;
								continue;
							}
							fP4 = fP3;
							num5 = num4;
							dictionary4 = dictionary3;
							num = 6;
							continue;
							IL_0164:
							dictionary4[num5] = fP4;
							goto IL_01a9;
							continue;
							end_IL_008f:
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
				switch (0)
				{
				default:
					enumerator = BattleConf.BackUpCharacterConfs.GetEnumerator();
					try
					{
						Dictionary<int, Dictionary<ENumericId, FP>> dictionary26 = default;
						int num19 = default;
						Dictionary<ENumericId, FP> dictionary25 = default;
						BattleCharacterConf current2 = default;
						NumericInfo numericInfo3 = default;
						NumericInfo numericInfo4 = default;
						FP fP10 = default;
						int num17 = default;
						Dictionary<ENumericId, FP> dictionary22 = default;
						Dictionary<int, Dictionary<ENumericId, FP>> dictionary18 = default;
						int num15 = default;
						Dictionary<ENumericId, FP> dictionary20 = default;
						FP fP8 = default;
						int num13 = default;
						Dictionary<ENumericId, FP> dictionary16 = default;
						Dictionary<int, FP> dictionary28 = default;
						int num21 = default;
						FP fP12 = default;
						while (true)
						{
							num = 17;
							while (true)
							{
								Dictionary<ENumericId, FP> dictionary21;
								int num16;
								FP fP9;
								Dictionary<int, Dictionary<ENumericId, FP>> dictionary23;
								int num18;
								Dictionary<ENumericId, FP> dictionary24;
								Dictionary<ENumericId, FP> dictionary15;
								int num12;
								FP fP7;
								Dictionary<int, FP> dictionary27;
								int num20;
								FP fP11;
								Dictionary<int, Dictionary<ENumericId, FP>> dictionary17;
								int num14;
								Dictionary<ENumericId, FP> dictionary19;
								switch (num)
								{
								case 19:
									dictionary26[num19] = dictionary25;
									BattleUtil.BuildBaseAttr((BattleCharacterConf)(current2), (NumericComponent)(numericComponent));
									enumerator2 = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
									goto IL_0562;
								case 11:
									numericInfo3 = ((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->Current;
									if (numericInfo3 != null)
									{
										num = 18;
										continue;
									}
									goto IL_0562;
								case 15:
									dictionary21 = result.result[current2.Info.VTypeID];
									num16 = numericInfo4.nid;
									fP9 = ((NumericInfo)(numericInfo4)).Final;
									if (TraceRt.On)
									{
										fP10 = fP9;
										num17 = num16;
										dictionary22 = dictionary21;
										num = 14;
										continue;
									}
									goto IL_08ea;
								case 9:
									dictionary18[num15] = dictionary20;
									dictionary23 = result.baseResult;
									num18 = current2.Info.VTypeID;
									dictionary24 = new Dictionary<ENumericId, FP>();
									if (TraceRt.On)
									{
										dictionary25 = dictionary24;
										num19 = num18;
										dictionary26 = dictionary23;
										num = 3;
										continue;
									}
									goto IL_08a2;
								case 14:
									dictionary21 = dictionary22;
									num16 = num17;
									fP9 = fP10;
									TraceRt.WS((ExprUtility.Multiply((1614763989), (-1397887558))));
									goto IL_08ea;
								case 18:
									dictionary15 = result.baseResult[current2.Info.VTypeID];
									num12 = numericInfo3.nid;
									fP7 = ((NumericInfo)(numericInfo3)).Final;
									if (TraceRt.On)
									{
										fP8 = fP7;
										num13 = num12;
										dictionary16 = dictionary15;
										num = 6;
										continue;
									}
									goto IL_08c6;
								case 5:
									num = (((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->MoveNext() ? 11 : 0);
									continue;
								case 0:
									BattleUtil.AppendCharacterNumeric((BattleCharacterConf)(current2), (NumericComponent)(numericComponent));
									enumerator2 = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
									goto IL_0628;
								case 7:
									dictionary27 = dictionary28;
									num20 = num21;
									fP11 = fP12;
									TraceRt.WS((ExprUtility.Add((954395251), (-703583043))));
									goto IL_090e;
								case 8:
									break;
								case 3:
									dictionary23 = dictionary26;
									num18 = num19;
									dictionary24 = dictionary25;
									TraceRt.WS((ExprUtility.Add((838761906), (-364925097))));
									goto IL_08a2;
								default:
									current2 = enumerator.Current;
									((NumericComponent)(numericComponent)).Reset();
									dictionary17 = result.result;
									num14 = current2.Info.VTypeID;
									dictionary19 = new Dictionary<ENumericId, FP>();
									if (TraceRt.On)
									{
										dictionary20 = dictionary19;
										num15 = num14;
										dictionary18 = dictionary17;
										num = 16;
										continue;
									}
									goto IL_087e;
								case 13:
									dictionary27 = result.AttrTotalScore;
									num20 = current2.Info.VTypeID;
									fP11 = ((NumericComponent)(numericComponent)).综合能力();
									if (TraceRt.On)
									{
										fP12 = fP11;
										num21 = num20;
										dictionary28 = dictionary27;
										num = 7;
										continue;
									}
									goto IL_090e;
								case 2:
									dictionary16[(ENumericId)num13] = fP8;
									goto IL_0562;
								case 1:
									numericInfo4 = ((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->Current;
									if (numericInfo4 != null)
									{
										num = 15;
										continue;
									}
									goto IL_0628;
								case 10:
									dictionary22[(ENumericId)num17] = fP10;
									goto IL_0628;
								case 12:
									num = (((NumericInfoArray.Enumerator*)((nint)(&enumerator2)))->MoveNext() ? 1 : 13);
									continue;
								case 17:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									return result;
								case 16:
									dictionary17 = dictionary18;
									num14 = num15;
									dictionary19 = dictionary20;
									TraceRt.WS((318668854));
									goto IL_087e;
								case 6:
									{
										dictionary15 = dictionary16;
										num12 = num13;
										fP7 = fP8;
										TraceRt.WS((300956764));
										goto IL_08c6;
									}
									IL_08c6:
									fP8 = fP7;
									num13 = num12;
									dictionary16 = dictionary15;
									num = 2;
									continue;
									IL_0562:
									num = 5;
									continue;
									IL_08a2:
									dictionary25 = dictionary24;
									num19 = num18;
									dictionary26 = dictionary23;
									num = 19;
									continue;
									IL_087e:
									dictionary20 = dictionary19;
									num15 = num14;
									dictionary18 = dictionary17;
									num = 9;
									continue;
									IL_090e:
									fP12 = fP11;
									num21 = num20;
									dictionary28 = dictionary27;
									num = 8;
									continue;
									IL_0628:
									num = 12;
									continue;
									IL_08ea:
									fP10 = fP9;
									num17 = num16;
									dictionary22 = dictionary21;
									num = 10;
									continue;
								}
								break;
							}
							dictionary28[num21] = fP12;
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
			TraceRt.E0((315010583));
			goto IL_0023;
		}

		public unsafe static void GetTeamAttrData(this TeamPresetComponent self, int fans, int teamHpBonus, Dictionary<ENumericId, FP> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0009;
			}
			goto IL_014f;
			IL_014f:
			num = 8;
			goto IL_0009;
			IL_0009:
			Dictionary<ENumericId, FP> dictionary3 = default;
			Dictionary<ENumericId, FP> dictionary2 = default;
			int num3 = default;
			FP fP2 = default;
			NumericInfo numericInfo = default;
			NumericInfoArray.Enumerator enumerator = default;
			while (true)
			{
				Dictionary<ENumericId, FP> dictionary4;
				Dictionary<ENumericId, FP> dictionary;
				int num2;
				FP fP;
				switch (num)
				{
				case 5:
					dictionary4 = dictionary3;
					TraceRt.WS((498960908));
					goto IL_0194;
				case 4:
					dictionary = dictionary2;
					num2 = num3;
					fP = fP2;
					TraceRt.WS((440353213));
					goto IL_01b4;
				case 8:
					dictionary4 = ret;
					if (TraceRt.On)
					{
						dictionary3 = dictionary4;
						num = 5;
						continue;
					}
					goto IL_0194;
				case 7:
					dictionary2[(ENumericId)num3] = fP2;
					goto IL_005b;
				case 2:
					dictionary = ret;
					num2 = numericInfo.nid;
					fP = ((NumericInfo)(numericInfo)).Final;
					if (TraceRt.On)
					{
						fP2 = fP;
						num3 = num2;
						dictionary2 = dictionary;
						num = 4;
						continue;
					}
					goto IL_01b4;
				case 3:
				{
					dictionary3.Clear();
					NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
					((NumericComponent)(numericComponent)).InitTeamTemplate((fans), (teamHpBonus), (null));
					enumerator = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
					goto IL_005b;
				}
				case 1:
					if (((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->MoveNext())
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					{
						numericInfo = ((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->Current;
						if (numericInfo != null)
						{
							num = 2;
							continue;
						}
						goto IL_005b;
					}
					IL_01b4:
					fP2 = fP;
					num3 = num2;
					dictionary2 = dictionary;
					num = 7;
					continue;
					IL_005b:
					num = 1;
					continue;
					IL_0194:
					dictionary3 = dictionary4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Add((-1297951806), (1516012535))), (fans), (teamHpBonus));
			goto IL_014f;
		}

		public unsafe static void GetOnlyCharacterAttrData(this TeamPresetComponent self, int vtypeID, int logic, Dictionary<ENumericId, FP> ret)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_02ed;
			IL_02ed:
			num = 14;
			goto IL_000c;
			IL_000c:
			TeamSaveData teamSaveData = default;
			NumericComponent numericComponent = default;
			BattleBuildConf battleBuildConf = default;
			TeamExtraBuildData teamExtraBuildData = default;
			int num5 = default;
			CharacterExtraBuildData characterExtraBuildData3 = default;
			int num11 = default;
			Dictionary<int, CharacterExtraBuildData> dictionary7 = default;
			Dictionary<ENumericId, FP> dictionary6 = default;
			int num9 = default;
			FP fP2 = default;
			Dictionary<int, int> dictionary = default;
			int num2 = default;
			int num3 = default;
			Dictionary<int, int> dictionary3 = default;
			NumericInfo numericInfo = default;
			NumericInfoArray.Enumerator enumerator = default;
			int num4 = default;
			CharacterExtraBuildData characterExtraBuildData = default;
			while (true)
			{
				Dictionary<int, CharacterExtraBuildData> dictionary8;
				int num12;
				CharacterExtraBuildData characterExtraBuildData4;
				Dictionary<ENumericId, FP> dictionary5;
				int num8;
				FP fP;
				Dictionary<int, int> dictionary4;
				int num6;
				int num7;
				Dictionary<int, int> dictionary2;
				CharacterExtraBuildData characterExtraBuildData2;
				int num10;
				switch (num)
				{
				case 14:
					teamSaveData = TeamSaveData.CreateOnlyCharacterDefaultData((vtypeID), (CharacterBuildInfo)(null));
					numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
					battleBuildConf = new BattleBuildConf();
					teamExtraBuildData = new TeamExtraBuildData();
					num5 = (int)((CCharacter)(((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((vtypeID)))).IpId;
					dictionary8 = teamExtraBuildData.data;
					num12 = num5;
					characterExtraBuildData4 = new CharacterExtraBuildData();
					if (TraceRt.On)
					{
						characterExtraBuildData3 = characterExtraBuildData4;
						num11 = num12;
						dictionary7 = dictionary8;
						num = 9;
						continue;
					}
					goto IL_030b;
				case 0:
					dictionary5 = dictionary6;
					num8 = num9;
					fP = fP2;
					TraceRt.WS((0x3BA78AAD ^ 726909783));
					goto IL_038f;
				case 7:
					dictionary4 = dictionary;
					num6 = num2;
					num7 = num3;
					TraceRt.WS((88685377));
					goto IL_036b;
				case 9:
					dictionary8 = dictionary7;
					num12 = num11;
					characterExtraBuildData4 = characterExtraBuildData3;
					TraceRt.WS((200360812));
					goto IL_030b;
				case 11:
					dictionary2 = dictionary3;
					TraceRt.WS((328432387));
					goto IL_034b;
				case 6:
					numericInfo = ((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->Current;
					if (numericInfo != null)
					{
						num = 13;
						continue;
					}
					goto IL_015d;
				case 8:
					dictionary7[num11] = characterExtraBuildData3;
					characterExtraBuildData2 = teamExtraBuildData.data[num5];
					num10 = 0;
					if (TraceRt.On)
					{
						num4 = num10;
						characterExtraBuildData = characterExtraBuildData2;
						num = 1;
						continue;
					}
					goto IL_032d;
				case 13:
					dictionary5 = ret;
					num8 = numericInfo.nid;
					fP = ((NumericInfo)(numericInfo)).Final;
					if (TraceRt.On)
					{
						fP2 = fP;
						num9 = num8;
						dictionary6 = dictionary5;
						num = 0;
						continue;
					}
					goto IL_038f;
				case 10:
					dictionary6[(ENumericId)num9] = fP2;
					goto IL_015d;
				case 1:
					characterExtraBuildData2 = characterExtraBuildData;
					num10 = TraceRt.WI((num4), (339393043));
					goto IL_032d;
				case 4:
					if (((NumericInfoArray.Enumerator*)((nint)(&enumerator)))->MoveNext())
					{
						num = 6;
						continue;
					}
					return;
				case 2:
					dictionary3.Clear();
					dictionary4 = teamExtraBuildData.data[num5].Attributes;
					num6 = 1;
					num7 = logic;
					if (TraceRt.On)
					{
						num3 = num7;
						num2 = num6;
						dictionary = dictionary4;
						num = 7;
						continue;
					}
					goto IL_036b;
				case 5:
					characterExtraBuildData.OnStageState = (EOnStageState)num4;
					dictionary2 = teamExtraBuildData.data[num5].Attributes;
					if (TraceRt.On)
					{
						dictionary3 = dictionary2;
						num = 11;
						continue;
					}
					goto IL_034b;
				case 12:
					{
						dictionary[num2] = num3;
						((TeamPresetComponent)(self)).Build((BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(null), (TeamExtraBuildData)(teamExtraBuildData), (List<ChessBuildResult>)(null));
						BattleCharacterConf battleCharacterConf = battleBuildConf.CharacterConfs[0];
						((NumericComponent)(numericComponent)).Reset();
						BattleUtil.BuildAttr((BattleCharacterConf)(battleCharacterConf), (NumericComponent)(numericComponent));
						enumerator = ((NumericComponent)(numericComponent)).NumericInfos.GetEnumerator();
						goto IL_015d;
					}
					IL_036b:
					num3 = num7;
					num2 = num6;
					dictionary = dictionary4;
					num = 12;
					continue;
					IL_038f:
					fP2 = fP;
					num9 = num8;
					dictionary6 = dictionary5;
					num = 10;
					continue;
					IL_032d:
					num4 = num10;
					characterExtraBuildData = characterExtraBuildData2;
					num = 5;
					continue;
					IL_030b:
					characterExtraBuildData3 = characterExtraBuildData4;
					num11 = num12;
					dictionary7 = dictionary8;
					num = 8;
					continue;
					IL_015d:
					num = 4;
					continue;
					IL_034b:
					dictionary3 = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((222514805), (vtypeID), (logic));
			goto IL_02ed;
		}
	}
}
