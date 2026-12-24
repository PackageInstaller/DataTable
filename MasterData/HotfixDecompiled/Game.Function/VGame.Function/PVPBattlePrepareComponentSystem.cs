namespace VGame.Function
{
	[FriendOf(typeof(PVPBattlePrepareComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	public static class PVPBattlePrepareComponentSystem
	{
		public static void TryEnterBattleWhenReady(this PVPBattlePrepareComponent self)
		{
			int num = 1;
			object obj6 = default;
			int num7 = default;
			PVPArenaComponent pVPArenaComponent = default;
			object obj2 = default;
			DungeonComponent dungeonComponent = default;
			long num4 = default;
			object obj4 = default;
			object obj10 = default;
			long num15 = default;
			int num14 = default;
			object obj7 = default;
			int num10 = default;
			int num9 = default;
			bool flag = default;
			bool flag2 = default;
			object obj9 = default;
			int num13 = default;
			while (true)
			{
				object obj5;
				int num6;
				int num8;
				object obj;
				int num2;
				object obj3;
				long num3;
				int num5;
				switch (num)
				{
				case 5:
					obj5 = obj6;
					num6 = num7;
					num8 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_02a8;
				case 0:
					obj5 = obj6;
					num6 = num7;
					num8 = -1;
					goto IL_02a8;
				case 4:
					if (pVPArenaComponent == null)
					{
						obj2 = "[PVPResume][Prepare] WaitFightData mode={0} phase={1} playerReady={2} enemyReady={3} overMs={4}";
						num = 13;
					}
					else
					{
						obj2 = "[PVPResume][Prepare] WaitFightData mode={0} phase={1} playerReady={2} enemyReady={3} overMs={4}";
						num = 10;
					}
					break;
				case 10:
					obj = obj2;
					num2 = (int)((PVPArenaComponent)(pVPArenaComponent)).GameMode;
					goto IL_0278;
				case 14:
				{
					long num11 = ((Entity)(dungeonComponent)).InstanceId;
					if (pVPArenaComponent == null)
					{
						num4 = num11;
						obj4 = "[PVPPrepare] 对战数据就绪 dungeonInst={0} mode={1} → Battle";
						num = 7;
					}
					else
					{
						num4 = num11;
						obj4 = "[PVPPrepare] 对战数据就绪 dungeonInst={0} mode={1} → Battle";
						num = 8;
					}
					break;
				}
				case 9:
					Log.Info((string)(ZString.Format((string)(obj10), (num15), (EPVPGameMode)(num14))));
					if (!PVPBattlePrepareComponentSystem.ValidateBattleTeamData((PVPBattlePrepareComponent)(self), (DungeonComponent)(dungeonComponent), (PVPArenaComponent)(pVPArenaComponent)))
					{
						return;
					}
					num = 3;
					break;
				case 8:
					obj3 = obj4;
					num3 = num4;
					num5 = (int)((PVPArenaComponent)(pVPArenaComponent)).GameMode;
					goto IL_02da;
				case 11:
					Log.LogWarning((string)(obj7), (EPVPGameMode)(num10), (num9), ((flag ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow() - ((PVPBattlePrepareComponent)(self)).RoomStartEndTime));
					((PVPBattlePrepareComponent)(self)).WaitFightDataDeadline = (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow() + 5000);
					goto IL_018e;
				default:
					if (((PVPBattlePrepareComponent)(self)).RoomStartRunning)
					{
						return;
					}
					num = 2;
					break;
				case 12:
				{
					object obj8 = obj9;
					int num12 = num13;
					if (pVPArenaComponent == null)
					{
						num7 = num12;
						obj6 = obj8;
						num = 0;
					}
					else
					{
						num7 = num12;
						obj6 = obj8;
						num = 5;
					}
					break;
				}
				case 2:
					pVPArenaComponent = ((Entity)(self)).GetParentOfType<PVPArenaComponent>();
					dungeonComponent = ((Entity)(pVPArenaComponent)).DungeonComp();
					flag = ((DungeonComponent)(dungeonComponent)).HasTeamSaveData((((byte)(1))) != 0);
					flag2 = ((DungeonComponent)(dungeonComponent)).HasTeamSaveData((((byte)(0))) != 0);
					num = ((!flag || !flag2) ? 15 : 14);
					break;
				case 15:
					if (!((PVPBattlePrepareComponent)(self)).WaitForFightData)
					{
						num = 4;
						break;
					}
					goto IL_018e;
				case 7:
					obj3 = obj4;
					num3 = num4;
					num5 = 0;
					goto IL_02da;
				case 6:
					((PVPBattlePrepareComponent)(self)).WaitForFightData = (((byte)(1))) != 0;
					return;
				case 13:
					obj = obj2;
					num2 = 0;
					goto IL_0278;
				case 3:
					{
						((PVPBattlePrepareComponent)(self)).WaitForFightData = (((byte)(0))) != 0;
						PVPBattlePrepareComponentSystem.EnterBattleFromPrepare((PVPBattlePrepareComponent)(self));
						return;
					}
					IL_02a8:
					num9 = num8;
					num10 = num6;
					obj7 = obj5;
					num = 11;
					break;
					IL_0278:
					num13 = num2;
					obj9 = obj;
					num = 12;
					break;
					IL_018e:
					num = 6;
					break;
					IL_02da:
					num14 = num5;
					num15 = num3;
					obj10 = obj3;
					num = 9;
					break;
				}
			}
		}

		private static bool ValidateBattleTeamData(this PVPBattlePrepareComponent self, DungeonComponent dungeon, PVPArenaComponent arena)
		{
			int num;
			if (arena != null)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0135;
			IL_0135:
			num = 0;
			goto IL_000b;
			IL_000b:
			object obj3 = default;
			int num6 = default;
			int num5 = default;
			object obj5 = default;
			object obj7 = default;
			int num9 = default;
			int num3 = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				int num7;
				object obj;
				int num2;
				int num4;
				switch (num)
				{
				case 10:
					Log.LogError((string)(obj3), (num6), (num5));
					((PVPBattlePrepareComponent)(self)).OnWaitFightDataTimeout();
					return (byte)(0) != 0;
				case 7:
					obj4 = obj5;
					num7 = (int)arena.CurrentPhase;
					goto IL_01c0;
				case 0:
					if (arena == null)
					{
						obj5 = "[PVPPrepare] 未收到本局 GameBegin，拒绝进战 phase={0} mode={1}";
						num = 3;
					}
					else
					{
						obj5 = "[PVPPrepare] 未收到本局 GameBegin，拒绝进战 phase={0} mode={1}";
						num = 7;
					}
					continue;
				case 5:
					((PVPBattlePrepareComponent)(self)).OnWaitFightDataTimeout();
					return (byte)(0) != 0;
				case 9:
				{
					bool flag = PVPBattlePrepareComponentSystem.ValidateTeamSaveData((PVPBattlePrepareComponent)(self), (TeamSaveData)(((DungeonComponent)(dungeon)).GetTeamSaveData((((byte)(1))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					bool flag2 = PVPBattlePrepareComponentSystem.ValidateTeamSaveData((PVPBattlePrepareComponent)(self), (TeamSaveData)(((DungeonComponent)(dungeon)).GetTeamSaveData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((!flag || !flag2) ? 5 : 1);
					continue;
				}
				case 6:
				{
					object obj6 = obj7;
					int num8 = num9;
					if (arena == null)
					{
						num3 = num8;
						obj2 = obj6;
						num = 8;
					}
					else
					{
						num3 = num8;
						obj2 = obj6;
						num = 2;
					}
					continue;
				}
				case 3:
					obj4 = obj5;
					num7 = -1;
					goto IL_01c0;
				case 2:
					obj = obj2;
					num2 = num3;
					num4 = (int)((PVPArenaComponent)(arena)).GameMode;
					goto IL_01ec;
				case 8:
					obj = obj2;
					num2 = num3;
					num4 = 0;
					goto IL_01ec;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_01ec:
					num5 = num4;
					num6 = num2;
					obj3 = obj;
					num = 10;
					continue;
					IL_01c0:
					num9 = num7;
					obj7 = obj4;
					num = 6;
					continue;
				}
				if (((PVPArenaComponent)(arena)).GameBeginFight != null)
				{
					num = 9;
					continue;
				}
				break;
			}
			goto IL_0135;
		}

		private unsafe static bool ValidateTeamSaveData(this PVPBattlePrepareComponent self, TeamSaveData saveData, bool isPlayer)
		{
			object obj = ((!isPlayer) ? "敌方" : "己方");
			int num = 2;
			string text = default;
			object obj11 = default;
			object obj6 = default;
			object obj8 = default;
			object obj10 = default;
			int num6 = default;
			int num4 = default;
			int boardID = default;
			bool flag = default;
			object obj2 = default;
			object obj3 = default;
			object obj4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = (string)obj;
					obj11 = saveData?.boardList;
					num = 4;
					break;
				case 4:
					if (obj11 != null)
					{
						num = 0;
						break;
					}
					goto IL_0026;
				case 3:
					Log.LogError((string)("[PVPPrepare] {0}阵容为空，拒绝进战"), (string)(text));
					return (byte)(0) != 0;
				case 0:
					if (saveData.boardList.Count != 0)
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 1:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							num = 4;
							while (true)
							{
								object obj5;
								object obj7;
								object obj9;
								int num5;
								int num7;
								switch (num)
								{
								case 6:
									obj5 = obj6;
									obj7 = obj8;
									obj9 = obj10;
									num5 = num6;
									num7 = 1;
									goto IL_02d2;
								case 10:
									num = ((num4 >= saveData.boardList.Count) ? 8 : 7);
									break;
								case 3:
									num4 = ExprUtility.Add((num4), (1));
									goto IL_015d;
								case 7:
									boardID = saveData.boardList[num4].boardID;
									if (num4 > 0)
									{
										num = 1;
										break;
									}
									goto IL_019b;
								case 8:
								{
									string text2 = text;
									string text3 = utf16ValueStringBuilder.ToString();
									int selectBoardIdx = saveData.selectBoardIdx;
									if (!flag)
									{
										num6 = selectBoardIdx;
										obj10 = text3;
										obj8 = text2;
										obj6 = "[PVPPrepare] {0}阵容 boards=[{1}] selectIdx={2} valid={3}";
										num = 2;
									}
									else
									{
										num6 = selectBoardIdx;
										obj10 = text3;
										obj8 = text2;
										obj6 = "[PVPPrepare] {0}阵容 boards=[{1}] selectIdx={2} valid={3}";
										num = 6;
									}
									break;
								}
								case 2:
									obj5 = obj6;
									obj7 = obj8;
									obj9 = obj10;
									num5 = num6;
									num7 = 0;
									goto IL_02d2;
								case 5:
									Log.LogError((string)("[PVPPrepare] {0}阵容棋盘 {1} 不存在配置，拒绝进战"), (string)(text), (boardID));
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									goto IL_0169;
								case 1:
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
									goto IL_019b;
								default:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									num4 = 0;
									goto IL_015d;
								case 9:
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((boardID));
									if (((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((boardID)) == null)
									{
										num = 5;
										break;
									}
									goto IL_0169;
								case 0:
									{
										Log.LogWarning((string)(obj2), (string)(obj3), (string)(obj4), (num2), (num3));
										return flag;
									}
									IL_015d:
									num = 10;
									break;
									IL_0169:
									num = 3;
									break;
									IL_02d2:
									num3 = num7;
									num2 = num5;
									obj4 = obj9;
									obj3 = obj7;
									obj2 = obj5;
									num = 0;
									break;
									IL_019b:
									num = 9;
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0026:
					num = 3;
					break;
				}
			}
		}

		private static void EnterBattleFromPrepare(this PVPBattlePrepareComponent self)
		{
			int num = 4;
			PVPArenaComponent pVPArenaComponent = default;
			object obj3 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				int num3;
				switch (num)
				{
				case 6:
					if (pVPArenaComponent.CurrentPhase == (EPVPArenaPhase)7)
					{
						num = 5;
						break;
					}
					goto IL_0039;
				case 1:
					obj2 = obj3;
					num3 = -1;
					goto IL_00db;
				case 5:
					Log.LogInfo((string)("[PVPResume][Prepare] EnterBattle phase={0} mode={1}"), ((int)pVPArenaComponent.CurrentPhase), (EPVPGameMode)((int)((PVPArenaComponent)(pVPArenaComponent)).GameMode));
					((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).SwitchPhase((EPVPArenaPhase)(8)))).Coroutine();
					return;
				default:
					pVPArenaComponent = ((Entity)(self)).GetParentOfType<PVPArenaComponent>();
					if (pVPArenaComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0039;
				case 0:
					if (pVPArenaComponent == null)
					{
						obj3 = "[PVPResume][Prepare] EnterBattle skipped phase={0}";
						num = 1;
					}
					else
					{
						obj3 = "[PVPResume][Prepare] EnterBattle skipped phase={0}";
						num = 3;
					}
					break;
				case 3:
					obj2 = obj3;
					num3 = (int)pVPArenaComponent.CurrentPhase;
					goto IL_00db;
				case 2:
					{
						Log.LogWarning((string)(obj), (num2));
						return;
					}
					IL_00db:
					num2 = num3;
					obj = obj2;
					num = 2;
					break;
					IL_0039:
					num = 0;
					break;
				}
			}
		}

		public static void OnWaitFightDataTimeout(this PVPBattlePrepareComponent self)
		{
			int num = 1;
			EPVPGameMode ePVPGameMode = default;
			EPVPArenaPhase ePVPArenaPhase2 = default;
			PVPArenaComponent pVPArenaComponent = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (ePVPGameMode != (EPVPGameMode)3)
					{
						ePVPArenaPhase2 = (EPVPArenaPhase)5;
						goto IL_0028;
					}
					num = 0;
					continue;
				case 2:
					ePVPGameMode = ((PVPArenaComponent)(pVPArenaComponent)).GameMode;
					num = ((ePVPGameMode == (EPVPGameMode)2) ? 5 : 3);
					continue;
				case 5:
					ePVPArenaPhase2 = (EPVPArenaPhase)ExprUtility.Multiply((-1698596379), (-1555418321));
					goto IL_0028;
				case 0:
					ePVPArenaPhase2 = (EPVPArenaPhase)(12);
					goto IL_0028;
				case 4:
					{
						EPVPArenaPhase ePVPArenaPhase = ePVPArenaPhase2;
						Log.LogError((string)("[PVPPrepare] 开战数据超时，退出倒计时 mode={0} phase={1} -> {2}"), (EPVPGameMode)((int)((PVPArenaComponent)(pVPArenaComponent)).GameMode), ((int)pVPArenaComponent.CurrentPhase), ((int)ePVPArenaPhase));
						((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).SwitchPhase((EPVPArenaPhase)((int)ePVPArenaPhase)))).Coroutine();
						return;
					}
					IL_0028:
					num = 4;
					continue;
				}
				((PVPBattlePrepareComponent)(self)).WaitForFightData = (((byte)(0))) != 0;
				((PVPBattlePrepareComponent)(self)).WaitFightDataDeadline = (0);
				pVPArenaComponent = ((Entity)(self)).GetParentOfType<PVPArenaComponent>();
				if (pVPArenaComponent == null)
				{
					return;
				}
				num = 2;
			}
		}

		public static int GetPreBattleRemainSec(this PVPBattlePrepareComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				default:
					num = (((PVPBattlePrepareComponent)(self)).RoomStartRunning ? 1 : 2);
					break;
				case 1:
				{
					long num2 = ((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow();
					return Math.Max(ExprUtility.Multiply((-1691519837), (0)), (int)Math.Ceiling((double)(((PVPBattlePrepareComponent)(self)).RoomStartEndTime - num2) / -1748121018));
				}
				}
			}
		}

		public static bool IsZoneConnected(this PVPBattlePrepareComponent self)
		{
			int num = 5;
			ZoneSession zoneSession = default;
			PVPArenaComponent pVPArenaComponent2 = default;
			object obj3 = default;
			object obj6 = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				object obj;
				switch (num)
				{
				case 4:
					return (((ZoneSession)(zoneSession)).IsConnectReconnecting() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				default:
				{
					PVPArenaComponent pVPArenaComponent = ((Entity)(self)).GetParentOfType<PVPArenaComponent>();
					if (pVPArenaComponent == null)
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 6;
					}
					else
					{
						pVPArenaComponent2 = pVPArenaComponent;
						num = 8;
					}
					break;
				}
				case 8:
					obj4 = ((Entity)(pVPArenaComponent2)).ClientScene();
					goto IL_010d;
				case 2:
					zoneSession = (ZoneSession)obj3;
					num = ((zoneSession == null) ? 0 : 10);
					break;
				case 1:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj2 = obj5;
						num = 3;
					}
					else
					{
						obj2 = obj5;
						num = 7;
					}
					break;
				}
				case 6:
					obj4 = null;
					goto IL_010d;
				case 0:
					return (byte)(1) != 0;
				case 7:
					obj = ((Entity)(obj2)).GetComponent<ZoneSession>();
					goto IL_0133;
				case 3:
					obj = null;
					goto IL_0133;
				case 10:
					num = (((ZoneSession)(zoneSession)).IsConnOK ? 4 : 9);
					break;
				case 9:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0133:
					obj3 = obj;
					num = 2;
					break;
					IL_010d:
					obj6 = obj4;
					num = 1;
					break;
				}
			}
		}
	}
}
