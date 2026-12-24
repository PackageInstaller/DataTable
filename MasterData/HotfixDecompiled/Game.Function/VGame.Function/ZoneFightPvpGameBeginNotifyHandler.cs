namespace VGame.Function
{
	[MessageHandler(SceneType.Client)]
	public class ZoneFightPvpGameBeginNotifyHandler : MessageHandler<Scene, ZoneFightPvpGameBeginNotify>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ZoneFightPvpGameBeginNotify resp;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2;
					if (num == 0)
					{
						num2 = 0;
						goto IL_09e2;
					}
					num2 = 13;
					object obj8 = default;
					int num18 = default;
					int num19 = default;
					int num20 = default;
					PvpGameFightInfo pvpGameFightInfo3 = default;
					PvpGameSetting pvpGameSetting = default;
					int num16 = default;
					int num14 = default;
					int num12 = default;
					object obj7 = default;
					object obj4 = default;
					int num6 = default;
					int num8 = default;
					PvpGameFightInfo pvpGameFightInfo = default;
					RepeatedField<FightPlayer> repeatedField2 = default;
					int num9 = default;
					int num10 = default;
					object obj5 = default;
					DungeonComponent dungeonComponent5 = default;
					object obj9 = default;
					int num24 = default;
					int num23 = default;
					int num22 = default;
					ulong? num21 = default;
					DungeonComponent dungeonComponent = default;
					PvpGameDungeonSetting pvpGameDungeonSetting = default;
					object obj12 = default;
					int num35 = default;
					int num34 = default;
					int? num33 = default;
					ZoneFightExplosionPointInfo zoneFightExplosionPointInfo = default;
					DungeonComponent dungeonComponent3 = default;
					object obj13 = default;
					PVPArenaComponent pVPArenaComponent = default;
					DungeonTeamData dungeonTeamData9 = default;
					DungeonTeamData dungeonTeamData8 = default;
					FightPlayer current = default;
					SID sID = default;
					bool flag = default;
					int num3 = default;
					TeamSaveData teamSaveData = default;
					Cfg.TeamExtraBuildData teamExtraBuildData = default;
					DungeonTeamData dungeonTeamData4 = default;
					DungeonTeamData dungeonTeamData2 = default;
					PvpExtraData pvpExtraData2 = default;
					DungeonTeamData dungeonTeamData6 = default;
					DungeonTeamData dungeonTeamData7 = default;
					object customTeamName = default;
					object obj2 = default;
					DungeonTeamData dungeonTeamData13 = default;
					DungeonTeamData dungeonTeamData14 = default;
					while (true)
					{
						DungeonComponent dungeonComponent4;
						object obj14;
						object obj11;
						int num30;
						int num31;
						int? num32;
						object obj6;
						int num11;
						int num13;
						int num15;
						ulong? num17;
						switch (num2)
						{
						case 9:
						{
							object obj10 = obj8;
							int num27 = num18;
							int num28 = num19;
							int num29 = num20;
							PvpGameSetting pvpGameSetting2 = ((PvpGameFightInfo)(pvpGameFightInfo3)).Setting;
							if (pvpGameSetting2 == null)
							{
								pvpGameSetting = pvpGameSetting2;
								num16 = num29;
								num14 = num28;
								num12 = num27;
								obj7 = obj10;
								num2 = 5;
							}
							else
							{
								pvpGameSetting = pvpGameSetting2;
								num16 = num29;
								num14 = num28;
								num12 = num27;
								obj7 = obj10;
								num2 = 3;
							}
							continue;
						}
						case 18:
						{
							object obj3 = obj4;
							int num5 = num6;
							int num7 = num8;
							RepeatedField<FightPlayer> repeatedField = ((PvpGameFightInfo)(pvpGameFightInfo)).PlayerSet;
							if (repeatedField == null)
							{
								repeatedField2 = repeatedField;
								num9 = num7;
								num10 = num5;
								obj5 = obj3;
								num2 = 14;
							}
							else
							{
								repeatedField2 = repeatedField;
								num9 = num7;
								num10 = num5;
								obj5 = obj3;
								num2 = 2;
							}
							continue;
						}
						case 6:
							dungeonComponent4 = dungeonComponent5;
							obj14 = null;
							goto IL_052f;
						case 15:
							Log.LogError((string)("[PVP][Network] GameBeginNotify: PVPArenaComponent 缺失，非 PVP 流程，忽略"));
							goto end_IL_0030;
						case 2:
							obj11 = obj5;
							num30 = num10;
							num31 = num9;
							num32 = ((RepeatedField<FightPlayer>)(repeatedField2)).Count;
							goto IL_048d;
						case 0:
						{
							Log.LogInfo((string)(obj9), (num24), (EPVPGameMode)(num23), (num22), (num21));
							Scene scene = this.scene;
							TraceRt.ViewEnter((330711285));
							DungeonComponent dungeonComponent2 = ((Entity)(scene)).GetOrAddComponent<DungeonComponent>();
							TraceRt.ViewExit();
							dungeonComponent = dungeonComponent2;
							long num25 = ((Entity)(dungeonComponent)).InstanceId;
							long num26 = ((Entity)(this.scene)).InstanceId;
							Log.LogInfo((string)("[PVP] GameBegin 目标 dungeon: dungeonInst={0} sceneInst={1}"), (num25), (num26));
							pvpGameDungeonSetting = ((PvpGameSetting)(((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(resp)).Fight)).Setting)).DungeonSetting;
							if (pvpGameDungeonSetting != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_0210;
						}
						case 12:
							obj6 = obj8;
							num11 = num18;
							num13 = num19;
							num15 = num20;
							num17 = null;
							goto IL_04f9;
						case 4:
							Log.LogWarning((string)("[PVP][Network] GameBeginNotify 返回错误, retCode: {0}"), (((RetInfo)(((ZoneFightPvpGameBeginNotify)(resp)).RetInfo)).RetCode));
							goto end_IL_0030;
						case 1:
						{
							object obj15 = obj12;
							int num36 = num35;
							int num37 = num34;
							int? num38 = num33;
							int valueOrDefault = num38.GetValueOrDefault();
							PvpGameFightInfo pvpGameFightInfo4 = ((ZoneFightPvpGameBeginNotify)(resp)).Fight;
							if (pvpGameFightInfo4 == null)
							{
								pvpGameFightInfo3 = pvpGameFightInfo4;
								num20 = valueOrDefault;
								num19 = num37;
								num18 = num36;
								obj8 = obj15;
								num2 = 12;
							}
							else
							{
								pvpGameFightInfo3 = pvpGameFightInfo4;
								num20 = valueOrDefault;
								num19 = num37;
								num18 = num36;
								obj8 = obj15;
								num2 = 9;
							}
							continue;
						}
						case 16:
						{
							((DungeonComponent)(dungeonComponent)).SetDungeonBasicData((((PvpGameDungeonSetting)(pvpGameDungeonSetting)).DungeonId), (EDungeonType)(((PvpGameDungeonSetting)(pvpGameDungeonSetting)).DungeonType), (((PvpGameDungeonSetting)(pvpGameDungeonSetting)).Difficulty));
							DungeonComponent dungeonComponent6 = dungeonComponent;
							ZoneFightExplosionPointInfo zoneFightExplosionPointInfo2 = ((PvpGameDungeonSetting)(pvpGameDungeonSetting)).ExplosionPointInfo;
							if (zoneFightExplosionPointInfo2 == null)
							{
								zoneFightExplosionPointInfo = zoneFightExplosionPointInfo2;
								dungeonComponent5 = dungeonComponent6;
								num2 = 6;
							}
							else
							{
								zoneFightExplosionPointInfo = zoneFightExplosionPointInfo2;
								dungeonComponent5 = dungeonComponent6;
								num2 = 20;
							}
							continue;
						}
						case 20:
							dungeonComponent4 = dungeonComponent5;
							obj14 = ((ZoneFightExplosionPointInfo)(zoneFightExplosionPointInfo)).ExplosionPointList;
							goto IL_052f;
						case 7:
							((DungeonComponent)(dungeonComponent3)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneFightExplosionPointDetailInfo>)(obj13), (Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
							goto IL_0210;
						case 19:
							obj11 = obj4;
							num30 = num6;
							num31 = num8;
							num32 = null;
							goto IL_048d;
						case 11:
							Log.LogInfo((string)("[PVP][Network] ZoneFightPvpGameBeginNotify: {0}"), (string)(resp.ToString()));
							pVPArenaComponent = ((Entity)(this.scene)).PVPArenaComp();
							num2 = ((pVPArenaComponent == null) ? 15 : 17);
							continue;
						case 14:
							obj11 = obj5;
							num30 = num10;
							num31 = num9;
							num32 = null;
							goto IL_048d;
						case 5:
							obj6 = obj7;
							num11 = num12;
							num13 = num14;
							num15 = num16;
							num17 = null;
							goto IL_04f9;
						case 10:
						{
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneFightPvpGameBeginNotify)(resp)).VideoKeyInfo), (string)("ZoneFightPvpGameBeginNotify"));
							EPVPArenaPhase ePVPArenaPhase = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhase();
							EPVPGameMode ePVPGameMode = ((PVPArenaComponent)(pVPArenaComponent)).GameMode;
							PvpGameFightInfo pvpGameFightInfo2 = ((ZoneFightPvpGameBeginNotify)(resp)).Fight;
							if (pvpGameFightInfo2 == null)
							{
								pvpGameFightInfo = pvpGameFightInfo2;
								num8 = (int)ePVPGameMode;
								num6 = (int)ePVPArenaPhase;
								obj4 = "[PVPResume][GameBegin] recv phase={0} mode={1} players={2} gameSid={3}";
								num2 = 19;
							}
							else
							{
								pvpGameFightInfo = pvpGameFightInfo2;
								num8 = (int)ePVPGameMode;
								num6 = (int)ePVPArenaPhase;
								obj4 = "[PVPResume][GameBegin] recv phase={0} mode={1} players={2} gameSid={3}";
								num2 = 18;
							}
							continue;
						}
						default:
							if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 11;
								continue;
							}
							num2 = 7;
							break;
						case 17:
							num2 = ((((RetInfo)(((ZoneFightPvpGameBeginNotify)(resp)).RetInfo)).RetCode == 0) ? 10 : 4);
							continue;
						case 3:
							obj6 = obj7;
							num11 = num12;
							num13 = num14;
							num15 = num16;
							num17 = ((PvpGameSetting)(pvpGameSetting)).GameSid;
							goto IL_04f9;
						case 8:
							{
								((DungeonComponent)(dungeonComponent)).SetDungeonBattleToken((((PvpGameSetting)(((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(resp)).Fight)).Setting)).GameId), (((PvpGameSetting)(((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(resp)).Fight)).Setting)).RandomSeed));
								IEnumerator<FightPlayer> enumerator = ((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(resp)).Fight)).PlayerSet.GetEnumerator();
								try
								{
									while (true)
									{
										IL_07c4:
										num2 = 10;
										while (true)
										{
											DungeonTeamData dungeonTeamData10;
											DungeonTeamData dungeonTeamData11;
											object obj;
											int num4;
											DungeonTeamData dungeonTeamData;
											DungeonTeamData dungeonTeamData3;
											string text;
											switch (num2)
											{
											case 1:
												dungeonTeamData10 = dungeonTeamData9;
												dungeonTeamData11 = dungeonTeamData8;
												obj = null;
												break;
											default:
												current = enumerator.Current;
												sID = (SID)((uint)((FightPlayer)(current)).Sid);
												num2 = ((((FightPlayer)(current)).Gid == ((PlayerComponent)(((Entity)(this.scene)).PlayerComp())).GID) ? 5 : 9);
												continue;
											case 5:
												num4 = ((((FightPlayer)(current)).IsRobot == 0) ? 1 : 0);
												goto IL_091a;
											case 7:
												flag = (byte)num3 != 0;
												num2 = (flag ? 11 : 8);
												continue;
											case 12:
												goto IL_06a0;
											case 0:
											{
												((PVPArenaComponent)(pVPArenaComponent)).TeamName = (string)(ZString.Format((string)("{0}的队伍"), (string)(((PlayerComponent)(((Entity)(this.scene)).PlayerComp())).Name)));
												CellBoxInfoMsg cellBoxInfoMsg = ((CellBoxTeamInfo)(((FightPlayer)(current)).CellBoxTeam)).Info;
												teamSaveData = ((PVPArenaComponent)(pVPArenaComponent)).PVPGetTeamSaveDataFromMsg((CellBoxInfoMsg)(cellBoxInfoMsg));
												teamExtraBuildData = ((CellBoxTeamInfo)(((FightPlayer)(current)).CellBoxTeam)).TeamExtraBuildData;
												DungeonTeamData dungeonTeamData12 = new DungeonTeamData
												{
													TeamID = ((SID*)((nint)(&sID)))->RoleIndex,
													SaveData = teamSaveData,
													ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(teamExtraBuildData))
												};
												if (!flag)
												{
													dungeonTeamData4 = dungeonTeamData12;
													dungeonTeamData2 = dungeonTeamData12;
													num2 = 4;
												}
												else
												{
													dungeonTeamData4 = dungeonTeamData12;
													dungeonTeamData2 = dungeonTeamData12;
													num2 = 3;
												}
												continue;
											}
											case 10:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_05bc;
											case 9:
												num4 = ExprUtility.Multiply((-1691519837), (0));
												goto IL_091a;
											case 4:
												dungeonTeamData = dungeonTeamData2;
												dungeonTeamData3 = dungeonTeamData4;
												text = ZoneFightPvpGameBeginNotifyHandler.BuildOpponentTeamName((FightPlayer)(current));
												goto IL_0948;
											case 13:
												dungeonTeamData10 = dungeonTeamData9;
												dungeonTeamData11 = dungeonTeamData8;
												obj = ((PvpExtraData)(pvpExtraData2)).BadgeDisplayList;
												break;
											case 8:
												((PVPArenaComponent)(pVPArenaComponent)).OpponentGid = (((FightPlayer)(current)).Gid);
												((PVPArenaComponent)(pVPArenaComponent)).IsOpponentRobot = (((FightPlayer)(current)).IsRobot);
												((PVPArenaComponent)(pVPArenaComponent)).MatchOpponentRole = (RoomSvrRoleInfo)(ZoneFightPvpGameBeginNotifyHandler.BuildMatchOpponentRole((FightPlayer)(current)));
												goto IL_0806;
											case 6:
											{
												DungeonTeamData dungeonTeamData5 = dungeonTeamData6;
												dungeonTeamData7.CustomTeamName = (string)customTeamName;
												dungeonTeamData5.CustomTeamIcon = ((PVPArenaComponent)(pVPArenaComponent)).TeamIcon;
												PvpExtraData pvpExtraData = ((FightPlayer)(current)).PvpData;
												if (pvpExtraData == null)
												{
													pvpExtraData2 = pvpExtraData;
													dungeonTeamData8 = dungeonTeamData5;
													dungeonTeamData9 = dungeonTeamData5;
													num2 = 1;
												}
												else
												{
													pvpExtraData2 = pvpExtraData;
													dungeonTeamData8 = dungeonTeamData5;
													dungeonTeamData9 = dungeonTeamData5;
													num2 = 13;
												}
												continue;
											}
											case 3:
												dungeonTeamData = dungeonTeamData2;
												dungeonTeamData3 = dungeonTeamData4;
												text = ((PVPArenaComponent)(pVPArenaComponent)).TeamName;
												goto IL_0948;
											case 11:
												{
													Log.LogInfo((string)("[PVP][Network] player sid: {0}"), ((((SID*)((nint)(&sID)))->RoleIndex)));
													((PVPArenaComponent)(pVPArenaComponent)).MyTeamId = (((SID*)((nint)(&sID)))->RoleIndex);
													goto IL_0806;
												}
												IL_0806:
												num2 = 0;
												continue;
												IL_0948:
												customTeamName = text;
												dungeonTeamData7 = dungeonTeamData3;
												dungeonTeamData6 = dungeonTeamData;
												num2 = 6;
												continue;
												IL_091a:
												num3 = num4;
												num2 = 7;
												continue;
											}
											obj2 = obj;
											dungeonTeamData13 = dungeonTeamData11;
											dungeonTeamData14 = dungeonTeamData10;
											num2 = 12;
											continue;
											IL_06a0:
											DungeonTeamData dungeonTeamData15 = dungeonTeamData14;
											DungeonTeamData dungeonTeamData16 = dungeonTeamData13;
											GloryMemoryDungeonData gloryData = ServerDataConverter.GetGloryMemoryDungeonData((IEnumerable<int>)(obj2));
											TraceRt.ViewDirect((303480184));
											dungeonTeamData16.GloryData = gloryData;
											DungeonTeamData dungeonTeamData17 = dungeonTeamData15;
											((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData17), ((flag ? ((byte)1) : ((byte)0))) != 0);
											Log.LogInfo((string)("[PVP] GameBegin 写 dungeon: isMyPlayer={0} sid={1} gid={2} saveDataNull={3} extraNull={4}"), ((flag ? ((byte)1) : ((byte)0))) != 0, ((((SID*)((nint)(&sID)))->RoleIndex)), (((FightPlayer)(current)).Gid), (((teamSaveData == null) ? ((byte)1) : ((byte)0))) != 0, (((teamExtraBuildData == null) ? ((byte)1) : ((byte)0))) != 0);
											goto IL_07c4;
											continue;
											end_IL_05bc:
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
										if (num < ExprUtility.Multiply((-1691519837), (0)))
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								num2 = 1;
								break;
							}
							IL_04f9:
							num21 = num17;
							num22 = num15;
							num23 = num13;
							num24 = num11;
							obj9 = obj6;
							num2 = 0;
							continue;
							IL_0210:
							num2 = 8;
							continue;
							IL_048d:
							num33 = num32;
							num34 = num31;
							num35 = num30;
							obj12 = obj11;
							num2 = 1;
							continue;
							IL_052f:
							obj13 = obj14;
							dungeonComponent3 = dungeonComponent4;
							num2 = 7;
							continue;
						}
						goto IL_09e2;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_09e2:
					ETTask eTTask = default;
					EPVPArenaPhase ePVPArenaPhase2 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0a23;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a1a;
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a5b;
						case 5:
							Log.LogInfo((string)("[PVP][Network] GameBeginNotify 驱动 RoomHall -> PreBattle, mode={0}"), (EPVPGameMode)((int)((PVPArenaComponent)(pVPArenaComponent)).GameMode));
							eTTask = ((ETTask)(((PVPArenaComponent)(pVPArenaComponent)).SwitchPhase((EPVPArenaPhase)(7)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0a1a;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a23;
						case 9:
						{
							Log.LogInfo((string)("[PVP][Network] GameBeginNotify 视为匹配成功 → 驱动 Matching -> PreBattle, mode={0}"), (EPVPGameMode)((int)((PVPArenaComponent)(pVPArenaComponent)).GameMode));
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene2 = this.scene;
							TraceRt.ViewEnter((84478751));
							((EventSystem)(eventSystem)).Publish((Scene)(scene2), (default));
							TraceRt.ViewExit();
							goto IL_0a5b;
						}
						default:
							Log.LogInfo((string)(ZString.Format((string)("[PVP] GameBegin 写 dungeon 完成: playerCount={0}"), (((RepeatedField<FightPlayer>)(((PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(resp)).Fight)).PlayerSet)).Count))));
							FightPatchNetWorkSystem.HotReloadData((Scene)(this.scene), (FightPatchConfigInfoMsg)(((ZoneFightPvpGameBeginNotify)(resp)).PatchConfigInfo));
							((PVPArenaComponent)(pVPArenaComponent)).BattleReport = (PVPBattleReportCache)(null);
							((PVPArenaComponent)(pVPArenaComponent)).GameBeginFight = (PvpGameFightInfo)(((ZoneFightPvpGameBeginNotify)(resp)).Fight);
							ePVPArenaPhase2 = ((PVPArenaComponent)(pVPArenaComponent)).GetCurrentPhase();
							Log.LogInfo((string)("[PVPResume][GameBegin] advanceCheck phase={0} mode={1}"), ((int)ePVPArenaPhase2), (EPVPGameMode)((int)((PVPArenaComponent)(pVPArenaComponent)).GameMode));
							num2 = ((!((PVPArenaComponent)(pVPArenaComponent)).IsMatching()) ? 2 : 9);
							continue;
						case 2:
							if (ePVPArenaPhase2 == (EPVPArenaPhase)(11))
							{
								num2 = 5;
								continue;
							}
							goto IL_0a5b;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0a1a:
							num2 = 3;
							continue;
							IL_0a23:
							num2 = 4;
							continue;
							IL_0a5b:
							num2 = 8;
							continue;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<Run>d__0))]
		protected unsafe override ETTask Run(Scene scene, ZoneFightPvpGameBeginNotify resp)
		{
			<Run>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.resp = resp;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ZoneFightPvpGameBeginNotifyHandler.<Run>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string BuildOpponentTeamName(FightPlayer fightPlayer)
		{
			int num;
			if (fightPlayer != null)
			{
				num = 3;
				goto IL_0008;
			}
			object obj = null;
			goto IL_007c;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!(ByteString)(obj2) == (ByteString)(null))
					{
						num = 2;
						continue;
					}
					goto IL_0076;
				case 2:
					if (!((ByteString)(((FightPlayer)(fightPlayer)).Name)).IsEmpty)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 0:
					{
						return ZString.Format((string)("{0}的队伍"), (string)(((ByteString)(((FightPlayer)(fightPlayer)).Name)).ToStringUtf8()));
					}
					IL_0076:
					return "对手的队伍";
				}
				break;
			}
			obj = ((FightPlayer)(fightPlayer)).Name;
			goto IL_007c;
			IL_007c:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		private static RoomSvrRoleInfo BuildMatchOpponentRole(FightPlayer fightPlayer)
		{
			if (fightPlayer == null)
			{
				return null;
			}
			int num = 4;
			RoomSvrRoleInfo roomSvrRoleInfo4 = default;
			int num2 = default;
			RoomSvrRoleInfo roomSvrRoleInfo = default;
			RoomSvrRoleInfo roomSvrRoleInfo3 = default;
			while (true)
			{
				RoomSvrRoleInfo roomSvrRoleInfo5;
				int num3;
				switch (num)
				{
				case 2:
					((RoomSvrRoleInfo)(roomSvrRoleInfo4)).Level = (num2);
					if (((FightPlayer)(fightPlayer)).PvpData != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					roomSvrRoleInfo = new RoomSvrRoleInfo();
					if ((ByteString)(((FightPlayer)(fightPlayer)).Name) != (ByteString)(null))
					{
						num = 6;
						continue;
					}
					goto IL_0030;
				case 5:
					roomSvrRoleInfo5 = roomSvrRoleInfo3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019a;
				case 1:
					roomSvrRoleInfo5 = roomSvrRoleInfo3;
					num3 = ((FightPlayer)(fightPlayer)).Order;
					goto IL_019a;
				case 7:
					((RoomSvrRoleInfo)(roomSvrRoleInfo)).Name = (string)(((ByteString)(((FightPlayer)(fightPlayer)).Name)).ToStringUtf8());
					goto IL_0030;
				case 0:
					((RoomSvrRoleInfo)(roomSvrRoleInfo)).StreamerIpId = (((PvpExtraData)(((FightPlayer)(fightPlayer)).PvpData)).StreamerIpid);
					((RoomSvrRoleInfo)(roomSvrRoleInfo)).MedalIpId = (((PvpExtraData)(((FightPlayer)(fightPlayer)).PvpData)).EquipFansIpid);
					break;
				case 3:
				{
					RoomSvrRoleInfo roomSvrRoleInfo2 = roomSvrRoleInfo;
					if (((FightPlayer)(fightPlayer)).Order <= 0)
					{
						roomSvrRoleInfo3 = roomSvrRoleInfo2;
						num = 5;
					}
					else
					{
						roomSvrRoleInfo3 = roomSvrRoleInfo2;
						num = 1;
					}
					continue;
				}
				case 6:
					{
						if (!((ByteString)(((FightPlayer)(fightPlayer)).Name)).IsEmpty)
						{
							num = 7;
							continue;
						}
						goto IL_0030;
					}
					IL_0030:
					num = 3;
					continue;
					IL_019a:
					num2 = num3;
					roomSvrRoleInfo4 = roomSvrRoleInfo5;
					num = 2;
					continue;
				}
				break;
			}
			return roomSvrRoleInfo;
		}
	}
}
