namespace VGame.FunctionView
{
	[FriendOf(typeof(BattleBackupResComponent))]
	public static class BattleLineupGate
	{
		private const long WaitTimeoutMs = 20000L;

		public static void ApplyTeamData(Scene battleScene, int teamId, TeamSaveData data, EBattleTeamApply flags)
		{
			int num = 1;
			BattleBackupResComponent battleBackupResComponent5 = default;
			ref BattleLineupCommand reference3 = default;
			BattleBackupResComponent battleBackupResComponent4 = default;
			BattleLineupCommand battleLineupCommand = default;
			BattleBackupResComponent battleBackupResComponent2 = default;
			ref BattleLineupCommand reference = default;
			object data2 = default;
			while (true)
			{
				BattleBackupResComponent battleBackupResComponent3;
				ref BattleLineupCommand reference2;
				object obj;
				switch (num)
				{
				case 7:
					battleBackupResComponent3 = battleBackupResComponent5;
					reference2 = ref reference3;
					TraceRt.ViewEnter((ExprUtility.Xor((-1209483620), (-1259229569))));
					obj = ((TeamSaveData)(data)).Clone();
					TraceRt.ViewExit();
					goto IL_0149;
				case 0:
					battleBackupResComponent3 = battleBackupResComponent5;
					reference2 = ref reference3;
					obj = null;
					goto IL_0149;
				case 2:
				{
					BattleBackupResComponent battleBackupResComponent6 = battleBackupResComponent4;
					battleLineupCommand = new BattleLineupCommand
					{
						Kind = (EBattleLineupCommand)(0),
						TeamId = teamId
					};
					if (data == null)
					{
						reference3 = ref battleLineupCommand;
						battleBackupResComponent5 = battleBackupResComponent6;
						num = 0;
					}
					else
					{
						reference3 = ref battleLineupCommand;
						battleBackupResComponent5 = battleBackupResComponent6;
						num = 7;
					}
					break;
				}
				case 4:
					if (battleBackupResComponent4.LineupCommands.Count != 0)
					{
						goto IL_00c1;
					}
					goto IL_0122;
				case 5:
				{
					EBattleTeamApply eBattleTeamApply = flags;
					TraceRt.ViewEnter((168929396));
					BattleAPI.ApplyTeamData((Scene)(battleScene), (teamId), (TeamSaveData)(data), (EBattleTeamApply)(((byte)eBattleTeamApply)));
					TraceRt.ViewExit();
					return;
				}
				default:
					battleBackupResComponent4 = BattleLineupGate.Gate((Scene)(battleScene));
					if (battleBackupResComponent4 != null)
					{
						num = 6;
						break;
					}
					goto IL_0122;
				case 6:
					if (!BattleLineupGate.Rebuilds((EBattleTeamApply)(((byte)flags))))
					{
						num = 4;
						break;
					}
					goto IL_00c1;
				case 3:
					{
						BattleBackupResComponent battleBackupResComponent = battleBackupResComponent2;
						reference.Data = (TeamSaveData)data2;
						battleLineupCommand.Flags = flags;
						BattleLineupGate.Enqueue((BattleBackupResComponent)(battleBackupResComponent), (battleLineupCommand));
						return;
					}
					IL_0149:
					data2 = obj;
					reference = ref reference2;
					battleBackupResComponent2 = battleBackupResComponent3;
					num = 3;
					break;
					IL_0122:
					num = 5;
					break;
					IL_00c1:
					num = 2;
					break;
				}
			}
		}

		public static void RebuildTeam(Scene battleScene, int teamId, bool ignoreEffect = false)
		{
			int num = 2;
			BattleBackupResComponent battleBackupResComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					bool flag = ignoreEffect;
					TraceRt.ViewEnter((479000475));
					BattleAPI.RebuildTeam((Scene)(battleScene), (teamId), ((flag ? ((byte)1) : ((byte)0))) != 0);
					TraceRt.ViewExit();
					return;
				}
				default:
					battleBackupResComponent = BattleLineupGate.Gate((Scene)(battleScene));
					num = ((battleBackupResComponent != null) ? 0 : 1);
					break;
				case 0:
					BattleLineupGate.Enqueue((BattleBackupResComponent)(battleBackupResComponent), (new BattleLineupCommand
					{
						Kind = (EBattleLineupCommand)(1),
						TeamId = teamId,
						IgnoreEffect = ignoreEffect
					}));
					return;
				}
			}
		}

		public static void ExitPreBattle(Scene battleScene)
		{
			int num = 2;
			BattleBackupResComponent battleBackupResComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					TraceRt.ViewEnter((200793327));
					BattleAPI.ExitPreBattle((Scene)(battleScene));
					TraceRt.ViewExit();
					return;
				default:
					battleBackupResComponent = BattleLineupGate.Gate((Scene)(battleScene));
					num = ((battleBackupResComponent == null) ? 0 : 1);
					break;
				case 1:
					BattleLineupGate.Enqueue((BattleBackupResComponent)(battleBackupResComponent), (new BattleLineupCommand
					{
						Kind = (EBattleLineupCommand)2
					}));
					return;
				}
			}
		}

		private static bool Rebuilds(EBattleTeamApply flags)
		{
			return ((uint)flags & (uint)6) > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		private static BattleBackupResComponent Gate(Scene battleScene)
		{
			if (BattleCharacterLoads.Split)
			{
				return 0 switch
				{
					_ => BattleBackupResComponentSystem.Find((Scene)(battleScene)), 
				};
			}
			return null;
		}

		public static void OnDataPosted(BattleBackupResComponent self)
		{
			if (self == null)
			{
				return;
			}
						goto __obf_state_66_default;
			__obf_state_66_0:
				if (self.LineupCommands.Count == 0)
				{
					return;
				}
				goto __obf_state_66_2;
			__obf_state_66_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_66_0;
			__obf_state_66_2:
				BattleLineupGate.Pump((BattleBackupResComponent)(self));
				return;


		}

		public static void Clear(BattleBackupResComponent self)
		{
			self.LineupCommands.Clear();
			self.LineupSentSequence = -1;
		}

		private static void Enqueue(BattleBackupResComponent self, BattleLineupCommand command)
		{
			self.LineupCommands.Enqueue(command);
			BattleLineupGate.Pump((BattleBackupResComponent)(self));
		}

		private unsafe static void Pump(BattleBackupResComponent self)
		{
			int num = 5;
			Scene scene = default;
			BattleLineupCommand battleLineupCommand = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					BattleBackupResComponentSystem.HoldLineupBlock((BattleBackupResComponent)(self));
					if (BattleBackupResComponentSystem.NowMs() - self.UiBlockLineupSinceMs < ExprUtility.Add((-2031459901), (2031479901)))
					{
						return;
					}
					num = 7;
					break;
				case 2:
					num = ((!BattleLineupGate.WaitingForApply((BattleBackupResComponent)(self), (Scene)(scene))) ? 3 : 8);
					break;
				case 4:
					self.LineupCommands.Dequeue();
					BattleLineupGate.Send((BattleBackupResComponent)(self), (Scene)(scene), in *(BattleLineupCommand*)((UIntPtr)(&battleLineupCommand)));
					goto IL_012d;
				case 3:
					battleLineupCommand = self.LineupCommands.Peek();
					if (!BattleLineupGate.IsReady((BattleBackupResComponent)(self), (Scene)(scene), in *(BattleLineupCommand*)((UIntPtr)(&battleLineupCommand))))
					{
						num = 0;
						break;
					}
					goto IL_0138;
				case 7:
					Log.Error((string)(ZString.Format((string)("[CharRes] 阵容命令 {0} 等角色数据超过 {1} 毫秒，照发"), (EBattleLineupCommand)(((byte)battleLineupCommand.Kind)), (20000))));
					self.UiBlockLineupSinceMs = BattleBackupResComponentSystem.NowMs();
					goto IL_0138;
				default:
					scene = ((Entity)(self)).DomainScene();
					goto IL_012d;
				case 6:
					num = ((self.LineupCommands.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					break;
				case 8:
					Log.Info((string)(ZString.Format((string)("[CharRes] 阵容命令 {0} 等快照追平再发 sentSeq={1}"), (EBattleLineupCommand)(((byte)self.LineupCommands.Peek().Kind)), (self.LineupSentSequence))));
					return;
				case 1:
					{
						BattleBackupResComponentSystem.ReleaseLineupBlock((BattleBackupResComponent)(self));
						return;
					}
					IL_012d:
					num = 6;
					break;
					IL_0138:
					num = 4;
					break;
				}
			}
		}

		private static void Send(BattleBackupResComponent self, Scene battleScene, in BattleLineupCommand command)
		{
			int num = 2;
			BattleWorldSnapshot battleWorldSnapshot = default;
			BattleBackupResComponent battleBackupResComponent3 = default;
			BattleBackupResComponent battleBackupResComponent = default;
			long lineupSentSequence = default;
			while (true)
			{
				BattleBackupResComponent battleBackupResComponent2;
				long num2;
				switch (num)
				{
				case 6:
				{
					TraceRt.ViewEnter((273674074));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(battleScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot == null)
					{
						battleBackupResComponent3 = self;
						num = 3;
					}
					else
					{
						battleBackupResComponent3 = self;
						num = 1;
					}
					break;
				}
				case 3:
					battleBackupResComponent2 = battleBackupResComponent3;
					num2 = -1;
					goto IL_01b5;
				case 0:
				{
					int teamId2 = command.TeamId;
					TeamSaveData data = command.Data;
					EBattleTeamApply flags = command.Flags;
					TraceRt.ViewEnter((436766364));
					BattleAPI.ApplyTeamData((Scene)(battleScene), (teamId2), (TeamSaveData)(data), (EBattleTeamApply)(((byte)flags)));
					TraceRt.ViewExit();
					goto IL_00ee;
				}
				case 7:
					TraceRt.ViewEnter((41881402));
					BattleAPI.ExitPreBattle((Scene)(battleScene));
					TraceRt.ViewExit();
					goto IL_00ee;
				default:
					Log.Info((string)(ZString.Format((string)("[CharRes] 发阵容命令 {0} team={1}"), (EBattleLineupCommand)(((byte)command.Kind)), (command.TeamId))));
					switch (command.Kind)
					{
					case EBattleLineupCommand.ApplyTeamData:
						num = 0;
						goto end_IL_0007;
					case EBattleLineupCommand.RebuildTeam:
						num = 4;
						goto end_IL_0007;
					case EBattleLineupCommand.ExitPreBattle:
						num = 7;
						goto end_IL_0007;
					}
					goto IL_00ee;
				case 1:
					battleBackupResComponent2 = battleBackupResComponent3;
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence;
					goto IL_01b5;
				case 4:
				{
					int teamId = command.TeamId;
					bool ignoreEffect = command.IgnoreEffect;
					TraceRt.ViewEnter((442968263));
					BattleAPI.RebuildTeam((Scene)(battleScene), (teamId), ((ignoreEffect ? ((byte)1) : ((byte)0))) != 0);
					TraceRt.ViewExit();
					goto IL_00ee;
				}
				case 5:
					{
						battleBackupResComponent.LineupSentSequence = lineupSentSequence;
						return;
					}
					IL_00ee:
					num = 6;
					break;
					IL_01b5:
					lineupSentSequence = num2;
					battleBackupResComponent = battleBackupResComponent2;
					num = 5;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private static bool WaitingForApply(BattleBackupResComponent self, Scene battleScene)
		{
			int num = 0;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence < self.LineupSentSequence + 2)
					{
						num = 4;
						break;
					}
					goto IL_00d0;
				case 5:
				{
					TraceRt.ViewEnter((ExprUtility.Add((474597063), (-226661187))));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(battleScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					if (battleWorldSnapshot != null)
					{
						num = 7;
						break;
					}
					goto IL_00e6;
				}
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 6:
					self.LineupSentSequence = -1;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((self.LineupSentSequence >= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 2);
					break;
				case 7:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).Sequence < self.LineupSentSequence)
					{
						num = 6;
						break;
					}
					goto IL_00e6;
				case 3:
					{
						self.LineupSentSequence = -1;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00e6:
					if (battleWorldSnapshot != null)
					{
						num = 1;
						break;
					}
					goto IL_00d0;
					IL_00d0:
					num = 3;
					break;
				}
			}
		}

		private unsafe static bool IsReady(BattleBackupResComponent self, Scene battleScene, in BattleLineupCommand command)
		{
			int num = 4;
			BattleWorldSnapshot battleWorldSnapshot = default;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					TraceRt.ViewEnter((194621567));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.ReadAny((Scene)(battleScene));
					TraceRt.ViewExit();
					battleWorldSnapshot = battleWorldSnapshot2;
					num = ((battleWorldSnapshot == null) ? 1 : 3);
					break;
				}
				case 0:
					return BattleLineupGate.CombatDataReady((BattleBackupResComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
				case 1:
					return (byte)(1) != 0;
				case 3:
					BattleBackupResComponentSystem.CountCreatedUnits((BattleBackupResComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
					num = (((int)command.Kind != 2) ? 2 : 0);
					break;
				case 2:
				{
					VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out *(Dictionary<int, int>*)((UIntPtr)(&dictionary)));
					try
					{
						switch (0)
						{
						default:
						{
							BattleLineupGate.CollectNewUnits((BattleWorldSnapshot)(battleWorldSnapshot), in *(BattleLineupCommand*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref command)), (Dictionary<int, int>)(dictionary));
							bool flag = (byte)(1) != 0;
							Dictionary<int, int>.Enumerator enumerator = dictionary.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0120:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0109;
											}
											num = 2;
											continue;
										case 0:
											flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
											break;
										default:
										{
											KeyValuePair<int, int> current = enumerator.Current;
											if (!BattleBackupResComponentSystem.EnsureLogicData((BattleBackupResComponent)(self), (current.Key), (current.Value)))
											{
												num = 0;
												continue;
											}
											break;
										}
										}
										goto IL_0120;
										continue;
										end_IL_0109:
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
								_ => flag, 
							};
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
			}
		}

		private unsafe static void CollectNewUnits(BattleWorldSnapshot snapshot, in BattleLineupCommand command, Dictionary<int, int> needs)
		{
			int num = 3;
			BattleBuildConf battleBuildConf3 = default;
			TeamSaveData teamSaveData3 = default;
			BattleTeamBuild build = default;
			object obj9 = default;
			TeamSaveData teamSaveData6 = default;
			BattleBuildConf battleBuildConf6 = default;
			TeamPresetComponent teamPresetComponent5 = default;
			int num4 = default;
			object obj6 = default;
			TeamPresetComponent teamPresetComponent2 = default;
			BattleBuildConf battleBuildConf2 = default;
			TeamSaveData teamSaveData2 = default;
			object obj2 = default;
			object obj4 = default;
			Dictionary<int, int> dictionary = default;
			ref BattleWorldUnit reference = default;
			int key = default;
			int num2 = default;
			int num3 = default;
			int value = default;
			List<BattleCharacterConf> characterConfs = default;
			while (true)
			{
				TeamPresetComponent teamPresetComponent3;
				BattleBuildConf battleBuildConf4;
				TeamSaveData teamSaveData4;
				object obj8;
				object obj7;
				object obj5;
				switch (num)
				{
				case 5:
					if (!BattleLineupGate.Rebuilds((EBattleTeamApply)(((byte)command.Flags))))
					{
						return;
					}
					goto IL_0103;
				case 0:
				{
					battleBuildConf3 = new BattleBuildConf();
					TeamPresetComponent teamPresetComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					BattleBuildConf battleBuildConf5 = battleBuildConf3;
					TeamSaveData teamSaveData5 = teamSaveData3;
					if (build == null)
					{
						obj9 = null;
						teamSaveData6 = teamSaveData5;
						battleBuildConf6 = battleBuildConf5;
						teamPresetComponent5 = teamPresetComponent4;
						num = 4;
					}
					else
					{
						obj9 = null;
						teamSaveData6 = teamSaveData5;
						battleBuildConf6 = battleBuildConf5;
						teamPresetComponent5 = teamPresetComponent4;
						num = 1;
					}
					break;
				}
				case 1:
					teamPresetComponent3 = teamPresetComponent5;
					battleBuildConf4 = battleBuildConf6;
					teamSaveData4 = teamSaveData6;
					obj8 = obj9;
					obj7 = ((BattleTeamBuild)(build)).Extra;
					goto IL_0188;
				case 9:
					if (command.Kind == EBattleLineupCommand.ApplyTeamData)
					{
						num = 5;
						break;
					}
					goto IL_0103;
				default:
					num4 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((command.TeamId));
					if (num4 >= 0)
					{
						num = 9;
						break;
					}
					return;
				case 4:
					teamPresetComponent3 = teamPresetComponent5;
					battleBuildConf4 = battleBuildConf6;
					teamSaveData4 = teamSaveData6;
					obj8 = obj9;
					obj7 = null;
					goto IL_0188;
				case 6:
					build = ((BattleWorldSnapshot)(snapshot)).TeamAt((num4)).Build;
					if (command.Kind != EBattleLineupCommand.ApplyTeamData)
					{
						if (build != null)
						{
							num = 8;
							break;
						}
						obj5 = null;
					}
					else
					{
						obj5 = command.Data;
					}
					goto IL_0152;
				case 2:
					teamSaveData3 = (TeamSaveData)obj6;
					if (teamSaveData3 != null)
					{
						num = 0;
						break;
					}
					return;
				case 8:
					obj5 = ((BattleTeamBuild)(build)).DataSource;
					goto IL_0152;
				case 7:
					{
						TeamPresetComponent teamPresetComponent = teamPresetComponent2;
						BattleBuildConf battleBuildConf = battleBuildConf2;
						TeamSaveData teamSaveData = teamSaveData2;
						object obj = obj2;
						object obj3 = obj4;
						TraceRt.ViewEnter((258334083));
						BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(obj), (VGame.Battle.Model.TeamExtraBuildData)(obj3));
						TraceRt.ViewExit();
						VGame.Core.Pool.PooledObject<Dictionary<int, int>> pooledObject = VGame.Core.Pool.DictionaryPool<int, int>.Get(out *(Dictionary<int, int>*)((UIntPtr)(&dictionary)));
						try
						{
							num = 7;
							while (true)
							{
								switch (num)
								{
								case 8:
									if (reference.Group == command.TeamId)
									{
										num = 6;
										break;
									}
									goto IL_02c5;
								case 1:
								{
									needs.TryGetValue(key, out var value2);
									needs[key] = value2 + (1);
									goto IL_02b9;
								}
								case 2:
									num = ((num2 < ((BattleWorldSnapshot)(snapshot)).UnitCount) ? 4 : 0);
									break;
								default:
									num2 = 0;
									goto IL_0269;
								case 9:
									num3 += 1;
									goto IL_03a9;
								case 3:
									if (value > 0)
									{
										num = 10;
										break;
									}
									goto IL_0391;
								case 6:
								{
									dictionary.TryGetValue(reference.ConfigId, out var value3);
									dictionary[reference.ConfigId] = ExprUtility.Add((value3), (ExprUtility.Xor((-2097817526), (-2097817525))));
									goto IL_02c5;
								}
								case 4:
									reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
									if (reference.Type == (EEntityType)(1))
									{
										num = 8;
										break;
									}
									goto IL_02c5;
								case 12:
									if (num3 >= characterConfs.Count)
									{
										return;
									}
									num = 11;
									break;
								case 11:
									key = ((BattleCharacterConf)(characterConfs[num3])).ID;
									if (dictionary.TryGetValue(key, out value))
									{
										num = 3;
										break;
									}
									goto IL_0391;
								case 0:
									characterConfs = battleBuildConf3.CharacterConfs;
									num3 = 0;
									goto IL_03a9;
								case 5:
									num2 += 1;
									goto IL_0269;
								case 10:
									{
										dictionary[key] = ExprUtility.Subtract((value), (1));
										goto IL_02b9;
									}
									IL_02c5:
									num = 5;
									break;
									IL_02b9:
									num = 9;
									break;
									IL_0391:
									num = 1;
									break;
									IL_03a9:
									num = 12;
									break;
									IL_0269:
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
					IL_0103:
					num = 6;
					break;
					IL_0188:
					obj4 = obj7;
					obj2 = obj8;
					teamSaveData2 = teamSaveData4;
					battleBuildConf2 = battleBuildConf4;
					teamPresetComponent2 = teamPresetComponent3;
					num = 7;
					break;
					IL_0152:
					obj6 = obj5;
					num = 2;
					break;
				}
			}
		}

		private static bool CombatDataReady(BattleBackupResComponent self, BattleWorldSnapshot snapshot)
		{
			int num = 3;
			int num2 = default;
			ref BattleWorldUnit reference = default;
			bool result = default;
			HashSet<int> combatDataWaiting = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_016d;
				case 6:
					if (!BattleBackupResComponentSystem.EnsureCombatData((BattleBackupResComponent)(self), (reference.ConfigId)))
					{
						num = 7;
						break;
					}
					goto IL_010e;
				case 5:
					return (byte)(1) != 0;
				case 8:
					result = (byte)(1) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_016d;
				case 4:
					reference = ref result = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num2));
					if (reference.Type == (EEntityType)(1))
					{
						num = 1;
						break;
					}
					goto IL_010e;
				case 0:
					if (num2 < ((BattleWorldSnapshot)(snapshot)).UnitCount)
					{
						num = 4;
						break;
					}
					return result;
				default:
					combatDataWaiting = BattleCharacterLoads.CombatDataWaiting;
					num = ((((HashSet<int>)(combatDataWaiting)).Count != 0) ? 8 : 5);
					break;
				case 1:
					if (((HashSet<int>)(combatDataWaiting)).Contains((reference.ConfigId)))
					{
						num = 6;
						break;
					}
					goto IL_010e;
				case 7:
					{
						result = (byte)(0) != 0;
						goto IL_010e;
					}
					IL_016d:
					num = 0;
					break;
					IL_010e:
					num = 2;
					break;
				}
			}
		}
	}
}
