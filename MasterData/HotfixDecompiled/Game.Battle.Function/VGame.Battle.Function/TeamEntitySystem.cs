namespace VGame.Battle.Function
{
	[FriendOf(typeof(TeamEntity))]
	[FriendOf(typeof(TeamComponent))]
	public static class TeamEntitySystem
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct CompareTeamCode : IComparer<Unit>
		{
			public int Compare(Unit a, Unit b)
			{
				return ((Unit)(a)).TeamCode.CompareTo(((Unit)(b)).TeamCode);
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_TeamEntity_int_AwakeSystem : AwakeSystem<TeamEntity, int>
		{
			protected override void Awake(TeamEntity self, int TeamId)
			{
				TeamEntitySystem.Awake((TeamEntity)(self), (TeamId));
			}
		}

		private const int RebuildMemberTraceLimit = 40;

		private static int s_rebuildMemberTraceCount;

		[EntitySystem]
		private static void Awake(this TeamEntity self, int TeamId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0073;
			IL_0073:
			num = 0;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity4 = default;
			List<Unit> list2 = default;
			BattleBuildConf battleBuildConf = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				TeamEntity teamEntity2;
				BattleBuildConf battleBuildConf2;
				TeamEntity teamEntity3;
				List<Unit> list;
				switch (num)
				{
				case 3:
					teamEntity4._teamMember = list2;
					((TeamEntity)(self)).TurnLength = (0);
					((TeamEntity)(self)).state = (ETeamState)(0);
					teamEntity2 = self;
					battleBuildConf2 = new BattleBuildConf();
					if (TraceRt.On)
					{
						battleBuildConf = battleBuildConf2;
						teamEntity = teamEntity2;
						num = 1;
						continue;
					}
					goto IL_0114;
				case 4:
					teamEntity3 = teamEntity4;
					list = list2;
					TraceRt.WO((list), (524936825));
					goto IL_00f9;
				case 0:
					((TeamEntity)(self)).TeamId = (TeamId);
					teamEntity3 = self;
					list = new List<Unit>();
					if (TraceRt.On)
					{
						list2 = list;
						teamEntity4 = teamEntity3;
						num = 4;
						continue;
					}
					goto IL_00f9;
				case 1:
					teamEntity2 = teamEntity;
					battleBuildConf2 = battleBuildConf;
					TraceRt.WO((battleBuildConf2), (34646010));
					goto IL_0114;
				case 5:
					{
						teamEntity.BattleConf = battleBuildConf;
						return;
					}
					IL_0114:
					battleBuildConf = battleBuildConf2;
					teamEntity = teamEntity2;
					num = 5;
					continue;
					IL_00f9:
					list2 = list;
					teamEntity4 = teamEntity3;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((137001737), (TeamId));
			goto IL_0073;
		}

		public static void AddTeamMember(this TeamEntity self, Unit unit, bool bBackUp = false, bool bIgnoreEff = true, bool bNotFreshShow = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_02a9;
			IL_02a9:
			num = 10;
			goto IL_000c;
			IL_000c:
			List<Unit> list3 = default;
			Unit unit4 = default;
			int num4 = default;
			int num5 = default;
			List<Unit> list2 = default;
			Unit unit3 = default;
			int num2 = default;
			while (true)
			{
				List<Unit> list4;
				Unit unit5;
				int num3;
				List<Unit> list;
				Unit unit2;
				switch (num)
				{
				case 11:
					list4 = list3;
					unit5 = unit4;
					TraceRt.WS((470397121));
					goto IL_039a;
				case 12:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
					{
						team = self,
						unit = unit,
						bIgnoreEff = bIgnoreEff
					}));
					return;
				case 0:
					num = ((((uint)num4 | (bBackUp ? 1u : 0u)) != 0) ? 18 : 12);
					continue;
				case 17:
					list4 = self._teamMember;
					unit5 = unit;
					if (TraceRt.On)
					{
						unit4 = unit5;
						list3 = list4;
						num = 11;
						continue;
					}
					goto IL_039a;
				case 8:
					list3.Add(unit4);
					goto IL_020a;
				case 20:
					num5 = 0;
					goto IL_01e5;
				case 6:
					num3 = ((self._teamMember.Count > (1)) ? 1 : 0);
					goto IL_03ca;
				case 7:
					list2.Add(unit3);
					goto IL_020a;
				case 4:
					if (num5 < self._backupMember.Count)
					{
						num = 19;
					}
					else
					{
						num = (bBackUp ? 1 : 17);
					}
					continue;
				case 3:
					list = list2;
					unit2 = unit3;
					TraceRt.WS((0x3C8BDAB6 ^ 917242075));
					goto IL_03ba;
				case 13:
					num2 += 1;
					goto IL_02c4;
				case 19:
					if (self._backupMember[num5] == unit)
					{
						return;
					}
					num = 16;
					continue;
				case 9:
					num = ((((TeamEntity)(self)).state != (ETeamState)(1)) ? 14 : 6);
					continue;
				case 2:
					if (self._teamMember[num2] == unit)
					{
						return;
					}
					num = 13;
					continue;
				case 16:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_01e5;
				case 10:
					num2 = 0;
					goto IL_02c4;
				case 14:
					num3 = 0;
					goto IL_03ca;
				case 1:
					list = self._backupMember;
					unit2 = unit;
					if (TraceRt.On)
					{
						unit3 = unit2;
						list2 = list;
						num = 3;
						continue;
					}
					goto IL_03ba;
				case 5:
					num = ((num2 < self._teamMember.Count) ? 2 : 20);
					continue;
				case 18:
					{
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
						{
							team = self,
							unit = unit,
							bPauseLogic = ((byte)(1) != 0),
							bIgnoreEff = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
						}));
						return;
					}
					IL_03ca:
					num4 = num3;
					num = 0;
					continue;
					IL_01e5:
					num = 4;
					continue;
					IL_020a:
					if (!bNotFreshShow)
					{
						num = 9;
						continue;
					}
					return;
					IL_039a:
					unit4 = unit5;
					list3 = list4;
					num = 8;
					continue;
					IL_02c4:
					num = 5;
					continue;
					IL_03ba:
					unit3 = unit2;
					list2 = list;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E3((483329397), (bBackUp ? 1 : 0), (bIgnoreEff ? 1 : 0), (bNotFreshShow ? 1 : 0));
			goto IL_02a9;
		}

		public static void BuildBattleConf(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_012a;
			IL_012a:
			num = 9;
			goto IL_000b;
			IL_000b:
			TeamPresetComponent teamPresetComponent2 = default;
			BattleBuildConf battleBuildConf2 = default;
			BattleBuildConf battleBuildConf4 = default;
			int num4 = default;
			BattleBuildConf battleBuildConf11 = default;
			TeamEntity teamEntity2 = default;
			TeamPresetComponent teamPresetComponent4 = default;
			BattleBuildConf battleBuildConf6 = default;
			BattleBuildConf battleBuildConf8 = default;
			int num6 = default;
			int num7 = default;
			BattleBuildConf battleBuildConf9 = default;
			BattleBuildConf battleBuildConf10 = default;
			TeamPresetComponent teamPresetComponent5 = default;
			TeamPresetComponent teamPresetComponent17 = default;
			BattleBuildConf battleBuildConf33 = default;
			BattleBuildConf battleBuildConf34 = default;
			object obj4 = default;
			object obj = default;
			BattleBuildConf battleBuildConf17 = default;
			BattleBuildConf battleBuildConf16 = default;
			TeamPresetComponent teamPresetComponent9 = default;
			BattleBuildConf battleConf = default;
			BattleBuildConf battleBuildConf18 = default;
			BattleBuildConf battleBuildConf19 = default;
			TeamPresetComponent teamPresetComponent10 = default;
			List<TacticInfo> list7 = default;
			List<TacticInfo> list8 = default;
			List<TacticInfo> list10 = default;
			TeamPresetComponent teamPresetComponent7 = default;
			BattleBuildConf battleBuildConf14 = default;
			BattleBuildConf battleBuildConf13 = default;
			BattleBuildConf battleBuildConf24 = default;
			BattleBuildConf battleBuildConf22 = default;
			TeamPresetComponent teamPresetComponent12 = default;
			List<TacticInfo> list5 = default;
			List<TacticInfo> list4 = default;
			TeamPresetComponent teamPresetComponent16 = default;
			BattleBuildConf battleBuildConf31 = default;
			BattleBuildConf battleBuildConf32 = default;
			int num11 = default;
			int num2 = default;
			TeamEntity teamEntity = default;
			List<TacticInfo> list = default;
			while (true)
			{
				TeamEntity teamEntity4;
				BattleBuildConf battleBuildConf20;
				TeamPresetComponent teamPresetComponent3;
				BattleBuildConf battleBuildConf5;
				BattleBuildConf battleBuildConf7;
				int num5;
				TeamPresetComponent teamPresetComponent13;
				BattleBuildConf battleBuildConf25;
				BattleBuildConf battleBuildConf26;
				object obj3;
				List<TacticInfo> list11;
				List<TacticInfo> list9;
				List<TacticInfo> list6;
				TeamPresetComponent teamPresetComponent14;
				BattleBuildConf battleBuildConf27;
				BattleBuildConf battleBuildConf28;
				int num9;
				TeamPresetComponent teamPresetComponent15;
				BattleBuildConf battleBuildConf29;
				BattleBuildConf battleBuildConf30;
				int num10;
				TeamPresetComponent teamPresetComponent11;
				BattleBuildConf battleBuildConf21;
				BattleBuildConf battleBuildConf23;
				object obj2;
				List<TacticInfo> list2;
				List<TacticInfo> list3;
				TeamPresetComponent teamPresetComponent;
				BattleBuildConf battleBuildConf;
				BattleBuildConf battleBuildConf3;
				int num3;
				TeamEntity teamEntity3;
				int num8;
				List<TacticInfo> list12;
				switch (num)
				{
				case 16:
				{
					TeamPresetComponent teamPresetComponent19 = teamPresetComponent2;
					BattleBuildConf battleBuildConf36 = battleBuildConf2;
					battleBuildConf4.boardSize = num4;
					BattleBuildConf battleBuildConf37 = battleBuildConf36;
					((TeamPresetComponent)(teamPresetComponent19)).Build((BattleBuildConf)(battleBuildConf37), (TeamSaveData)(self.DataSource), (BoardData)(null), (TeamExtraBuildData)(((TeamEntity)(self)).ExtraBuildData), (List<ChessBuildResult>)(null));
					teamEntity4 = self;
					battleBuildConf20 = battleBuildConf37;
					if (TraceRt.On)
					{
						battleBuildConf11 = battleBuildConf20;
						teamEntity2 = teamEntity4;
						num = 2;
						continue;
					}
					goto IL_04ef;
				}
				case 10:
					teamPresetComponent3 = teamPresetComponent4;
					battleBuildConf5 = battleBuildConf6;
					battleBuildConf7 = battleBuildConf8;
					num5 = num6;
					if (TraceRt.On)
					{
						num7 = num5;
						battleBuildConf9 = battleBuildConf7;
						battleBuildConf10 = battleBuildConf5;
						teamPresetComponent5 = teamPresetComponent3;
						num = 22;
						continue;
					}
					goto IL_0472;
				case 17:
					teamPresetComponent13 = teamPresetComponent17;
					battleBuildConf25 = battleBuildConf33;
					battleBuildConf26 = battleBuildConf34;
					obj3 = obj4;
					if (TraceRt.On)
					{
						obj = obj3;
						battleBuildConf17 = battleBuildConf26;
						battleBuildConf16 = battleBuildConf25;
						teamPresetComponent9 = teamPresetComponent13;
						num = 14;
						continue;
					}
					goto IL_0417;
				case 25:
				{
					TeamPresetComponent teamPresetComponent8 = teamPresetComponent9;
					BattleBuildConf battleBuildConf15 = battleBuildConf16;
					battleBuildConf17.dataSource = (TeamSaveData)obj;
					if (battleConf == null)
					{
						battleBuildConf18 = battleBuildConf15;
						battleBuildConf19 = battleBuildConf15;
						teamPresetComponent10 = teamPresetComponent8;
						num = 6;
					}
					else
					{
						battleBuildConf18 = battleBuildConf15;
						battleBuildConf19 = battleBuildConf15;
						teamPresetComponent10 = teamPresetComponent8;
						num = 15;
					}
					continue;
				}
				case 22:
					teamPresetComponent3 = teamPresetComponent5;
					battleBuildConf5 = battleBuildConf10;
					battleBuildConf7 = battleBuildConf9;
					num5 = TraceRt.WI((num7), (497947780));
					goto IL_0472;
				case 13:
					list7.Clear();
					list11 = self.Tactic;
					list9 = self.BattleConf.Tactic;
					if (TraceRt.On)
					{
						list8 = list9;
						list10 = list11;
						num = 26;
						continue;
					}
					goto IL_0527;
				case 19:
					list6 = list7;
					TraceRt.WS((74877846));
					goto IL_050b;
				case 6:
					teamPresetComponent14 = teamPresetComponent10;
					battleBuildConf27 = battleBuildConf19;
					battleBuildConf28 = battleBuildConf18;
					num9 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_044c;
				case 28:
					teamPresetComponent15 = teamPresetComponent7;
					battleBuildConf29 = battleBuildConf14;
					battleBuildConf30 = battleBuildConf13;
					num10 = 0;
					goto IL_04a7;
				case 9:
				{
					TeamPresetComponent teamPresetComponent18 = ((Entity)(((Entity)(self)).GetParent<TeamComponent>())).GetOrAddComponent<TeamPresetComponent>();
					battleConf = self.BattleConf;
					BattleBuildConf battleBuildConf35 = new BattleBuildConf();
					if (battleConf == null)
					{
						battleBuildConf24 = battleBuildConf35;
						battleBuildConf22 = battleBuildConf35;
						teamPresetComponent12 = teamPresetComponent18;
						num = 7;
					}
					else
					{
						battleBuildConf24 = battleBuildConf35;
						battleBuildConf22 = battleBuildConf35;
						teamPresetComponent12 = teamPresetComponent18;
						num = 5;
					}
					continue;
				}
				case 5:
					teamPresetComponent11 = teamPresetComponent12;
					battleBuildConf21 = battleBuildConf22;
					battleBuildConf23 = battleBuildConf24;
					obj2 = battleConf.dataSource;
					goto IL_03f1;
				case 23:
					list2 = list5;
					list3 = list4;
					TraceRt.WS((819440354 ^ 0x34A6A13B));
					goto IL_055f;
				case 0:
					teamPresetComponent = teamPresetComponent16;
					battleBuildConf = battleBuildConf31;
					battleBuildConf3 = battleBuildConf32;
					num3 = num11;
					if (TraceRt.On)
					{
						num4 = num3;
						battleBuildConf4 = battleBuildConf3;
						battleBuildConf2 = battleBuildConf;
						teamPresetComponent2 = teamPresetComponent;
						num = 11;
						continue;
					}
					goto IL_04cd;
				case 2:
					teamEntity4 = teamEntity2;
					battleBuildConf20 = battleBuildConf11;
					TraceRt.WO((battleBuildConf20), (5702350));
					goto IL_04ef;
				case 21:
					list5.AddRange(list4);
					teamEntity3 = self;
					num8 = self.BattleConf.boardSize;
					if (TraceRt.On)
					{
						num2 = num8;
						teamEntity = teamEntity3;
						num = 3;
						continue;
					}
					goto IL_057d;
				case 4:
					teamPresetComponent15 = teamPresetComponent7;
					battleBuildConf29 = battleBuildConf14;
					battleBuildConf30 = battleBuildConf13;
					num10 = battleConf.boardSize;
					goto IL_04a7;
				case 27:
					list12 = list;
					TraceRt.WS((ExprUtility.Xor((1795590368), (1900094023))));
					goto IL_0543;
				case 15:
					teamPresetComponent14 = teamPresetComponent10;
					battleBuildConf27 = battleBuildConf19;
					battleBuildConf28 = battleBuildConf18;
					num9 = battleConf.boardID;
					goto IL_044c;
				case 14:
					teamPresetComponent13 = teamPresetComponent9;
					battleBuildConf25 = battleBuildConf16;
					battleBuildConf26 = battleBuildConf17;
					obj3 = obj;
					TraceRt.WO((obj3), (345902564));
					goto IL_0417;
				case 7:
					teamPresetComponent11 = teamPresetComponent12;
					battleBuildConf21 = battleBuildConf22;
					battleBuildConf23 = battleBuildConf24;
					obj2 = null;
					goto IL_03f1;
				case 12:
					list10.AddRange(list8);
					list12 = self.BackUpTactic;
					if (TraceRt.On)
					{
						list = list12;
						num = 27;
						continue;
					}
					goto IL_0543;
				case 26:
					list11 = list10;
					list9 = list8;
					TraceRt.WS((402261663));
					goto IL_0527;
				case 20:
				{
					TeamPresetComponent teamPresetComponent6 = teamPresetComponent5;
					BattleBuildConf battleBuildConf12 = battleBuildConf10;
					battleBuildConf9.boardID = num7;
					if (battleConf == null)
					{
						battleBuildConf13 = battleBuildConf12;
						battleBuildConf14 = battleBuildConf12;
						teamPresetComponent7 = teamPresetComponent6;
						num = 28;
					}
					else
					{
						battleBuildConf13 = battleBuildConf12;
						battleBuildConf14 = battleBuildConf12;
						teamPresetComponent7 = teamPresetComponent6;
						num = 4;
					}
					continue;
				}
				case 3:
					teamEntity3 = teamEntity;
					num8 = TraceRt.WI((num2), (311166995));
					goto IL_057d;
				case 18:
					teamEntity2.BattleConf = battleBuildConf11;
					list6 = self.Tactic;
					if (TraceRt.On)
					{
						list7 = list6;
						num = 19;
						continue;
					}
					goto IL_050b;
				case 24:
					list.Clear();
					list2 = self.BackUpTactic;
					list3 = self.BattleConf.BackUpTactic;
					if (TraceRt.On)
					{
						list4 = list3;
						list5 = list2;
						num = 23;
						continue;
					}
					goto IL_055f;
				case 11:
					teamPresetComponent = teamPresetComponent2;
					battleBuildConf = battleBuildConf2;
					battleBuildConf3 = battleBuildConf4;
					num3 = TraceRt.WI((num4), (483995032));
					goto IL_04cd;
				case 8:
					{
						teamEntity.BoardSize = num2;
						return;
					}
					IL_0527:
					list8 = list9;
					list10 = list11;
					num = 12;
					continue;
					IL_04ef:
					battleBuildConf11 = battleBuildConf20;
					teamEntity2 = teamEntity4;
					num = 18;
					continue;
					IL_0543:
					list = list12;
					num = 24;
					continue;
					IL_0472:
					num7 = num5;
					battleBuildConf9 = battleBuildConf7;
					battleBuildConf10 = battleBuildConf5;
					teamPresetComponent5 = teamPresetComponent3;
					num = 20;
					continue;
					IL_057d:
					num2 = num8;
					teamEntity = teamEntity3;
					num = 8;
					continue;
					IL_04cd:
					num4 = num3;
					battleBuildConf4 = battleBuildConf3;
					battleBuildConf2 = battleBuildConf;
					teamPresetComponent2 = teamPresetComponent;
					num = 16;
					continue;
					IL_055f:
					list4 = list3;
					list5 = list2;
					num = 21;
					continue;
					IL_03f1:
					obj4 = obj2;
					battleBuildConf34 = battleBuildConf23;
					battleBuildConf33 = battleBuildConf21;
					teamPresetComponent17 = teamPresetComponent11;
					num = 17;
					continue;
					IL_0417:
					obj = obj3;
					battleBuildConf17 = battleBuildConf26;
					battleBuildConf16 = battleBuildConf25;
					teamPresetComponent9 = teamPresetComponent13;
					num = 25;
					continue;
					IL_04a7:
					num11 = num10;
					battleBuildConf32 = battleBuildConf30;
					battleBuildConf31 = battleBuildConf29;
					teamPresetComponent16 = teamPresetComponent15;
					num = 0;
					continue;
					IL_044c:
					num6 = num9;
					battleBuildConf8 = battleBuildConf28;
					battleBuildConf6 = battleBuildConf27;
					teamPresetComponent4 = teamPresetComponent14;
					num = 10;
					continue;
					IL_050b:
					list7 = list6;
					num = 13;
					continue;
				}
				break;
			}
			TraceRt.E0((10058115));
			goto IL_012a;
		}

		public static void RebuildTeamBattleConf(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_006f;
			IL_006f:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self.BattleConf.dataSource != null)
					{
						num = 1;
						continue;
					}
					goto IL_0067;
				case 1:
					((TeamEntity)(self)).BuildBattleConf();
					goto IL_0067;
				case 2:
					{
						((TeamEntity)(self)).ResetAttr();
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TeamRebuildFinish
						{
							team = self,
							TeamId = ((TeamEntity)(self)).TeamId
						}));
						return;
					}
					IL_0067:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((265281693));
			goto IL_006f;
		}

		public static int GetChessIDByTeamCode(this TeamEntity self, int code)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_004d;
			IL_004d:
			num = 0;
			goto IL_0009;
			IL_0009:
			BattleCharacterConf current2 = default;
			BattleCharacterConf current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (code >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_0068;
					}
					switch (0)
					{
					}
					List<BattleCharacterConf>.Enumerator enumerator = self.BattleConf.BackUpCharacterConfs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_016c:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_014e;
								case 2:
									return current2.ChessID;
								}
								current2 = enumerator.Current;
								if (current2.TeamCode == code)
								{
									num = 2;
									continue;
								}
								goto IL_016c;
								continue;
								end_IL_014e:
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
					goto IL_01e8;
				}
				case 2:
					{
						List<BattleCharacterConf>.Enumerator enumerator = self.BattleConf.CharacterConfs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00de:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008b;
										}
										num = 2;
										continue;
									case 0:
										return current.ChessID;
									}
									current = enumerator.Current;
									if (current.TeamCode == code)
									{
										num = 0;
										continue;
									}
									goto IL_00de;
									continue;
									end_IL_008b:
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
						goto IL_01e8;
					}
					IL_01e8:
					return 0 switch
					{
						_ => 0, 
					};
				}
				break;
				IL_0068:
				num = 2;
			}
			TraceRt.E1((390168986), (code));
			goto IL_004d;
		}

		public static int GetChessCntOnDataSource(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((TeamSaveData)(self.BattleConf.dataSource)).GetNoCharacterChessCntOnBoard();
				case 1:
					num = ((self.BattleConf.dataSource == null) ? 3 : 0);
					continue;
				case 3:
					return 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-638535573), (727618333))));
			goto IL_0046;
		}

		public static void ShowRebuiltUnit(this TeamEntity self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0125;
			IL_0125:
			num = 6;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
					{
						team = self,
						unit = unit,
						bIgnoreEff = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					}));
					return;
				case 1:
					if (unit == ((TeamEntity)(self)).GetCurMainMember())
					{
						num = 0;
						continue;
					}
					return;
				case 6:
					BattleUtil.ForceTickFrame((Unit)(unit));
					num = ((((TeamEntity)(self)).state == ETeamState.View) ? 2 : 1);
					continue;
				case 2:
					if (self.viewForceIdx >= 0)
					{
						num = 4;
						continue;
					}
					goto IL_00f0;
				case 4:
					if (((Unit)(unit)).TeamCode == self.viewForceIdx)
					{
						goto IL_00f0;
					}
					return;
				case 3:
					{
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
						{
							team = self,
							unit = unit,
							bIgnoreEff = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
						}));
						return;
					}
					IL_00f0:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((337889238));
			goto IL_0125;
		}

		private static Unit CreateMemberUnit(this TeamEntity self, BattleCharacterConf conf, bool bIgnorEff, bool tempRebuild, List<Unit> needTickUnits)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_0008;
			}
			goto IL_014c;
			IL_014c:
			num = 6;
			goto IL_0008;
			IL_0008:
			UnitInfo unitInfo16 = default;
			UnitInfo unitInfo17 = default;
			TSVector tSVector3 = default;
			TeamEntity teamEntity = default;
			Unit unit5 = default;
			int num11 = default;
			int num10 = default;
			UnitInfo unitInfo2 = default;
			UnitInfo unitInfo3 = default;
			int num2 = default;
			Unit unit2 = default;
			Unit unit3 = default;
			List<Unit> list2 = default;
			UnitInfo unitInfo6 = default;
			UnitInfo unitInfo5 = default;
			int num4 = default;
			int num5 = default;
			UnitInfo unitInfo7 = default;
			UnitInfo unitInfo9 = default;
			TeamEntity teamEntity3 = default;
			Unit unit7 = default;
			int num14 = default;
			int num15 = default;
			int num16 = default;
			TSVector tSVector2 = default;
			UnitInfo unitInfo14 = default;
			UnitInfo unitInfo12 = default;
			TSVector tSVector4 = default;
			while (true)
			{
				UnitInfo unitInfo20;
				UnitInfo unitInfo19;
				TSVector tSVector5;
				TeamEntity teamEntity2;
				Unit unit6;
				int num12;
				int num13;
				bool flag;
				UnitInfo unitInfo15;
				UnitInfo unitInfo18;
				int num7;
				List<Unit> list;
				Unit unit;
				UnitInfo unitInfo10;
				UnitInfo unitInfo8;
				int num6;
				UnitInfo unitInfo;
				UnitInfo unitInfo4;
				int num3;
				UnitInfo unitInfo11;
				UnitInfo unitInfo13;
				TSVector tSVector;
				switch (num)
				{
				case 13:
					unitInfo20 = unitInfo16;
					unitInfo19 = unitInfo17;
					tSVector5 = __TraceHelpers.W_TSVector((tSVector3), (122853258));
					goto IL_03a0;
				case 7:
					teamEntity2 = teamEntity;
					unit6 = unit5;
					num12 = num11;
					num13 = num10;
					flag = (bIgnorEff ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					goto IL_043d;
				case 4:
					teamEntity2 = teamEntity;
					unit6 = unit5;
					num12 = num11;
					num13 = num10;
					flag = bIgnorEff;
					goto IL_043d;
				case 0:
					unitInfo15 = unitInfo2;
					unitInfo18 = unitInfo3;
					num7 = TraceRt.WI((num2), (192897252));
					goto IL_03c2;
				case 9:
					list = needTickUnits;
					unit = unit2;
					if (TraceRt.On)
					{
						unit3 = unit;
						list2 = list;
						num = 16;
						continue;
					}
					goto IL_0461;
				case 18:
					unitInfo10 = unitInfo6;
					unitInfo5.TeamCode = num4;
					unitInfo8 = unitInfo10;
					num6 = conf.Info.StyleID;
					if (TraceRt.On)
					{
						num5 = num6;
						unitInfo7 = unitInfo8;
						unitInfo9 = unitInfo10;
						num = 3;
						continue;
					}
					goto IL_0406;
				case 17:
					list2.Add(unit3);
					goto IL_0470;
				case 10:
					unitInfo = unitInfo6;
					unitInfo4 = unitInfo5;
					num3 = TraceRt.WI((num4), (448681139));
					goto IL_03e4;
				case 15:
					((TeamEntity)(teamEntity3)).AddTeamMember((Unit)(unit7), (((byte)num14)) != 0, (((byte)num15)) != 0, (((byte)num16)) != 0);
					if (!bIgnorEff)
					{
						num = 9;
						continue;
					}
					goto IL_0470;
				case 14:
					unitInfo11 = new UnitInfo();
					((UnitInfo)(unitInfo11)).Type = (1);
					((UnitInfo)(unitInfo11)).ConfigId = (((BattleCharacterConf)(conf)).ID);
					unitInfo13 = unitInfo11;
					tSVector = ((TeamEntity)(self)).InitPos;
					if (TraceRt.On)
					{
						tSVector2 = tSVector;
						unitInfo14 = unitInfo13;
						unitInfo12 = unitInfo11;
						num = 2;
						continue;
					}
					goto IL_037e;
				case 3:
					unitInfo10 = unitInfo9;
					unitInfo8 = unitInfo7;
					num6 = TraceRt.WI((num5), (ExprUtility.Xor((1493137045), (1182835223))));
					goto IL_0406;
				case 5:
					unitInfo20 = unitInfo12;
					unitInfo14.Pos = tSVector2;
					unitInfo19 = unitInfo20;
					tSVector5 = tSVector4;
					if (TraceRt.On)
					{
						tSVector3 = tSVector5;
						unitInfo17 = unitInfo19;
						unitInfo16 = unitInfo20;
						num = 13;
						continue;
					}
					goto IL_03a0;
				case 11:
				{
					UnitInfo unitInfo21 = unitInfo9;
					unitInfo7.Style = num5;
					UnitInfo unitInfo22 = unitInfo21;
					Scene scene = ((Entity)(self)).DomainScene();
					unit2 = UnitFactory.CreateBasic((Scene)(scene), (UnitInfo)(unitInfo22), (((byte)(0))) != 0);
					UnitFactory.SetupForBattle((Scene)(scene), (Unit)(unit2), (UnitInfo)(null));
					BattleUtil.ChangeMaterial2P((Scene)(scene), (Unit)(unit2), ((TeamEntitySystem.IsEnemyTeam((TeamEntity)(self)) ? ((byte)1) : ((byte)0))) != 0);
					Unit unit4 = unit2;
					int num8 = 0;
					int num9 = 1;
					if (!tempRebuild)
					{
						num10 = num9;
						num11 = num8;
						unit5 = unit4;
						teamEntity = self;
						num = 7;
					}
					else
					{
						num10 = num9;
						num11 = num8;
						unit5 = unit4;
						teamEntity = self;
						num = 4;
					}
					continue;
				}
				case 6:
					tSVector4 = (((TeamEntity)(self)).InitRot) * (TSVector.forward);
					if ((tSVector4) == (TSVector.zero))
					{
						tSVector4 = TSVector.forward;
					}
					num = 14;
					continue;
				case 16:
					list = list2;
					unit = unit3;
					TraceRt.WS((448295180));
					goto IL_0461;
				case 8:
					unitInfo15 = unitInfo16;
					unitInfo17.Forward = tSVector3;
					unitInfo18 = unitInfo15;
					num7 = ((TeamEntity)(self)).TeamId;
					if (TraceRt.On)
					{
						num2 = num7;
						unitInfo3 = unitInfo18;
						unitInfo2 = unitInfo15;
						num = 0;
						continue;
					}
					goto IL_03c2;
				case 2:
					unitInfo11 = unitInfo12;
					unitInfo13 = unitInfo14;
					tSVector = __TraceHelpers.W_TSVector((tSVector2), (ExprUtility.Add((855553790), (-324531593))));
					goto IL_037e;
				case 1:
					{
						unitInfo = unitInfo2;
						unitInfo3.Group = num2;
						unitInfo4 = unitInfo;
						num3 = conf.TeamCode;
						if (TraceRt.On)
						{
							num4 = num3;
							unitInfo5 = unitInfo4;
							unitInfo6 = unitInfo;
							num = 10;
							continue;
						}
						goto IL_03e4;
					}
					IL_0406:
					num5 = num6;
					unitInfo7 = unitInfo8;
					unitInfo9 = unitInfo10;
					num = 11;
					continue;
					IL_0461:
					unit3 = unit;
					list2 = list;
					num = 17;
					continue;
					IL_03a0:
					tSVector3 = tSVector5;
					unitInfo17 = unitInfo19;
					unitInfo16 = unitInfo20;
					num = 8;
					continue;
					IL_03c2:
					num2 = num7;
					unitInfo3 = unitInfo18;
					unitInfo2 = unitInfo15;
					num = 1;
					continue;
					IL_037e:
					tSVector2 = tSVector;
					unitInfo14 = unitInfo13;
					unitInfo12 = unitInfo11;
					num = 5;
					continue;
					IL_043d:
					num16 = (flag ? 1 : 0);
					num15 = num13;
					num14 = num12;
					unit7 = unit6;
					teamEntity3 = teamEntity2;
					num = 15;
					continue;
					IL_03e4:
					num4 = num3;
					unitInfo5 = unitInfo4;
					unitInfo6 = unitInfo;
					num = 18;
					continue;
					IL_0470:
					return unit2;
				}
				break;
			}
			TraceRt.E2((382149514), (bIgnorEff ? 1 : 0), (tempRebuild ? 1 : 0));
			goto IL_014c;
		}

		private unsafe static void DestroyMemberUnit(this TeamEntity self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_00c0;
			IL_00c0:
			num = 4;
			goto IL_0009;
			IL_0009:
			Unit unit6 = default;
			List<Unit> list18 = default;
			List<Unit> list = default;
			Unit unit2 = default;
			List<Unit> list2 = default;
			int num5 = default;
			int num2 = default;
			int num7 = default;
			List<OnStageShowMode> list7 = default;
			List<int> list17 = default;
			int num16 = default;
			int num3 = default;
			UnitComponent unitComponent = default;
			List<int> list15 = default;
			int num14 = default;
			Dictionary<string, PuppetInfo> dictionary = default;
			int num10 = default;
			List<string> list5 = default;
			PuppetOwnerComponent puppetOwnerComponent = default;
			int num4 = default;
			List<Unit> list4 = default;
			Unit unit4 = default;
			List<string> list9 = default;
			List<int> list13 = default;
			int num12 = default;
			Unit unit5 = default;
			List<int> list11 = default;
			int num9 = default;
			PuppetInfo value = default;
			while (true)
			{
				List<Unit> list20;
				Unit unit8;
				List<Unit> list19;
				Unit unit7;
				switch (num)
				{
				case 4:
					list20 = self._teamMember;
					unit8 = unit;
					if (TraceRt.On)
					{
						unit6 = unit8;
						list18 = list20;
						num = 3;
						continue;
					}
					goto IL_00dc;
				case 3:
					list20 = list18;
					unit8 = unit6;
					TraceRt.WS((344114934));
					goto IL_00dc;
				case 1:
					list19 = list;
					unit7 = unit2;
					TraceRt.WS((ExprUtility.Xor((-1913259072), (-1856808121))));
					goto IL_00fc;
				case 2:
					list18.Remove(unit6);
					list19 = self._backupMember;
					unit7 = unit;
					if (TraceRt.On)
					{
						unit2 = unit7;
						list = list19;
						num = 1;
						continue;
					}
					goto IL_00fc;
				case 0:
					{
						list.Remove(unit2);
						PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list2)));
						try
						{
							num = 34;
							while (true)
							{
								List<OnStageShowMode> list6;
								int num6;
								List<int> list14;
								int num13;
								Dictionary<string, PuppetInfo> dictionary2;
								List<string> list8;
								List<int> list16;
								int num15;
								List<int> list12;
								int num11;
								List<int> list10;
								int num8;
								List<Unit> list3;
								Unit unit3;
								switch (num)
								{
								case 27:
									num5 = 0;
									goto IL_082d;
								case 42:
									num2 = self.OnStageShowModeList.Count - (1);
									goto IL_0674;
								case 1:
									list6 = self.OnStageShowModeList;
									num6 = num2;
									if (TraceRt.On)
									{
										num7 = num6;
										list7 = list6;
										num = 21;
										continue;
									}
									break;
								case 37:
									list17.Remove(num16);
									num3 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_02f2;
								case 13:
									((UnitComponent)(unitComponent)).Remove((((Unit)(list2[num5])).LogicId));
									num5 += 1;
									goto IL_082d;
								case 17:
									list7.RemoveAt(num7);
									goto IL_065c;
								case 4:
									list14 = list15;
									num13 = num14;
									TraceRt.WS((65720596));
									goto IL_08e3;
								case 7:
									((UnitComponent)(unitComponent)).Remove((((Unit)(unit)).LogicId));
									return;
								case 39:
									dictionary2 = dictionary;
									TraceRt.WS((447130236));
									goto IL_08a5;
								case 19:
									((DisposeObject)(list2[num10])).Dispose();
									num10 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_02b4;
								case 33:
									unitComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<UnitComponent>();
									num = ((unitComponent != null) ? 27 : 8);
									continue;
								case 9:
									list5 = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList;
									num4 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_03d8;
								case 20:
									num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_03d8;
								case 46:
									list4.Add(unit4);
									goto IL_0668;
								case 16:
									if (num10 < list2.Count)
									{
										num = 19;
										continue;
									}
									return;
								case 45:
									num2 -= 1;
									goto IL_0674;
								case 3:
									list8 = list9;
									TraceRt.WS((220067200));
									goto IL_0889;
								case 5:
									list13.Remove(num12);
									list16 = self.curSkillOwner_ForRoundEnd;
									num15 = ((Unit)(list2[num3])).LogicId;
									if (TraceRt.On)
									{
										num16 = num15;
										list17 = list16;
										num = 41;
										continue;
									}
									goto IL_0923;
								case 2:
									list12 = list13;
									num11 = num12;
									TraceRt.WS((182029925));
									goto IL_0903;
								case 8:
									((DisposeObject)(unit)).Dispose();
									num10 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_02b4;
								case 18:
									unit5 = self.OnStageShowModeList[num2].unit;
									if (unit5 != unit)
									{
										num = 26;
										continue;
									}
									goto IL_039b;
								case 36:
									list11.Remove(num9);
									list14 = self.curSkillOwner_ForRoundEnd;
									num13 = ((Unit)(unit)).LogicId;
									if (TraceRt.On)
									{
										num14 = num13;
										list15 = list14;
										num = 4;
										continue;
									}
									goto IL_08e3;
								case 11:
									if (((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic.TryGetValue(list5[num4], out value) && value != null)
									{
										num = 43;
										continue;
									}
									goto IL_0668;
								case 6:
									num = ((num2 < 0) ? 31 : 18);
									continue;
								case 41:
									list16 = list17;
									num15 = num16;
									TraceRt.WS((ExprUtility.Multiply((-1628749749), (1615151160))));
									goto IL_0923;
								case 25:
									list15.Remove(num14);
									num3 = 0;
									goto IL_02f2;
								case 38:
									list10 = list11;
									num8 = num9;
									TraceRt.WS((354897662));
									goto IL_08c3;
								case 32:
									num = ((num4 < list5.Count) ? 11 : 12);
									continue;
								case 30:
									if (!((Entity)(value.puppet)).IsDisposed)
									{
										num = 15;
										continue;
									}
									goto IL_0668;
								case 24:
									((TeamEntity)(self)).recordMember = (Unit)(null);
									goto IL_0737;
								case 29:
									((TeamEntity)(self)).ChangeSkill_SetInfo((CChangeSkill)(null), (Unit)(null));
									goto IL_079c;
								default:
									puppetOwnerComponent = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
									if (puppetOwnerComponent != null)
									{
										num = 9;
										continue;
									}
									goto IL_0528;
								case 23:
									list12 = self.curSkillOwner_ForAttackEnd;
									num11 = ((Unit)(list2[num3])).LogicId;
									if (TraceRt.On)
									{
										num12 = num11;
										list13 = list12;
										num = 2;
										continue;
									}
									goto IL_0903;
								case 31:
									if (((TeamEntity)(self)).recordMember == unit)
									{
										num = 24;
										continue;
									}
									goto IL_0737;
								case 28:
									list3 = list4;
									unit3 = unit4;
									TraceRt.WS((474489678));
									goto IL_086b;
								case 14:
									list9.Clear();
									dictionary2 = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetDic;
									if (TraceRt.On)
									{
										dictionary = dictionary2;
										num = 39;
										continue;
									}
									goto IL_08a5;
								case 22:
									list10 = self.curSkillOwner_ForAttackEnd;
									num8 = ((Unit)(unit)).LogicId;
									if (TraceRt.On)
									{
										num9 = num8;
										list11 = list10;
										num = 38;
										continue;
									}
									goto IL_08c3;
								case 40:
									if (((TeamEntity)(self)).changeSkillNewMember != unit)
									{
										goto IL_079c;
									}
									goto IL_0802;
								case 12:
									list8 = ((PuppetOwnerComponent)(puppetOwnerComponent)).PuppetKeyList;
									if (TraceRt.On)
									{
										list9 = list8;
										num = 3;
										continue;
									}
									goto IL_0889;
								case 21:
									list6 = list7;
									num6 = num7;
									TraceRt.WS((439355837));
									break;
								case 10:
									num = ((num5 >= list2.Count) ? 7 : 13);
									continue;
								case 26:
									if (list2.Contains(unit5))
									{
										goto IL_039b;
									}
									goto IL_065c;
								case 0:
									num = ((num3 >= list2.Count) ? 42 : 23);
									continue;
								case 44:
									dictionary.Clear();
									goto IL_0528;
								case 35:
									if (((TeamEntity)(self)).changeSkillOldMember != unit)
									{
										num = 40;
										continue;
									}
									goto IL_0802;
								case 15:
									list3 = list2;
									unit3 = value.puppet;
									if (TraceRt.On)
									{
										unit4 = unit3;
										list4 = list3;
										num = 28;
										continue;
									}
									goto IL_086b;
								case 43:
									{
										if (value.puppet != null)
										{
											num = 30;
											continue;
										}
										goto IL_0668;
									}
									IL_0668:
									num = 20;
									continue;
									IL_03d8:
									num = 32;
									continue;
									IL_0674:
									num = 6;
									continue;
									IL_0802:
									num = 29;
									continue;
									IL_086b:
									unit4 = unit3;
									list4 = list3;
									num = 46;
									continue;
									IL_02b4:
									num = 16;
									continue;
									IL_08a5:
									dictionary = dictionary2;
									num = 44;
									continue;
									IL_0528:
									num = 22;
									continue;
									IL_079c:
									num = 33;
									continue;
									IL_0737:
									num = 35;
									continue;
									IL_08e3:
									num14 = num13;
									list15 = list14;
									num = 25;
									continue;
									IL_08c3:
									num9 = num8;
									list11 = list10;
									num = 36;
									continue;
									IL_065c:
									num = 45;
									continue;
									IL_02f2:
									num = 0;
									continue;
									IL_039b:
									num = 1;
									continue;
									IL_0903:
									num12 = num11;
									list13 = list12;
									num = 5;
									continue;
									IL_082d:
									num = 10;
									continue;
									IL_0923:
									num16 = num15;
									list17 = list16;
									num = 37;
									continue;
									IL_0889:
									list9 = list8;
									num = 14;
									continue;
								}
								num7 = num6;
								list7 = list6;
								num = 17;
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
					IL_00dc:
					unit6 = unit8;
					list18 = list20;
					num = 2;
					continue;
					IL_00fc:
					unit2 = unit7;
					list = list19;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((164223006));
			goto IL_00c0;
		}

		public unsafe static void DestroyAllBackupMembers(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<Unit> list = default;
			List<Unit> list3 = default;
			List<Unit> list2 = default;
			int num2 = default;
			List<Unit> list5 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (self._backupMember.Count != 0)
					{
						goto IL_001d;
					}
					return;
				case 0:
				{
					PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list)));
					try
					{
						num = 4;
						while (true)
						{
							List<Unit> list6;
							List<Unit> list7;
							List<Unit> list4;
							switch (num)
							{
							default:
								list6 = list;
								list7 = self._backupMember;
								if (TraceRt.On)
								{
									list3 = list7;
									list2 = list6;
									num = 6;
									continue;
								}
								goto IL_017c;
							case 1:
								if (num2 >= list.Count)
								{
									return;
								}
								num = 5;
								continue;
							case 2:
								list5.Clear();
								num2 = 0;
								goto IL_00fb;
							case 0:
								list4 = list5;
								TraceRt.WS((70061874));
								break;
							case 6:
								list6 = list2;
								list7 = list3;
								TraceRt.WS((ExprUtility.Xor((668332413), (981803351))));
								goto IL_017c;
							case 3:
								list2.AddRange(list3);
								list4 = self._backupMember;
								if (TraceRt.On)
								{
									list5 = list4;
									num = 0;
									continue;
								}
								break;
							case 5:
								{
									TeamEntitySystem.DestroyMemberUnit((TeamEntity)(self), (Unit)(list[num2]));
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_00fb;
								}
								IL_00fb:
								num = 1;
								continue;
								IL_017c:
								list3 = list7;
								list2 = list6;
								num = 3;
								continue;
							}
							list5 = list4;
							num = 2;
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
				IL_001d:
				num = 0;
			}
			TraceRt.E0((188355533));
			goto IL_003c;
		}

		private static bool IsEnemyTeam(this TeamEntity self)
		{
			int num = 8;
			int num2 = default;
			BattleStateComponent battleStateComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0168;
				case 0:
					num = ((num2 < ((BattleStateComponent)(battleStateComponent)).TeamDatas.Count) ? 5 : 1);
					continue;
				case 5:
					num = ((((BattleStateComponent)(battleStateComponent)).TeamDatas[num2].Item1 == ((TeamEntity)(self)).TeamId) ? 7 : 4);
					continue;
				case 3:
					num2 = 0;
					goto IL_00f3;
				case 9:
					obj2 = ((BattleScriptComponent)(battleScriptComponent)).GetBattleStateComp();
					goto IL_0168;
				case 10:
					battleStateComponent = (BattleStateComponent)obj;
					num = ((battleStateComponent != null) ? 3 : 6);
					continue;
				case 7:
					return ((BattleStateComponent)(battleStateComponent)).TeamDatas[num2].Item2;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num2 += 1;
					goto IL_00f3;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00f3:
					num = 0;
					continue;
					IL_0168:
					obj = obj2;
					num = 10;
					continue;
				}
				BattleScriptComponent battleScriptComponent2 = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleScriptComponent>();
				if (battleScriptComponent2 == null)
				{
					battleScriptComponent = battleScriptComponent2;
					num = 2;
				}
				else
				{
					battleScriptComponent = battleScriptComponent2;
					num = 9;
				}
			}
		}

		public static void RebuildTeam(this TeamEntity self, bool bIgnorEff = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				TeamEntitySystem.RebuildTeamCore((TeamEntity)(self), ((bIgnorEff ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0);
				return;
			}
			TraceRt.E1((133055448), (bIgnorEff ? 1 : 0));
			goto IL_0032;
		}

		private unsafe static void RebuildTeamCore(this TeamEntity self, bool bIgnorEff, bool tempRebuild)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001a;
			IL_001a:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				List<Unit> list = default;
				PooledObject<List<Unit>> pooledObject = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list)));
				try
				{
					num = 1;
					BattleScriptComponent battleScriptComponent = default;
					int num2 = default;
					List<Unit> list2 = default;
					Unit current = default;
					BattleCharacterConf current2 = default;
					List<Unit> list4 = default;
					Unit unit2 = default;
					List<Unit> list16 = default;
					List<Unit> list13 = default;
					List<Unit> list14 = default;
					List<Unit> list5 = default;
					TeamEntity teamEntity = default;
					Unit unit4 = default;
					int num10 = default;
					int num9 = default;
					bool flag3 = default;
					List<Unit> list8 = default;
					Unit unit5 = default;
					TeamEntity teamEntity3 = default;
					Unit unit8 = default;
					int num14 = default;
					int num15 = default;
					int num16 = default;
					int num4 = default;
					BattleCharacterConf current4 = default;
					bool flag4 = default;
					int num6 = default;
					List<Unit> list7 = default;
					List<Unit> list11 = default;
					Unit unit10 = default;
					int num18 = default;
					int num17 = default;
					while (true)
					{
						int num19;
						switch (num)
						{
						case 4:
							battleScriptComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleScriptComponent>();
							num = ((battleScriptComponent == null) ? 0 : 2);
							continue;
						case 3:
							((TeamEntity)(self)).BuildBattleConf();
							if (!self.bInInit)
							{
								num = 4;
								continue;
							}
							break;
						case 0:
							num19 = 0;
							goto IL_010e;
						case 2:
							num19 = (((BattleScriptComponent)(battleScriptComponent)).BInBattle ? 1 : 0);
							goto IL_010e;
						default:
							if (self.DataSource != null)
							{
								num = 3;
								continue;
							}
							break;
						case 5:
							{
								bool flag = (byte)num2 != 0;
								PooledObject<List<Unit>> pooledObject2 = ListPool<Unit>.Get(out *(List<Unit>*)((UIntPtr)(&list2)));
								try
								{
									switch (0)
									{
									default:
									{
										List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0425:
												num = 0;
												while (true)
												{
													List<Unit> list3;
													Unit unit;
													switch (num)
													{
													default:
														((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
														{
															team = self,
															unit = current,
															bPauseLogic = ((byte)(1) != 0),
															bIgnoreEff = ((byte)(1) != 0)
														}));
														goto IL_0431;
													case 0:
													{
														if (!enumerator.MoveNext())
														{
															goto end_IL_0367;
														}
														switch (0)
														{
														}
														current = enumerator.Current;
														bool flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
														List<BattleCharacterConf>.Enumerator enumerator2 = self.BattleConf.CharacterConfs.GetEnumerator();
														try
														{
															while (true)
															{
																IL_01f3:
																num = 1;
																while (true)
																{
																	switch (num)
																	{
																	default:
																		current2 = enumerator2.Current;
																		if (((Unit)(current)).ConfigId == ((BattleCharacterConf)(current2)).ID)
																		{
																			num = 3;
																			continue;
																		}
																		break;
																	case 0:
																		flag2 = (byte)(1) != 0;
																		goto end_IL_01b5;
																	case 1:
																		if (enumerator2.MoveNext())
																		{
																			num = 2;
																			continue;
																		}
																		goto end_IL_01b5;
																	case 3:
																		if (((Unit)(current)).TeamCode != current2.TeamCode)
																		{
																			num = 0;
																			continue;
																		}
																		break;
																	}
																	goto IL_01f3;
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
																((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														if (!flag2)
														{
															switch (0)
															{
															}
															enumerator2 = self.BattleConf.BackUpCharacterConfs.GetEnumerator();
															try
															{
																while (true)
																{
																	IL_02fd:
																	num = 2;
																	while (true)
																	{
																		switch (num)
																		{
																		default:
																		{
																			BattleCharacterConf current3 = enumerator2.Current;
																			if (((Unit)(current)).ConfigId == ((BattleCharacterConf)(current3)).ID)
																			{
																				num = 0;
																				continue;
																			}
																			break;
																		}
																		case 2:
																			if (!enumerator2.MoveNext())
																			{
																				goto end_IL_02ba;
																			}
																			num = 1;
																			continue;
																		case 0:
																			flag2 = (byte)(1) != 0;
																			break;
																		}
																		goto IL_02fd;
																		continue;
																		end_IL_02ba:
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
														}
														if (flag2)
														{
															num = 4;
															continue;
														}
														goto IL_0431;
													}
													case 3:
														list3 = list4;
														unit = unit2;
														TraceRt.WS((525131517));
														break;
													case 2:
														list3 = list2;
														unit = current;
														if (TraceRt.On)
														{
															unit2 = unit;
															list4 = list3;
															num = 3;
															continue;
														}
														break;
													case 1:
														goto IL_041a;
														IL_0431:
														num = 2;
														continue;
													}
													unit2 = unit;
													list4 = list3;
													num = 1;
													continue;
													IL_041a:
													list4.Add(unit2);
													goto IL_0425;
													continue;
													end_IL_0367:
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
											List<Unit> list15;
											List<Unit> list12;
											List<Unit> list17;
											List<Unit> list18;
											switch (num)
											{
											case 1:
												list15 = list16;
												TraceRt.WS((281004584));
												goto IL_0588;
											case 4:
												list13.AddRange(list14);
												list15 = self._backupMember;
												if (TraceRt.On)
												{
													list16 = list15;
													num = 1;
													continue;
												}
												goto IL_0588;
											case 5:
												list16.Clear();
												list12 = self._teamMember;
												if (TraceRt.On)
												{
													list5 = list12;
													num = 0;
													continue;
												}
												goto IL_05a4;
											case 2:
												list17 = list13;
												list18 = list14;
												TraceRt.WS((188226832));
												goto IL_056a;
											default:
												list17 = list2;
												list18 = self._backupMember;
												if (TraceRt.On)
												{
													list14 = list18;
													list13 = list17;
													num = 2;
													continue;
												}
												goto IL_056a;
											case 0:
												list12 = list5;
												TraceRt.WS((495473073));
												goto IL_05a4;
											case 6:
												{
													list5.Clear();
													int num3 = 0;
													List<BattleCharacterConf>.Enumerator enumerator2 = self.BattleConf.CharacterConfs.GetEnumerator();
													try
													{
														while (true)
														{
															IL_066b:
															num = 1;
															while (true)
															{
																TeamEntity teamEntity2;
																Unit unit7;
																int num11;
																int num12;
																bool num13;
																List<Unit> list9;
																Unit unit6;
																List<Unit> list6;
																int num5;
																switch (num)
																{
																case 16:
																	teamEntity2 = teamEntity;
																	unit7 = unit4;
																	num11 = num10;
																	num12 = num9;
																	num13 = bIgnorEff | flag3;
																	goto IL_09b2;
																case 2:
																	list9 = list8;
																	unit6 = unit5;
																	TraceRt.WS((207307888));
																	goto IL_09d8;
																case 17:
																	((TeamEntity)(teamEntity3)).AddTeamMember((Unit)(unit8), (((byte)num14)) != 0, (((byte)num15)) != 0, (((byte)num16)) != 0);
																	if (!(bIgnorEff | flag3))
																	{
																		num = 11;
																		continue;
																	}
																	goto IL_0739;
																case 0:
																	num = ((((Unit)(list2[num4])).ConfigId == ((BattleCharacterConf)(current4)).ID) ? 12 : 9);
																	continue;
																default:
																	current4 = enumerator2.Current;
																	flag4 = (byte)(0) != 0;
																	num4 = 0;
																	goto IL_083b;
																case 8:
																	list6 = list2;
																	num5 = num4;
																	if (TraceRt.On)
																	{
																		num6 = num5;
																		list7 = list6;
																		num = 7;
																		continue;
																	}
																	break;
																case 15:
																	list8.Add(unit5);
																	goto IL_0739;
																case 6:
																	((PhysicsComponent)(((Entity)(list2[num4])).GetComponent<PhysicsComponent>())).SetPositionAndRotation((((TeamEntity)(self)).InitPos), (((TeamEntity)(self)).InitRot), (((byte)(1))) != 0);
																	((Unit)(list2[num4])).Position = (((TeamEntity)(self)).InitPos);
																	((Unit)(list2[num4])).Rotation = (((TeamEntity)(self)).InitRot);
																	goto IL_068f;
																case 13:
																	((Unit)(list2[num4])).TeamCode = (current4.TeamCode);
																	((Unit)(list2[num4])).Style = (current4.Info.StyleID);
																	if (num3 == 0)
																	{
																		num = 6;
																		continue;
																	}
																	goto IL_068f;
																case 10:
																	list7.RemoveAt(num6);
																	flag4 = (byte)(1) != 0;
																	goto IL_0745;
																case 11:
																	list9 = list;
																	unit6 = list2[num4];
																	if (TraceRt.On)
																	{
																		unit5 = unit6;
																		list8 = list9;
																		num = 2;
																		continue;
																	}
																	goto IL_09d8;
																case 18:
																	teamEntity2 = teamEntity;
																	unit7 = unit4;
																	num11 = num10;
																	num12 = num9;
																	num13 = ((bIgnorEff | flag3) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
																	goto IL_09b2;
																case 12:
																{
																	flag3 = ((Unit)(list2[num4])).TeamCode == current4.TeamCode;
																	Unit unit3 = list2[num4];
																	int num7 = 0;
																	int num8 = ExprUtility.Xor((-2097817526), (-2097817525));
																	if (!tempRebuild)
																	{
																		num9 = num8;
																		num10 = num7;
																		unit4 = unit3;
																		teamEntity = self;
																		num = 18;
																	}
																	else
																	{
																		num9 = num8;
																		num10 = num7;
																		unit4 = unit3;
																		teamEntity = self;
																		num = 16;
																	}
																	continue;
																}
																case 9:
																	num4 += 1;
																	goto IL_083b;
																case 7:
																	list6 = list7;
																	num5 = num6;
																	TraceRt.WS((427951540));
																	break;
																case 4:
																	TeamEntitySystem.CreateMemberUnit((TeamEntity)(self), (BattleCharacterConf)(current4), ((bIgnorEff ? ((byte)1) : ((byte)0))) != 0, ((tempRebuild ? ((byte)1) : ((byte)0))) != 0, (List<Unit>)(list));
																	goto IL_08ee;
																case 3:
																	goto IL_0930;
																case 14:
																	if (num4 < list2.Count)
																	{
																		num = 0;
																		continue;
																	}
																	goto IL_0745;
																case 1:
																	{
																		if (enumerator2.MoveNext())
																		{
																			num = 5;
																			continue;
																		}
																		goto end_IL_05e4;
																	}
																	IL_083b:
																	num = 14;
																	continue;
																	IL_09d8:
																	unit5 = unit6;
																	list8 = list9;
																	num = 15;
																	continue;
																	IL_0745:
																	if (!flag4)
																	{
																		num = 4;
																		continue;
																	}
																	goto IL_08ee;
																	IL_09b2:
																	num16 = (num13 ? 1 : 0);
																	num15 = num12;
																	num14 = num11;
																	unit8 = unit7;
																	teamEntity3 = teamEntity2;
																	num = 17;
																	continue;
																	IL_08ee:
																	num = 3;
																	continue;
																	IL_0739:
																	num = 13;
																	continue;
																	IL_068f:
																	num = 8;
																	continue;
																}
																num6 = num5;
																list7 = list6;
																num = 10;
																continue;
																IL_0930:
																num3 = ExprUtility.Add((num3), (1));
																goto IL_066b;
																continue;
																end_IL_05e4:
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
													num = 3;
													while (true)
													{
														List<Unit> list10;
														Unit unit9;
														switch (num)
														{
														case 6:
															list10 = list11;
															unit9 = unit10;
															TraceRt.WS((384406743));
															break;
														case 2:
															num18 = ExprUtility.Add((num18), (ExprUtility.Xor((-2097817526), (-2097817525))));
															goto IL_0b77;
														case 1:
															((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
															{
																team = self,
																unit = list2[num18],
																bPauseLogic = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
																bIgnoreEff = ((byte)(1) != 0)
															}));
															TeamEntitySystem.SetBenchCode((TeamEntity)(self), (Unit)(list2[num18]), ref *(int*)((UIntPtr)(&num17)));
															list10 = self._backupMember;
															unit9 = list2[num18];
															if (TraceRt.On)
															{
																unit10 = unit9;
																list11 = list10;
																num = 6;
																continue;
															}
															break;
														case 4:
															list11.Add(unit10);
															goto IL_0b83;
														case 5:
															if (num18 < list2.Count)
															{
																num = (flag ? 0 : 1);
																continue;
															}
															goto end_IL_0a3f;
														case 0:
															TeamEntitySystem.DestroyMemberUnit((TeamEntity)(self), (Unit)(list2[num18]));
															goto IL_0b83;
														default:
															{
																num17 = -self.BattleConf.BackUpCharacterConfs.Count;
																num18 = 0;
																goto IL_0b77;
															}
															IL_0b77:
															num = 5;
															continue;
															IL_0b83:
															num = 2;
															continue;
														}
														unit10 = unit9;
														list11 = list10;
														num = 4;
														continue;
														end_IL_0a3f:
														break;
													}
													break;
												}
												IL_05a4:
												list5 = list12;
												num = 6;
												continue;
												IL_0588:
												list16 = list15;
												num = 5;
												continue;
												IL_056a:
												list14 = list18;
												list13 = list17;
												num = 4;
												continue;
											}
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
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							IL_010e:
							num2 = num19;
							num = 5;
							continue;
						}
						break;
					}
					num = 2;
					while (true)
					{
						switch (num)
						{
						default:
							((TeamEntity)(self)).ResetAttr();
							if (!self.bInInit)
							{
								num = 0;
								break;
							}
							goto IL_0cad;
						case 0:
							TeamEntitySystem.InputViewEntranceKey((TeamEntity)(self));
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamRebuild
							{
								team = self,
								TeamId = ((TeamEntity)(self)).TeamId
							}));
							goto IL_0cad;
						case 1:
							{
								TeamEntitySystem.LogRebuildMembers((TeamEntity)(self));
								List<Unit>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0d20:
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
												goto end_IL_0ce1;
											}
											Unit current5 = enumerator.Current;
											((TeamEntity)(self)).ShowRebuiltUnit((Unit)(current5));
											goto IL_0d20;
											continue;
											end_IL_0ce1:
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
								}
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TeamRebuildFinish
								{
									team = self,
									TeamId = ((TeamEntity)(self)).TeamId
								}));
								EventSystem eventSystem = Singleton<EventSystem>.Instance;
								Scene scene = ((Entity)(self)).DomainScene();
								Evt_SetCameraTarget evt_SetCameraTarget = default;
								((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_SetCameraTarget*)((UIntPtr)(&evt_SetCameraTarget)));
								return;
							}
							IL_0cad:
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
			TraceRt.E2((278861102), (bIgnorEff ? 1 : 0), (tempRebuild ? 1 : 0));
			goto IL_001a;
		}

		private static void LogRebuildMembers(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0192;
			IL_0192:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num5 = default;
			int num3 = default;
			int num6 = default;
			while (true)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 3:
					num2 = s_rebuildMemberTraceCount + (1);
					num4 = num2;
					if (TraceRt.On)
					{
						num5 = num4;
						num3 = num2;
						num = 4;
						continue;
					}
					goto IL_01ac;
				case 2:
				{
					int num7 = num3;
					s_rebuildMemberTraceCount = num5;
					if (num7 > ExprUtility.Add((878968331), (-878968291)))
					{
						return;
					}
					num = 0;
					continue;
				}
				case 5:
					if (num6 >= self._teamMember.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
				{
					Unit unit = self._teamMember[num6];
					Log.Info((string)(ZString.Format((string)("[ShowGuard] rebuild team={0} idx={1} id={2} cfg={3} code={4} pos={5}"), (((TeamEntity)(self)).TeamId), (num6), (((Unit)(unit)).LogicId), (((Unit)(unit)).ConfigId), (((Unit)(unit)).TeamCode), (string)(((Unit)(unit)).Position.ToString()))));
					num6 = ExprUtility.Add((num6), (1));
					goto IL_0098;
				}
				case 1:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0098;
				case 4:
					{
						num2 = num3;
						num4 = TraceRt.WI((num5), (495337525));
						goto IL_01ac;
					}
					IL_0098:
					num = 5;
					continue;
					IL_01ac:
					num5 = num4;
					num3 = num2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((0x3CBDC514 ^ 954730639));
			goto IL_0192;
		}

		private static void SetBenchCode(this TeamEntity self, Unit unit, ref int extraCode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_00ae;
			IL_00ae:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<BattleCharacterConf> backUpCharacterConfs = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((Unit)(unit)).TeamCode = (backUpCharacterConfs[num2].TeamCode);
					((Unit)(unit)).Style = (backUpCharacterConfs[num2].Info.StyleID);
					return;
				case 1:
					num = ((num2 < backUpCharacterConfs.Count) ? 3 : 4);
					continue;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0067;
				case 3:
					num = ((((BattleCharacterConf)(backUpCharacterConfs[num2])).ID == ((Unit)(unit)).ConfigId) ? 6 : 5);
					continue;
				case 2:
					backUpCharacterConfs = self.BattleConf.BackUpCharacterConfs;
					num2 = 0;
					goto IL_0067;
				case 4:
					{
						((Unit)(unit)).TeamCode = (extraCode -= 1);
						return;
					}
					IL_0067:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((356166286));
			goto IL_00ae;
		}

		private static void InputViewEntranceKey(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_0110;
			IL_0110:
			num = 8;
			goto IL_000b;
			IL_000b:
			BattleScriptComponent battleScriptComponent2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 5:
					num2 = ((((BattleScriptComponent)(battleScriptComponent2)).preBattleType == (EPreBattleType)3) ? 1 : 0);
					goto IL_0163;
				case 0:
					if (((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattlePlayerComponent>() != null)
					{
						num = 6;
						continue;
					}
					goto IL_0140;
				case 7:
					num2 = 0;
					goto IL_0163;
				case 6:
					if (((TeamComponent)(((Entity)(self)).GetParent<TeamComponent>())).GetLocalMyTeam() != self)
					{
						return;
					}
					goto IL_0140;
				case 8:
					if (((TeamEntity)(self)).state != ETeamState.View)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					if (num3 != 0)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					if (self._teamMember.Count == 0)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
				{
					BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent == null)
					{
						battleScriptComponent2 = battleScriptComponent;
						num = 7;
					}
					else
					{
						battleScriptComponent2 = battleScriptComponent;
						num = 5;
					}
					continue;
				}
				case 1:
					{
						((TeamInputComponent)(((Entity)(self)).GetComponent<TeamInputComponent>())).SetInputValue((EInputKey)(0x766C37C8 ^ 1986803335), (((byte)(1))) != 0, (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_0163:
					num3 = num2;
					num = 3;
					continue;
					IL_0140:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((44769887));
			goto IL_0110;
		}

		public static void RebuildTeamTemporary(this TeamEntity self, bool bIgnorEff = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				TeamEntitySystem.RebuildTeamCore((TeamEntity)(self), ((bIgnorEff ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
				return;
			}
			TraceRt.E1((268677609), (bIgnorEff ? 1 : 0));
			goto IL_0041;
		}

		public static void ResetTeamPositionAndFSM(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamEntity)(self)).ResetMemberPositions();
				((TeamEntity)(self)).RestartMemberStates();
				return;
			}
			TraceRt.E0((29198371));
			goto IL_0038;
		}

		internal static void ResetMemberPositions(this TeamEntity self)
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
				List<Unit>.Enumerator enumerator = ((TeamEntity)(self)).TeamMember.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((PhysicsComponent)(((Entity)(enumerator.Current)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((((TeamEntity)(self)).InitPos), (((TeamEntity)(self)).InitRot), (((byte)(1))) != 0);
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
			TraceRt.E0((101759392));
			goto IL_0029;
		}

		internal static void RestartMemberStates(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_010e;
			IL_010e:
			num = 10;
			goto IL_000c;
			IL_000c:
			PuppetOwnerComponent puppetOwnerComponent = default;
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PuppetOwnerComponent)(puppetOwnerComponent)).ResetAllPuppetPos();
					goto IL_0184;
				case 3:
					((PuppetOwnerComponent)(puppetOwnerComponent2)).ReInit((((byte)(1))) != 0);
					goto IL_01d4;
				case 8:
					num = ((num3 < ((TeamEntity)(self)).TeamMember.Count) ? 7 : 9);
					continue;
				case 7:
				{
					Unit unit = ((TeamEntity)(self)).TeamMember[num3];
					FSMComponent fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					((FSMComponent)(fSMComponent)).RestartFSM();
					((FSMComponent)(fSMComponent)).ReInit();
					puppetOwnerComponent2 = ((Entity)(unit)).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent2 != null)
					{
						num = 3;
						continue;
					}
					goto IL_01d4;
				}
				case 6:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b0;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01c8;
				case 0:
					puppetOwnerComponent = ((Entity)(((TeamEntity)(self)).TeamMember[num2])).GetComponent<PuppetOwnerComponent>();
					if (puppetOwnerComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0184;
				case 5:
					if (num2 >= ((TeamEntity)(self)).TeamMember.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 10:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b0;
				case 9:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_01c8;
					}
					IL_0184:
					num = 1;
					continue;
					IL_01c8:
					num = 5;
					continue;
					IL_01b0:
					num = 8;
					continue;
					IL_01d4:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((132812750));
			goto IL_010e;
		}

		public static bool RemoveTeamMember(this TeamEntity self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<Unit> list = default;
			Unit unit2 = default;
			while (true)
			{
				List<Unit> list2;
				Unit unit3;
				switch (num)
				{
				case 2:
					list2 = list;
					unit3 = unit2;
					TraceRt.WS((481876191));
					goto IL_0087;
				case 3:
					list2 = self._teamMember;
					unit3 = unit;
					if (TraceRt.On)
					{
						unit2 = unit3;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_0087;
				case 1:
					{
						return list.Remove(unit2);
					}
					IL_0087:
					unit2 = unit3;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((652271271), (1395446971))));
			goto IL_0020;
		}

		public static bool IsMemberActive(this TeamEntity self, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((idx < self._teamMember.Count) ? 1 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((Unit)(self._teamMember[idx])).IsMemberActive((((byte)(0))) != 0);
				}
				break;
			}
			TraceRt.E1((281570910), (idx));
			goto IL_0028;
		}

		[LogTrackIgnore]
		public static bool IsMemberActive(this Unit member, bool bCheckGuard = false)
		{
			int num = 1;
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(160))) <= ((ExprUtility.Multiply((-1691519837), (0))));
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(2))) > ((0)) ? 4 : 2);
					break;
				default:
					numericComponent = ((Entity)(member)).GetOrAddComponent<NumericComponent>();
					num = ((!bCheckGuard) ? 0 : 3);
					break;
				case 0:
					return (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(160))) <= ((0));
				}
			}
		}

		[LogTrackIgnore]
		public static bool CanChangeAtkOrSupport(this Unit member)
		{
			int num = 1;
			CCharacterStyle cCharacterStyle = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (uint)ExprUtility.And(((int)((CCharacterStyle)(cCharacterStyle)).ChangeType), (3)) > (uint)(0);
				case 2:
					num = (((Unit)(member)).IsMemberActive((((byte)(0))) != 0) ? 0 : 3);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				}
				int num2 = ((Unit)(member)).Style;
				cCharacterStyle = ((TBCharacterStyle)(((Tables)(CfgManager.tables)).TBCharacterStyle)).Get((((Unit)(member)).ConfigId), (num2));
				num = ((cCharacterStyle == null) ? 4 : 2);
			}
		}

		public static int GetActiveTeamMemberCount(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				int num2 = 0;
				List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
				try
				{
					Unit current = default;
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return num2;
							case 0:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							default:
								current = enumerator.Current;
								if (num2 != 0)
								{
									num = 2;
									continue;
								}
								goto IL_00af;
							case 2:
								{
									if (!((Unit)(current)).IsMemberActive((((byte)(0))) != 0))
									{
										break;
									}
									goto IL_00af;
								}
								IL_00af:
								num = 0;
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
			TraceRt.E0((184300827));
			goto IL_003a;
		}

		[LogTrackIgnore]
		public static Unit GetCurMainMember(this TeamEntity self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self._teamMember[0];
				}
				if (self._teamMember.Count > 0)
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		public static Unit GetMemberByConfID(this TeamEntity self, int confID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
				try
				{
					Unit current = default;
					while (true)
					{
						IL_007a:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								return current;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_005e;
							}
							current = enumerator.Current;
							if (((Unit)(current)).ConfigId == confID)
							{
								num = 2;
								continue;
							}
							goto IL_007a;
							continue;
							end_IL_005e:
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
				return null;
			}
			}
			TraceRt.E1((0x6AC89B93 ^ 1934422979), (confID));
			goto IL_0039;
		}

		public static Unit GetMemberByIdx(this TeamEntity self, int idx)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self._teamMember.Count > idx)
					{
						num = 1;
						continue;
					}
					break;
				default:
					if (idx >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					return self._teamMember[idx];
				}
				break;
			}
			return null;
		}

		[LogTrackIgnore]
		public static Unit GetMemberByTeamCode(this TeamEntity self, int teamCode)
		{
			switch (0)
			{
			default:
			{
				List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
				try
				{
					Unit current = default;
					while (true)
					{
						IL_005f:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_002e;
							case 1:
								return current;
							}
							current = enumerator.Current;
							if (((Unit)(current)).TeamCode == teamCode)
							{
								num = 1;
								continue;
							}
							goto IL_005f;
							continue;
							end_IL_002e:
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
				return null;
			}
			}
		}

		public static bool IsInInit(this TeamEntity self)
		{
			return self.bInInit;
		}

		public static void SetInitState(this TeamEntity self, bool bInInit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 2:
					teamEntity2 = self;
					num3 = (bInInit ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						continue;
					}
					goto IL_0080;
				case 0:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (531565200));
					goto IL_0080;
				case 1:
					{
						teamEntity.bInInit = (byte)num2 != 0;
						return;
					}
					IL_0080:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((536828915), (bInInit ? 1 : 0));
			goto IL_005d;
		}

		public static void GetPSkillList(this TeamEntity self, int confID, List<int> pskillInt, List<string> pskillStr)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_00f9;
			IL_00f9:
			num = 1;
			goto IL_0008;
			IL_0008:
			Unit unit = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PassiveSlot)(((PassiveSlotComponent)(((Entity)(unit)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(1)))).GetAllSkillInfo((List<int>)(pskillInt), (List<string>)(pskillStr));
					goto IL_005a;
				case 0:
					num2 += 1;
					goto IL_0091;
				case 6:
					num = ((num2 >= self._teamMember.Count) ? 3 : 2);
					continue;
				case 1:
					num2 = 0;
					goto IL_0091;
				case 2:
					unit = self._teamMember[num2];
					if (((Unit)(unit)).ConfigId == confID)
					{
						num = 4;
						continue;
					}
					goto IL_005a;
				case 3:
					{
						((PassiveSlot)(((PassiveSlotComponent)(((Entity)(self)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(2)))).GetAllSkillInfo((List<int>)(pskillInt), (List<string>)(pskillStr));
						return;
					}
					IL_0091:
					num = 6;
					continue;
					IL_005a:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((1646145029 ^ 0x79BE0C97), (confID));
			goto IL_00f9;
		}

		public static PassiveSkillInstance FindPSkillByID(this TeamEntity self, int configID, int pSkillID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0009;
			}
			goto IL_0117;
			IL_0117:
			num = 4;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num2 >= self._teamMember.Count) ? 0 : 6);
					continue;
				case 6:
					unit = self._teamMember[num2];
					if (((Unit)(unit)).ConfigId == configID)
					{
						num = 3;
						continue;
					}
					goto IL_012f;
				case 0:
				{
					PassiveSkillInstance passiveSkillInstance2 = ((PassiveSlot)(((PassiveSlotComponent)(((Entity)(self)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(2)))).FindPSkillByID((pSkillID));
					if (passiveSkillInstance2 != null)
					{
						return passiveSkillInstance2;
					}
					return null;
				}
				case 4:
					num2 = 0;
					goto IL_0123;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0123;
				case 3:
					{
						PassiveSkillInstance passiveSkillInstance = ((PassiveSlot)(((PassiveSlotComponent)(((Entity)(unit)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(1)))).FindPSkillByID((pSkillID));
						if (passiveSkillInstance != null)
						{
							return passiveSkillInstance;
						}
						goto IL_012f;
					}
					IL_0123:
					num = 2;
					continue;
					IL_012f:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Xor((819516603), (968816515))), (configID), (pSkillID));
			goto IL_0117;
		}

		public static void ForceTriggerPSkill(this TeamEntity self, int configID, int pSkillID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0084;
			IL_0084:
			num = 2;
			goto IL_0008;
			IL_0008:
			PassiveSkillInstance passiveSkillInstance = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TriggerPSkillEvent
					{
						owner = passiveSkillInstance
					}));
					return;
				case 2:
					passiveSkillInstance = ((TeamEntity)(self)).FindPSkillByID((configID), (pSkillID));
					if (passiveSkillInstance != null)
					{
						goto IL_009a;
					}
					return;
				}
				break;
				IL_009a:
				num = 0;
			}
			TraceRt.E2((120450443), (configID), (pSkillID));
			goto IL_0084;
		}

		private static int? GetOpeningOpponentFans(this TeamEntity self)
		{
			int num = 3;
			List<(int, bool, TeamSaveData, TeamExtraBuildData)> list = default;
			BattleStateComponent battleStateComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					return list[1].Item4.fans;
				case 17:
					if (list[0].Item4 != null)
					{
						num = 9;
						continue;
					}
					goto IL_0059;
				case 0:
					if (!((Entity)(battleStateComponent)).IsDisposed)
					{
						num = 8;
						continue;
					}
					goto IL_0179;
				case 8:
					if (((BattleStateComponent)(battleStateComponent)).Setup != null)
					{
						num = 1;
						continue;
					}
					goto IL_0179;
				case 15:
					obj = null;
					goto IL_02b4;
				case 9:
					if (list[1].Item4 == null)
					{
						goto IL_0059;
					}
					num = 5;
					continue;
				case 6:
					return list[0].Item4.fans;
				case 14:
					if (list[0].Item1 != list[1].Item1)
					{
						num = 17;
						continue;
					}
					goto IL_0059;
				case 1:
					if (((TeamEntity)(self)).ExtraBuildData != null)
					{
						num = 7;
						continue;
					}
					goto IL_0179;
				case 16:
					num = ((list[1].Item1 == ((TeamEntity)(self)).TeamId) ? 6 : 12);
					continue;
				case 7:
					list = ((BattleStateComponent)(battleStateComponent)).TeamDatas;
					if (list.Count == 2)
					{
						num = 14;
						continue;
					}
					goto IL_0059;
				case 13:
					battleStateComponent = (BattleStateComponent)obj2;
					if (battleStateComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_0179;
				case 11:
					obj = ((Entity)(scene)).GetComponent<BattleStateComponent>();
					goto IL_02b4;
				case 10:
					return null;
				case 2:
					return null;
				case 5:
					num = ((list[ExprUtility.Multiply((-1691519837), (0))].Item1 != ((TeamEntity)(self)).TeamId) ? 16 : 4);
					continue;
				case 12:
					{
						return null;
					}
					IL_02b4:
					obj2 = obj;
					num = 13;
					continue;
					IL_0059:
					num = 10;
					continue;
					IL_0179:
					num = 2;
					continue;
				}
				Scene scene2 = ((Entity)(self)).DomainScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 15;
				}
				else
				{
					scene = scene2;
					num = 11;
				}
			}
		}

		public static void ResetAttr(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			HashSet<int> hashSet = default;
			List<FP> list = default;
			TeamExtraBuildData teamExtraBuildData = default;
			NumericComponent numericComponent5 = default;
			NumericComponent numericComponent3 = default;
			NumericComponent numericComponent7 = default;
			NumericComponent numericComponent8 = default;
			int num4 = default;
			while (true)
			{
				HashSet<int> hashSet2;
				switch (num)
				{
				case 0:
					((TeamEntity)(self)).ClearSkillOwner();
					hashSet2 = self.HoldBreakDefenseSource;
					if (TraceRt.On)
					{
						hashSet = hashSet2;
						num = 3;
						continue;
					}
					goto IL_0091;
				case 3:
					hashSet2 = hashSet;
					TraceRt.WS((533719730));
					goto IL_0091;
				case 2:
					{
						((HashSet<int>)(hashSet)).Clear();
						((TeamEntity)(self)).bDelayDead = (((byte)(0))) != 0;
						((TeamEntity)(self)).DoDead = (((byte)(0))) != 0;
						int num2 = 0;
						List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0185:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f9;
										}
										num = 1;
										continue;
									}
									Unit current = enumerator.Current;
									NumericComponent numericComponent = ((Entity)(current)).GetComponent<NumericComponent>();
									((NumericComponent)(numericComponent)).ClearRandFailTime();
									BattleUtil.BuildAttr((BattleCharacterConf)(self.BattleConf.CharacterConfs[num2]), (NumericComponent)(numericComponent));
									((BlackboardComponent)(((Entity)(current)).GetComponent<BlackboardComponent>())).Clear();
									num2 = ExprUtility.Add((num2), (1));
									goto IL_0185;
									continue;
									end_IL_00f9:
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
							List<FP> list2;
							NumericComponent numericComponent2;
							NumericComponent numericComponent4;
							int num3;
							switch (num)
							{
							case 2:
								list2 = list;
								TraceRt.WS((476830584));
								goto IL_0347;
							default:
							{
								NumericComponent numericComponent9 = ((Entity)(self)).GetComponent<NumericComponent>();
								((NumericComponent)(numericComponent9)).ClearRandFailTime();
								TeamExtraBuildData teamExtraBuildData2 = ((TeamEntity)(self)).ExtraBuildData;
								if (teamExtraBuildData2 == null)
								{
									teamExtraBuildData = teamExtraBuildData2;
									numericComponent5 = numericComponent9;
									numericComponent3 = numericComponent9;
									num = 1;
								}
								else
								{
									teamExtraBuildData = teamExtraBuildData2;
									numericComponent5 = numericComponent9;
									numericComponent3 = numericComponent9;
									num = 4;
								}
								break;
							}
							case 4:
								numericComponent2 = numericComponent3;
								numericComponent4 = numericComponent5;
								num3 = teamExtraBuildData.fans;
								goto IL_0329;
							case 0:
							{
								NumericComponent numericComponent6 = numericComponent7;
								((NumericComponent)(numericComponent8)).InitTeamTemplate((num4), (((BattleBuildConf)(self.BattleConf)).TeamHpBonus), (TeamEntitySystem.GetOpeningOpponentFans((TeamEntity)(self))));
								((NumericComponent)(numericComponent6)).InitTokenNumeric((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								((TeamEntity)(self)).latestTurn = (ExprUtility.Multiply((-1691519837), (0)));
								((TeamEntity)(self)).atkTurn = (0);
								((TeamEntity)(self)).defTurn = (0);
								list2 = self.manaCache;
								if (TraceRt.On)
								{
									list = list2;
									num = 2;
									break;
								}
								goto IL_0347;
							}
							case 1:
								numericComponent2 = numericComponent3;
								numericComponent4 = numericComponent5;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0329;
							case 5:
								{
									list.Clear();
									((TeamEntity)(self)).FreashRelationNumeric();
									return;
								}
								IL_0347:
								list = list2;
								num = 5;
								break;
								IL_0329:
								num4 = num3;
								numericComponent8 = numericComponent4;
								numericComponent7 = numericComponent2;
								num = 0;
								break;
							}
						}
					}
					IL_0091:
					hashSet = hashSet2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((184824535));
			goto IL_0020;
		}

		public static int GetCurBoardID(this TeamEntity self)
		{
			return self.BattleConf.boardID;
		}

		public static List<TacticInfo> GetTacticList(this TeamEntity self)
		{
			return self.Tactic;
		}

		public static List<TacticInfo> GetBackUpTacticList(this TeamEntity self)
		{
			return self.BackUpTactic;
		}

		public static TacticInfo GetTacticByRoundNum(this TeamEntity self, int round)
		{
						goto __obf_state_28_default;
			__obf_state_28_0:
				if (round > 0)
				{
					goto __obf_state_28_1;
				}
				goto IL_004f;
			__obf_state_28_1:
				return self.Tactic[round - (1)];
			__obf_state_28_default:
				if (self.Tactic.Count >= round)
				{
					goto __obf_state_28_0;
				}
				goto IL_004f;
			__obf_state_28_3:
				{
					return new TacticInfo((EAgainstTag)(0), -1);
				}
			IL_004f:
				goto __obf_state_28_3;


		}

		public static void ClearPassiveSkill(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0067;
			IL_0067:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = 0;
					goto IL_0057;
				case 4:
				{
					Unit unit = self._teamMember[num2];
					((BuffComponent)(((Entity)(unit)).GetComponent<BuffComponent>())).RemoveAllBuffImmediately();
					((PassiveSlot)(((PassiveSlotComponent)(((Entity)(unit)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(ExprUtility.Xor((-2097817526), (-2097817525)))))).Clear();
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0057;
				}
				case 3:
					num = ((num2 < self._teamMember.Count) ? 4 : 1);
					continue;
				case 1:
					{
						((PassiveSlot)(((TeamEntity)(self)).GetTeamFeatureSlot())).Clear();
						TeamEntitySystem.PublishFreshFeature((TeamEntity)(self), (0));
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_FreashTactic
						{
							team = self,
							TeamId = ((TeamEntity)(self)).TeamId
						}));
						return;
					}
					IL_0057:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((285483218));
			goto IL_0067;
		}

		public static void AddDungeonPSkillAndNumeric(this TeamEntity self, EDungeonType type, bool bEnemy)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_002e;
			IL_002e:
			num = 3;
			goto IL_000c;
			IL_000c:
			CDungeonSkill cDungeonSkill = default;
			PassiveSkillMgrComponent passiveSkillMgrComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					cDungeonSkill = ((TBDungeonSkill)(((Tables)(CfgManager.tables)).TBDungeonSkill)).GetOrDefault((EDungeonType)((int)type));
					if (cDungeonSkill == null)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					passiveSkillMgrComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<PassiveSkillMgrComponent>();
					if (!bEnemy)
					{
						num = 0;
						continue;
					}
					switch (0)
					{
					default:
					{
						List<cfg.passiveSkill.PSkillInfo>.Enumerator enumerator = ((CDungeonSkill)(cDungeonSkill)).PSkillEnemy.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02c1:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_0260;
									}
									cfg.passiveSkill.PSkillInfo current2 = enumerator.Current;
									((PassiveSkillMgrComponent)(passiveSkillMgrComponent)).AddPassiveByID((Entity)(self), (((cfg.passiveSkill.PSkillInfo)(current2)).Id), (((cfg.passiveSkill.PSkillInfo)(current2)).Level), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (PassiveSkillInstance)(null));
									goto IL_02c1;
									continue;
									end_IL_0260:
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
							List<Unit>.Enumerator enumerator2 = self._teamMember.GetEnumerator();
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
											if (!enumerator2.MoveNext())
											{
												return;
											}
											num = 1;
											continue;
										}
										break;
									}
									((NumericComponent)(((Entity)(enumerator2.Current)).GetComponent<NumericComponent>())).InitDungeonNumeric((List<NumGroup>)(((CDungeonSkill)(cDungeonSkill)).NumEnemy));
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
					}
				case 0:
				{
					List<cfg.passiveSkill.PSkillInfo>.Enumerator enumerator = ((CDungeonSkill)(cDungeonSkill)).PSkillSelf.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e9:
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
									goto end_IL_00cf;
								}
								cfg.passiveSkill.PSkillInfo current = enumerator.Current;
								((PassiveSkillMgrComponent)(passiveSkillMgrComponent)).AddPassiveByID((Entity)(self), (((cfg.passiveSkill.PSkillInfo)(current)).Id), (((cfg.passiveSkill.PSkillInfo)(current)).Level), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (PassiveSkillInstance)(null));
								goto IL_00e9;
								continue;
								end_IL_00cf:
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
						List<Unit>.Enumerator enumerator2 = self._teamMember.GetEnumerator();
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
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								((NumericComponent)(((Entity)(enumerator2.Current)).GetComponent<NumericComponent>())).InitDungeonNumeric((List<NumGroup>)(((CDungeonSkill)(cDungeonSkill)).NumSelf));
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
				}
				break;
			}
			TraceRt.E1((30821975), (bEnemy ? 1 : 0));
			goto IL_002e;
		}

		public static void ResetPassiveSkill(this TeamEntity self, bool bDelayInvoke)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_010a;
			IL_010a:
			num = 3;
			goto IL_000c;
			IL_000c:
			Unit unit = default;
			int num2 = default;
			BattleCharacterConf battleCharacterConf = default;
			BattleStatisticComponent battleStatisticComponent2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					unit = self._teamMember[num2];
					((BuffComponent)(((Entity)(unit)).GetComponent<BuffComponent>())).RemoveAllBuffImmediately();
					battleCharacterConf = self.BattleConf.CharacterConfs[num2];
					if (battleCharacterConf != null)
					{
						num = 5;
						continue;
					}
					goto IL_0283;
				case 6:
					((BattleStatisticComponent)(battleStatisticComponent2)).RecordCharacterSkillConfiguration((((TeamEntity)(self)).TeamId), (BattleCharacterConf)(battleCharacterConf));
					goto case 4;
				case 4:
					num = 2;
					continue;
				case 3:
					if (((GameScene)(((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Entity)(self)).CurrentScene())).Id)))).SceneType == (ESceneType)(4))
					{
						num = 1;
						continue;
					}
					return;
				case 5:
				{
					((Unit)(unit)).Style = (battleCharacterConf.Info.StyleID);
					BattleStatisticComponent battleStatisticComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleStatisticComponent>();
					if (battleStatisticComponent == null)
					{
						battleStatisticComponent2 = battleStatisticComponent;
						num = 4;
					}
					else
					{
						battleStatisticComponent2 = battleStatisticComponent;
						num = 6;
					}
					continue;
				}
				case 1:
					num2 = 0;
					goto IL_02a5;
				case 2:
					{
						PassiveSlot passiveSlot = ((PassiveSlotComponent)(((Entity)(unit)).GetOrAddComponent<PassiveSlotComponent>())).AddOrGetSlot((EPSkillSlotType)(1));
						((PassiveSlot)(passiveSlot)).Clear();
						List<BattleElementConf>.Enumerator enumerator = battleCharacterConf.SkillList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_021f:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01e9;
									}
									BattleElementConf current = enumerator.Current;
									((PassiveSlot)(passiveSlot)).AddPassive((BattleElementConf)(current), ((bDelayInvoke ? ((byte)1) : ((byte)0))) != 0);
									goto IL_021f;
									continue;
									end_IL_01e9:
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
						num = 0;
						goto IL_026a;
					}
					IL_0283:
					num = 3;
					goto IL_026a;
					IL_026a:
					while (true)
					{
						switch (num)
						{
						case 3:
							break;
						case 1:
							goto IL_02ae;
						default:
							goto IL_02ca;
						case 2:
						{
							PassiveSlot passiveSlot2 = ((TeamEntity)(self)).GetTeamFeatureSlot();
							((PassiveSlot)(passiveSlot2)).Clear();
							List<BattleElementConf>.Enumerator enumerator = self.BattleConf.TeamPSkillConfs.GetEnumerator();
							try
							{
								while (true)
								{
									IL_033e:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											goto end_IL_0314;
										}
										BattleElementConf current2 = enumerator.Current;
										((PassiveSlot)(passiveSlot2)).AddPassive((BattleElementConf)(current2), ((bDelayInvoke ? ((byte)1) : ((byte)0))) != 0);
										goto IL_033e;
										continue;
										end_IL_0314:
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
							}
							TeamEntitySystem.PublishFreshFeature((TeamEntity)(self), (ExprUtility.Multiply((-1691519837), (0))));
							((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_FreashTactic
							{
								team = self,
								TeamId = ((TeamEntity)(self)).TeamId
							}));
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_TeamResetPSkill
							{
								team = self,
								TeamId = ((TeamEntity)(self)).TeamId
							}));
							return;
						}
						}
						break;
						IL_02ae:
						if (num2 >= self._teamMember.Count)
						{
							num = 2;
							continue;
						}
						goto IL_0160;
					}
					num2 += 1;
					goto IL_02a5;
					IL_02ca:
					TeamEntitySystem.PublishFreshFeature((TeamEntity)(self), (((Unit)(unit)).LogicId));
					goto IL_0283;
					IL_0160:
					num = 0;
					continue;
					IL_02a5:
					num = 1;
					goto IL_026a;
				}
				break;
			}
			TraceRt.E1((474042911), (bDelayInvoke ? 1 : 0));
			goto IL_010a;
		}

		[LogTrackIgnore]
		private static void PublishFreshFeature(this TeamEntity self, int ownerLogicId)
		{
			if (ClientSceneManagerComponent.Instance == null)
			{
				return;
			}
			int num = 4;
			Scene scene = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = null;
					goto IL_007b;
				case 0:
					obj2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_007b;
				case 2:
					eventDispatcherComponent = (EventDispatcherComponent)obj;
					if (eventDispatcherComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_FreashFeature
						{
							TeamId = ((TeamEntity)(self)).TeamId,
							OwnerLogicId = ownerLogicId
						}));
						return;
					}
					IL_007b:
					obj = obj2;
					num = 2;
					continue;
				}
				Scene scene2 = ((Entity)(self)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 3;
				}
				else
				{
					scene = scene2;
					num = 0;
				}
			}
		}

		public static bool IsSameMember(this TeamEntity self, int[] characters, bool bCanEmpty = true, CheckTeamType checkType = CheckTeamType.FixedLeader)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return TeamEntitySystem.MatchesMembers((TeamEntity)(self), (IReadOnlyList<int>)(characters), ((bCanEmpty ? ((byte)1) : ((byte)0))) != 0, (CheckTeamType)((int)checkType));
			}
			TraceRt.E1((ExprUtility.Add((-1897518707), (-1971977651))), (bCanEmpty ? 1 : 0));
			goto IL_004a;
		}

		public static bool IsSameMember(this TeamEntity self, List<int> characters, bool bCanEmpty = true, CheckTeamType checkType = CheckTeamType.FixedLeader)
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
				return TeamEntitySystem.MatchesMembers((TeamEntity)(self), (IReadOnlyList<int>)(characters), ((bCanEmpty ? ((byte)1) : ((byte)0))) != 0, (CheckTeamType)((int)checkType));
			}
			TraceRt.E1((84647216), (bCanEmpty ? 1 : 0));
			goto IL_0018;
		}

		private static bool MatchesMembers(TeamEntity self, IReadOnlyList<int> characters, bool canEmpty, CheckTeamType checkType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0329;
			IL_0329:
			num = 13;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			int num4 = default;
			int num2 = default;
			int count2 = default;
			int count = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num3 += 1;
					goto IL_01b8;
				case 7:
					num = ((num3 < num4) ? 3 : 10);
					continue;
				case 2:
					num2 = 1;
					num3 = 0;
					goto IL_01b8;
				case 4:
					if (count2 != count)
					{
						goto IL_0229;
					}
					goto IL_0288;
				case 5:
					if (num6 < count)
					{
						num = 14;
						continue;
					}
					goto IL_0372;
				case 19:
					return (byte)(0) != 0;
				case 25:
					num4 = 0;
					goto IL_04ca;
				case 15:
					return (byte)(0) != 0;
				case 0:
					if (characters[ExprUtility.Multiply((-1691519837), (0))] != ((Unit)(((TeamEntity)(self)).GetCurMainMember())).ConfigId)
					{
						num = 15;
						continue;
					}
					goto IL_0142;
				case 17:
					return (byte)(0) != 0;
				case 21:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					if (characters[0] != -1)
					{
						num = 0;
						continue;
					}
					goto IL_0142;
				case 9:
					num5 = characters[num4];
					if (num5 != -1)
					{
						num = 30;
						continue;
					}
					goto IL_0366;
				case 29:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 17;
						continue;
					}
					goto IL_0366;
				case 26:
					num6 = ExprUtility.Add((num6), (1));
					goto IL_035a;
				case 13:
					count2 = characters.Count;
					num = ((count2 == 0) ? 21 : 20);
					continue;
				case 10:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_035a;
				case 1:
					if (checkType != (CheckTeamType)2)
					{
						num = 18;
						continue;
					}
					goto IL_0142;
				case 24:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01d0;
				case 16:
					num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_04ca;
				case 11:
					if (((Unit)(((TeamEntity)(self)).TeamMember[num4])).ConfigId != num5)
					{
						num = 19;
						continue;
					}
					goto IL_0366;
				case 8:
					if (((Unit)(((TeamEntity)(self)).TeamMember[num6])).ConfigId == num5)
					{
						num = 24;
						continue;
					}
					goto IL_01d0;
				case 3:
					if (characters[num3] == num5)
					{
						num = 22;
						continue;
					}
					goto IL_037e;
				case 23:
					num = ((num4 >= count2) ? 28 : 9);
					continue;
				case 22:
					num2 += 1;
					goto IL_037e;
				case 27:
					return (byte)(0) != 0;
				case 30:
					num = ((checkType == (CheckTeamType)(1)) ? 11 : 2);
					continue;
				case 20:
					count = ((TeamEntity)(self)).TeamMember.Count;
					if (count2 > count)
					{
						goto IL_0229;
					}
					if (!canEmpty)
					{
						num = 4;
						continue;
					}
					goto IL_0288;
				case 14:
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 8;
						continue;
					}
					goto IL_0372;
				case 28:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0142:
					num = 25;
					continue;
					IL_04ca:
					num = 23;
					continue;
					IL_037e:
					num = 6;
					continue;
					IL_01b8:
					num = 7;
					continue;
					IL_01d0:
					num = 26;
					continue;
					IL_0372:
					num = 29;
					continue;
					IL_0229:
					num = 27;
					continue;
					IL_035a:
					num = 5;
					continue;
					IL_0288:
					num = 1;
					continue;
					IL_0366:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E1((346787325), (canEmpty ? 1 : 0));
			goto IL_0329;
		}

		public unsafe static void FreashAgainstNumeric(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0009;
			IL_0009:
			TeamEntity teamEntity = default;
			HashSet<int> hashSet = default;
			NumericComponent numericComponent = default;
			HashSet<int> hashSet3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					teamEntity = ((BattleScriptComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetOtherTeam((TeamEntity)(self));
					if (teamEntity != null && teamEntity != null)
					{
						goto IL_001f;
					}
					return;
				case 0:
				{
					PooledObject<HashSet<int>> pooledObject = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet)));
					try
					{
						switch (0)
						{
						default:
						{
							List<Unit>.Enumerator enumerator = teamEntity._teamMember.GetEnumerator();
							try
							{
								while (true)
								{
									num = 0;
									while (true)
									{
										HashSet<int> hashSet2;
										switch (num)
										{
										default:
											numericComponent = ((Entity)(enumerator.Current)).GetComponent<NumericComponent>();
											hashSet2 = hashSet;
											if (TraceRt.On)
											{
												hashSet3 = hashSet2;
												num = 3;
												continue;
											}
											break;
										case 3:
											hashSet2 = hashSet3;
											TraceRt.WS((372576351));
											break;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											return;
										case 2:
											goto end_IL_00c0;
										}
										hashSet3 = hashSet2;
										num = 2;
										continue;
										end_IL_00c0:
										break;
									}
									((HashSet<int>)(hashSet3)).Clear();
									TeamEntitySystem.GetCharacterProperty((Unit)(((TeamEntity)(self)).GetCurMainMember()), (HashSet<int>)(hashSet));
									TeamEntitySystem.SetPropertysNumericValue((HashSet<int>)(hashSet), (NumericComponent)(numericComponent), (ENumericId)(93));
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
				IL_001f:
				num = 0;
			}
			TraceRt.E0((97986280));
			goto IL_0039;
		}

		public unsafe static void SetPropertysNumericValue(HashSet<int> propertys, NumericComponent numericComponent, ENumericId numericId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				FP fP = (0);
				HashSet<int>.Enumerator enumerator = propertys.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0099:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									goto end_IL_0077;
								}
								num = 1;
								continue;
							}
							int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
							fP = (fP) + (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(num2)));
							goto IL_0099;
							continue;
							end_IL_0077:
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
				}
				((NumericComponent)(numericComponent)).Set((ENumericId)((int)numericId), (fP));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((1048271965), (-62381678))));
			goto IL_0020;
		}

		public static ENumericId GetScenePropertys(this TeamEntity self)
		{
			return (ENumericId)110;
		}

		public static void GetCharacterProperty(Unit character, HashSet<int> propertys)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 2;
			goto IL_0008;
			IL_0008:
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((Unit)(character)).ConfigId));
					if (cCharacter != null)
					{
						goto IL_001c;
					}
					return;
				case 1:
					((HashSet<int>)(propertys)).AddRange((IEnumerable<int>)(((CCharacter)(cCharacter)).AgainstPropertyList));
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((31509562));
			goto IL_002c;
		}

		public static void FreashRelationNumeric(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0051;
			IL_0051:
			num = 0;
			goto IL_0009;
			IL_0009:
			NumericComponent numericComponent2 = default;
			FP fP = default;
			Unit current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (self._teamMember.Count != 0)
					{
						goto IL_0048;
					}
					return;
				case 2:
				{
					int num2 = ((Unit)(((TeamEntity)(self)).GetCurMainMember())).ConfigId;
					CRelation cRelation = ((TbRelation)(((Tables)(CfgManager.tables)).TbRelation)).GetOrDefault((num2));
					List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								NumericComponent numericComponent;
								switch (num)
								{
								case 3:
									numericComponent = numericComponent2;
									fP = ((CRelation)(cRelation)).NumericMap[((Unit)(current)).ConfigId];
									break;
								case 4:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								case 2:
									goto end_IL_00b5;
								default:
									current = enumerator.Current;
									numericComponent = ((Entity)(current)).GetComponent<NumericComponent>();
									fP = (0);
									if (cRelation != null)
									{
										numericComponent2 = numericComponent;
										num = 1;
										continue;
									}
									break;
								case 1:
									numericComponent = numericComponent2;
									if (((CRelation)(cRelation)).NumericMap.ContainsKey(((Unit)(current)).ConfigId))
									{
										numericComponent2 = numericComponent;
										num = 3;
										continue;
									}
									break;
								}
								numericComponent2 = numericComponent;
								num = 2;
								continue;
								end_IL_00b5:
								break;
							}
							((NumericComponent)(numericComponent2)).SetPart((ENumericId)(ExprUtility.Add((-603827156), (603827175))), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (fP));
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
				break;
				IL_0048:
				num = 2;
			}
			TraceRt.E0((133413423));
			goto IL_0051;
		}

		public static void OnCurMainMemberChange(this TeamEntity self, Unit oldUnit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0260;
			IL_0260:
			num = 13;
			goto IL_000c;
			IL_000c:
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_ChangeTeamMainMember reference4 = default;
			EventDispatcherComponent eventDispatcherComponent12 = default;
			Evt_ChangeTeamMainMember evt_ChangeTeamMainMember = default;
			ref Evt_ChangeTeamMainMember reference8 = default;
			EventDispatcherComponent eventDispatcherComponent9 = default;
			EventDispatcherComponent eventDispatcherComponent10 = default;
			ref Evt_ChangeTeamMainMember reference9 = default;
			int oldUnitId2 = default;
			Unit unit = default;
			ref Evt_ChangeTeamMainMember reference2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent20 = default;
			ref Evt_ChangeTeamMainMember reference12 = default;
			int newUnitId2 = default;
			EventDispatcherComponent eventDispatcherComponent11 = default;
			EventDispatcherComponent eventDispatcherComponent7 = default;
			ref Evt_ChangeTeamMainMember reference6 = default;
			EventDispatcherComponent eventDispatcherComponent16 = default;
			ref Evt_ChangeTeamMainMember reference11 = default;
			int newUnitId = default;
			EventDispatcherComponent eventDispatcherComponent6 = default;
			ref Evt_ChangeTeamMainMember reference5 = default;
			int oldUnitId = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent3;
				ref Evt_ChangeTeamMainMember reference3;
				int num3;
				EventDispatcherComponent eventDispatcherComponent8;
				ref Evt_ChangeTeamMainMember reference7;
				int num4;
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_ChangeTeamMainMember reference;
				int num2;
				EventDispatcherComponent eventDispatcherComponent14;
				ref Evt_ChangeTeamMainMember reference10;
				int num5;
				switch (num)
				{
				case 2:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3 = ref reference4;
					num3 = ((Unit)(oldUnit)).LogicId;
					goto IL_02a0;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent18 = eventDispatcherComponent12;
					evt_ChangeTeamMainMember = new Evt_ChangeTeamMainMember
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId,
						oldUnit = oldUnit
					};
					if (oldUnit == null)
					{
						reference8 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent9 = eventDispatcherComponent18;
						num = 11;
					}
					else
					{
						reference8 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent9 = eventDispatcherComponent18;
						num = 7;
					}
					continue;
				}
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent13 = eventDispatcherComponent10;
					reference9.OldUnitId = oldUnitId2;
					evt_ChangeTeamMainMember.newUnit = unit;
					if (unit == null)
					{
						reference2 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent2 = eventDispatcherComponent13;
						num = 10;
					}
					else
					{
						reference2 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent2 = eventDispatcherComponent13;
						num = 9;
					}
					continue;
				}
				case 11:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference7 = ref reference8;
					num4 = 0;
					goto IL_0304;
				case 9:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = ((Unit)(unit)).LogicId;
					goto IL_0336;
				case 4:
				{
					EventDispatcherComponent eventDispatcherComponent19 = eventDispatcherComponent20;
					reference12.NewUnitId = newUnitId2;
					((EventDispatcherComponent)(eventDispatcherComponent19)).FireEvent((evt_ChangeTeamMainMember));
					goto IL_01b8;
				}
				case 16:
				{
					EventDispatcherComponent eventDispatcherComponent17 = eventDispatcherComponent11;
					evt_ChangeTeamMainMember = new Evt_ChangeTeamMainMember
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId,
						oldUnit = oldUnit
					};
					if (oldUnit == null)
					{
						reference4 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent4 = eventDispatcherComponent17;
						num = 12;
					}
					else
					{
						reference4 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent4 = eventDispatcherComponent17;
						num = 2;
					}
					continue;
				}
				case 15:
					eventDispatcherComponent14 = eventDispatcherComponent7;
					reference10 = ref reference6;
					num5 = ((Unit)(unit)).LogicId;
					goto IL_02d2;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent15 = eventDispatcherComponent16;
					reference11.NewUnitId = newUnitId;
					((EventDispatcherComponent)(eventDispatcherComponent15)).FireEvent((evt_ChangeTeamMainMember));
					goto IL_0070;
				}
				case 7:
					eventDispatcherComponent8 = eventDispatcherComponent9;
					reference7 = ref reference8;
					num4 = ((Unit)(oldUnit)).LogicId;
					goto IL_0304;
				case 5:
					eventDispatcherComponent14 = eventDispatcherComponent7;
					reference10 = ref reference6;
					num5 = 0;
					goto IL_02d2;
				case 13:
					unit = ((TeamEntity)(self)).GetCurMainMember();
					eventDispatcherComponent11 = ((Entity)(self)).GetComponent<EventDispatcherComponent>();
					eventDispatcherComponent12 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent11 != null)
					{
						num = 16;
						continue;
					}
					goto IL_0070;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent5 = eventDispatcherComponent6;
					reference5.OldUnitId = oldUnitId;
					evt_ChangeTeamMainMember.newUnit = unit;
					if (unit == null)
					{
						reference6 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent7 = eventDispatcherComponent5;
						num = 5;
					}
					else
					{
						reference6 = ref evt_ChangeTeamMainMember;
						eventDispatcherComponent7 = eventDispatcherComponent5;
						num = 15;
					}
					continue;
				}
				case 12:
					eventDispatcherComponent3 = eventDispatcherComponent4;
					reference3 = ref reference4;
					num3 = 0;
					goto IL_02a0;
				case 10:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = 0;
					goto IL_0336;
				case 14:
					{
						((TeamEntity)(self)).FreashRelationNumeric();
						return;
					}
					IL_0304:
					oldUnitId2 = num4;
					reference9 = ref reference7;
					eventDispatcherComponent10 = eventDispatcherComponent8;
					num = 0;
					continue;
					IL_0070:
					if (eventDispatcherComponent12 != null)
					{
						num = 1;
						continue;
					}
					goto IL_01b8;
					IL_02d2:
					newUnitId = num5;
					reference11 = ref reference10;
					eventDispatcherComponent16 = eventDispatcherComponent14;
					num = 3;
					continue;
					IL_02a0:
					oldUnitId = num3;
					reference5 = ref reference3;
					eventDispatcherComponent6 = eventDispatcherComponent3;
					num = 8;
					continue;
					IL_01b8:
					num = 14;
					continue;
					IL_0336:
					newUnitId2 = num2;
					reference12 = ref reference;
					eventDispatcherComponent20 = eventDispatcherComponent;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((463698054));
			goto IL_0260;
		}

		public static void ResetTeam(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0043;
			IL_0043:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				Unit unit = ((TeamEntity)(self)).GetCurMainMember();
				InsertionSort.Sort<Unit, TeamEntitySystem.CompareTeamCode>((IList<Unit>)(self._teamMember));
				EventDispatcherComponent eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
				if (eventDispatcherComponent != null)
				{
					try
					{
						switch (0)
						{
						default:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_TeamSortChange
							{
								team = self,
								TeamId = ((TeamEntity)(self)).TeamId
							}));
							break;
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
				}
				num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Unit unit2 = ((TeamEntity)(self)).GetCurMainMember();
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_ChangeTeamState
						{
							Team = self
						}));
						if (unit != unit2)
						{
							num = 2;
							break;
						}
						goto IL_0183;
					}
					case 2:
						((TeamEntity)(self)).OnCurMainMemberChange((Unit)(unit));
						goto IL_0183;
					case 0:
						{
							((TeamEntity)(self)).ChangeSkill_SetInfo((CChangeSkill)(null), (Unit)(null));
							((TeamEntity)(self)).bHasRestInput = (((byte)(0))) != 0;
							((TeamEntity)(self)).bLogicEnd = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							return;
						}
						IL_0183:
						num = 0;
						break;
					}
				}
			}
			}
			TraceRt.E0((157248829));
			goto IL_0043;
		}

		public static void ChangeOldMemberInsertSlot(this TeamEntity self, int newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00b8;
			IL_00b8:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num3 = default;
			TeamEntity teamEntity2 = default;
			TeamEntity teamEntity4 = default;
			int num5 = default;
			while (true)
			{
				TeamEntity teamEntity;
				int num2;
				TeamEntity teamEntity3;
				int num4;
				switch (num)
				{
				case 6:
					teamEntity = self;
					num2 = newValue;
					if (TraceRt.On)
					{
						num3 = num2;
						teamEntity2 = teamEntity;
						num = 4;
						continue;
					}
					goto IL_011f;
				case 5:
					teamEntity4.OldMemberInsertSlot = num5;
					return;
				case 0:
					teamEntity2.OldMemberInsertSlot = num3;
					if (self.OldMemberInsertSlot > self._teamMember.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					teamEntity3 = self;
					num4 = self._teamMember.Count;
					if (TraceRt.On)
					{
						num5 = num4;
						teamEntity4 = teamEntity3;
						num = 2;
						continue;
					}
					goto IL_013a;
				case 2:
					teamEntity3 = teamEntity4;
					num4 = TraceRt.WI((num5), (67963282));
					goto IL_013a;
				case 4:
					{
						teamEntity = teamEntity2;
						num2 = TraceRt.WI((num3), (ExprUtility.Add((1635200342), (-1191531081))));
						goto IL_011f;
					}
					IL_013a:
					num5 = num4;
					teamEntity4 = teamEntity3;
					num = 5;
					continue;
					IL_011f:
					num3 = num2;
					teamEntity2 = teamEntity;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((-1315038549), (1851854877))), (newValue));
			goto IL_00b8;
		}

		public static void SortTeam(this TeamEntity self, Unit newCurMember)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_004a;
			IL_004a:
			num = 0;
			goto IL_000b;
			IL_000b:
			EventDispatcherComponent eventDispatcherComponent = default;
			List<Unit> list3 = default;
			int num5 = default;
			Unit unit3 = default;
			int num3 = default;
			List<Unit> list2 = default;
			int num4 = default;
			Unit unit2 = default;
			while (true)
			{
				List<Unit> list4;
				int num6;
				Unit unit4;
				List<Unit> list;
				int num2;
				Unit unit;
				switch (num)
				{
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_TeamSortChange
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId
					}));
					goto IL_00a5;
				case 2:
					list3[num5] = unit3;
					goto IL_017a;
				case 4:
					eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						num = 10;
						continue;
					}
					goto IL_00a5;
				case 1:
					list4 = list3;
					num6 = num5;
					unit4 = unit3;
					TraceRt.WS((117903187));
					goto IL_0235;
				case 5:
					if (num3 < self._teamMember.Count)
					{
						num = 11;
						continue;
					}
					goto IL_017a;
				case 3:
					list2[num4] = unit2;
					list4 = self._teamMember;
					num6 = 0;
					unit4 = newCurMember;
					if (TraceRt.On)
					{
						unit3 = unit4;
						num5 = num6;
						list3 = list4;
						num = 1;
						continue;
					}
					goto IL_0235;
				case 9:
					num3 += 1;
					goto IL_015f;
				case 6:
					list = list2;
					num2 = num4;
					unit = unit2;
					TraceRt.WS((243298426));
					goto IL_0213;
				case 11:
					num = ((self._teamMember[num3] != newCurMember) ? 9 : 8);
					continue;
				case 0:
					((TeamEntity)(self)).RecordManaValue();
					num3 = 1;
					goto IL_015f;
				case 8:
					list = self._teamMember;
					num2 = num3;
					unit = self._teamMember[ExprUtility.Multiply((-1691519837), (0))];
					if (TraceRt.On)
					{
						unit2 = unit;
						num4 = num2;
						list2 = list;
						num = 6;
						continue;
					}
					goto IL_0213;
				case 12:
					{
						((TeamEntity)(self)).ResetManaValue();
						((TeamEntity)(self)).ClampManaValue();
						return;
					}
					IL_00a5:
					num = 12;
					continue;
					IL_0213:
					unit2 = unit;
					num4 = num2;
					list2 = list;
					num = 3;
					continue;
					IL_015f:
					num = 5;
					continue;
					IL_017a:
					num = 4;
					continue;
					IL_0235:
					unit3 = unit4;
					num5 = num6;
					list3 = list4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((243982473));
			goto IL_004a;
		}

		public static void ChangeMainMember(this TeamEntity self, Unit newMember, bool bFireBP = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0243;
			IL_0243:
			num = 3;
			goto IL_000c;
			IL_000c:
			TeamEntity teamEntity8 = default;
			ref Evt_PointEvent reference6 = default;
			Unit unit = default;
			Evt_PointEvent evt_PointEvent = default;
			TeamEntity teamEntity2 = default;
			ref Evt_PointEvent reference2 = default;
			TeamEntity teamEntity6 = default;
			ref Evt_PointEvent reference4 = default;
			int unitId2 = default;
			TeamEntity teamEntity4 = default;
			ref Evt_PointEvent reference3 = default;
			int unitId = default;
			while (true)
			{
				TeamEntity teamEntity7;
				ref Evt_PointEvent reference5;
				int num3;
				TeamEntity teamEntity;
				ref Evt_PointEvent reference;
				int num2;
				switch (num)
				{
				case 9:
					teamEntity7 = teamEntity8;
					reference5 = ref reference6;
					num3 = 0;
					goto IL_026f;
				case 3:
					unit = ((TeamEntity)(self)).GetCurMainMember();
					if (unit == newMember || newMember == null)
					{
						return;
					}
					num = 8;
					continue;
				case 2:
					teamEntity7 = teamEntity8;
					reference5 = ref reference6;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_026f;
				case 4:
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = unit
					};
					if (unit == null)
					{
						reference6 = ref evt_PointEvent;
						teamEntity8 = self;
						num = 9;
					}
					else
					{
						reference6 = ref evt_PointEvent;
						teamEntity8 = self;
						num = 2;
					}
					continue;
				case 0:
					teamEntity = teamEntity2;
					reference = ref reference2;
					num2 = ((Unit)(newMember)).LogicId;
					goto IL_02a1;
				case 8:
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_BeforeTeamMainMemberChange
					{
						team = self,
						newMember = newMember
					}));
					((TeamEntity)(self)).SortTeam((Unit)(newMember));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_AfterTeamMainMemberChange
					{
						team = self,
						oldMember = unit
					}));
					((TeamEntity)(self)).OnCurMainMemberChange((Unit)(unit));
					if (bFireBP)
					{
						num = 4;
						continue;
					}
					return;
				case 5:
				{
					TeamEntity teamEntity5 = teamEntity6;
					reference4.UnitId = unitId2;
					evt_PointEvent.Team = self;
					evt_PointEvent.TeamId = ((TeamEntity)(self)).TeamId;
					evt_PointEvent.EventID = BPDef.CharacterExitEvtID;
					((Entity)(teamEntity5)).FireBattlePoint((evt_PointEvent));
					evt_PointEvent = new Evt_PointEvent
					{
						Unit = newMember
					};
					if (newMember == null)
					{
						reference2 = ref evt_PointEvent;
						teamEntity2 = self;
						num = 7;
					}
					else
					{
						reference2 = ref evt_PointEvent;
						teamEntity2 = self;
						num = 0;
					}
					continue;
				}
				case 1:
				{
					TeamEntity teamEntity3 = teamEntity4;
					reference3.UnitId = unitId;
					evt_PointEvent.Team = self;
					evt_PointEvent.TeamId = ((TeamEntity)(self)).TeamId;
					evt_PointEvent.EventID = BPDef.CharacterEnterEvtID;
					((Entity)(teamEntity3)).FireBattlePoint((evt_PointEvent));
					return;
				}
				case 7:
					{
						teamEntity = teamEntity2;
						reference = ref reference2;
						num2 = 0;
						goto IL_02a1;
					}
					IL_026f:
					unitId2 = num3;
					reference4 = ref reference5;
					teamEntity6 = teamEntity7;
					num = 5;
					continue;
					IL_02a1:
					unitId = num2;
					reference3 = ref reference;
					teamEntity4 = teamEntity;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((411145430), (bFireBP ? 1 : 0));
			goto IL_0243;
		}

		public static void RecordCurMainMember(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamEntity)(self)).recordMember = (Unit)(((TeamEntity)(self)).GetCurMainMember());
				return;
			}
			TraceRt.E0((200212453));
			goto IL_003a;
		}

		public unsafe static void UpdateInput(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_00be;
			IL_00be:
			num = 6;
			goto IL_000c;
			IL_000c:
			SInputValue sInputValue = default;
			TeamComponent teamComponent = default;
			Unit current = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((TeamInputComponent)(((Entity)(self)).GetComponent<TeamInputComponent>())).TryGetInputValue((EInputKey)(19), out *(SInputValue*)((UIntPtr)(&sInputValue))))
					{
						num = 1;
						continue;
					}
					goto IL_009d;
				case 2:
					if (!((TeamEntity)(self)).bChangeSkillTriggered)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((TeamEntity)(self)).ChangeSkill_InvokeSkill();
					return;
				case 3:
					teamComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>();
					if (((TeamComponent)(teamComponent)).bManualInput)
					{
						num = 4;
						continue;
					}
					return;
				case 7:
					if (!((TeamEntity)(self)).IsSetChangeSkill())
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (sInputValue.BoolValue)
					{
						num = 2;
						continue;
					}
					goto IL_009d;
				case 4:
					{
						skillKeyInputConf manualChange = teamComponent.ManualChange;
						Unit unit = null;
						List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0188:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0157;
										}
										num = 0;
										continue;
									case 2:
										unit = current;
										goto end_IL_0157;
									}
									current = enumerator.Current;
									if (((Unit)(current)).LogicId == manualChange.unitID)
									{
										num = 2;
										continue;
									}
									goto IL_0188;
									continue;
									end_IL_0157:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								if (unit != null)
								{
									break;
								}
								return;
							case 1:
								((BattleScriptComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>())).SetChangeSkillByID((TeamEntity)(self), (Unit)(unit), (manualChange.value), ref *(bool*)((UIntPtr)(&flag)));
								return;
							}
							num = 1;
						}
					}
					IL_009d:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((185730126));
			goto IL_00be;
		}

		public static bool ChangeSkill_SetInfo(this TeamEntity self, CChangeSkill skill, Unit nextMember)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_01cc;
			IL_01cc:
			num = 4;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity3 = default;
			int num4 = default;
			EChangeSkillType eChangeSkillType = default;
			TeamEntity teamEntity2 = default;
			int num3 = default;
			while (true)
			{
				TeamEntity teamEntity4;
				int num5;
				TeamEntity teamEntity;
				int num2;
				switch (num)
				{
				case 1:
					teamEntity4 = teamEntity3;
					num5 = TraceRt.WI((num4), (195644299));
					goto IL_0238;
				case 10:
					((TeamEntity)(self)).changeSkillOldMember = (Unit)(((TeamEntity)(self)).GetCurMainMember());
					eChangeSkillType = (EChangeSkillType)ExprUtility.Multiply((-1691519837), (0));
					if (skill != null)
					{
						num = 0;
						continue;
					}
					goto IL_004a;
				case 8:
					teamEntity = teamEntity2;
					num2 = TraceRt.WI((num3), (163577412));
					goto IL_0254;
				case 5:
					eChangeSkillType = (EChangeSkillType)2;
					goto IL_004a;
				case 9:
					eChangeSkillType = (EChangeSkillType)ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004a;
				case 7:
					((TeamEntity)(self)).changeSkillNewMember = (Unit)(nextMember);
					teamEntity4 = self;
					num5 = (int)eChangeSkillType;
					if (TraceRt.On)
					{
						num4 = num5;
						teamEntity3 = teamEntity4;
						num = 1;
						continue;
					}
					goto IL_0238;
				case 0:
					num = ((skill is CChangeDef) ? 5 : 9);
					continue;
				case 12:
					teamEntity3.ChangeSkillType = (EChangeSkillType)num4;
					((TeamEntity)(self)).changeSkill = (CChangeSkill)(skill);
					((TeamEntity)(self)).bChangeSkillTriggered = (((byte)(0))) != 0;
					goto IL_018a;
				case 3:
					teamEntity = self;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num3 = num2;
						teamEntity2 = teamEntity;
						num = 8;
						continue;
					}
					goto IL_0254;
				case 11:
					teamEntity2.ChangeSkillType = (EChangeSkillType)num3;
					((TeamEntity)(self)).changeSkill = (CChangeSkill)(null);
					((TeamEntity)(self)).bChangeSkillTriggered = (((byte)(1))) != 0;
					((TeamEntity)(self)).changeSkillOldMember = (Unit)(null);
					((TeamEntity)(self)).changeSkillNewMember = (Unit)(null);
					goto IL_018a;
				case 4:
					num = ((skill == null || nextMember == null) ? 3 : 10);
					continue;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_0254:
					num3 = num2;
					teamEntity2 = teamEntity;
					num = 11;
					continue;
					IL_018a:
					num = 6;
					continue;
					IL_0238:
					num4 = num5;
					teamEntity3 = teamEntity4;
					num = 12;
					continue;
					IL_004a:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((0x731EFB61 ^ 1880663023));
			goto IL_01cc;
		}

		public static bool IsSetChangeSkill(this TeamEntity self)
		{
						goto __obf_state_29_default;
			__obf_state_29_default:
				if (!((TeamEntity)(self)).bChangeSkillTriggered)
				{
					goto __obf_state_29_3;
				}
				goto IL_0026;
			__obf_state_29_1:
				return ((TeamEntity)(self)).changeSkill != null;
			__obf_state_29_3:
				if (self.ChangeSkillType != EChangeSkillType.None)
				{
					goto __obf_state_29_1;
				}
				goto IL_0026;
			__obf_state_29_0:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0026:
				goto __obf_state_29_0;


		}

		public static void ChangeSkill_InvokeSkill(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0234;
			IL_0234:
			num = 4;
			goto IL_000c;
			IL_000c:
			CChangeAtk cChangeAtk = default;
			Unit unit = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CChangeSkill)(((TeamEntity)(self)).changeSkill)).BNewImmediately)
					{
						num = 1;
						continue;
					}
					goto IL_0276;
				case 3:
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_OnChangeSkillInvoke
					{
						unit = ((TeamEntity)(self)).changeSkillNewMember,
						bSupport = ((uint)((CChangeAtk)(cChangeAtk)).Type > (uint)(0))
					}));
					return;
				case 2:
					cChangeAtk = ((TeamEntity)(self)).changeSkill as CChangeAtk;
					if (cChangeAtk != null)
					{
						num = 3;
						continue;
					}
					return;
				case 9:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(22));
					goto IL_00fe;
				case 8:
					unit = ((TeamEntity)(self)).changeSkillOldMember;
					num = ((self.ChangeSkillType == (EChangeSkillType)2) ? 7 : 9);
					continue;
				case 5:
				{
					((TeamEntity)(self)).bChangeSkillTriggered = (((byte)(1))) != 0;
					Unit unit2 = ((TeamEntity)(self)).changeSkillNewMember;
					int num2 = ((CChangeSkill)(((TeamEntity)(self)).changeSkill)).Id;
					Entity entity = ((TeamEntity)(self)).changeSkillOldMember;
					string text = self.ChangeSkillType.ToString();
					BattleTestSession.Emit((Entity)(unit2), (string)("assist.executed"), (num2), (default), (Entity)(entity), (ExprUtility.Multiply((-1691519837), (0))), (0), (default), (default), (string)(text));
					if ((uint)((CChangeSkill)(((TeamEntity)(self)).changeSkill)).ExitType > (uint)(0))
					{
						num = 8;
						continue;
					}
					goto IL_00fe;
				}
				case 1:
					((TeamEntity)(self)).ChangeSkill_ShowNew();
					goto IL_0276;
				case 4:
					if (((TeamEntity)(self)).IsSetChangeSkill())
					{
						num = 5;
						continue;
					}
					return;
				case 7:
					{
						((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(23));
						goto IL_00fe;
					}
					IL_0276:
					num = 2;
					continue;
					IL_00fe:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((296962154));
			goto IL_0234;
		}

		public static void ChangeSkill_HiddenSelf(this TeamEntity self, Unit unit, bool bForce, bool bPauseLogic, bool bIgnoreEff)
		{
			BattleScriptComponent battleScriptComponent = default;
						goto __obf_state_30_default;
			__obf_state_30_default:
				battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
				if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
				{
					goto __obf_state_30_0;
				}
				goto IL_0058;
			__obf_state_30_2:
				if (((TeamEntity)(self)).GetCurMainMember() != unit)
				{
					goto IL_0060;
				}
				return;
			__obf_state_30_1:
				if (self._teamMember.Contains(unit))
				{
					if (!bForce)
					{
						goto __obf_state_30_2;
					}
					goto IL_0060;
				}
				return;
			__obf_state_30_4:
				((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
				{
					team = self,
					unit = unit,
					bPauseLogic = bPauseLogic,
					bIgnoreEff = bIgnoreEff
				}));
				return;
			__obf_state_30_0:
				{
					if (((BattleScriptComponent)(battleScriptComponent)).IsBattleWinner((Unit)(unit)))
					{
						return;
					}
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_30_1;
			IL_0060:
				goto __obf_state_30_4;


		}

		public static void ChangeSkill_PauseSelf(this TeamEntity self, Unit unit, bool bForce)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0088;
			IL_0088:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (((BattleScriptComponent)(battleScriptComponent)).IsBattleWinner((Unit)(unit)))
					{
						return;
					}
					goto IL_006d;
				case 0:
					if (self._teamMember.Contains(unit))
					{
						if (!bForce)
						{
							num = 2;
							continue;
						}
						goto IL_0093;
					}
					return;
				case 3:
					if (unit == ((Unit)(unit)).RootUnit)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					PauseUnitLogicEvent_Member.Apply((Unit)(unit));
					return;
				case 1:
					battleScriptComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>();
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 6;
						continue;
					}
					goto IL_006d;
				case 2:
					{
						if (((TeamEntity)(self)).GetCurMainMember() != unit)
						{
							goto IL_0093;
						}
						return;
					}
					IL_006d:
					num = 3;
					continue;
					IL_0093:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((287185309), (bForce ? 1 : 0));
			goto IL_0088;
		}

		public static void ChangeSkill_ShowSelf(this TeamEntity self, Unit unit)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self._teamMember.Contains(unit))
					{
						break;
					}
					return;
				case 0:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
					{
						team = self,
						unit = unit
					}));
					return;
				}
				num = 0;
			}
		}

		public static void ChangeSkill_HiddenOld(this TeamEntity self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((TeamEntity)(self)).changeSkillOldMember != null)
					{
						break;
					}
					return;
				case 0:
				{
					Unit unit = ((TeamEntity)(self)).changeSkillOldMember;
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
					{
						team = self,
						unit = unit,
						bPauseLogic = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
					}));
					return;
				}
				}
				num = 0;
			}
		}

		public static EMoveType GetLastMoveType(this TeamEntity self)
		{
			return self.lastMoveType;
		}

		public static int GetUnitIdxByConfigId(this TeamEntity self, long unitID)
		{
			int num = 3;
			int result = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					result = -1;
					num2 = 0;
					goto IL_007b;
				case 2:
					num = ((((Unit)(self._teamMember[num2])).ConfigId != unitID) ? 4 : 0);
					continue;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007b;
				case 0:
					result = num2;
					break;
				case 1:
					{
						if (num2 < self._teamMember.Count)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_007b:
					num = 1;
					continue;
				}
				break;
			}
			return result;
		}

		public static int GetUnitIdx(this TeamEntity self, long unitID)
		{
			int num = 3;
			int num2 = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 >= self._teamMember.Count)
					{
						break;
					}
					num = 0;
					continue;
				case 0:
					num = ((((Unit)(self._teamMember[num2])).Id == unitID) ? 2 : 1);
					continue;
				default:
					result = -1;
					num2 = 0;
					goto IL_004a;
				case 1:
					num2 += 1;
					goto IL_004a;
				case 2:
					{
						result = num2;
						break;
					}
					IL_004a:
					num = 4;
					continue;
				}
				break;
			}
			return result;
		}

		public static int GetUnitIdx(this TeamEntity self, Unit unit)
		{
			int num = 2;
			int num2 = default;
			int result = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				case 3:
					if (num2 >= self._teamMember.Count)
					{
						break;
					}
					num = 1;
					continue;
				case 1:
					num = ((self._teamMember[num2] == unit) ? 0 : 4);
					continue;
				case 0:
					result = num2;
					break;
				default:
					{
						result = -1;
						num2 = 0;
						goto IL_0022;
					}
					IL_0022:
					num = 3;
					continue;
				}
				break;
			}
			return result;
		}

		public static void SetPSkillOnStage(this TeamEntity self, int idx, EPSkillSlotType target, int targetIdx)
		{
		}

		public static void SetPSkillToBackUpEnd(this TeamEntity self, EPSkillSlotType src, int srcIdx)
		{
		}

		public static void RecordManaValue(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0059;
			IL_0059:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<FP> list = default;
			List<FP> list3 = default;
			FP fP2 = default;
			while (true)
			{
				List<FP> list4;
				switch (num)
				{
				case 3:
					list4 = self.manaCache;
					if (TraceRt.On)
					{
						list = list4;
						num = 0;
						continue;
					}
					goto IL_008d;
				case 0:
					list4 = list;
					TraceRt.WS((378898254));
					goto IL_008d;
				case 1:
					{
						list.Clear();
						List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
						try
						{
							while (true)
							{
								num = 3;
								while (true)
								{
									List<FP> list2;
									FP fP;
									switch (num)
									{
									case 2:
										goto end_IL_00b3;
									case 1:
										list2 = list3;
										fP = fP2;
										TraceRt.WS((168853523));
										break;
									default:
									{
										Unit current = enumerator.Current;
										list2 = self.manaCache;
										fP = ((NumericComponent)(((Entity)(current)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(100));
										if (TraceRt.On)
										{
											fP2 = fP;
											list3 = list2;
											num = 1;
											continue;
										}
										break;
									}
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										return;
									}
									fP2 = fP;
									list3 = list2;
									num = 2;
									continue;
									end_IL_00b3:
									break;
								}
								list3.Add(fP2);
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
					IL_008d:
					list = list4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((549560349), (586524882))));
			goto IL_0059;
		}

		public static void TryRecordManaValue(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<FP> list = default;
			FP fP2 = default;
			List<FP> list3 = default;
			while (true)
			{
				List<FP> list4;
				switch (num)
				{
				case 2:
					list4 = self.manaCache;
					if (TraceRt.On)
					{
						list = list4;
						num = 3;
						continue;
					}
					goto IL_00a8;
				case 0:
					if (self.manaCache.Count == 0)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					list4 = list;
					TraceRt.WS((170262257));
					goto IL_00a8;
				case 1:
					{
						list.Clear();
						List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									List<FP> list2;
									FP fP;
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 0:
										goto end_IL_00ce;
									default:
									{
										Unit current = enumerator.Current;
										list2 = self.manaCache;
										fP = ((NumericComponent)(((Entity)(current)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(100));
										if (TraceRt.On)
										{
											fP2 = fP;
											list3 = list2;
											num = 3;
											continue;
										}
										break;
									}
									case 3:
										list2 = list3;
										fP = fP2;
										TraceRt.WS((282573430));
										break;
									}
									fP2 = fP;
									list3 = list2;
									num = 0;
									continue;
									end_IL_00ce:
									break;
								}
								list3.Add(fP2);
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
					IL_00a8:
					list = list4;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-836725678), (1282431319))));
			goto IL_0033;
		}

		public static void ResetManaValue(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			FP fP = default;
			Unit unit = default;
			while (true)
			{
				Unit unit2;
				switch (num)
				{
				case 1:
					unit2 = self._teamMember[num2];
					fP = (0);
					if (self.manaCache.Count > num2)
					{
						unit = unit2;
						num = 5;
						continue;
					}
					goto IL_0124;
				case 4:
					if (num2 >= self._teamMember.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ba;
				case 5:
					unit2 = unit;
					fP = self.manaCache[num2];
					goto IL_0124;
				case 3:
					{
						((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).Set((ENumericId)(100), (fP));
						num2 += 1;
						goto IL_00ba;
					}
					IL_00ba:
					num = 4;
					continue;
					IL_0124:
					unit = unit2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((13272882));
			goto IL_006c;
		}

		public static void ClampManaValue(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000c;
			}
			goto IL_00e2;
			IL_00e2:
			num = 7;
			goto IL_000c;
			IL_000c:
			List<FP> list = default;
			int num2 = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				List<FP> list2;
				switch (num)
				{
				case 0:
					list2 = list;
					TraceRt.WS((ExprUtility.Add((25623339), (61195037))));
					goto IL_01b9;
				case 2:
					num = ((num2 < self._teamMember.Count) ? 5 : 6);
					continue;
				case 6:
					list2 = self.manaCache;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_01b9;
				case 5:
					numericComponent = ((Entity)(self._teamMember[num2])).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 4;
						continue;
					}
					goto IL_0106;
				case 3:
					num2 += 1;
					goto IL_00fa;
				case 7:
					num2 = 0;
					goto IL_00fa;
				case 4:
				{
					FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Add((-2060908889), (2060908989))));
					FP fP2 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(98));
					((NumericComponent)(numericComponent)).Set((ENumericId)(ExprUtility.Add((-2060908889), (2060908989))), (TSMath.Clamp((fP), ((0)), (fP2))));
					goto IL_0106;
				}
				case 1:
					{
						list.Clear();
						return;
					}
					IL_00fa:
					num = 2;
					continue;
					IL_0106:
					num = 3;
					continue;
					IL_01b9:
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((50089434));
			goto IL_00e2;
		}

		public static void ChangeUnitToIdx(this TeamEntity self, int curIdx, int idx, int newMainMemberTeamCode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 15;
				goto IL_000c;
			}
			goto IL_032a;
			IL_032a:
			num = 26;
			goto IL_000c;
			IL_000c:
			Unit unit8 = default;
			int num4 = default;
			List<Unit> list3 = default;
			List<Unit> list2 = default;
			int num3 = default;
			Unit unit = default;
			Unit unit7 = default;
			int num12 = default;
			List<Unit> list7 = default;
			int num5 = default;
			TeamEntity teamEntity5 = default;
			int num10 = default;
			int num7 = default;
			TeamEntity teamEntity2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj4 = default;
			List<Unit> list5 = default;
			int num9 = default;
			Unit unit3 = default;
			Scene scene = default;
			object obj2 = default;
			TeamEntity teamEntity4 = default;
			CSubSkill cSubSkill = default;
			Unit unit5 = default;
			Unit unit4 = default;
			while (true)
			{
				List<Unit> list8;
				int num13;
				List<Unit> list6;
				int num11;
				Unit unit6;
				TeamEntity teamEntity;
				int num6;
				object obj3;
				object obj;
				TeamEntity teamEntity3;
				EMoveType eMoveType;
				List<Unit> list4;
				int num8;
				Unit unit2;
				List<Unit> list;
				int num2;
				switch (num)
				{
				case 14:
					unit8 = self._teamMember[curIdx];
					list8 = self._teamMember;
					num13 = curIdx;
					if (TraceRt.On)
					{
						num4 = num13;
						list3 = list8;
						num = 13;
						continue;
					}
					goto IL_060f;
				case 28:
					list2.RemoveAt(num3);
					list6 = self._teamMember;
					num11 = 0;
					unit6 = unit;
					if (TraceRt.On)
					{
						unit7 = unit6;
						num12 = num11;
						list7 = list6;
						num = 16;
						continue;
					}
					goto IL_0651;
				case 21:
					BattleUtil.ForceTickFrame((Unit)(unit8));
					goto IL_00c7;
				case 13:
					list8 = list3;
					num13 = num4;
					TraceRt.WS((503280220));
					goto IL_060f;
				case 30:
					num5 = 0;
					goto IL_0500;
				case 20:
					teamEntity = teamEntity5;
					num6 = num10;
					if (TraceRt.On)
					{
						num7 = num6;
						teamEntity2 = teamEntity;
						num = 25;
						continue;
					}
					goto IL_0709;
				case 24:
					obj3 = ((Entity)(self)).RootDispatcher();
					goto IL_06bf;
				case 34:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0500;
				case 25:
					teamEntity = teamEntity2;
					num6 = TraceRt.WI((num7), (440163146));
					goto IL_0709;
				case 0:
					obj = null;
					goto IL_06a3;
				case 33:
					eventDispatcherComponent = (EventDispatcherComponent)obj4;
					if (eventDispatcherComponent != null)
					{
						num = 10;
						continue;
					}
					goto IL_05d8;
				case 10:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_TeamSortChange
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId
					}));
					goto IL_05d8;
				case 19:
				{
					list5.Insert(num9, unit3);
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 0;
					}
					else
					{
						scene = scene2;
						num = 3;
					}
					continue;
				}
				case 17:
					obj3 = obj2;
					if (obj3 == null)
					{
						obj4 = obj3;
						num = 24;
						continue;
					}
					goto IL_06bf;
				case 5:
					teamEntity3 = teamEntity4;
					eMoveType = ((CSubSkill)(cSubSkill)).MoveType;
					goto IL_06e9;
				case 23:
					num = ((((Unit)(self._teamMember[num5])).TeamCode == newMainMemberTeamCode) ? 22 : 34);
					continue;
				case 7:
					((TeamEntity)(self)).bInForceChange = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					cSubSkill = ((SkillComponent)(((Entity)(unit5)).GetComponent<SkillComponent>())).SubSkillConfigClone;
					if (((CSubSkill)(cSubSkill)).MoveType != (EMoveType)(9999))
					{
						teamEntity4 = self;
						num = 5;
					}
					else
					{
						teamEntity4 = self;
						num = 12;
					}
					continue;
				case 4:
					list7.Insert(num12, unit7);
					goto IL_02e6;
				case 2:
					if (num5 >= self._teamMember.Count)
					{
						goto IL_02e6;
					}
					num = 23;
					continue;
				case 27:
					list4 = self._teamMember;
					num8 = idx;
					unit2 = unit8;
					if (TraceRt.On)
					{
						unit3 = unit2;
						num9 = num8;
						list5 = list4;
						num = 32;
						continue;
					}
					goto IL_0675;
				case 16:
					list6 = list7;
					num11 = num12;
					unit6 = unit7;
					TraceRt.WS((372761779));
					goto IL_0651;
				case 8:
					teamEntity2.lastMoveType = (EMoveType)num7;
					((PhysicsComponent)(((Entity)(unit4)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((((Unit)(unit5)).Position), (((Unit)(unit5)).Rotation), (((byte)(1))) != 0);
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
					{
						team = self,
						unit = unit5,
						bPauseLogic = ((byte)(1) != 0)
					}));
					((FSMComponent)(((Entity)(unit4)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(24));
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
					{
						team = self,
						unit = unit4
					}));
					if (((Entity)(self)).IsBattlePaused())
					{
						num = 21;
						continue;
					}
					goto IL_00c7;
				case 3:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_06a3;
				case 26:
					((TeamEntity)(self)).TryRecordManaValue();
					unit5 = ((TeamEntity)(self)).GetCurMainMember();
					if (curIdx != -1)
					{
						num = 18;
						continue;
					}
					return;
				case 29:
					if (((Unit)(self._teamMember[ExprUtility.Multiply((-1691519837), (0))])).TeamCode != newMainMemberTeamCode)
					{
						num = 30;
						continue;
					}
					goto IL_02e6;
				case 1:
					((TeamEntity)(self)).OnCurMainMemberChange((Unit)(unit5));
					((TeamEntity)(self)).bInForceChange = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					goto IL_02da;
				case 12:
					teamEntity3 = teamEntity4;
					eMoveType = self.lastMoveType;
					goto IL_06e9;
				case 11:
					unit4 = ((TeamEntity)(self)).GetCurMainMember();
					if (unit5 != unit4)
					{
						num = 7;
						continue;
					}
					goto IL_02da;
				case 32:
					list4 = list5;
					num8 = num9;
					unit2 = unit3;
					TraceRt.WS((361664890));
					goto IL_0675;
				case 18:
					if (curIdx == idx)
					{
						return;
					}
					num = 14;
					continue;
				case 22:
					unit = self._teamMember[num5];
					list = self._teamMember;
					num2 = curIdx;
					if (TraceRt.On)
					{
						num3 = num2;
						list2 = list;
						num = 9;
						continue;
					}
					goto IL_062f;
				case 6:
					list3.RemoveAt(num4);
					if (idx != 0)
					{
						num = 29;
						continue;
					}
					goto IL_02e6;
				case 9:
					list = list2;
					num2 = num3;
					TraceRt.WS((0x569391C9 ^ 1223039615));
					goto IL_062f;
				case 31:
					{
						((TeamEntity)(self)).ResetManaValue();
						return;
					}
					IL_06a3:
					obj2 = obj;
					num = 17;
					continue;
					IL_062f:
					num3 = num2;
					list2 = list;
					num = 28;
					continue;
					IL_02da:
					num = 31;
					continue;
					IL_06bf:
					obj4 = obj3;
					num = 33;
					continue;
					IL_0675:
					unit3 = unit2;
					num9 = num8;
					list5 = list4;
					num = 19;
					continue;
					IL_0709:
					num7 = num6;
					teamEntity2 = teamEntity;
					num = 8;
					continue;
					IL_02e6:
					num = 27;
					continue;
					IL_0500:
					num = 2;
					continue;
					IL_06e9:
					num10 = (int)eMoveType;
					teamEntity5 = teamEntity3;
					num = 20;
					continue;
					IL_00c7:
					num = 1;
					continue;
					IL_060f:
					num4 = num13;
					list3 = list8;
					num = 6;
					continue;
					IL_0651:
					unit7 = unit6;
					num12 = num11;
					list7 = list6;
					num = 4;
					continue;
					IL_05d8:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E3((260932718), (curIdx), (idx), (newMainMemberTeamCode));
			goto IL_032a;
		}

		public unsafe static void ChangeSkill_ShowNew(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_04dc;
			IL_04dc:
			num = 16;
			goto IL_000c;
			IL_000c:
			Evt_ResumeUnitLogic evt_ResumeUnitLogic = default;
			Unit unit = default;
			ref Evt_ResumeUnitLogic reference4 = default;
			Scene scene2 = default;
			EventSystem eventSystem2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			ref Evt_ResumeUnitLogic reference2 = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ResumeUnitLogic reference5 = default;
			int unitId = default;
			TeamEntity teamEntity = default;
			TeamEntity teamEntity3 = default;
			TeamEntity teamEntity2 = default;
			EventDispatcherComponent eventDispatcherComponent4 = default;
			ref Evt_ResumeUnitLogic reference6 = default;
			int unitId2 = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent;
				ref Evt_ResumeUnitLogic reference;
				int num2;
				EventSystem eventSystem;
				Scene scene;
				ref Evt_ResumeUnitLogic reference3;
				int num3;
				switch (num)
				{
				case 1:
				{
					EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
					Scene scene5 = ((Entity)(self)).DomainScene();
					evt_ResumeUnitLogic = new Evt_ResumeUnitLogic
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId,
						unit = unit
					};
					if (unit == null)
					{
						reference4 = ref evt_ResumeUnitLogic;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 5;
					}
					else
					{
						reference4 = ref evt_ResumeUnitLogic;
						scene2 = scene5;
						eventSystem2 = eventSystem5;
						num = 3;
					}
					continue;
				}
				case 18:
					eventDispatcherComponent = eventDispatcherComponent2;
					reference = ref reference2;
					num2 = 0;
					goto IL_05a4;
				case 5:
					eventSystem = eventSystem2;
					scene = scene2;
					reference3 = ref reference4;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0570;
				case 8:
				{
					EventSystem eventSystem3 = eventSystem4;
					Scene scene3 = scene4;
					reference5.UnitId = unitId;
					((EventSystem)(eventSystem3)).Publish((Scene)(scene3), (evt_ResumeUnitLogic));
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					evt_ResumeUnitLogic = new Evt_ResumeUnitLogic
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId,
						unit = unit
					};
					if (unit == null)
					{
						reference2 = ref evt_ResumeUnitLogic;
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 18;
					}
					else
					{
						reference2 = ref evt_ResumeUnitLogic;
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 13;
					}
					continue;
				}
				case 14:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(21));
					goto IL_0394;
				case 2:
					teamEntity = teamEntity3;
					teamEntity2 = self;
					goto IL_01c8;
				case 0:
					if (((TeamEntity)(self)).changeSkill != null)
					{
						num = 10;
						continue;
					}
					goto IL_03c9;
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent5 = eventDispatcherComponent4;
					reference6.UnitId = unitId2;
					((EventDispatcherComponent)(eventDispatcherComponent5)).FireEvent((evt_ResumeUnitLogic));
					return;
				}
				case 21:
				{
					Unit unit2 = ((TeamEntity)(teamEntity)).GetCurMainMember();
					TSVector tSVector = (((Unit)(((TeamEntity)(teamEntity2)).GetCurMainMember())).Position) - (((Unit)(unit2)).Position);
					tSVector.y = (0);
					((TSVector*)((nint)(&tSVector)))->Normalize();
					FP fP = ((CChangeSkill)(((TeamEntity)(self)).changeSkill)).AppearRot;
					TSVector tSVector2 = ((TSQuaternion.Euler(((FP)(1913848805)), (fP), ((FP)(1913848805)))) * (tSVector)) * (((CChangeSkill)(((TeamEntity)(self)).changeSkill)).AppearDis);
					TSVector tSVector3 = (((Unit)(unit2)).Position) + (tSVector2);
					tSVector3.y = (0);
					TSVector tSVector4 = (((Unit)(((TeamEntity)(teamEntity3)).GetCurMainMember())).Position) - (tSVector3);
					tSVector4.y = (0);
					TSQuaternion tSQuaternion = TSQuaternion.LookRotation((tSVector4));
					((PhysicsComponent)(((Entity)(unit)).GetComponent<PhysicsComponent>())).SetPositionAndRotation((tSVector3), (tSQuaternion), (((byte)(1))) != 0);
					goto IL_0369;
				}
				case 16:
					if (((TeamEntity)(self)).changeSkill == null)
					{
						return;
					}
					num = 0;
					continue;
				case 7:
					((CChangeAtk)(((TeamEntity)(self)).changeSkill as CChangeAtk)).Type;
					goto IL_03c9;
				case 9:
					if (((TeamEntity)(self)).changeSkillNewMember != null)
					{
						num = 15;
						continue;
					}
					return;
				case 20:
					if (self.ChangeSkillType == (EChangeSkillType)2)
					{
						num = 14;
						continue;
					}
					goto IL_0394;
				case 19:
					teamEntity = null;
					teamEntity2 = null;
					teamEntity3 = ((BattleScriptComponent)(((Entity)(((Entity)(self)).CurrentScene())).GetComponent<BattleScriptComponent>())).GetOtherTeam((TeamEntity)(self));
					num = ((((CChangeSkill)(((TeamEntity)(self)).changeSkill)).AppearType == EApperaType.Self) ? 17 : 2);
					continue;
				case 17:
					teamEntity = self;
					teamEntity2 = teamEntity3;
					goto IL_01c8;
				case 4:
					if (self.ChangeSkillType == (EChangeSkillType)(1))
					{
						num = 12;
						continue;
					}
					goto IL_04d0;
				case 12:
					((FSMComponent)(((Entity)(unit)).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)(20));
					goto IL_04d0;
				case 3:
					eventSystem = eventSystem2;
					scene = scene2;
					reference3 = ref reference4;
					num3 = ((Unit)(unit)).LogicId;
					goto IL_0570;
				case 10:
					if (((TeamEntity)(self)).changeSkill is CChangeAtk)
					{
						num = 7;
						continue;
					}
					goto IL_03c9;
				case 15:
					unit = ((TeamEntity)(self)).changeSkillNewMember;
					if (((CChangeSkill)(((TeamEntity)(self)).changeSkill)).AppearType != (EApperaType)2)
					{
						num = 19;
						continue;
					}
					goto IL_0369;
				case 13:
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						reference = ref reference2;
						num2 = ((Unit)(unit)).LogicId;
						goto IL_05a4;
					}
					IL_01c8:
					num = 21;
					continue;
					IL_0394:
					num = 1;
					continue;
					IL_04d0:
					num = 20;
					continue;
					IL_05a4:
					unitId2 = num2;
					reference6 = ref reference;
					eventDispatcherComponent4 = eventDispatcherComponent;
					num = 6;
					continue;
					IL_0570:
					unitId = num3;
					reference5 = ref reference3;
					scene4 = scene;
					eventSystem4 = eventSystem;
					num = 8;
					continue;
					IL_0369:
					num = 4;
					continue;
					IL_03c9:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((434048870));
			goto IL_04dc;
		}

		public static void ChangeSkill_ChangeMain(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((TeamEntity)(self)).ChangeMainMember((Unit)(((TeamEntity)(self)).changeSkillNewMember), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			}
			TraceRt.E0((238964936));
			goto IL_0020;
		}

		public static bool Contains(this TeamEntity self, Unit unit)
		{
			return self._teamMember.Contains(unit);
		}

		public static bool Contains(this TeamEntity self, long id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_004a;
			IL_004a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
				try
				{
					while (true)
					{
						IL_008b:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0067;
							}
							if (((Unit)(enumerator.Current)).Id == id)
							{
								num = 1;
								continue;
							}
							goto IL_008b;
							continue;
							end_IL_0067:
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
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
			TraceRt.E1((412024034), ((int)(id ^ (id >> 32))));
			goto IL_004a;
		}

		public static bool IsMainMember(this TeamEntity self, Unit unit)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((TeamEntity)(self)).GetCurMainMember() != unit) ? 0 : 1);
			}
		}

		public static bool IsManualInputTeam(this TeamEntity self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((TeamComponent)(((Entity)(((Entity)(self)).DomainScene())).GetComponent<TeamComponent>())).GetManualInputTeam() == self;
				}
				num = ((((Entity)(self)).DomainScene() != null) ? 2 : 1);
			}
		}

		public static void UseRoundPauseTime(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).ModifyPart((ENumericId)(79), (ENumericPart)(1), ((-1)), (null));
				return;
			}
			TraceRt.E0((ExprUtility.Add((-407187756), (715266951))));
			goto IL_0041;
		}

		[LogTrackIgnore]
		public unsafe static int GetRestRoundPauseTime(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(ExprUtility.Xor((-1379296056), (-1379296121))));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		[LogTrackIgnore]
		public unsafe static int GetTotalRoundPauseTime(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetPart((ENumericId)(ExprUtility.Xor((-1379296056), (-1379296121))), (ENumericPart)(7));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		[LogTrackIgnore]
		public unsafe static int GetAp(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		[LogTrackIgnore]
		public unsafe static int GetApMax(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetPart((ENumericId)(20), (ENumericPart)(7));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		public static void ResetPPMax(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).Set((ENumericId)(37), ((100)));
				return;
			}
			TraceRt.E0((150264920));
			goto IL_0020;
		}

		public static void UseRestPP(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007f;
			IL_007f:
			num = 4;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			int num2 = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 0:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (393874623));
					goto IL_011f;
				case 2:
					teamEntity2 = self;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						continue;
					}
					goto IL_011f;
				case 4:
					if (!self.bUseRestPP)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					{
						teamEntity.bUseRestPP = (byte)num2 != 0;
						NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
						FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(168));
						((NumericComponent)(numericComponent)).Set((ENumericId)(37), (fP));
						((NumericComponent)(numericComponent)).Set((ENumericId)(168), ((0)));
						((NumericComponent)(numericComponent)).Set((ENumericId)(80), (fP));
						return;
					}
					IL_011f:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((126068316));
			goto IL_007f;
		}

		public static bool CanGetAttackChance(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((TeamEntity)(self)).GetAp() <= 0) ? 3 : 2);
					continue;
				case 3:
					return ((TeamEntity)(self)).HasRestPP();
				case 2:
					return (byte)(1) != 0;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-796759918), (947281495))));
			goto IL_0080;
		}

		public static bool HasRestPP(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00aa;
			IL_00aa:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(168));
					NumericComponent numericComponent = ((Entity)(((TeamEntity)(self)).GetCurMainMember())).GetOrAddComponent<NumericComponent>();
					return (fP) > (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(167)));
				}
				case 0:
					num = ((!self.bUseRestPP) ? 3 : 2);
					continue;
				case 2:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((279801315));
			goto IL_00aa;
		}

		public static void ConvertPP(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0022;
			IL_0022:
			num = 1;
			goto IL_000b;
			IL_000b:
			NumericComponent numericComponent = default;
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					FP fP2 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(168));
					Log.Info((string)("Convert PP"));
					fP = (fP) + (fP2);
					((NumericComponent)(numericComponent)).Set((ENumericId)(168), (fP));
					((NumericComponent)(numericComponent)).Set((ENumericId)(80), ((ExprUtility.Multiply((-1691519837), (0)))));
					return;
				}
				case 1:
					numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
					fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(80));
					if ((fP) > ((0)))
					{
						goto IL_00f1;
					}
					return;
				}
				break;
				IL_00f1:
				num = 2;
			}
			TraceRt.E0((0x3EB36509 ^ 1044486399));
			goto IL_0022;
		}

		public static void FillPP(this TeamEntity self)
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
				Log.Info((string)("Fill PP"));
				NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
				FP fP = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(168))) + ((100));
				((NumericComponent)(numericComponent)).Set((ENumericId)(37), (fP));
				((NumericComponent)(numericComponent)).Set((ENumericId)(168), ((0)));
				((NumericComponent)(numericComponent)).Set((ENumericId)(80), (fP));
				return;
			}
			}
			TraceRt.E0((ExprUtility.Xor((-1239832795), (-1440586857))));
			goto IL_0018;
		}

		public static void FillPPWithValue(this TeamEntity self, int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003b;
			IL_003b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).SetPart((ENumericId)(80), (ENumericPart)(1), ((value)));
				return;
			}
			TraceRt.E1((287629808), (value));
			goto IL_003b;
		}

		[LogTrackIgnore]
		public unsafe static int GetPp(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(80));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		[LogTrackIgnore]
		public unsafe static int GetPpCache(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(168));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		[LogTrackIgnore]
		public unsafe static int GetPpMax(this TeamEntity self)
		{
			FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(37));
			return ((FP*)((nint)(&fP)))->AsInt();
		}

		[LogTrackIgnore]
		public static FP GetPpPercent(this TeamEntity self)
		{
			return ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetCurrentPercent((80));
		}

		public static void ShowMain(this TeamEntity self)
		{
			((TeamEntity)(self)).ChangeSkill_ShowSelf((Unit)(((TeamEntity)(self)).GetCurMainMember()));
		}

		public static void InitAP(this TeamEntity self, int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0026;
			IL_0026:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 2:
				{
					NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(20), (ENumericPart)(6), ((ExprUtility.Multiply((-1691519837), (0)))));
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))), (ENumericPart)(7), ((value)));
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(20), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((value)));
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(80), (ENumericPart)(6), ((-9999)));
					teamEntity2 = self;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 1;
						continue;
					}
					goto IL_0170;
				}
				case 1:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (ExprUtility.Multiply((757938173), (-1808942529))));
					goto IL_0170;
				case 3:
					{
						teamEntity.bUseRestPP = (byte)num2 != 0;
						return;
					}
					IL_0170:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((608311800 ^ 0x269FDD27), (value));
			goto IL_0026;
		}

		public unsafe static int GetExecutantCount(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(40));
				return ((FP*)((nint)(&fP)))->AsInt();
			}
			}
			TraceRt.E0((ExprUtility.Multiply((-124680797), (2118956691))));
			goto IL_0049;
		}

		public static void AddExecutantCount(this TeamEntity self)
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
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).ModifyPart((ENumericId)(40), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((1)), (null));
				return;
			}
			TraceRt.E0((113487458));
			goto IL_0029;
		}

		public static void ClearExecutantCount(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((TeamEntity)(self)).ResetPPMax();
				((TeamEntity)(self)).ClearTurnCount();
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).SetPart((ENumericId)(ExprUtility.Add((878968331), (-878968291))), (ENumericPart)(1), ((0)));
				return;
			}
			TraceRt.E0((0x6F4F606B ^ 1705018339));
			goto IL_0020;
		}

		public unsafe static int GetTurnCount(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = ((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).GetFinalValue((ENumericId)(ExprUtility.Add((211491680), (-211491641))));
				return ((FP*)((nint)(&fP)))->AsInt();
			}
			}
			TraceRt.E0((301645553));
			goto IL_0021;
		}

		public static void AddTurnCount(this TeamEntity self)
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
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).ModifyPart((ENumericId)(39), (ENumericPart)(1), ((1)), (null));
				return;
			}
			TraceRt.E0((352694728));
			goto IL_0029;
		}

		public static void ClearTurnCount(this TeamEntity self)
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
				((NumericComponent)(((Entity)(self)).GetOrAddComponent<NumericComponent>())).SetPart((ENumericId)(39), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((ExprUtility.Multiply((-1691519837), (0)))));
				return;
			}
			TraceRt.E0((164775698));
			goto IL_0018;
		}

		public static void FakeInitAPValue(this TeamEntity self, Vector2_Int value)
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
				NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
				((NumericComponent)(numericComponent)).SetPart((ENumericId)(20), (ENumericPart)(6), ((0)));
				((NumericComponent)(numericComponent)).SetPart((ENumericId)(20), (ENumericPart)(7), ((value.y)));
				((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))), (ENumericPart)(1), ((value.y)));
				return;
			}
			}
			TraceRt.E0((64968752));
			goto IL_0029;
		}

		public static void FakeUseAP(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
				((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))), (ENumericPart)(6), ((ExprUtility.Multiply((-1691519837), (0)))));
				int num2 = ((TeamEntity)(self)).GetAp();
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				FP fP = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))))) - (TSMath.Max((FP.Zero), ((num2))));
				((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))), (ENumericPart)(1), ((num2)));
				((Entity)(self)).NotifyNumericConsumed((ENumericId)(20), (fP));
				return;
			}
			}
			TraceRt.E0((1942406211 ^ 0x7E8C6BE3));
			goto IL_0020;
		}

		private static EventDispatcherComponent GetBattleDispatcher(this TeamEntity self)
		{
			int num = 3;
			Scene scene2 = default;
			object obj2 = default;
			object result = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				default:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 4;
					}
					else
					{
						scene2 = scene;
						num = 1;
					}
					break;
				}
				case 4:
					obj3 = null;
					goto IL_0077;
				case 1:
					obj3 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					goto IL_0077;
				case 2:
					obj = obj2;
					if (obj == null)
					{
						result = obj;
						num = 5;
						break;
					}
					goto IL_008c;
				case 5:
					obj = ((Entity)(self)).RootDispatcher();
					goto IL_008c;
				case 0:
					{
						return (EventDispatcherComponent)result;
					}
					IL_008c:
					result = obj;
					num = 0;
					break;
					IL_0077:
					obj2 = obj3;
					num = 2;
					break;
				}
			}
		}

		private static void NotifyActionPointUsed(this TeamEntity self, FP amount)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0079;
			IL_0079:
			num = 4;
			goto IL_0008;
			IL_0008:
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!(amount) <= (FP.Zero))
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = TeamEntitySystem.GetBattleDispatcher((TeamEntity)(self));
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					continue;
				}
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireLogicEvent((new Evt_ActionPointUsed
					{
						Team = self,
						TeamId = ((TeamEntity)(self)).TeamId,
						Amount = amount
					}));
					return;
				}
				break;
			}
			int num2 = 80428326;
			long serializedValue = amount._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0079;
		}

		private static void FireBattlePointEvent(this TeamEntity self, Unit owner, int eventId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0091;
			IL_0091:
			num = 2;
			goto IL_000b;
			IL_000b:
			ref Evt_PointEvent reference3 = default;
			int unitId = default;
			Evt_PointEvent evt_PointEvent2 = default;
			Evt_PointEvent evt_PointEvent = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			ref Evt_PointEvent reference2 = default;
			while (true)
			{
				ref Evt_PointEvent reference;
				int num2;
				switch (num)
				{
				case 3:
					reference3.UnitId = unitId;
					evt_PointEvent2.Team = self;
					evt_PointEvent2.TeamId = ((TeamEntity)(self)).TeamId;
					evt_PointEvent2.EventID = eventId;
					evt_PointEvent = evt_PointEvent2;
					eventDispatcherComponent = TeamEntitySystem.GetBattleDispatcher((TeamEntity)(self));
					num = ((eventDispatcherComponent != null) ? 1 : 6);
					continue;
				case 2:
					evt_PointEvent2 = new Evt_PointEvent
					{
						Unit = owner
					};
					if (owner == null)
					{
						reference2 = ref evt_PointEvent2;
						num = 0;
					}
					else
					{
						reference2 = ref evt_PointEvent2;
						num = 5;
					}
					continue;
				case 5:
					reference = ref reference2;
					num2 = ((Unit)(owner)).LogicId;
					goto IL_012f;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireLogicAndViewEvent((evt_PointEvent));
					return;
				case 0:
					reference = ref reference2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012f;
				case 6:
					{
						ThreadBoundary.TryPublishGlobal((evt_PointEvent));
						return;
					}
					IL_012f:
					unitId = num2;
					reference3 = ref reference;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((485757809), (eventId));
			goto IL_0091;
		}

		public static void DefaultUsePP(this TeamEntity self, Unit owner, bool overrideFormula = false, FP num = default(FP))
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 3;
				goto IL_000c;
			}
			goto IL_0384;
			IL_0384:
			num2 = 5;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			FP fP3 = default;
			FP fP = default;
			NumericComponent numericComponent2 = default;
			FP fP2 = default;
			FP fP4 = default;
			while (true)
			{
				FP fP5;
				switch (num2)
				{
				case 5:
					if (owner == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0091;
				case 8:
					if ((fP2) == ((0)))
					{
						return;
					}
					num2 = 7;
					continue;
				case 10:
					if (self.bHasFakeAtkResult)
					{
						num2 = 0;
						continue;
					}
					goto IL_036c;
				case 1:
					((NumericComponent)(numericComponent)).Set((ENumericId)(168), (fP3));
					((NumericComponent)(numericComponent)).Set((ENumericId)(80), ((0)));
					goto IL_0390;
				case 9:
					owner = ((TeamEntity)(self)).GetCurMainMember();
					goto IL_0091;
				case 6:
					fP5 = NumericComponentSystem.CalcExpression((EExpression)(14), (Unit)(owner));
					goto IL_042c;
				case 7:
					if ((((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(80))) <= ((0)))
					{
						num2 = 4;
						continue;
					}
					goto IL_009c;
				case 14:
					((TeamEntity)(self)).FillPP();
					goto IL_009c;
				case 12:
				{
					FP fP6 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(80));
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(80), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (((-1)) * (fP2)), (null));
					fP3 = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(80));
					fP = (fP6) - (fP3);
					Log.Info((string)(ZString.Format((string)("{0} use PP {1} rest {2}"), (string)(((Unit)(owner)).Name()), (fP2), (fP3))));
					if ((fP3) < ((((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(167))) / ((2))))
					{
						num2 = 1;
						continue;
					}
					goto IL_0390;
				}
				case 11:
					numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
					numericComponent2 = ((Entity)(owner)).GetOrAddComponent<NumericComponent>();
					if (overrideFormula)
					{
						fP5 = num;
						goto IL_042c;
					}
					num2 = 6;
					continue;
				case 2:
					if (((TeamEntity)(self)).UseAP((1), (Unit)(owner)))
					{
						num2 = 14;
						continue;
					}
					goto IL_009c;
				case 15:
					fP2 = fP4;
					((NumericComponent)(numericComponent2)).SetPart((ENumericId)(0x7C58273A ^ 2086152043), (ENumericPart)(1), (fP2));
					TeamEntitySystem.FireBattlePointEvent((TeamEntity)(self), (Unit)(owner), (BPDef.PreUsePP));
					fP2 = ((NumericComponent)(numericComponent2)).GetFinalValue((ENumericId)(ExprUtility.Xor((2086151994), (2086152043))));
					if (((BattleScriptComponent)(((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>())).bFake)
					{
						num2 = 10;
						continue;
					}
					goto IL_036c;
				case 4:
					if ((fP2) > ((0)))
					{
						num2 = 2;
						continue;
					}
					goto IL_009c;
				case 0:
					fP2 = (fP2) + ((self.curFakeAtkResult.extraPP));
					goto IL_036c;
				case 13:
					{
						((Entity)(self)).NotifyNumericConsumed((ENumericId)(80), (fP));
						TeamEntitySystem.FireBattlePointEvent((TeamEntity)(self), (Unit)(owner), (BPDef.PostUsePP));
						return;
					}
					IL_0390:
					num2 = 13;
					continue;
					IL_036c:
					num2 = 8;
					continue;
					IL_0091:
					if (owner == null)
					{
						return;
					}
					num2 = 11;
					continue;
					IL_009c:
					num2 = 12;
					continue;
					IL_042c:
					fP4 = fP5;
					num2 = 15;
					continue;
				}
				break;
			}
			int num3 = 235627418;
			bool flag = overrideFormula;
			long serializedValue = num._serializedValue;
			TraceRt.E2((num3), (flag ? 1 : 0), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0384;
		}

		public static bool CheckCanSupport(this TeamEntity self, bool bFireEvent)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_00b1;
			IL_00b1:
			num = 3;
			goto IL_000c;
			IL_000c:
			BattleScriptComponent battleScriptComponent = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					battleScriptComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_0083;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return ((TeamEntity)(self)).CheckManaFull(((bFireEvent ? ((byte)1) : ((byte)0))) != 0);
				case 4:
					num3 = 1;
					goto IL_01d7;
				case 0:
				{
					TeamEntity teamEntity = ((BattleScriptComponent)(battleScriptComponent)).GetOtherTeam((TeamEntity)(self));
					flag2 = ((TeamEntity)(self)).CanGetAttackChance() | ((TeamEntity)(teamEntity)).CanGetAttackChance();
					num = ((((TeamEntity)(self)).GetPp() <= 0) ? 8 : 4);
					continue;
				}
				case 8:
					num3 = ((((((BattleScriptComponent)(battleScriptComponent)).GetRestRoundNum() > 0) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01d7;
				case 7:
					if (((BattleScriptComponent)(battleScriptComponent)).IsInBattle())
					{
						num = 0;
						continue;
					}
					goto IL_0083;
				case 2:
				{
					bool flag = (byte)((uint)num2 | (flag2 ? 1u : 0u)) != 0;
					((BattleScriptComponent)(battleScriptComponent)).BattleInfo((EBattleInfoType)(0), (string)(ZString.Format((string)("连携检测:\n  前置条件{0}\n {1}"), ((flag ? ((byte)1) : ((byte)0))) != 0, (string)(((TeamEntity)(self)).GetManaStr()))));
					num = (flag ? 5 : 9);
					continue;
				}
				case 9:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01d7:
					num2 = num3;
					num = 2;
					continue;
					IL_0083:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((198004933), (bFireEvent ? 1 : 0));
			goto IL_00b1;
		}

		public static string GetManaStr(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				string text = "";
				List<Unit>.Enumerator enumerator = ((TeamEntity)(self)).TeamMember.GetEnumerator();
				try
				{
					Unit current = default;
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
									num = 2;
									continue;
								}
								return text;
							case 4:
								if (((Unit)(current)).IsMemberActive((((byte)(0))) != 0))
								{
									num = 1;
									continue;
								}
								goto IL_00b6;
							case 1:
								text = ZString.Format((string)("{0} {1}[{2}]"), (string)(text), (string)(((Unit)(current)).Name()), (string)("X"));
								break;
							default:
								current = enumerator.Current;
								if (current != ((TeamEntity)(self)).GetCurMainMember())
								{
									num = 4;
									continue;
								}
								goto IL_00b6;
							case 3:
								{
									text = ZString.Format((string)("{0} {1}[{2}]"), (string)(text), (string)(((Unit)(current)).Name()), (((NumericComponent)(((Entity)(current)).GetComponent<NumericComponent>())).GetCurrentPercent((100))));
									break;
								}
								IL_00b6:
								num = 3;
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
			TraceRt.E0((74786424));
			goto IL_002f;
		}

		public static bool CheckManaFull(this TeamEntity self, bool bFireEvent)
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
				bool result = (byte)(0) != 0;
				List<Unit>.Enumerator enumerator = ((TeamEntity)(self)).TeamMember.GetEnumerator();
				try
				{
					Unit current = default;
					while (true)
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return result;
							case 2:
								if (((NumericComponent)(((Entity)(current)).GetComponent<NumericComponent>())).IsManaFull())
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != ((TeamEntity)(self)).GetCurMainMember())
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (((Unit)(current)).IsMemberActive((((byte)(0))) != 0))
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								result = (byte)(1) != 0;
								if (bFireEvent)
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								((Entity)(self)).FireBattlePoint((new Evt_PointEvent
								{
									Unit = current,
									UnitId = ((Unit)(current)).LogicId,
									Team = self,
									TeamId = ((TeamEntity)(self)).TeamId,
									EventID = BPDef.ManaFullEvtID
								}));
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
			TraceRt.E1((210665166), (bFireEvent ? 1 : 0));
			goto IL_0023;
		}

		public static void ClearMana(this Unit self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00aa;
			IL_00aa:
			num = 1;
			goto IL_0008;
			IL_0008:
			NumericComponent numericComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = ((Entity)(self)).GetComponent<NumericComponent>();
					goto IL_00b5;
				case 2:
					((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(100), (ENumericPart)(5), ((-100)), (null));
					return;
				case 0:
					numericComponent = (NumericComponent)obj2;
					if (numericComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					{
						if (self == null)
						{
							obj = null;
							goto IL_00b5;
						}
						num = 4;
						continue;
					}
					IL_00b5:
					obj2 = obj;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((52314421));
			goto IL_00aa;
		}

		public static void DefaultRecoverMana(this TeamEntity self, Unit owner, bool bPerform)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0077;
			IL_0077:
			num = 5;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Unit)(owner)).RecoverMana((NumericComponentSystem.CalcExpression((EExpression)(17), (Unit)(owner))));
					return;
				case 1:
					((TeamEntity)(self)).FakeRecoverMana((Unit)(owner));
					return;
				case 5:
					if (((BattleScriptComponent)(((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>())).bFake)
					{
						num = 4;
						continue;
					}
					goto IL_0044;
				case 4:
					if (self.extraMana != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0044;
				case 3:
					{
						((Unit)(owner)).RecoverMana((NumericComponentSystem.CalcExpression((EExpression)(13), (Unit)(owner))));
						return;
					}
					IL_0044:
					num = (bPerform ? 0 : 3);
					continue;
				}
				break;
			}
			TraceRt.E1((278868177), (bPerform ? 1 : 0));
			goto IL_0077;
		}

		public static void RecoverMana(this Unit owner, FP num)
		{
			int num2;
			if (TraceRt.On)
			{
				num2 = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num2 = 1;
			goto IL_0008;
			IL_0008:
			switch (num2)
			{
			case 1:
				((NumericComponent)(((Entity)(owner)).GetOrAddComponent<NumericComponent>())).ModifyPart((ENumericId)(ExprUtility.Add((-2060908889), (2060908989))), (ENumericPart)(1), (num), (null));
				return;
			}
			int num3 = 73225497;
			long serializedValue = num._serializedValue;
			TraceRt.E1((num3), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_0049;
		}

		public static void SetExtraMana(this TeamEntity self, int mana)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			int num2 = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 2:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((1228714401), (-1182414291))));
					goto IL_0083;
				case 1:
					teamEntity2 = self;
					num3 = mana;
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 2;
						continue;
					}
					goto IL_0083;
				case 3:
					{
						teamEntity.extraMana = num2;
						return;
					}
					IL_0083:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((451190061), (mana));
			goto IL_0029;
		}

		public static void FakeRecoverMana(this TeamEntity self, Unit owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				NumericComponent numericComponent = ((Entity)(owner)).GetOrAddComponent<NumericComponent>();
				((Unit)(owner)).RecoverMana(((((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Add((-2053832094), (2053832183))))) * ((self.extraMana))));
				return;
			}
			}
			TraceRt.E0((245575080));
			goto IL_0021;
		}

		public static bool UseAP(this TeamEntity self, int value = 1, Unit owner = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_004d;
			IL_004d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (owner != null)
					{
						num = 5;
						continue;
					}
					goto IL_0036;
				case 1:
					owner = ((TeamEntity)(self)).GetCurMainMember();
					goto IL_0031;
				case 5:
					if (((Unit)(owner)).Type != (EEntityType)(4))
					{
						goto IL_0031;
					}
					goto IL_0036;
				case 0:
					return (byte)(0) != 0;
				case 4:
					{
						NumericComponent numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
						((NumericComponent)(numericComponent)).Set((ENumericId)(ExprUtility.Multiply((-1468429859), (1466438143))), ((((value)) * (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(33)))) * (((NumericComponent)(((Entity)(owner)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(33)))));
						TeamEntitySystem.FireBattlePointEvent((TeamEntity)(self), (Unit)(owner), (BPDef.PreUseAP));
						int num2 = ((TeamEntity)(self)).GetAp();
						bool result = num2 > ExprUtility.Multiply((-1691519837), (0));
						((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Multiply((-1468429859), (1466438143))), (ENumericPart)(1), ((FP)(MathF.Min((int)(long)(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(20))), (int)(long)(((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35)))))));
						FP fP = ((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(35));
						((NumericComponent)(numericComponent)).ModifyPart((ENumericId)(20), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), (((-1)) * (fP)), (null));
						((Entity)(self)).NotifyNumericConsumed((ENumericId)(20), (fP));
						TeamEntitySystem.NotifyActionPointUsed((TeamEntity)(self), (fP));
						BattleTestHooks.ApUsed((TeamEntity)(self), (Unit)(owner), (num2));
						TeamEntitySystem.FireBattlePointEvent((TeamEntity)(self), (Unit)(owner), (BPDef.PostUseAP));
						return result;
					}
					IL_0031:
					num = ((owner != null) ? 4 : 0);
					continue;
					IL_0036:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((316266958), (-201924841))), (value));
			goto IL_004d;
		}

		public static void AddAP(this TeamEntity self, int value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0189;
			IL_0189:
			num = 2;
			goto IL_000c;
			IL_000c:
			NumericComponent numericComponent = default;
			int num2 = default;
			int num3 = default;
			FP fP2 = default;
			while (true)
			{
				FP fP3;
				switch (num)
				{
				case 3:
					fP3 = (((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))))) - (TSMath.Clamp((((num2)) + ((value))), (((NumericComponent)(numericComponent)).GetPart((ENumericId)(20), (ENumericPart)(6))), ((num3))));
					goto IL_0195;
				case 2:
					numericComponent = ((Entity)(self)).GetOrAddComponent<NumericComponent>();
					num2 = ((TeamEntity)(self)).GetAp();
					num3 = ((TeamEntity)(self)).GetApMax();
					if (num3 < num2 + value)
					{
						num = 4;
						continue;
					}
					goto IL_00c6;
				case 4:
					num3 = TSMath.Max((num3), (ExprUtility.Add((num2), (value))));
					((NumericComponent)(numericComponent)).SetPart((ENumericId)(20), (ENumericPart)(7), ((num3)));
					goto IL_00c6;
				case 0:
					if (value < 0)
					{
						num = 3;
						continue;
					}
					fP3 = FP.Zero;
					goto IL_0195;
				case 5:
					{
						FP fP = fP2;
						((NumericComponent)(numericComponent)).SetPart((ENumericId)(ExprUtility.Multiply((-875938825), (1760768908))), (ENumericPart)(ExprUtility.Xor((-2097817526), (-2097817525))), ((ExprUtility.Add((num2), (value)))));
						((Entity)(self)).NotifyNumericConsumed((ENumericId)(20), (fP));
						return;
					}
					IL_00c6:
					num = 0;
					continue;
					IL_0195:
					fP2 = fP3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E1((449287288), (value));
			goto IL_0189;
		}

		public static bool IsAlive(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (((TeamEntity)(self)).GetTeamHp()) > ((0));
			}
			TraceRt.E0((ExprUtility.Multiply((53577977), (-406470666))));
			goto IL_0020;
		}

		public static FP GetTeamHp(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((NumericComponent)(((Entity)(self)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(ExprUtility.Xor((-2097817526), (-2097817525))));
			}
			TraceRt.E0((310580522));
			goto IL_0020;
		}

		public static FP GetTeamMaxHp(this TeamEntity self)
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
				return ((NumericComponent)(((Entity)(self)).GetComponent<NumericComponent>())).GetFinalValue((ENumericId)(10));
			}
			TraceRt.E0((480430984));
			goto IL_0018;
		}

		public static bool IsMemberLock(this TeamEntity self, Unit unit)
		{
			return (byte)(0) != 0;
		}

		public static void SetSkillOwner(this TeamEntity self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0086;
			IL_0086:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<int> list = default;
			int num2 = default;
			List<int> list7 = default;
			List<int> list5 = default;
			int num4 = default;
			List<int> list3 = default;
			while (true)
			{
				List<int> list8;
				int num5;
				List<int> list4;
				List<int> list6;
				List<int> list2;
				int num3;
				switch (num)
				{
				case 2:
					list8 = list;
					num5 = num2;
					TraceRt.WS((166572492));
					goto IL_01b3;
				case 0:
					list7.Clear();
					list4 = self.curSkillOwner_ForRoundEnd;
					if (TraceRt.On)
					{
						list5 = list4;
						num = 7;
						continue;
					}
					goto IL_017c;
				case 1:
					list6 = list7;
					TraceRt.WS((284502573));
					goto IL_0164;
				case 6:
					list5.Clear();
					list2 = self.curSkillOwner_ForAttackEnd;
					num3 = ((Unit)(unit)).LogicId;
					if (TraceRt.On)
					{
						num4 = num3;
						list3 = list2;
						num = 4;
						continue;
					}
					goto IL_0196;
				case 9:
					list3.Add(num4);
					list8 = self.curSkillOwner_ForRoundEnd;
					num5 = ((Unit)(unit)).LogicId;
					if (TraceRt.On)
					{
						num2 = num5;
						list = list8;
						num = 2;
						continue;
					}
					goto IL_01b3;
				case 3:
					list6 = self.curSkillOwner_ForAttackEnd;
					if (TraceRt.On)
					{
						list7 = list6;
						num = 1;
						continue;
					}
					goto IL_0164;
				case 7:
					list4 = list5;
					TraceRt.WS((114138548));
					goto IL_017c;
				case 4:
					list2 = list3;
					num3 = num4;
					TraceRt.WS((98821313));
					goto IL_0196;
				case 8:
					{
						list.Add(num2);
						return;
					}
					IL_01b3:
					num2 = num5;
					list = list8;
					num = 8;
					continue;
					IL_017c:
					list5 = list4;
					num = 6;
					continue;
					IL_0196:
					num4 = num3;
					list3 = list2;
					num = 9;
					continue;
					IL_0164:
					list7 = list6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((553316783), (-198724483))));
			goto IL_0086;
		}

		public static void ClearSkillOwner(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 2;
			goto IL_0008;
			IL_0008:
			List<int> list3 = default;
			List<int> list = default;
			while (true)
			{
				List<int> list2;
				List<int> list4;
				switch (num)
				{
				case 0:
					list2 = list3;
					TraceRt.WS((ExprUtility.Add((788813295), (-672910723))));
					goto IL_00d7;
				case 1:
					list4 = list;
					TraceRt.WS((ExprUtility.Xor((-1063159890), (-902132629))));
					goto IL_00ef;
				case 5:
					list3.Clear();
					list4 = self.curSkillOwner_ForRoundEnd;
					if (TraceRt.On)
					{
						list = list4;
						num = 1;
						continue;
					}
					goto IL_00ef;
				case 2:
					list2 = self.curSkillOwner_ForAttackEnd;
					if (TraceRt.On)
					{
						list3 = list2;
						num = 0;
						continue;
					}
					goto IL_00d7;
				case 3:
					{
						list.Clear();
						return;
					}
					IL_00d7:
					list3 = list2;
					num = 5;
					continue;
					IL_00ef:
					list = list4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1503201737), (-115225268))));
			goto IL_004c;
		}

		public static void AppendSkillOwner(this TeamEntity self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0141;
			IL_0141:
			num = 2;
			goto IL_000b;
			IL_000b:
			List<int> list4 = default;
			int num5 = default;
			List<int> list2 = default;
			int num3 = default;
			int item = default;
			while (true)
			{
				List<int> list3;
				int num4;
				List<int> list;
				int num2;
				switch (num)
				{
				case 5:
					list3 = list4;
					num4 = num5;
					TraceRt.WS((ExprUtility.Xor((-1952008867), (-2043409321))));
					goto IL_0159;
				case 6:
					list2.Add(num3);
					return;
				case 2:
					item = ((Unit)(unit)).LogicId;
					if (!self.curSkillOwner_ForRoundEnd.Contains(item))
					{
						num = 0;
						continue;
					}
					goto IL_0136;
				case 4:
					list = list2;
					num2 = num3;
					TraceRt.WS((348702486));
					goto IL_0175;
				case 8:
					if (!self.curSkillOwner_ForAttackEnd.Contains(item))
					{
						num = 1;
						continue;
					}
					return;
				case 7:
					list4.Add(num5);
					goto IL_0136;
				case 0:
					list3 = self.curSkillOwner_ForRoundEnd;
					num4 = ((Unit)(unit)).LogicId;
					if (TraceRt.On)
					{
						num5 = num4;
						list4 = list3;
						num = 5;
						continue;
					}
					goto IL_0159;
				case 1:
					{
						list = self.curSkillOwner_ForAttackEnd;
						num2 = ((Unit)(unit)).LogicId;
						if (TraceRt.On)
						{
							num3 = num2;
							list2 = list;
							num = 4;
							continue;
						}
						goto IL_0175;
					}
					IL_0136:
					num = 8;
					continue;
					IL_0175:
					num3 = num2;
					list2 = list;
					num = 6;
					continue;
					IL_0159:
					num5 = num4;
					list4 = list3;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((411800090));
			goto IL_0141;
		}

		public static bool IsInSkillOwner(this TeamEntity self, Unit unit)
		{
			int num = 0;
			int item = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return self.curSkillOwner_ForAttackEnd.Contains(item);
				case 2:
					return (byte)(1) != 0;
				}
				item = ((Unit)(unit)).LogicId;
				num = (self.curSkillOwner_ForRoundEnd.Contains(item) ? 2 : 1);
			}
		}

		public static bool HasRestSkillOwner(this TeamEntity self)
		{
			return (uint)self.curSkillOwner_ForAttackEnd.Count > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static string GetRestSkillOwner(this TeamEntity self)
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
				string text = "";
				UnitComponent unitComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<UnitComponent>();
				List<int>.Enumerator enumerator = self.curSkillOwner_ForAttackEnd.GetEnumerator();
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
								return text;
							}
							break;
						}
						int current = enumerator.Current;
						Unit unit = ((UnitComponent)(unitComponent)).Get((current));
						text = ZString.Concat((string)(text), (string)(ZString.Format((string)("{0}-{1} "), (current), (string)(((Unit)(unit)).Name()))));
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
			TraceRt.E0((308423452));
			goto IL_003a;
		}

		public static void RemoveSkillOwner(this TeamEntity self, Unit unit, bool bRoundEnd)
		{
			int num;
			if (TraceRt.On)
			{
				num = 10;
				goto IL_0008;
			}
			goto IL_0131;
			IL_0131:
			num = 1;
			goto IL_0008;
			IL_0008:
			BattleScriptComponent battleScriptComponent = default;
			List<int> list2 = default;
			int num4 = default;
			int num2 = default;
			List<int> list4 = default;
			int num6 = default;
			while (true)
			{
				List<int> list;
				int num3;
				List<int> list3;
				int num5;
				switch (num)
				{
				case 4:
					((BattleScriptComponent)(battleScriptComponent)).AttackEnd((TeamEntity)(self));
					return;
				case 6:
					list = list2;
					num3 = num4;
					TraceRt.WS((94157979));
					goto IL_01d7;
				case 1:
					num2 = ((Unit)(unit)).LogicId;
					battleScriptComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>();
					num = ((!bRoundEnd) ? 0 : 9);
					continue;
				case 5:
					((BattleScriptComponent)(battleScriptComponent)).MarkRoundEnd((TeamEntity)(self));
					return;
				case 7:
					list4.Remove(num6);
					if (self.curSkillOwner_ForAttackEnd.Count == 0)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					if (self.curSkillOwner_ForAttackEnd.Contains(num2))
					{
						num = 8;
						continue;
					}
					return;
				case 3:
					list2.Remove(num4);
					if (self.curSkillOwner_ForRoundEnd.Count == 0)
					{
						num = 5;
						continue;
					}
					return;
				case 2:
					list3 = list4;
					num5 = num6;
					TraceRt.WS((149949355));
					goto IL_01f4;
				case 11:
					list = self.curSkillOwner_ForRoundEnd;
					num3 = num2;
					if (TraceRt.On)
					{
						num4 = num3;
						list2 = list;
						num = 6;
						continue;
					}
					goto IL_01d7;
				case 8:
					list3 = self.curSkillOwner_ForAttackEnd;
					num5 = num2;
					if (TraceRt.On)
					{
						num6 = num5;
						list4 = list3;
						num = 2;
						continue;
					}
					goto IL_01f4;
				case 9:
					{
						if (self.curSkillOwner_ForRoundEnd.Contains(num2))
						{
							num = 11;
							continue;
						}
						return;
					}
					IL_01f4:
					num6 = num5;
					list4 = list3;
					num = 7;
					continue;
					IL_01d7:
					num4 = num3;
					list2 = list;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((484462597), (bRoundEnd ? 1 : 0));
			goto IL_0131;
		}

		public static void AttackStart(this TeamEntity self, int turn)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamEntity)(self)).atkTurn = (turn);
				((TeamEntity)(self)).latestTurn = (turn);
				return;
			}
			TraceRt.E1((ExprUtility.Xor((1886896645), (1724558487))), (turn));
			goto IL_0021;
		}

		public static void DefStart(this TeamEntity self, int turn)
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
				((TeamEntity)(self)).defTurn = (turn);
				((TeamEntity)(self)).latestTurn = (turn);
				return;
			}
			TraceRt.E1((466621181), (turn));
			goto IL_0029;
		}

		[LogTrackIgnore]
		public static PassiveSlot GetTeamFeatureSlot(this TeamEntity self)
		{
			return ((PassiveSlotComponent)(((Entity)(self)).GetComponent<PassiveSlotComponent>())).GetSlot((EPSkillSlotType)(2));
		}

		[LogTrackIgnore]
		public static BattleBuildConf GetBattleConf(this TeamEntity self)
		{
			return self.BattleConf;
		}

		[LogTrackIgnore]
		public static TeamSaveData GetDataSource(this TeamEntity self)
		{
			return self.DataSource;
		}

		public static void GetLastVaildData(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamSaveData)(self.DataSource)).CopyFrom((TeamSaveData)(self.DataSourceBackUp));
				((TeamEntity)(self)).RebuildTeam((((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((0x56FBBC1A ^ 1409097771));
			goto IL_0021;
		}

		public static void SetDataSource(this TeamEntity self, TeamSaveData saveData, TeamExtraBuildData extraBuildData, int? recordedEnemyRule = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_02c5;
			IL_02c5:
			num = 11;
			goto IL_000b;
			IL_000b:
			PresetTeamData presetTeamData = default;
			string text = default;
			TeamEntity teamEntity2 = default;
			TeamSaveData teamSaveData2 = default;
			CChallengeTeamConf cChallengeTeamConf = default;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			EnemyTeamChangeComponent enemyTeamChangeComponent2 = default;
			int num3 = default;
			while (true)
			{
				object obj2;
				TeamEntity teamEntity;
				TeamSaveData teamSaveData;
				int num4;
				EnemyTeamChangeComponent enemyTeamChangeComponent;
				switch (num)
				{
				case 14:
					obj2 = presetTeamData.fileName;
					goto IL_0339;
				case 19:
					text = null;
					if (recordedEnemyRule.HasValue)
					{
						goto IL_017c;
					}
					if (saveData != null)
					{
						num = 18;
						continue;
					}
					obj2 = null;
					goto IL_0339;
				case 13:
					teamEntity = teamEntity2;
					teamSaveData = teamSaveData2;
					TraceRt.WO((teamSaveData), (94656955));
					goto IL_0310;
				case 5:
				{
					CChallengeTeamConf challengeTeamConf = self.ChallengeTeamConf;
					if (challengeTeamConf == null)
					{
						cChallengeTeamConf = challengeTeamConf;
						num = 20;
					}
					else
					{
						cChallengeTeamConf = challengeTeamConf;
						num = 15;
					}
					continue;
				}
				case 2:
					text = (string)obj3;
					goto IL_017c;
				case 7:
					text = (string)obj;
					if (string.IsNullOrEmpty(text))
					{
						obj3 = saveData?.teamName;
						num = 2;
						continue;
					}
					goto IL_017c;
				case 11:
					teamEntity = self;
					teamSaveData = saveData;
					if (TraceRt.On)
					{
						teamSaveData2 = teamSaveData;
						teamEntity2 = teamEntity;
						num = 13;
						continue;
					}
					goto IL_0310;
				case 1:
					if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					goto IL_00cf;
				case 8:
				{
					int? num5 = recordedEnemyRule;
					if (num5.HasValue)
					{
						num4 = num5.GetValueOrDefault();
						goto IL_036d;
					}
					num = 5;
					continue;
				}
				case 18:
				{
					PresetTeamData parent = saveData.parent;
					if (parent == null)
					{
						presetTeamData = parent;
						num = 6;
					}
					else
					{
						presetTeamData = parent;
						num = 14;
					}
					continue;
				}
				case 0:
					((Entity)(self)).RemoveComponent<EnemyTeamChangeComponent>();
					return;
				case 21:
					((EnemyTeamChangeComponent)(enemyTeamChangeComponent2)).Setup((string)(text), (num2));
					return;
				case 6:
					obj2 = null;
					goto IL_0339;
				case 15:
					num4 = ((CPresetTeamConf)(cChallengeTeamConf)).Id;
					goto IL_036d;
				case 20:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_036d;
				case 4:
					teamEntity2.DataSource = teamSaveData2;
					((TeamSaveData)(self.DataSourceBackUp)).CopyFrom((TeamSaveData)(self.DataSource));
					((TeamEntity)(self)).ExtraBuildData = (TeamExtraBuildData)(extraBuildData);
					if (((TeamEntity)(self)).ExtraBuildData == null)
					{
						num = 12;
						continue;
					}
					goto IL_006b;
				case 10:
					((TeamEntity)(self)).BuildBattleConf();
					if (!((TeamEntity)(self)).IsHumanTeam())
					{
						num = 19;
						continue;
					}
					return;
				case 16:
					enemyTeamChangeComponent = ((Entity)(self)).AddComponent<EnemyTeamChangeComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0387;
				case 12:
					((TeamEntity)(self)).ExtraBuildData = (TeamExtraBuildData)(new TeamExtraBuildData());
					goto IL_006b;
				case 17:
					num2 = num3;
					if (string.IsNullOrEmpty(text))
					{
						num = 1;
						continue;
					}
					goto IL_00cf;
				case 9:
					{
						enemyTeamChangeComponent = ((Entity)(self)).GetComponent<EnemyTeamChangeComponent>();
						if (enemyTeamChangeComponent == null)
						{
							enemyTeamChangeComponent2 = enemyTeamChangeComponent;
							num = 16;
							continue;
						}
						goto IL_0387;
					}
					IL_0339:
					obj = obj2;
					num = 7;
					continue;
					IL_0387:
					enemyTeamChangeComponent2 = enemyTeamChangeComponent;
					num = 21;
					continue;
					IL_006b:
					num = 10;
					continue;
					IL_017c:
					num = 8;
					continue;
					IL_0310:
					teamSaveData2 = teamSaveData;
					teamEntity2 = teamEntity;
					num = 4;
					continue;
					IL_036d:
					num3 = num4;
					num = 17;
					continue;
					IL_00cf:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1901009362), (-1785165225))));
			goto IL_02c5;
		}

		public static void SetChallengeTeamConf(this TeamEntity self, CChallengeTeamConf conf)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0068;
			IL_0068:
			num = 2;
			goto IL_0008;
			IL_0008:
			TeamEntity teamEntity = default;
			CChallengeTeamConf cChallengeTeamConf = default;
			while (true)
			{
				TeamEntity teamEntity2;
				CChallengeTeamConf cChallengeTeamConf2;
				switch (num)
				{
				case 3:
					teamEntity2 = teamEntity;
					cChallengeTeamConf2 = cChallengeTeamConf;
					TraceRt.WO((cChallengeTeamConf2), (507101705));
					goto IL_007a;
				case 2:
					teamEntity2 = self;
					cChallengeTeamConf2 = conf;
					if (TraceRt.On)
					{
						cChallengeTeamConf = cChallengeTeamConf2;
						teamEntity = teamEntity2;
						num = 3;
						continue;
					}
					goto IL_007a;
				case 0:
					{
						teamEntity.ChallengeTeamConf = cChallengeTeamConf;
						return;
					}
					IL_007a:
					cChallengeTeamConf = cChallengeTeamConf2;
					teamEntity = teamEntity2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((289230576));
			goto IL_0068;
		}

		public static void SetHumanTeam(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 0:
					teamEntity2 = self;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 3;
						continue;
					}
					goto IL_007d;
				case 3:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (209298119));
					goto IL_007d;
				case 1:
					{
						teamEntity.bHumanTeam = (byte)num2 != 0;
						return;
					}
					IL_007d:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((437075313));
			goto IL_006b;
		}

		[LogTrackIgnore]
		public static bool IsHumanTeam(this TeamEntity self)
		{
			return self.bHumanTeam;
		}

		public unsafe static int GetActiveFeatureCnt(this TeamEntity self)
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
				int num2 = 0;
				BattleScriptComponent battleScriptComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>();
				HashSet<EAgainstTag> hashSet = default;
				PooledObject<HashSet<EAgainstTag>> pooledObject = HashSetPool<EAgainstTag>.Get(out *(HashSet<EAgainstTag>*)((UIntPtr)(&hashSet)));
				try
				{
					num = 1;
					HashSet<EAgainstTag> hashSet3 = default;
					int num5 = default;
					EAgainstTag type = default;
					int num3 = default;
					while (true)
					{
						HashSet<EAgainstTag> hashSet2;
						int num4;
						switch (num)
						{
						case 2:
							hashSet2 = hashSet3;
							num4 = num5;
							TraceRt.WS((90956392));
							goto IL_01bf;
						case 6:
							hashSet2 = hashSet;
							num4 = (int)type;
							if (TraceRt.On)
							{
								num5 = num4;
								hashSet3 = hashSet2;
								num = 2;
								break;
							}
							goto IL_01bf;
						case 3:
							((HashSet<EAgainstTag>)(hashSet3)).Add((EAgainstTag)(num5));
							num2 += self.BattleConf.TacticFeatureDic[type].Count;
							goto IL_00a6;
						default:
							num3 = 0;
							goto IL_01a3;
						case 4:
							type = ((TeamEntity)(self)).GetTacticByRoundNum((num3 + (1))).type;
							if (!((HashSet<EAgainstTag>)(hashSet)).Contains((EAgainstTag)((int)type)))
							{
								num = 6;
								break;
							}
							goto IL_00a6;
						case 5:
							num = ((num3 >= ((BattleScriptComponent)(battleScriptComponent)).CurRound) ? 7 : 4);
							break;
						case 0:
							num3 += 1;
							goto IL_01a3;
						case 7:
							{
								return num2;
							}
							IL_01bf:
							num5 = num4;
							hashSet3 = hashSet2;
							num = 3;
							break;
							IL_01a3:
							num = 5;
							break;
							IL_00a6:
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
			TraceRt.E0((230855052));
			goto IL_0023;
		}

		public static bool IsInPreCast(this TeamEntity self)
		{
			int num2 = default;
			bool flag = default;
						goto __obf_state_31_default;
			__obf_state_31_4:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00ae;
			__obf_state_31_3:
				if (!((Unit)(self._teamMember[num2])).Pause)
				{
					goto __obf_state_31_1;
				}
				goto IL_00c4;
			__obf_state_31_2:
				if (num2 < self._teamMember.Count)
				{
					goto __obf_state_31_3;
				}
				return flag;
			__obf_state_31_default:
				flag = (byte)(0) != 0;
				num2 = 0;
				goto IL_00ae;
			__obf_state_31_1:
				{
					SkillComponent skillComponent = ((Entity)(self._teamMember[num2])).GetComponent<SkillComponent>();
					flag |= ((SkillComponent)(skillComponent)).IsInPreCast();
					goto IL_00c4;
				}
			IL_00c4:
				goto __obf_state_31_4;
			IL_00ae:
				goto __obf_state_31_2;


		}

		public static FP GetPerCastRestTime(this TeamEntity self)
		{
			SkillComponent skillComponent = default;
			FP fP2 = default;
			FP fP = default;
			int num2 = default;
						goto __obf_state_32_default;
			__obf_state_32_3:
				if (((SkillComponent)(skillComponent)).IsInPreCast())
				{
					goto __obf_state_32_6;
				}
				goto IL_00ee;
			__obf_state_32_6:
				fP2 = ((SkillComponent)(skillComponent)).GetPerCastRestTime();
				if (!(fP) < ((ExprUtility.Multiply((-1691519837), (0)))))
				{
					goto __obf_state_32_1;
				}
				goto IL_012b;
			__obf_state_32_5:
				if (num2 < self._teamMember.Count)
				{
					goto __obf_state_32_4;
				}
				return fP;
			__obf_state_32_1:
				if (!(fP2) < (fP))
				{
					goto IL_00ee;
				}
				goto IL_012b;
			__obf_state_32_default:
				fP = (-1);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_009f;
			__obf_state_32_4:
				skillComponent = ((Entity)(self._teamMember[num2])).GetComponent<SkillComponent>();
				if (!((Unit)(self._teamMember[num2])).Pause)
				{
					goto __obf_state_32_3;
				}
				goto IL_00ee;
			__obf_state_32_2:
				{
					num2 += 1;
					goto IL_009f;
				}
			IL_00ee:
				goto __obf_state_32_2;
			IL_009f:
				goto __obf_state_32_5;
			IL_012b:
				fP = fP2;
				goto IL_00ee;


		}

		public static void SetOnStageShowMode(this TeamEntity self, Unit unit, EOnStageShowMode mode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 3;
			goto IL_0008;
			IL_0008:
			List<OnStageShowMode> list2 = default;
			OnStageShowMode onStageShowMode3 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			OnStageShowMode onStageShowMode = default;
			while (true)
			{
				List<OnStageShowMode> list;
				OnStageShowMode onStageShowMode2;
				switch (num)
				{
				case 2:
					list2.Add(onStageShowMode3);
					eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_ShowOnStageModeChange
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId
					}));
					return;
				case 4:
					list = list2;
					onStageShowMode2 = onStageShowMode3;
					TraceRt.WS((0x265FE196 ^ 609908187));
					goto IL_010d;
				case 3:
					{
						onStageShowMode.mode = mode;
						onStageShowMode.unit = unit;
						list = self.OnStageShowModeList;
						onStageShowMode2 = onStageShowMode;
						if (TraceRt.On)
						{
							onStageShowMode3 = onStageShowMode2;
							list2 = list;
							num = 4;
							continue;
						}
						goto IL_010d;
					}
					IL_010d:
					onStageShowMode3 = onStageShowMode2;
					list2 = list;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1042736691), (821586050))));
			goto IL_0040;
		}

		public static void RemoveOnStageShowMode(this TeamEntity self, Unit unit)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0123;
			IL_0123:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			List<OnStageShowMode> list2 = default;
			int num4 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				List<OnStageShowMode> list;
				int num3;
				switch (num)
				{
				case 8:
					num2 += 1;
					goto IL_00ca;
				case 9:
					list = list2;
					num3 = num4;
					TraceRt.WS((500969575));
					goto IL_0197;
				case 1:
					list = self.OnStageShowModeList;
					num3 = num2;
					if (TraceRt.On)
					{
						num4 = num3;
						list2 = list;
						num = 9;
						continue;
					}
					goto IL_0197;
				case 4:
					num = ((self.OnStageShowModeList[num2].unit == unit) ? 1 : 8);
					continue;
				case 2:
					list2.RemoveAt(num4);
					goto IL_012e;
				case 5:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_ShowOnStageModeChange
					{
						team = self,
						TeamId = ((TeamEntity)(self)).TeamId
					}));
					return;
				case 7:
					if (num2 >= self.OnStageShowModeList.Count)
					{
						goto IL_012e;
					}
					num = 4;
					continue;
				case 0:
					num2 = 0;
					goto IL_00ca;
				case 6:
					{
						eventDispatcherComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>();
						if (eventDispatcherComponent != null)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_00ca:
					num = 7;
					continue;
					IL_012e:
					num = 6;
					continue;
					IL_0197:
					num4 = num3;
					list2 = list;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((442983793));
			goto IL_0123;
		}

		[LogTrackIgnore]
		public static bool NeedShowOnStage(this TeamEntity self, Unit unit)
		{
			int num = 6;
			int num2 = default;
			bool result = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 2:
					if (self.OnStageShowModeList[num2].mode == EOnStageShowMode.HideCurMember)
					{
						num = 4;
						break;
					}
					goto IL_007c;
				case 1:
					num = ((self.OnStageShowModeList[num2].unit != unit) ? 2 : 3);
					break;
				case 4:
					result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_007c;
				case 5:
					if (num2 < self.OnStageShowModeList.Count)
					{
						num = 1;
						break;
					}
					return result;
				case 0:
					num2 += 1;
					goto IL_002d;
				default:
					{
						result = ((TeamEntity)(self)).GetCurMainMember() == unit;
						num2 = 0;
						goto IL_002d;
					}
					IL_002d:
					num = 5;
					break;
					IL_007c:
					num = 0;
					break;
				}
			}
		}

		public static Unit GetCurChangeSkillOwner(this TeamEntity self)
		{
						goto __obf_state_33_default;
			__obf_state_33_default:
				if (((TeamEntity)(self)).changeSkill != null)
				{
					goto __obf_state_33_2;
				}
				goto IL_0065;
			__obf_state_33_2:
				if (((TeamEntity)(self)).changeSkill is CChangeAtk)
				{
					goto __obf_state_33_3;
				}
				goto IL_0065;
			__obf_state_33_3:
				return ((TeamEntity)(self)).changeSkillNewMember;
			__obf_state_33_1:
				{
					return ((TeamEntity)(self)).GetCurMainMember();
				}
			IL_0065:
				goto __obf_state_33_1;


		}

		public static EAIStateType GetAIState(this TeamEntity self)
		{
			return ((TeamEntity)(self)).aiState;
		}

		public static void SetAIState(this TeamEntity self, EAIStateType newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((TeamEntity)(self)).aiState = (EAIStateType)((int)newState);
				return;
			}
			TraceRt.E0((384556587));
			goto IL_003a;
		}

		public static int GetLatestTurn(this TeamEntity self)
		{
			return ((TeamEntity)(self)).latestTurn;
		}

		public static void SwitchTeamState(this TeamEntity self, ETeamState newState)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((TeamEntity)(self)).state = (ETeamState)((int)newState);
					((TeamEntity)(self)).NotifyTeamState();
					return;
				case 1:
					if (((TeamEntity)(self)).state != newState)
					{
						goto IL_002c;
					}
					return;
				}
				break;
				IL_002c:
				num = 2;
			}
			TraceRt.E0((0x2B5B6ADA ^ 851603755));
			goto IL_001c;
		}

		internal static void PrepareOpeningRoster(this TeamEntity self, List<Unit> openingUnits)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0022;
			IL_0022:
			num = 2;
			goto IL_0009;
			IL_0009:
			int num2 = default;
			TeamEntity teamEntity = default;
			PuppetOwnerComponent puppetOwnerComponent2 = default;
			bool flag = default;
			Unit current = default;
			Unit unit2 = default;
			List<Unit> list = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 2:
					((TeamEntity)(self)).state = (ETeamState)(1);
					teamEntity2 = self;
					num3 = -1;
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 3;
						continue;
					}
					goto IL_00ae;
				case 3:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (ExprUtility.Add((-318418375), (751871053))));
					goto IL_00ae;
				case 0:
					{
						teamEntity.viewForceIdx = num2;
						((TeamEntity)(self)).bInForceChange = (((byte)(0))) != 0;
						Unit unit = ((TeamEntity)(self)).GetCurMainMember();
						List<Unit>.Enumerator enumerator = ((TeamEntity)(self)).TeamMember.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									List<Unit> list2;
									Unit unit3;
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 4;
										continue;
									case 2:
										((PuppetOwnerComponent)(puppetOwnerComponent2)).PrepareOpeningPuppets(((flag ? ((byte)1) : ((byte)0))) != 0, (List<Unit>)(openingUnits));
										break;
									default:
										current = enumerator.Current;
										flag = current == unit;
										((Unit)(current)).SetLogicActive(((flag ? ((byte)1) : ((byte)0))) != 0);
										((Unit)(current)).ResetBattlePauseFlags(((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0, (EPauseFlag)(0));
										list2 = openingUnits;
										unit3 = current;
										if (TraceRt.On)
										{
											unit2 = unit3;
											list = list2;
											num = 0;
											continue;
										}
										goto IL_01f0;
									case 0:
										list2 = list;
										unit3 = unit2;
										TraceRt.WS((0x54E24444 ^ 1152909871));
										goto IL_01f0;
									case 3:
										break;
									case 5:
										{
											list.Add(unit2);
											PuppetOwnerComponent puppetOwnerComponent = ((Entity)(current)).GetComponent<PuppetOwnerComponent>();
											if (puppetOwnerComponent == null)
											{
												puppetOwnerComponent2 = puppetOwnerComponent;
												num = 3;
											}
											else
											{
												puppetOwnerComponent2 = puppetOwnerComponent;
												num = 2;
											}
											continue;
										}
										IL_01f0:
										unit2 = unit3;
										list = list2;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00ae:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((951784717 ^ 0x3C7FB957));
			goto IL_0022;
		}

		internal static void NotifyTeamState(this TeamEntity self)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_ChangeTeamState
			{
				Team = self
			}));
		}

		public static int GetViewForceIdx(this TeamEntity self)
		{
			return self.viewForceIdx;
		}

		public static void SetViewForce(this TeamEntity self, int idx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_00be;
			IL_00be:
			num = 11;
			goto IL_000c;
			IL_000c:
			int viewForceIdx = default;
			int num2 = default;
			int num3 = default;
			TeamEntity teamEntity2 = default;
			int num5 = default;
			while (true)
			{
				TeamEntity teamEntity;
				int num4;
				switch (num)
				{
				case 16:
					if (viewForceIdx != num2)
					{
						num = 1;
						continue;
					}
					goto IL_0274;
				case 8:
					num2 = 0;
					goto IL_0068;
				case 19:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0068;
				case 12:
					if (self.viewForceIdx != idx)
					{
						num = 6;
						continue;
					}
					return;
				case 11:
					if (idx < 0)
					{
						idx = -1;
					}
					num = 12;
					continue;
				case 14:
					num = ((self.viewForceIdx < 0) ? 8 : 17);
					continue;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
					{
						team = self,
						unit = self._teamMember[num2]
					}));
					goto IL_0274;
				case 17:
					num3 = 0;
					goto IL_0071;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0071;
				case 5:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamShowUnit
					{
						team = self,
						unit = self._teamMember[num3]
					}));
					goto IL_0083;
				case 10:
					teamEntity2.viewForceIdx = num5;
					goto IL_01c8;
				case 2:
					num = ((num3 != self.viewForceIdx) ? 13 : 5);
					continue;
				case 18:
					if (num2 < self._teamMember.Count)
					{
						num = 16;
						continue;
					}
					return;
				case 7:
					teamEntity = self;
					num4 = idx;
					if (TraceRt.On)
					{
						num5 = num4;
						teamEntity2 = teamEntity;
						num = 3;
						continue;
					}
					goto IL_037f;
				case 13:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).DomainScene()), (new Evt_TeamHiddenUnit
					{
						team = self,
						unit = self._teamMember[num3]
					}));
					goto IL_0083;
				case 3:
					teamEntity = teamEntity2;
					num4 = TraceRt.WI((num5), (290682893));
					goto IL_037f;
				case 4:
					if (num3 < self._teamMember.Count)
					{
						num = 2;
						continue;
					}
					return;
				case 15:
					if (((TeamEntity)(self)).state == ETeamState.View)
					{
						num = 14;
						continue;
					}
					return;
				case 6:
					{
						viewForceIdx = self.viewForceIdx;
						if (idx < self._teamMember.Count)
						{
							num = 7;
							continue;
						}
						goto IL_01c8;
					}
					IL_037f:
					num5 = num4;
					teamEntity2 = teamEntity;
					num = 10;
					continue;
					IL_0068:
					num = 18;
					continue;
					IL_0274:
					num = 19;
					continue;
					IL_01c8:
					num = 15;
					continue;
					IL_0083:
					num = 0;
					continue;
					IL_0071:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((207047184), (idx));
			goto IL_00be;
		}

		public static void ClearPerformProb(this TeamEntity self)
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
				List<TeamNumericOpInfo>.Enumerator enumerator = self.performOps.GetEnumerator();
				try
				{
					while (true)
					{
						IL_00a9:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0057;
								}
								num = 1;
								continue;
							}
							TeamNumericOpInfo current = enumerator.Current;
							((NumericComponent)(((Entity)(current.owner)).GetOrAddComponent<NumericComponent>())).RestorePart((ENumericId)((int)current.nid), (ENumericPart)(2), (current.op));
							goto IL_00a9;
							continue;
							end_IL_0057:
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
				num = 2;
				List<TeamNumericOpInfo> list = default;
				while (true)
				{
					List<TeamNumericOpInfo> list2;
					switch (num)
					{
					case 1:
						list2 = list;
						TraceRt.WS((264836404));
						goto IL_0135;
					default:
						list2 = self.performOps;
						if (TraceRt.On)
						{
							list = list2;
							num = 1;
							break;
						}
						goto IL_0135;
					case 0:
						{
							list.Clear();
							return;
						}
						IL_0135:
						list = list2;
						num = 0;
						break;
					}
				}
			}
			}
			TraceRt.E0((504338018));
			goto IL_0029;
		}

		public static void ClearFakeCrushOp(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<TeamNumericOpInfo>.Enumerator enumerator = self.fakeCrushOps.GetEnumerator();
				try
				{
					while (true)
					{
						IL_006f:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0057;
							}
							TeamNumericOpInfo current = enumerator.Current;
							((NumericComponent)(((Entity)(current.owner)).GetOrAddComponent<NumericComponent>())).RestorePart((ENumericId)((int)current.nid), (ENumericPart)(4), (current.op));
							goto IL_006f;
							continue;
							end_IL_0057:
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
				num = 2;
				List<TeamNumericOpInfo> list = default;
				while (true)
				{
					List<TeamNumericOpInfo> list2;
					switch (num)
					{
					default:
						list2 = self.fakeCrushOps;
						if (TraceRt.On)
						{
							list = list2;
							num = 0;
							break;
						}
						goto IL_013b;
					case 0:
						list2 = list;
						TraceRt.WS((427019244));
						goto IL_013b;
					case 1:
						{
							list.Clear();
							return;
						}
						IL_013b:
						list = list2;
						num = 1;
						break;
					}
				}
			}
			}
			TraceRt.E0((421339061));
			goto IL_0029;
		}

		public static void SetFakeBeHit(this TeamEntity self, List<FakeBeHitInfo> fakeBeHitList)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_009e;
			IL_009e:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<FakeBeHitInfo> list = default;
			List<FakeBeHitInfo> list2 = default;
			List<FakeBeHitInfo> list3 = default;
			while (true)
			{
				List<FakeBeHitInfo> list4;
				List<FakeBeHitInfo> list5;
				List<FakeBeHitInfo> list6;
				switch (num)
				{
				case 2:
					list4 = list;
					list5 = list2;
					TraceRt.WS((ExprUtility.Xor((121702500), (179903983))));
					goto IL_00ef;
				case 1:
					list6 = self.fakeBeHitList;
					if (TraceRt.On)
					{
						list3 = list6;
						num = 4;
						continue;
					}
					goto IL_00d6;
				case 4:
					list6 = list3;
					TraceRt.WS((ExprUtility.Add((-583311890), (662530583))));
					goto IL_00d6;
				case 0:
					list3.Clear();
					list4 = self.fakeBeHitList;
					list5 = fakeBeHitList;
					if (TraceRt.On)
					{
						list2 = list5;
						list = list4;
						num = 2;
						continue;
					}
					goto IL_00ef;
				case 3:
					{
						list.AddRange(list2);
						return;
					}
					IL_00ef:
					list2 = list5;
					list = list4;
					num = 3;
					continue;
					IL_00d6:
					list3 = list6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((0x16B5C85D ^ 192206423));
			goto IL_009e;
		}

		public static void UseFakeAtkResult(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00c7;
			IL_00c7:
			num = 3;
			goto IL_000b;
			IL_000b:
			TeamEntity teamEntity = default;
			int num3 = default;
			TeamEntity teamEntity4 = default;
			FakeBeHitInfo fakeBeHitInfo2 = default;
			int num2 = default;
			List<FakeBeHitInfo> list = default;
			TeamEntity teamEntity6 = default;
			int num7 = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num5;
				TeamEntity teamEntity3;
				FakeBeHitInfo fakeBeHitInfo;
				List<FakeBeHitInfo> list2;
				int num4;
				TeamEntity teamEntity5;
				int num6;
				switch (num)
				{
				case 0:
					teamEntity2 = teamEntity;
					num5 = TraceRt.WI((num3), (486470482));
					goto IL_01b8;
				case 10:
					teamEntity3 = teamEntity4;
					fakeBeHitInfo = fakeBeHitInfo2;
					TraceRt.WS((362691653));
					goto IL_01f0;
				case 2:
					teamEntity4.curFakeAtkResult = fakeBeHitInfo2;
					list2 = self.fakeBeHitList;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num2 = num4;
						list = list2;
						num = 8;
						continue;
					}
					goto IL_020e;
				case 7:
					teamEntity6.bHasFakeAtkResult = (byte)num7 != 0;
					teamEntity3 = self;
					fakeBeHitInfo = self.fakeBeHitList[0];
					if (TraceRt.On)
					{
						fakeBeHitInfo2 = fakeBeHitInfo;
						teamEntity4 = teamEntity3;
						num = 10;
						continue;
					}
					goto IL_01f0;
				case 4:
					teamEntity5 = self;
					num6 = 1;
					if (TraceRt.On)
					{
						num7 = num6;
						teamEntity6 = teamEntity5;
						num = 6;
						continue;
					}
					goto IL_01d3;
				case 8:
					list2 = list;
					num4 = num2;
					TraceRt.WS((ExprUtility.Multiply((1271395055), (246218059))));
					goto IL_020e;
				case 6:
					teamEntity5 = teamEntity6;
					num6 = TraceRt.WI((num7), (77262764));
					goto IL_01d3;
				case 3:
					teamEntity2 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num3 = num5;
						teamEntity = teamEntity2;
						num = 0;
						continue;
					}
					goto IL_01b8;
				case 5:
					teamEntity.bHasFakeAtkResult = (byte)num3 != 0;
					if (self.fakeBeHitList.Count > 0)
					{
						num = 4;
						continue;
					}
					return;
				case 9:
					{
						list.RemoveAt(num2);
						return;
					}
					IL_020e:
					num2 = num4;
					list = list2;
					num = 9;
					continue;
					IL_01f0:
					fakeBeHitInfo2 = fakeBeHitInfo;
					teamEntity4 = teamEntity3;
					num = 2;
					continue;
					IL_01d3:
					num7 = num6;
					teamEntity6 = teamEntity5;
					num = 7;
					continue;
					IL_01b8:
					num3 = num5;
					teamEntity = teamEntity2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((482734158));
			goto IL_00c7;
		}

		public static bool IsFakeAtkBreak(this TeamEntity self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return self.curFakeAtkResult.beHitType == (EFakeBeHitType)3;
				}
				num = (self.bHasFakeAtkResult ? 2 : 0);
			}
		}

		public static bool IsFakeAtkChangeDef(this TeamEntity self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.curFakeAtkResult.beHitType == (EFakeBeHitType)(4);
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!self.bHasFakeAtkResult) ? 1 : 0);
			}
		}

		public static int GetFakeChangeDefID(this TeamEntity self)
		{
			return self.curFakeAtkResult.changeDefID;
		}

		public static int GetFakeChangeDefTarget(this TeamEntity self)
		{
			return self.curFakeAtkResult.changeDefTargetID;
		}

		public static bool HasFakeAtkResult(this TeamEntity self)
		{
			return self.bHasFakeAtkResult;
		}

		public static EAttackResult ResolveFakeAttackResult(this TeamEntity self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EAttackResult)ExprUtility.Add((2018297415), (-2018297411));
				case 0:
					return (EAttackResult)(1);
				case 3:
					return (EAttackResult)(1);
				}
				EFakeBeHitType beHitType = self.curFakeAtkResult.beHitType;
				switch (beHitType - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
				default:
					num = 3;
					break;
				case EFakeBeHitType.ChangeDef:
					num = 0;
					break;
				case EFakeBeHitType.BeHit:
					return (EAttackResult)2;
				case EFakeBeHitType.Crush:
					return (EAttackResult)6;
				case EFakeBeHitType.Dodge:
					return (EAttackResult)3;
				case EFakeBeHitType.Focus:
					return (EAttackResult)5;
				case EFakeBeHitType.Hit:
					num = 1;
					break;
				}
			}
		}

		public static bool GetFakeBSetDodgeDir(this TeamEntity self)
		{
						goto __obf_state_34_default;
			__obf_state_34_default:
				if (self.bHasFakeAtkResult)
				{
					goto __obf_state_34_2;
				}
				goto IL_001e;
			__obf_state_34_0:
				return self.curFakeAtkResult.bSetDodgeDir;
			__obf_state_34_2:
				if (self.curFakeAtkResult.beHitType == (EFakeBeHitType)(1))
				{
					goto __obf_state_34_0;
				}
				goto IL_001e;
			__obf_state_34_3:
				{
					return (byte)(0) != 0;
				}
			IL_001e:
				goto __obf_state_34_3;


		}

		public static EDodgeType GetFakeDodgeDir(this TeamEntity self)
		{
			return self.curFakeAtkResult.dodgeType;
		}

		public static void SetPerformProb(this TeamEntity self, CNumPr pr)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				((TeamEntity)(self)).ClearPerformProb();
				List<Unit>.Enumerator enumerator = self._teamMember.GetEnumerator();
				try
				{
					List<TeamNumericOpInfo> list3 = default;
					TeamNumericOpInfo teamNumericOpInfo4 = default;
					List<TeamNumericOpInfo> list = default;
					TeamNumericOpInfo teamNumericOpInfo = default;
					List<TeamNumericOpInfo> list4 = default;
					TeamNumericOpInfo teamNumericOpInfo5 = default;
					Unit current = default;
					NumericComponent numericComponent = default;
					while (true)
					{
						num = 2;
						while (true)
						{
							List<TeamNumericOpInfo> list2;
							TeamNumericOpInfo teamNumericOpInfo3;
							List<TeamNumericOpInfo> list6;
							TeamNumericOpInfo teamNumericOpInfo8;
							List<TeamNumericOpInfo> list5;
							TeamNumericOpInfo teamNumericOpInfo6;
							switch (num)
							{
							case 4:
								list2 = list3;
								teamNumericOpInfo3 = teamNumericOpInfo4;
								TraceRt.WS((384449368));
								break;
							case 3:
								list6 = list;
								teamNumericOpInfo8 = teamNumericOpInfo;
								TraceRt.WS((378934388));
								goto IL_02c1;
							case 0:
								list5 = list4;
								teamNumericOpInfo6 = teamNumericOpInfo5;
								TraceRt.WS((ExprUtility.Xor((1221296463), (1080071299))));
								goto IL_02a1;
							default:
							{
								current = enumerator.Current;
								numericComponent = ((Entity)(current)).GetOrAddComponent<NumericComponent>();
								TeamNumericOpInfo teamNumericOpInfo9 = default;
								teamNumericOpInfo9.owner = current;
								teamNumericOpInfo9.nid = (ENumericId)(14);
								teamNumericOpInfo9.op = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)teamNumericOpInfo9.nid), (ENumericPart)(2), ((((CNumPr)(pr)).DodgePr)), (null));
								list5 = self.performOps;
								teamNumericOpInfo6 = teamNumericOpInfo9;
								if (TraceRt.On)
								{
									teamNumericOpInfo5 = teamNumericOpInfo6;
									list4 = list5;
									num = 0;
									continue;
								}
								goto IL_02a1;
							}
							case 1:
								goto end_IL_0070;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								return;
							case 7:
							{
								list4.Add(teamNumericOpInfo5);
								TeamNumericOpInfo teamNumericOpInfo7 = default;
								teamNumericOpInfo7.owner = current;
								teamNumericOpInfo7.nid = (ENumericId)18;
								teamNumericOpInfo7.op = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)teamNumericOpInfo7.nid), (ENumericPart)(2), ((((CNumPr)(pr)).ChangeDefPr)), (null));
								list6 = self.performOps;
								teamNumericOpInfo8 = teamNumericOpInfo7;
								if (TraceRt.On)
								{
									teamNumericOpInfo = teamNumericOpInfo8;
									list = list6;
									num = 3;
									continue;
								}
								goto IL_02c1;
							}
							case 6:
								{
									list.Add(teamNumericOpInfo);
									TeamNumericOpInfo teamNumericOpInfo2 = default;
									teamNumericOpInfo2.owner = current;
									teamNumericOpInfo2.nid = (ENumericId)ExprUtility.Xor((2145438344), (2145438343));
									teamNumericOpInfo2.op = ((NumericComponent)(numericComponent)).ModifyPart((ENumericId)((int)teamNumericOpInfo2.nid), (ENumericPart)(2), ((((CNumPr)(pr)).BlockPr)), (null));
									list2 = self.performOps;
									teamNumericOpInfo3 = teamNumericOpInfo2;
									if (TraceRt.On)
									{
										teamNumericOpInfo4 = teamNumericOpInfo3;
										list3 = list2;
										num = 4;
										continue;
									}
									break;
								}
								IL_02a1:
								teamNumericOpInfo5 = teamNumericOpInfo6;
								list4 = list5;
								num = 7;
								continue;
								IL_02c1:
								teamNumericOpInfo = teamNumericOpInfo8;
								list = list6;
								num = 6;
								continue;
							}
							teamNumericOpInfo4 = teamNumericOpInfo3;
							list3 = list2;
							num = 1;
							continue;
							end_IL_0070:
							break;
						}
						list3.Add(teamNumericOpInfo4);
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
			TraceRt.E0((391381540));
			goto IL_003a;
		}

		public static void TryDead(this TeamEntity self, bool bSettlement = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0061;
			IL_0061:
			num = 4;
			goto IL_000b;
			IL_000b:
			Unit unit = default;
			FSMComponent fSMComponent = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					unit = ((TeamEntity)(self)).GetCurMainMember();
					fSMComponent = ((Entity)(unit)).GetComponent<FSMComponent>();
					num = (bSettlement ? 6 : 1);
					continue;
				case 3:
					((TeamEntity)(self)).bDelayDead = (((byte)(1))) != 0;
					return;
				case 1:
					((BattleScriptComponent)(battleScriptComponent)).OnTeamFinish((TeamEntity)(self));
					((FSMComponent)(fSMComponent)).AddVariable((string)("FirstDead"), (((byte)(1))) != 0);
					((FSMComponent)(fSMComponent)).TryManualCondition((EInputKey)(33));
					((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>())).Set((ENumericId)(2), ((0)));
					((TeamEntity)(self)).bDelayDead = (((byte)(0))) != 0;
					((TeamEntity)(self)).DoDead = (((byte)(0))) != 0;
					return;
				case 4:
					battleScriptComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					num = ((((TeamEntity)(self)).bHoldBreakDefense <= 0) ? 2 : 3);
					continue;
				case 6:
					((TeamEntity)(self)).DoDead = (((byte)(1))) != 0;
					return;
				}
				break;
			}
			TraceRt.E1((366268465), (bSettlement ? 1 : 0));
			goto IL_0061;
		}

		public unsafe static void ClearHoldBreak(this TeamEntity self, BattleTurnInfo turnInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_00cb;
			IL_00cb:
			num = 2;
			goto IL_000c;
			IL_000c:
			string text = default;
			BattleScriptComponent battleScriptComponent = default;
			SkillComponent skillComponent = default;
			HashSet<int> hashSet = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = ((BattleScriptComponent)(battleScriptComponent)).GetPerformStr((CPerformAction)(turnInfo.performAtkInfo));
					goto IL_0041;
				case 2:
					battleScriptComponent = ((Entity)(((Entity)(self)).Domain)).GetComponent<BattleScriptComponent>();
					if (((TeamEntity)(self)).bHoldBreakDefense > 0)
					{
						num = 3;
						continue;
					}
					return;
				case 0:
					text = ((BattleScriptComponent)(battleScriptComponent)).GetComboStr((CAttackCombo)(turnInfo.comboInfo));
					goto IL_0041;
				case 3:
					text = "";
					num = ((turnInfo.TurnType == ETurnType.Normal) ? 0 : 1);
					continue;
				case 5:
					{
						HashSet<int>.Enumerator enumerator = self.HoldBreakDefenseSource.GetEnumerator();
						try
						{
							while (true)
							{
								IL_016b:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_0110;
										}
										num = 1;
										continue;
									}
									int num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
									text = ZString.Format((string)("{0} {1} "), (string)(text), (string)(((Unit)(((BattleScriptComponent)(battleScriptComponent)).GetUnitByID((num2)))).Name()));
									goto IL_016b;
									continue;
									end_IL_0110:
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
						num = 5;
						while (true)
						{
							HashSet<int> hashSet2;
							switch (num)
							{
							case 1:
								if (((SkillComponent)(skillComponent)).HasDelayBreakDefense())
								{
									num = 2;
									continue;
								}
								return;
							case 2:
								((SkillComponent)(skillComponent)).TryBreakDefense();
								return;
							case 3:
								hashSet2 = hashSet;
								TraceRt.WS((ExprUtility.Multiply((-1214641987), (1160472498))));
								break;
							case 4:
								((TeamEntity)(self)).TryDead((((byte)(1))) != 0);
								return;
							default:
								text = ZString.Format((string)("破防锁残留 ： {0}"), (string)(text));
								Log.Error((string)(text));
								hashSet2 = self.HoldBreakDefenseSource;
								if (TraceRt.On)
								{
									hashSet = hashSet2;
									num = 3;
									continue;
								}
								break;
							case 0:
								((HashSet<int>)(hashSet)).Clear();
								skillComponent = ((Entity)(((TeamEntity)(self)).GetCurMainMember())).GetComponent<SkillComponent>();
								num = ((!((TeamEntity)(self)).bDelayDead) ? 1 : 4);
								continue;
							}
							hashSet = hashSet2;
							num = 0;
						}
					}
					IL_0041:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((55763030));
			goto IL_00cb;
		}

		public static void SetHoldBreakDefense(this TeamEntity self, bool bValue, bool bSettlement, Unit owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_0177;
			IL_0177:
			num = 7;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			HashSet<int> hashSet = default;
			SkillComponent skillComponent = default;
			int num4 = default;
			HashSet<int> hashSet3 = default;
			while (true)
			{
				HashSet<int> hashSet2;
				int num3;
				HashSet<int> hashSet4;
				int num5;
				switch (num)
				{
				case 6:
					hashSet2 = self.HoldBreakDefenseSource;
					num3 = ((Unit)(owner)).LogicId;
					if (TraceRt.On)
					{
						num2 = num3;
						hashSet = hashSet2;
						num = 5;
						continue;
					}
					goto IL_0270;
				case 5:
					hashSet2 = hashSet;
					num3 = num2;
					TraceRt.WS((399110142));
					goto IL_0270;
				case 11:
					num = ((!((TeamEntity)(self)).bDelayDead) ? 1 : 9);
					continue;
				case 3:
					if (!((HashSet<int>)(self.HoldBreakDefenseSource)).Contains((((Unit)(owner)).LogicId)))
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					if (((SkillComponent)(skillComponent)).HasDelayBreakDefense())
					{
						num = 8;
						continue;
					}
					return;
				case 0:
					if (((HashSet<int>)(self.HoldBreakDefenseSource)).Contains((((Unit)(owner)).LogicId)))
					{
						num = 6;
						continue;
					}
					return;
				case 9:
					((TeamEntity)(self)).TryDead((((byte)(1))) != 0);
					return;
				case 4:
					hashSet4 = self.HoldBreakDefenseSource;
					num5 = ((Unit)(owner)).LogicId;
					if (TraceRt.On)
					{
						num4 = num5;
						hashSet3 = hashSet4;
						num = 2;
						continue;
					}
					goto IL_0254;
				case 2:
					hashSet4 = hashSet3;
					num5 = num4;
					TraceRt.WS((269720622));
					goto IL_0254;
				case 12:
					((HashSet<int>)(hashSet)).Remove((num2));
					skillComponent = ((Entity)(((TeamEntity)(self)).GetCurMainMember())).GetComponent<SkillComponent>();
					if (ExprUtility.And(((((TeamEntity)(self)).bHoldBreakDefense == 0) ? 1 : 0), (bSettlement ? 1 : 0)) != 0)
					{
						num = 11;
						continue;
					}
					return;
				case 10:
					((HashSet<int>)(hashSet3)).Add((num4));
					return;
				case 7:
					num = ((!bValue) ? 0 : 3);
					continue;
				case 8:
					{
						((SkillComponent)(skillComponent)).TryBreakDefense();
						return;
					}
					IL_0270:
					num2 = num3;
					hashSet = hashSet2;
					num = 12;
					continue;
					IL_0254:
					num4 = num5;
					hashSet3 = hashSet4;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E2((402903834), (bValue ? 1 : 0), (bSettlement ? 1 : 0));
			goto IL_0177;
		}

		public static IPCharacterEnum[] GetBackUpTeamMember(this TeamEntity self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_00d2;
			IL_00d2:
			num = 1;
			goto IL_000c;
			IL_000c:
			List<BattleCharacterConf> list = default;
			IPCharacterEnum[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					list = ((TeamEntity)(self)).BackupConfs;
					array = new IPCharacterEnum[list.Count];
					num2 = 0;
					goto IL_0028;
				case 3:
				{
					CCharacter cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((BattleCharacterConf)(list[num2])).ID));
					array[num2] = ((CCharacter)(cCharacter)).IpId;
					num2 += 1;
					goto IL_0028;
				}
				case 0:
					{
						if (num2 < list.Count)
						{
							num = 3;
							continue;
						}
						return array;
					}
					IL_0028:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((482540997));
			goto IL_00d2;
		}

		public static void SetTacticType(this TeamEntity self, eTeamTacticType newType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			TeamEntity teamEntity = default;
			while (true)
			{
				TeamEntity teamEntity2;
				int num3;
				switch (num)
				{
				case 1:
					teamEntity2 = self;
					num3 = (int)newType;
					if (TraceRt.On)
					{
						num2 = num3;
						teamEntity = teamEntity2;
						num = 0;
						continue;
					}
					goto IL_007f;
				case 0:
					teamEntity2 = teamEntity;
					num3 = TraceRt.WI((num2), (449623067));
					goto IL_007f;
				case 3:
					{
						teamEntity.tacticType = (eTeamTacticType)num2;
						return;
					}
					IL_007f:
					num2 = num3;
					teamEntity = teamEntity2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((89812278));
			goto IL_002c;
		}

		public static eTeamTacticType GetTacticType(this TeamEntity self)
		{
			return self.tacticType;
		}
	}
}
