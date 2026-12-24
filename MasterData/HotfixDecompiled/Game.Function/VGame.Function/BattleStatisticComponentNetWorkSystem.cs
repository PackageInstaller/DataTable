namespace VGame.Function
{
	public static class BattleStatisticComponentNetWorkSystem
	{
		public unsafe static FightDetail GetFightDetail(BattleSettleSource source, int teamId)
		{
			int num = 1;
			BattleSettleTeam battleSettleTeam = default;
			object obj3 = default;
			object obj2 = default;
			FightDetail fightDetail = default;
			CharacterRoundData characterRoundData = default;
			CharacterStatisticData value = default;
			int num4 = default;
			FightDetailCharacterRound fightDetailCharacterRound4 = default;
			FightDetailCharacterRound fightDetailCharacterRound2 = default;
			FightDetailCharacter fightDetailCharacter = default;
			FightDetailCharacterRound fightDetailCharacterRound3 = default;
			int num3 = default;
			int num5 = default;
			FightDetailTeamRound fightDetailTeamRound2 = default;
			int num7 = default;
			FightDetailTeamRound fightDetailTeamRound4 = default;
			int num8 = default;
			List<int> current5 = default;
			FightDetailOperate fightDetailOperate = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					battleSettleTeam = (BattleSettleTeam)obj3;
					obj2 = battleSettleTeam?.Statistic;
					num = 3;
					continue;
				case 3:
				{
					TeamStatisticData teamStatisticData = (TeamStatisticData)obj2;
					if (teamStatisticData == null)
					{
						return fightDetail;
					}
					try
					{
						switch (0)
						{
						default:
						{
							((FightDetail)(fightDetail)).CellBoxStar = (battleSettleTeam.CellBoxStar);
							((FightDetail)(fightDetail)).BattleTimeMs = (source.BattleTimeMs);
							((FightDetail)(fightDetail)).RemainTeamHp = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref teamStatisticData.ResetHp)))->AsInt());
							((FightDetail)(fightDetail)).TeamDamageTaked = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref teamStatisticData.HpSufferre)))->AsInt());
							Dictionary<int, CharacterStatisticData>.Enumerator enumerator = teamStatisticData.CharacterData.GetEnumerator();
							try
							{
								while (true)
								{
									IL_055a:
									num = 1;
									while (true)
									{
										FightDetailCharacterRound fightDetailCharacterRound;
										int num2;
										switch (num)
										{
										case 7:
										{
											characterRoundData = value.RoundData[num4];
											fightDetailCharacterRound4 = new FightDetailCharacterRound();
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).UltimateSkillTimes = (characterRoundData.styleSkillTime);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).DodgeCount = (characterRoundData.dodgeTime);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).BlockCount = (characterRoundData.blockTime);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).CounterHitCount = (characterRoundData.crushTime);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).CriticalHitCount = (characterRoundData.focusTime);
											FightDetailCharacterRound fightDetailCharacterRound5 = fightDetailCharacterRound4;
											if (!characterRoundData.bOnStage)
											{
												fightDetailCharacterRound2 = fightDetailCharacterRound5;
												num = 2;
											}
											else
											{
												fightDetailCharacterRound2 = fightDetailCharacterRound5;
												num = 4;
											}
											continue;
										}
										default:
											num4 = 0;
											goto IL_04ee;
										case 0:
											goto IL_0509;
										case 4:
											fightDetailCharacterRound = fightDetailCharacterRound2;
											num2 = 1;
											break;
										case 6:
											num = ((num4 < value.RoundData.Count) ? 7 : 0);
											continue;
										case 1:
										{
											if (!enumerator.MoveNext())
											{
												goto end_IL_041b;
											}
											switch (0)
											{
											}
											KeyValuePair<int, CharacterStatisticData> current = enumerator.Current;
											value = current.Value;
											fightDetailCharacter = new FightDetailCharacter();
											((FightDetailCharacter)(fightDetailCharacter)).CharacterId = (current.Key);
											((FightDetailCharacter)(fightDetailCharacter)).RemainStress = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.TotalData.resetGuild)))->AsInt());
											((FightDetailCharacter)(fightDetailCharacter)).OutputDamage = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.TotalData.totalDamage)))->AsInt());
											((FightDetailCharacter)(fightDetailCharacter)).SufferDamage = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.TotalData.sufferre)))->AsInt());
											((FightDetailCharacter)(fightDetailCharacter)).HitCnt = (value.TotalData.breakTime);
											((FightDetailCharacter)(fightDetailCharacter)).HealHp = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.TotalData.heal)))->AsInt());
											((FightDetailCharacter)(fightDetailCharacter)).StyleId = (value.StyleId);
											((FightDetailCharacter)(fightDetailCharacter)).MaxOneDamage = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.TotalData.maxTurnDamage)))->AsInt());
											((FightDetailCharacter)(fightDetailCharacter)).RemainStress = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref value.TotalData.maxTurnDamage)))->AsInt());
											((FightDetailCharacter)(fightDetailCharacter)).BattleScore = (BattleStatisticComponentNetWorkSystem.BattleScoreOf((BattleSettleTeam)(battleSettleTeam), (current.Key), (((source.WinnerTeamId == teamId) ? ((byte)1) : ((byte)0))) != 0));
											Dictionary<int, int>.Enumerator enumerator2 = value.TotalData.skillUseTime.GetEnumerator();
											try
											{
												while (true)
												{
													IL_02b4:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_028d;
															}
															num = 1;
															continue;
														}
														KeyValuePair<int, int> current2 = enumerator2.Current;
														RepeatedField<IntKV> repeatedField = ((FightDetailCharacter)(fightDetailCharacter)).SkillUseCntList;
														IntKV intKV = new IntKV();
														((IntKV)(intKV)).Key = (current2.Key);
														((IntKV)(intKV)).Value = (current2.Value);
														((RepeatedField<IntKV>)(repeatedField)).Add((IntKV)(intKV));
														goto IL_02b4;
														continue;
														end_IL_028d:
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
											}
											List<Vector2_Int>.Enumerator enumerator3 = value.TotalData.skillAchievementList.GetEnumerator();
											try
											{
												while (true)
												{
													IL_03d3:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (enumerator3.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_036d;
														}
														Vector2_Int current3 = enumerator3.Current;
														RepeatedField<IntKV> repeatedField2 = ((FightDetailCharacter)(fightDetailCharacter)).PairList;
														IntKV intKV2 = new IntKV();
														((IntKV)(intKV2)).Key = (current3.x);
														((IntKV)(intKV2)).Value = (current3.y);
														((RepeatedField<IntKV>)(repeatedField2)).Add((IntKV)(intKV2));
														goto IL_03d3;
														continue;
														end_IL_036d:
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
											num = 3;
											continue;
										}
										case 5:
											((FightDetailCharacterRound)(fightDetailCharacterRound3)).IsOnField = (num3);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).HealingAmount = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref characterRoundData.heal)))->AsInt());
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).SwitchSkillCount = (characterRoundData.changeTime);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).LinkSkillCount = (characterRoundData.supportTime);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).SummonMonsterCount = (characterRoundData.createPuppet);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).MonsterDiedCount = (characterRoundData.destroyPuppet);
											((FightDetailCharacterRound)(fightDetailCharacterRound4)).RebornCharacterCount = (characterRoundData.reviveTime);
											((RepeatedField<FightDetailCharacterRound>)(((FightDetailCharacter)(fightDetailCharacter)).CharacterRoundList)).Add((FightDetailCharacterRound)(fightDetailCharacterRound4));
											num4 += 1;
											goto IL_04ee;
										case 2:
											{
												fightDetailCharacterRound = fightDetailCharacterRound2;
												num2 = 0;
												break;
											}
											IL_04ee:
											num = 6;
											continue;
										}
										num3 = num2;
										fightDetailCharacterRound3 = fightDetailCharacterRound;
										num = 5;
										continue;
										IL_0509:
										((RepeatedField<FightDetailCharacter>)(((FightDetail)(fightDetail)).CharacterFightDetailList)).Add((FightDetailCharacter)(fightDetailCharacter));
										goto IL_055a;
										continue;
										end_IL_041b:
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
								switch (num)
								{
								default:
									num5 = 0;
									goto IL_0a0a;
								case 0:
									{
										TeamRoundData teamRoundData = teamStatisticData.RoundData[num5];
										FightDetailTeamRound fightDetailTeamRound = new FightDetailTeamRound();
										((FightDetailTeamRound)(fightDetailTeamRound)).PauseTimes = (teamRoundData.pauseTime);
										Dictionary<int, int>.Enumerator enumerator2 = teamRoundData.tacticTime.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0770:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (enumerator2.MoveNext())
														{
															num = 1;
															continue;
														}
														goto end_IL_0701;
													}
													KeyValuePair<int, int> current4 = enumerator2.Current;
													RepeatedField<IntKV> repeatedField3 = ((FightDetailTeamRound)(fightDetailTeamRound)).TacticCardUsedList;
													IntKV intKV3 = new IntKV();
													((IntKV)(intKV3)).Key = (current4.Key);
													((IntKV)(intKV3)).Value = (current4.Value);
													((RepeatedField<IntKV>)(repeatedField3)).Add((IntKV)(intKV3));
													goto IL_0770;
													continue;
													end_IL_0701:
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
										while (true)
										{
											FightDetailTeamRound fightDetailTeamRound3;
											int num6;
											switch (num)
											{
											case 1:
												fightDetailTeamRound3 = fightDetailTeamRound2;
												num6 = 0;
												goto IL_0812;
											case 3:
												fightDetailTeamRound3 = fightDetailTeamRound2;
												num6 = 1;
												goto IL_0812;
											default:
												if (!teamRoundData.bWinAgainst)
												{
													fightDetailTeamRound2 = fightDetailTeamRound;
													num = 1;
												}
												else
												{
													fightDetailTeamRound2 = fightDetailTeamRound;
													num = 3;
												}
												continue;
											case 0:
												break;
												IL_0812:
												num7 = num6;
												fightDetailTeamRound4 = fightDetailTeamRound3;
												num = 0;
												continue;
											}
											break;
										}
										((FightDetailTeamRound)(fightDetailTeamRound4)).StalemateResult = (num7);
										((RepeatedField<FightDetailTeamRound>)(((FightDetail)(fightDetail)).TeamRoundDetailList)).Add((FightDetailTeamRound)(fightDetailTeamRound));
										List<List<int>>.Enumerator enumerator4 = teamRoundData.Operates.GetEnumerator();
										try
										{
											while (true)
											{
												IL_099c:
												num = 4;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (num8 >= current5.Count)
														{
															if (fightDetailOperate != null)
															{
																num = 5;
																continue;
															}
															break;
														}
														num = ((num8 == 0) ? 0 : 6);
														continue;
													default:
														current5 = enumerator4.Current;
														fightDetailOperate = null;
														num8 = 0;
														goto IL_096a;
													case 5:
														((RepeatedField<FightDetailOperate>)(((FightDetail)(fightDetail)).OperateFightDetailList)).Add((FightDetailOperate)(fightDetailOperate));
														break;
													case 6:
														((RepeatedField<int>)(((FightDetailOperate)(fightDetailOperate)).ParamList)).Add((current5[num8]));
														goto IL_0976;
													case 4:
														if (!enumerator4.MoveNext())
														{
															goto end_IL_085e;
														}
														num = 3;
														continue;
													case 1:
														num8 += ExprUtility.Xor((-2097817526), (-2097817525));
														goto IL_096a;
													case 0:
														{
															fightDetailOperate = new FightDetailOperate();
															((FightDetailOperate)(fightDetailOperate)).Type = (current5[num8]);
															((FightDetailOperate)(fightDetailOperate)).Round = (num5);
															goto IL_0976;
														}
														IL_0976:
														num = 1;
														continue;
														IL_096a:
														num = 2;
														continue;
													}
													goto IL_099c;
													continue;
													end_IL_085e:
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
										num = 1;
										goto IL_09dc;
									}
									IL_0a0a:
									num = 0;
									goto IL_09dc;
									IL_09dc:
									switch (num)
									{
									case 0:
										if (num5 >= teamStatisticData.RoundData.Count)
										{
											goto end_IL_068e;
										}
										goto IL_069d;
									default:
										num5 = ExprUtility.Add((num5), (1));
										break;
									}
									goto IL_0a0a;
									IL_069d:
									num = 0;
									continue;
									end_IL_068e:
									break;
								}
								break;
							}
							break;
						}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
							Log.Error((Exception)(ex));
							break;
						}
					}
					return fightDetail;
				}
				case 0:
					obj = ((BattleSettleSource)(source)).TeamOf((teamId));
					break;
				default:
					fightDetail = new FightDetail();
					if (source != null)
					{
						num = 0;
						continue;
					}
					obj = null;
					break;
				}
				obj3 = obj;
				num = 2;
			}
		}

		private unsafe static long BattleScoreOf(BattleSettleTeam team, int configId, bool win)
		{
			int num = 5;
			BattleSettleMember battleSettleMember = default;
			List<BattleSettleMember> members = default;
			int num2 = default;
			FP fP2 = default;
			while (true)
			{
				FP fP;
				switch (num)
				{
				case 4:
					battleSettleMember = members[num2];
					if (battleSettleMember != null)
					{
						num = 0;
						break;
					}
					goto IL_0063;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006c;
				case 2:
					num = ((num2 >= members.Count) ? 3 : 4);
					break;
				default:
					members = team.Members;
					num2 = 0;
					goto IL_006c;
				case 1:
				{
					FP fP3 = fP2;
					return (long)Mathf.Round((ExprUtility.Multiply((((FP*)((nint)(&fP3)))->AsFloat()), (-649406715))));
				}
				case 0:
					if (battleSettleMember.ConfigId != configId)
					{
						goto IL_0063;
					}
					if (!win)
					{
						num = 7;
						break;
					}
					fP = battleSettleMember.ScoreWin;
					goto IL_010e;
				case 7:
					fP = battleSettleMember.ScoreLose;
					goto IL_010e;
				case 3:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_0063:
					num = 6;
					break;
					IL_006c:
					num = 2;
					break;
					IL_010e:
					fP2 = fP;
					num = 1;
					break;
				}
			}
		}

		public unsafe static TeamSettleInfo GetTeamSettleInfo(BattleSettleSource source, int teamId)
		{
			int num = 6;
			TeamSettleInfo teamSettleInfo4 = default;
			BattleSettleTeam battleSettleTeam = default;
			object obj3 = default;
			object obj = default;
			TeamSettleInfo teamSettleInfo2 = default;
			TeamSettleInfo teamSettleInfo = default;
			int num2 = default;
			while (true)
			{
				TeamSettleInfo teamSettleInfo3;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					teamSettleInfo3 = teamSettleInfo4;
					num3 = 1;
					goto IL_00d8;
				case 2:
					teamSettleInfo3 = teamSettleInfo4;
					num3 = 2;
					goto IL_00d8;
				case 4:
					battleSettleTeam = (BattleSettleTeam)obj3;
					obj = battleSettleTeam?.Statistic;
					num = 7;
					break;
				case 3:
				{
					TeamSettleInfo teamSettleInfo5 = teamSettleInfo2;
					if (!battleSettleTeam.Human)
					{
						teamSettleInfo4 = teamSettleInfo5;
						num = 2;
					}
					else
					{
						teamSettleInfo4 = teamSettleInfo5;
						num = 0;
					}
					break;
				}
				case 5:
					obj2 = ((BattleSettleSource)(source)).TeamOf((teamId));
					goto IL_00a5;
				default:
					teamSettleInfo2 = new TeamSettleInfo();
					if (source != null)
					{
						num = 5;
						break;
					}
					obj2 = null;
					goto IL_00a5;
				case 7:
					if (obj == null)
					{
						return teamSettleInfo2;
					}
					num = 3;
					break;
				case 1:
					{
						((TeamSettleInfo)(teamSettleInfo)).TeamSide = (num2);
						((TeamSettleInfo)(teamSettleInfo2)).RemainHp = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleTeam.Statistic.ResetHp)))->AsInt());
						((TeamSettleInfo)(teamSettleInfo2)).MaxHp = (((FP*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref battleSettleTeam.Statistic.MaxHp)))->AsInt());
						return teamSettleInfo2;
					}
					IL_00d8:
					num2 = num3;
					teamSettleInfo = teamSettleInfo3;
					num = 1;
					break;
					IL_00a5:
					obj3 = obj2;
					num = 4;
					break;
				}
			}
		}
	}
}
