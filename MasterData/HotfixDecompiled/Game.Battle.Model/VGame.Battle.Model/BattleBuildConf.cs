namespace VGame.Battle.Model
{
	public class BattleBuildConf
	{
		public TeamSaveData dataSource;

		public int boardID;

		public int boardSize;

		public List<BattleCharacterConf> CharacterConfs = new List<BattleCharacterConf>();

		public List<BattleElementConf> TeamPSkillConfs = new List<BattleElementConf>();

		public List<int> FeatureList = new List<int>();

		public Dictionary<int, FeatureBuildConf> Features = new Dictionary<int, FeatureBuildConf>();

		public List<TacticInfo> Tactic = new List<TacticInfo>();

		public List<TacticInfo> BackUpTactic = new List<TacticInfo>();

		public List<BattleCharacterConf> BackUpCharacterConfs = new List<BattleCharacterConf>();

		public Dictionary<cfg.Board.ECellBuff, int> BuffChessCnt = new Dictionary<cfg.Board.ECellBuff, int>();

		public Dictionary<cfg.Board.ECellBuff, int> BuffCharacterCnt = new Dictionary<cfg.Board.ECellBuff, int>();

		public Dictionary<cfg.Board.ECellBuff, int> BuffUnlockCnt = new Dictionary<cfg.Board.ECellBuff, int>();

		public Dictionary<cfg.Board.ECellBuff, int> BuffLockCnt = new Dictionary<cfg.Board.ECellBuff, int>();

		public int TotalCost;

		public int Cost;

		public int TotalStar;

		public int BoardStarBonus;

		private List<(int StarInterval, int HpPerStar, int StartStar)> teamHpByBoardStar = new List<(int, int, int)>();

		public BoardStarTrace StarTrace;

		public int TotalPerception;

		public Dictionary<cfg.passive.EAgainstTag, List<int>> TacticFeatureDic = new Dictionary<cfg.passive.EAgainstTag, List<int>>();

		public int TeamHpBonus
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0009;
				}
				goto IL_003a;
				IL_003a:
				num = 0;
				goto IL_0009;
				IL_0009:
				switch (num)
				{
				case 0:
				{
					int num2 = 0;
					List<(int, int, int)>.Enumerator enumerator = teamHpByBoardStar.GetEnumerator();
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
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return num2;
								}
								break;
							}
							(int, int, int) current = enumerator.Current;
							int item = current.Item1;
							int item2 = current.Item2;
							int item3 = current.Item3;
							int num3 = Math.Max(0, TotalStar - item3);
							num2 += num3 / item * item * item2;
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
				TraceRt.E0((180487653));
				goto IL_003a;
			}
		}

		public void AddTeamHpByBoardStar(int starInterval, int hpPerStar, int startStar = 0)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_007f;
			IL_007f:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<(int, int, int)> list = default;
			(int, int, int) tuple = default;
			while (true)
			{
				List<(int StarInterval, int HpPerStar, int StartStar)> list2;
				(int, int, int) tuple2;
				switch (num)
				{
				case 1:
					list2 = list;
					tuple2 = tuple;
					TraceRt.WS((310755108));
					goto IL_0094;
				case 0:
					list2 = teamHpByBoardStar;
					tuple2 = (starInterval, hpPerStar, startStar);
					if (TraceRt.On)
					{
						tuple = tuple2;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_0094;
				case 2:
					{
						list.Add(tuple);
						return;
					}
					IL_0094:
					tuple = tuple2;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E3((ExprUtility.Multiply((-1835530105), (1698878364))), (starInterval), (hpPerStar), (startStar));
			goto IL_007f;
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_000b;
			}
			goto IL_0171;
			IL_0171:
			num = 9;
			goto IL_000b;
			IL_000b:
			Dictionary<int, FeatureBuildConf> dictionary36 = default;
			List<int> list17 = default;
			List<TacticInfo> list8 = default;
			List<BattleCharacterConf> list12 = default;
			List<BattleElementConf> list14 = default;
			List<BattleCharacterConf> list10 = default;
			List<TacticInfo> list = default;
			BoardStarTrace boardStarTrace = default;
			List<int> list2 = default;
			cfg.passive.EAgainstTag eAgainstTag = default;
			List<int> list3 = default;
			int num2 = default;
			Dictionary<cfg.passive.EAgainstTag, List<int>> dictionary = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary9 = default;
			int num19 = default;
			int num18 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary30 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary17 = default;
			int num34 = default;
			int num36 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary20 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary26 = default;
			int num51 = default;
			int num50 = default;
			int num15 = default;
			int num14 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary7 = default;
			int num38 = default;
			int num37 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary18 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary29 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary6 = default;
			int num9 = default;
			int num11 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary15 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary11 = default;
			int num21 = default;
			int num23 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary23 = default;
			int num45 = default;
			int num44 = default;
			BattleBuildConf battleBuildConf10 = default;
			int num57 = default;
			List<(int, int, int)> list6 = default;
			int num41 = default;
			int num40 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary21 = default;
			int num53 = default;
			int num52 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary27 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary4 = default;
			int num5 = default;
			int num7 = default;
			BattleBuildConf battleBuildConf4 = default;
			int num25 = default;
			int num13 = default;
			BattleBuildConf battleBuildConf2 = default;
			int num30 = default;
			BattleBuildConf battleBuildConf5 = default;
			BattleBuildConf battleBuildConf7 = default;
			int num32 = default;
			Dictionary<cfg.Board.ECellBuff, int> dictionary13 = default;
			int num27 = default;
			int num29 = default;
			while (true)
			{
				Dictionary<int, FeatureBuildConf> dictionary35;
				List<TacticInfo> list11;
				List<BattleElementConf> list13;
				List<BattleCharacterConf> list9;
				List<int> list16;
				List<TacticInfo> list18;
				List<BattleCharacterConf> list15;
				switch (num)
				{
				case 0:
					dictionary35 = dictionary36;
					TraceRt.WS((75373053));
					goto IL_028f;
				case 14:
					list17.Clear();
					list11 = BackUpTactic;
					if (TraceRt.On)
					{
						list8 = list11;
						num = 3;
						continue;
					}
					goto IL_02c3;
				case 8:
					list12.Clear();
					list13 = TeamPSkillConfs;
					if (TraceRt.On)
					{
						list14 = list13;
						num = 12;
						continue;
					}
					goto IL_0275;
				case 6:
					list8.Clear();
					list9 = BackUpCharacterConfs;
					if (TraceRt.On)
					{
						list10 = list9;
						num = 13;
						continue;
					}
					goto IL_02dd;
				case 1:
					list16 = list17;
					TraceRt.WS((285128089));
					goto IL_02a9;
				case 4:
					num = 7;
					continue;
				case 5:
					list10.Clear();
					list18 = Tactic;
					if (TraceRt.On)
					{
						list = list18;
						num = 15;
						continue;
					}
					goto IL_02f7;
				case 2:
					list15 = list12;
					TraceRt.WS((316519986));
					goto IL_025b;
				case 15:
					list18 = list;
					TraceRt.WS((235461540));
					goto IL_02f7;
				case 10:
					list14.Clear();
					dictionary35 = Features;
					if (TraceRt.On)
					{
						dictionary36 = dictionary35;
						num = 0;
						continue;
					}
					goto IL_028f;
				case 18:
					dictionary36.Clear();
					list16 = FeatureList;
					if (TraceRt.On)
					{
						list17 = list16;
						num = 1;
						continue;
					}
					goto IL_02a9;
				case 12:
					list13 = list14;
					TraceRt.WS((ExprUtility.Xor((-110943204), (-323246209))));
					goto IL_0275;
				case 13:
					list9 = list10;
					TraceRt.WS((181918439));
					goto IL_02dd;
				case 3:
					list11 = list8;
					TraceRt.WS((321703062));
					goto IL_02c3;
				case 7:
					list15 = CharacterConfs;
					if (TraceRt.On)
					{
						list12 = list15;
						num = 2;
						continue;
					}
					goto IL_025b;
				case 11:
					((BoardStarTrace)(boardStarTrace)).Clear();
					goto case 4;
				case 9:
				{
					BoardStarTrace starTrace = StarTrace;
					if (starTrace == null)
					{
						boardStarTrace = starTrace;
						num = 4;
					}
					else
					{
						boardStarTrace = starTrace;
						num = 11;
					}
					continue;
				}
				case 16:
					{
						list.Clear();
						IEnumerator enumerator = Enum.GetValues(typeof(cfg.passive.EAgainstTag)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0408:
								num = 4;
								while (true)
								{
									List<int> list5;
									Dictionary<cfg.passive.EAgainstTag, List<int>> dictionary2;
									int num3;
									List<int> list4;
									switch (num)
									{
									case 7:
										list2.Clear();
										break;
									case 5:
										list5 = list2;
										TraceRt.WS((480861466));
										goto IL_0436;
									case 3:
										dictionary2 = TacticFeatureDic;
										num3 = (int)eAgainstTag;
										list4 = new List<int>();
										if (TraceRt.On)
										{
											list3 = list4;
											num2 = num3;
											dictionary = dictionary2;
											num = 6;
											continue;
										}
										goto IL_0454;
									case 6:
										dictionary2 = dictionary;
										num3 = num2;
										list4 = list3;
										TraceRt.WS((373278454));
										goto IL_0454;
									case 1:
										dictionary[(cfg.passive.EAgainstTag)num2] = list3;
										break;
									case 2:
										list5 = TacticFeatureDic[eAgainstTag];
										if (TraceRt.On)
										{
											list2 = list5;
											num = 5;
											continue;
										}
										goto IL_0436;
									default:
										eAgainstTag = (cfg.passive.EAgainstTag)enumerator.Current;
										num = (TacticFeatureDic.ContainsKey(eAgainstTag) ? 2 : 3);
										continue;
									case 4:
										{
											if (!enumerator.MoveNext())
											{
												goto end_IL_0328;
											}
											num = 0;
											continue;
										}
										IL_0454:
										list3 = list4;
										num2 = num3;
										dictionary = dictionary2;
										num = 1;
										continue;
										IL_0436:
										list2 = list5;
										num = 7;
										continue;
									}
									goto IL_0408;
									continue;
									end_IL_0328:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 9;
						while (true)
						{
							Dictionary<cfg.Board.ECellBuff, int> dictionary31;
							Dictionary<cfg.Board.ECellBuff, int> dictionary19;
							Dictionary<cfg.Board.ECellBuff, int> dictionary33;
							int num58;
							int num59;
							Dictionary<cfg.Board.ECellBuff, int> dictionary32;
							int num54;
							int num55;
							Dictionary<cfg.Board.ECellBuff, int> dictionary28;
							Dictionary<cfg.Board.ECellBuff, int> dictionary8;
							int num16;
							int num17;
							Dictionary<cfg.Board.ECellBuff, int> dictionary14;
							Dictionary<cfg.Board.ECellBuff, int> dictionary10;
							int num20;
							int num22;
							Dictionary<cfg.Board.ECellBuff, int> dictionary25;
							int num48;
							int num49;
							Dictionary<cfg.Board.ECellBuff, int> dictionary22;
							int num42;
							int num43;
							List<(int, int, int)> list7;
							Dictionary<cfg.Board.ECellBuff, int> dictionary24;
							int num46;
							int num47;
							Dictionary<cfg.Board.ECellBuff, int> dictionary34;
							int num60;
							int num61;
							Dictionary<cfg.Board.ECellBuff, int> dictionary16;
							int num33;
							int num35;
							BattleBuildConf battleBuildConf;
							int num12;
							BattleBuildConf battleBuildConf9;
							int num56;
							BattleBuildConf battleBuildConf8;
							int num39;
							BattleBuildConf battleBuildConf3;
							int num24;
							Dictionary<cfg.Board.ECellBuff, int> dictionary3;
							int num4;
							int num6;
							BattleBuildConf battleBuildConf6;
							int num31;
							Dictionary<cfg.Board.ECellBuff, int> dictionary5;
							int num8;
							int num10;
							Dictionary<cfg.Board.ECellBuff, int> dictionary12;
							int num26;
							int num28;
							switch (num)
							{
							case 18:
								dictionary9[(cfg.Board.ECellBuff)num19] = num18;
								dictionary31 = BuffLockCnt;
								if (TraceRt.On)
								{
									dictionary30 = dictionary31;
									num = 14;
									break;
								}
								goto IL_0d6b;
							case 19:
								dictionary17[(cfg.Board.ECellBuff)num34] = num36;
								dictionary19 = BuffUnlockCnt;
								if (TraceRt.On)
								{
									dictionary20 = dictionary19;
									num = 3;
									break;
								}
								goto IL_0ceb;
							case 20:
								dictionary26[(cfg.Board.ECellBuff)num51] = num50;
								dictionary33 = BuffUnlockCnt;
								num58 = 1275490744 ^ 0x4C07F727;
								num59 = 0;
								if (TraceRt.On)
								{
									num15 = num59;
									num14 = num58;
									dictionary7 = dictionary33;
									num = 11;
									break;
								}
								goto IL_0d2b;
							case 30:
								dictionary30.Clear();
								dictionary32 = BuffLockCnt;
								num54 = 100000;
								num55 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num38 = num55;
									num37 = num54;
									dictionary18 = dictionary32;
									num = 43;
									break;
								}
								goto IL_0d89;
							default:
								dictionary28 = BuffChessCnt;
								if (TraceRt.On)
								{
									dictionary29 = dictionary28;
									num = 28;
									break;
								}
								goto IL_0beb;
							case 1:
								dictionary8 = dictionary9;
								num16 = num19;
								num17 = num18;
								TraceRt.WS((341381526));
								goto IL_0d4d;
							case 22:
								dictionary6[(cfg.Board.ECellBuff)num9] = num11;
								dictionary14 = BuffCharacterCnt;
								if (TraceRt.On)
								{
									dictionary15 = dictionary14;
									num = 23;
									break;
								}
								goto IL_0c6b;
							case 41:
								dictionary10 = dictionary11;
								num20 = num21;
								num22 = num23;
								TraceRt.WS((49687564));
								goto IL_0c2b;
							case 10:
								dictionary25 = dictionary26;
								num48 = num51;
								num49 = num50;
								TraceRt.WS((7628201));
								goto IL_0d09;
							case 28:
								dictionary28 = dictionary29;
								TraceRt.WS((76717027));
								goto IL_0beb;
							case 38:
								dictionary22 = dictionary23;
								num42 = num45;
								num43 = num44;
								TraceRt.WS((147667850));
								goto IL_0dcd;
							case 27:
								battleBuildConf10.BoardStarBonus = num57;
								list7 = teamHpByBoardStar;
								if (TraceRt.On)
								{
									list6 = list7;
									num = 12;
									break;
								}
								goto IL_0e81;
							case 17:
								dictionary29.Clear();
								dictionary24 = BuffChessCnt;
								num46 = 100000;
								num47 = 0;
								if (TraceRt.On)
								{
									num41 = num47;
									num40 = num46;
									dictionary21 = dictionary24;
									num = 39;
									break;
								}
								goto IL_0c09;
							case 42:
								dictionary15.Clear();
								dictionary34 = BuffCharacterCnt;
								num60 = 100000;
								num61 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num53 = num61;
									num52 = num60;
									dictionary27 = dictionary34;
									num = 0;
									break;
								}
								goto IL_0c89;
							case 0:
								dictionary34 = dictionary27;
								num60 = num52;
								num61 = num53;
								TraceRt.WS((324596357));
								goto IL_0c89;
							case 34:
								dictionary4[(cfg.Board.ECellBuff)num5] = num7;
								dictionary16 = BuffCharacterCnt;
								num33 = 0;
								num35 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num36 = num35;
									num34 = num33;
									dictionary17 = dictionary16;
									num = 35;
									break;
								}
								goto IL_0ccd;
							case 7:
								battleBuildConf4.TotalCost = num25;
								battleBuildConf = this;
								num12 = 0;
								if (TraceRt.On)
								{
									num13 = num12;
									battleBuildConf2 = battleBuildConf;
									num = 25;
									break;
								}
								goto IL_0e47;
							case 11:
								dictionary33 = dictionary7;
								num58 = num14;
								num59 = num15;
								TraceRt.WS((447915497));
								goto IL_0d2b;
							case 13:
								battleBuildConf9 = battleBuildConf10;
								num56 = TraceRt.WI((num57), (110961802));
								goto IL_0e65;
							case 15:
								battleBuildConf2.TotalStar = num13;
								battleBuildConf9 = this;
								num56 = 0;
								if (TraceRt.On)
								{
									num57 = num56;
									battleBuildConf10 = battleBuildConf9;
									num = 13;
									break;
								}
								goto IL_0e65;
							case 26:
								dictionary23[(cfg.Board.ECellBuff)num45] = num44;
								battleBuildConf8 = this;
								num39 = 0;
								if (TraceRt.On)
								{
									num30 = num39;
									battleBuildConf5 = battleBuildConf8;
									num = 29;
									break;
								}
								goto IL_0ded;
							case 43:
								dictionary32 = dictionary18;
								num54 = num37;
								num55 = num38;
								TraceRt.WS((376541172));
								goto IL_0d89;
							case 3:
								dictionary19 = dictionary20;
								TraceRt.WS((11193211));
								goto IL_0ceb;
							case 14:
								dictionary31 = dictionary30;
								TraceRt.WS((478027092));
								goto IL_0d6b;
							case 8:
								battleBuildConf7.Cost = num32;
								battleBuildConf3 = this;
								num24 = 0;
								if (TraceRt.On)
								{
									num25 = num24;
									battleBuildConf4 = battleBuildConf3;
									num = 32;
									break;
								}
								goto IL_0e29;
							case 21:
								dictionary27[(cfg.Board.ECellBuff)num52] = num53;
								dictionary3 = BuffCharacterCnt;
								num4 = 1275490744 ^ 0x4C07F727;
								num6 = 0;
								if (TraceRt.On)
								{
									num7 = num6;
									num5 = num4;
									dictionary4 = dictionary3;
									num = 33;
									break;
								}
								goto IL_0cab;
							case 44:
								battleBuildConf6 = battleBuildConf7;
								num31 = TraceRt.WI((num32), (164182208));
								goto IL_0e0b;
							case 2:
								dictionary20.Clear();
								dictionary25 = BuffUnlockCnt;
								num48 = 100000;
								num49 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num50 = num49;
									num51 = num48;
									dictionary26 = dictionary25;
									num = 10;
									break;
								}
								goto IL_0d09;
							case 39:
								dictionary24 = dictionary21;
								num46 = num40;
								num47 = num41;
								TraceRt.WS((66061665));
								goto IL_0c09;
							case 24:
								dictionary13[(cfg.Board.ECellBuff)num27] = num29;
								dictionary22 = BuffLockCnt;
								num42 = 0;
								num43 = 0;
								if (TraceRt.On)
								{
									num44 = num43;
									num45 = num42;
									dictionary23 = dictionary22;
									num = 38;
									break;
								}
								goto IL_0dcd;
							case 4:
								dictionary21[(cfg.Board.ECellBuff)num40] = num41;
								dictionary10 = BuffChessCnt;
								num20 = 1275490744 ^ 0x4C07F727;
								num22 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num23 = num22;
									num21 = num20;
									dictionary11 = dictionary10;
									num = 41;
									break;
								}
								goto IL_0c2b;
							case 31:
								dictionary11[(cfg.Board.ECellBuff)num21] = num23;
								dictionary5 = BuffChessCnt;
								num8 = ExprUtility.Multiply((-1691519837), (0));
								num10 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num11 = num10;
									num9 = num8;
									dictionary6 = dictionary5;
									num = 36;
									break;
								}
								goto IL_0c4d;
							case 29:
								battleBuildConf8 = battleBuildConf5;
								num39 = TraceRt.WI((num30), (ExprUtility.Xor((-1953105800), (-1755942361))));
								goto IL_0ded;
							case 40:
								dictionary18[(cfg.Board.ECellBuff)num37] = num38;
								dictionary12 = BuffLockCnt;
								num26 = 1275490744 ^ 0x4C07F727;
								num28 = ExprUtility.Multiply((-1691519837), (0));
								if (TraceRt.On)
								{
									num29 = num28;
									num27 = num26;
									dictionary13 = dictionary12;
									num = 6;
									break;
								}
								goto IL_0dab;
							case 35:
								dictionary16 = dictionary17;
								num33 = num34;
								num35 = num36;
								TraceRt.WS((0x770951C4 ^ 2135549231));
								goto IL_0ccd;
							case 23:
								dictionary14 = dictionary15;
								TraceRt.WS((42626239));
								goto IL_0c6b;
							case 37:
								battleBuildConf5.TotalPerception = num30;
								battleBuildConf6 = this;
								num31 = 0;
								if (TraceRt.On)
								{
									num32 = num31;
									battleBuildConf7 = battleBuildConf6;
									num = 44;
									break;
								}
								goto IL_0e0b;
							case 6:
								dictionary12 = dictionary13;
								num26 = num27;
								num28 = num29;
								TraceRt.WS((298369645));
								goto IL_0dab;
							case 32:
								battleBuildConf3 = battleBuildConf4;
								num24 = TraceRt.WI((num25), (110879603));
								goto IL_0e29;
							case 12:
								list7 = list6;
								TraceRt.WS((30203569));
								goto IL_0e81;
							case 16:
								dictionary7[(cfg.Board.ECellBuff)num14] = num15;
								dictionary8 = BuffUnlockCnt;
								num16 = 0;
								num17 = 0;
								if (TraceRt.On)
								{
									num18 = num17;
									num19 = num16;
									dictionary9 = dictionary8;
									num = 1;
									break;
								}
								goto IL_0d4d;
							case 25:
								battleBuildConf = battleBuildConf2;
								num12 = TraceRt.WI((num13), (216932877));
								goto IL_0e47;
							case 36:
								dictionary5 = dictionary6;
								num8 = num9;
								num10 = num11;
								TraceRt.WS((225982615));
								goto IL_0c4d;
							case 33:
								dictionary3 = dictionary4;
								num4 = num5;
								num6 = num7;
								TraceRt.WS((ExprUtility.Multiply((-1398408973), (878084240))));
								goto IL_0cab;
							case 5:
								{
									list6.Clear();
									return;
								}
								IL_0c2b:
								num23 = num22;
								num21 = num20;
								dictionary11 = dictionary10;
								num = 31;
								break;
								IL_0dab:
								num29 = num28;
								num27 = num26;
								dictionary13 = dictionary12;
								num = 24;
								break;
								IL_0c4d:
								num11 = num10;
								num9 = num8;
								dictionary6 = dictionary5;
								num = 22;
								break;
								IL_0c6b:
								dictionary15 = dictionary14;
								num = 42;
								break;
								IL_0d4d:
								num18 = num17;
								num19 = num16;
								dictionary9 = dictionary8;
								num = 18;
								break;
								IL_0e0b:
								num32 = num31;
								battleBuildConf7 = battleBuildConf6;
								num = 8;
								break;
								IL_0cab:
								num7 = num6;
								num5 = num4;
								dictionary4 = dictionary3;
								num = 34;
								break;
								IL_0d6b:
								dictionary30 = dictionary31;
								num = 30;
								break;
								IL_0e29:
								num25 = num24;
								battleBuildConf4 = battleBuildConf3;
								num = 7;
								break;
								IL_0beb:
								dictionary29 = dictionary28;
								num = 17;
								break;
								IL_0ded:
								num30 = num39;
								battleBuildConf5 = battleBuildConf8;
								num = 37;
								break;
								IL_0e65:
								num57 = num56;
								battleBuildConf10 = battleBuildConf9;
								num = 27;
								break;
								IL_0ceb:
								dictionary20 = dictionary19;
								num = 2;
								break;
								IL_0e47:
								num13 = num12;
								battleBuildConf2 = battleBuildConf;
								num = 15;
								break;
								IL_0d89:
								num38 = num55;
								num37 = num54;
								dictionary18 = dictionary32;
								num = 40;
								break;
								IL_0ccd:
								num36 = num35;
								num34 = num33;
								dictionary17 = dictionary16;
								num = 19;
								break;
								IL_0c89:
								num53 = num61;
								num52 = num60;
								dictionary27 = dictionary34;
								num = 21;
								break;
								IL_0c09:
								num41 = num47;
								num40 = num46;
								dictionary21 = dictionary24;
								num = 4;
								break;
								IL_0d2b:
								num15 = num59;
								num14 = num58;
								dictionary7 = dictionary33;
								num = 16;
								break;
								IL_0e81:
								list6 = list7;
								num = 5;
								break;
								IL_0dcd:
								num44 = num43;
								num45 = num42;
								dictionary23 = dictionary22;
								num = 26;
								break;
								IL_0d09:
								num50 = num49;
								num51 = num48;
								dictionary26 = dictionary25;
								num = 20;
								break;
							}
						}
					}
					IL_02c3:
					list8 = list11;
					num = 6;
					continue;
					IL_02dd:
					list10 = list9;
					num = 5;
					continue;
					IL_0275:
					list14 = list13;
					num = 10;
					continue;
					IL_025b:
					list12 = list15;
					num = 8;
					continue;
					IL_028f:
					dictionary36 = dictionary35;
					num = 18;
					continue;
					IL_02f7:
					list = list18;
					num = 16;
					continue;
					IL_02a9:
					list17 = list16;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E0((406151513));
			goto IL_0171;
		}

		public BattleBuildConf CloneWithSource(TeamSaveData source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 4;
			goto IL_0008;
			IL_0008:
			BattleBuildConf battleBuildConf = default;
			BattleBuildConf battleBuildConf2 = default;
			List<(int, int, int)> list = default;
			BattleBuildConf battleBuildConf4 = default;
			BattleBuildConf battleBuildConf5 = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				BattleBuildConf battleBuildConf3;
				BattleBuildConf battleBuildConf6;
				List<(int, int, int)> list2;
				BattleBuildConf battleBuildConf7;
				BattleBuildConf battleBuildConf8;
				TeamSaveData teamSaveData2;
				switch (num)
				{
				case 3:
					battleBuildConf3 = battleBuildConf;
					battleBuildConf6 = battleBuildConf2;
					list2 = list;
					TraceRt.WO((list2), (123016112));
					goto IL_00e9;
				case 2:
					battleBuildConf7 = battleBuildConf4;
					battleBuildConf8 = battleBuildConf5;
					teamSaveData2 = teamSaveData;
					TraceRt.WO((teamSaveData2), (132322362));
					goto IL_00ca;
				case 4:
					battleBuildConf7 = (BattleBuildConf)MemberwiseClone();
					battleBuildConf8 = battleBuildConf7;
					teamSaveData2 = source;
					if (TraceRt.On)
					{
						teamSaveData = teamSaveData2;
						battleBuildConf5 = battleBuildConf8;
						battleBuildConf4 = battleBuildConf7;
						num = 2;
						continue;
					}
					goto IL_00ca;
				case 5:
					battleBuildConf3 = battleBuildConf4;
					battleBuildConf5.dataSource = teamSaveData;
					battleBuildConf6 = battleBuildConf3;
					list2 = new List<(int, int, int)>(teamHpByBoardStar);
					if (TraceRt.On)
					{
						list = list2;
						battleBuildConf2 = battleBuildConf6;
						battleBuildConf = battleBuildConf3;
						num = 3;
						continue;
					}
					goto IL_00e9;
				case 0:
					{
						BattleBuildConf result = battleBuildConf;
						battleBuildConf2.teamHpByBoardStar = list;
						return result;
					}
					IL_00e9:
					list = list2;
					battleBuildConf2 = battleBuildConf6;
					battleBuildConf = battleBuildConf3;
					num = 0;
					continue;
					IL_00ca:
					teamSaveData = teamSaveData2;
					battleBuildConf5 = battleBuildConf8;
					battleBuildConf4 = battleBuildConf7;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((334647159));
			goto IL_0054;
		}

		public void FliterCharacter(cfg.ip_character.IPCharacterEnum _ipid)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_01b0;
			IL_01b0:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num3 = default;
			List<BattleCharacterConf> list = default;
			int num2 = default;
			List<BattleCharacterConf> list3 = default;
			cfg.character.CCharacter cCharacter = default;
			while (true)
			{
				List<BattleCharacterConf> list2;
				List<BattleCharacterConf> list4;
				int num4;
				switch (num)
				{
				case 10:
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0095;
				case 8:
					list2 = list;
					TraceRt.WS((ExprUtility.Add((-2076260111), (-2019417971))));
					goto IL_020f;
				case 11:
					num = ((num3 >= 0) ? 1 : 6);
					continue;
				case 3:
					list4 = CharacterConfs;
					num4 = num3;
					if (TraceRt.On)
					{
						num2 = num4;
						list3 = list4;
						num = 7;
						continue;
					}
					goto IL_01f4;
				case 7:
					list4 = list3;
					num4 = num2;
					TraceRt.WS((0x68473686 ^ 2016514651));
					goto IL_01f4;
				case 1:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((BattleCharacterConf)(CharacterConfs[num3])).ID)) as cfg.character.CCharacter;
					if (cCharacter != null)
					{
						num = 5;
						continue;
					}
					goto IL_005c;
				case 0:
					num3 = CharacterConfs.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0095;
				case 5:
					if (((cfg.character.CCharacter)(cCharacter)).IpId != _ipid)
					{
						goto IL_005c;
					}
					goto IL_00df;
				case 9:
					list3.RemoveAt(num2);
					goto IL_00df;
				case 6:
					list2 = BackUpCharacterConfs;
					if (TraceRt.On)
					{
						list = list2;
						num = 8;
						continue;
					}
					goto IL_020f;
				case 2:
					{
						list.Clear();
						return;
					}
					IL_0095:
					num = 11;
					continue;
					IL_00df:
					num = 10;
					continue;
					IL_005c:
					num = 3;
					continue;
					IL_020f:
					list = list2;
					num = 2;
					continue;
					IL_01f4:
					num2 = num4;
					list3 = list4;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-467871878), (-431250965))));
			goto IL_01b0;
		}

		public bool IsSameFeatures(BattleBuildConf other)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<int>.Enumerator enumerator = other.FeatureList.GetEnumerator();
				try
				{
					int current = default;
					while (true)
					{
						IL_0104:
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							default:
								current = enumerator.Current;
								if (other.Features[current].bSelected)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_006e;
							case 1:
								if (Features.ContainsKey(current))
								{
									num = 4;
									continue;
								}
								goto IL_0110;
							case 4:
								{
									if (Features[current].bSelected)
									{
										break;
									}
									goto IL_0110;
								}
								IL_0110:
								num = 0;
								continue;
							}
							goto IL_0104;
							continue;
							end_IL_006e:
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
					enumerator = FeatureList.GetEnumerator();
					try
					{
						int current2 = default;
						while (true)
						{
							IL_01c6:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (other.Features[current2].bSelected)
									{
										break;
									}
									goto IL_022a;
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0189;
									}
									num = 3;
									continue;
								default:
									current2 = enumerator.Current;
									if (Features[current2].bSelected)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (other.Features.ContainsKey(current2))
									{
										num = 2;
										continue;
									}
									goto IL_022a;
								case 0:
									{
										return (byte)(0) != 0;
									}
									IL_022a:
									num = 0;
									continue;
								}
								goto IL_01c6;
								continue;
								end_IL_0189:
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
						_ => (byte)(1) != 0, 
					};
				}
			}
			}
			TraceRt.E0((ExprUtility.Add((-8168671), (174356269))));
			goto IL_004c;
		}

		public void TryAddSkill(BattleElementConf newSkill)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_018f;
			IL_018f:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<BattleElementConf> list = default;
			BattleElementConf battleElementConf = default;
			List<BattleElementConf> list2 = default;
			int num3 = default;
			BattleElementConf battleElementConf2 = default;
			while (true)
			{
				List<BattleElementConf> list3;
				BattleElementConf battleElementConf3;
				List<BattleElementConf> list4;
				int num4;
				BattleElementConf battleElementConf4;
				switch (num)
				{
				case 3:
					num = ((TeamPSkillConfs[num2].skill.skillID == newSkill.skill.skillID) ? 9 : 0);
					continue;
				case 10:
					list3 = list;
					battleElementConf3 = battleElementConf;
					TraceRt.WS((0x59430B63 ^ 1306172579));
					goto IL_01ee;
				case 11:
					list2[num3] = battleElementConf2;
					return;
				case 0:
					num2 += 1;
					goto IL_009d;
				case 6:
					num2 = 0;
					goto IL_009d;
				case 1:
					list4 = TeamPSkillConfs;
					num4 = num2;
					battleElementConf4 = newSkill;
					if (TraceRt.On)
					{
						battleElementConf2 = battleElementConf4;
						num3 = num4;
						list2 = list4;
						num = 7;
						continue;
					}
					goto IL_01d0;
				case 8:
					list3 = TeamPSkillConfs;
					battleElementConf3 = newSkill;
					if (TraceRt.On)
					{
						battleElementConf = battleElementConf3;
						list = list3;
						num = 10;
						continue;
					}
					goto IL_01ee;
				case 7:
					list4 = list2;
					num4 = num3;
					battleElementConf4 = battleElementConf2;
					TraceRt.WS((59214206));
					goto IL_01d0;
				case 9:
					if (TeamPSkillConfs[num2].skill.level >= newSkill.skill.level)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					num = ((num2 < TeamPSkillConfs.Count) ? 3 : 8);
					continue;
				case 5:
					{
						list.Add(battleElementConf);
						return;
					}
					IL_009d:
					num = 4;
					continue;
					IL_01ee:
					battleElementConf = battleElementConf3;
					list = list3;
					num = 5;
					continue;
					IL_01d0:
					battleElementConf2 = battleElementConf4;
					num3 = num4;
					list2 = list4;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((97572421), (373470871))));
			goto IL_018f;
		}
	}
}
