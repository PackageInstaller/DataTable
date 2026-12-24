namespace VGame.Battle.Function
{
	public static class BattleEntryDataSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CheckTeamDatasAsync>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleSetupData self;

			private int <i>5__2;

			private bool <>7__wrap2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 9 : 11);
					ETTask<bool> eTTask = default;
					bool flag2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
						{
							bool flag3 = ((ETTask<bool>)(eTTask)).GetResult();
							flag2 = (byte)ExprUtility.And((<>7__wrap2 ? 1 : 0), (flag3 ? 1 : 0)) != 0;
							goto IL_02f7;
						}
						default:
							flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							num2 = ((((BattleSetupData)(self)).TeamDatas.Count >= 2) ? 3 : 7);
							continue;
						case 0:
						{
							int num3 = <i>5__2;
							<i>5__2 = num3 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0069;
						}
						case 3:
							<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0069;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(BattleEntryDataSystem.<CheckTeamDatasAsync>d__8*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							<>7__wrap2 = flag2;
							eTTask = ((ETTask<bool>)(((TeamSaveData)(((BattleSetupData)(self)).TeamDatas[<i>5__2].Item3)).Judgment((string)(ZString.Format((string)("队伍{0}"), (<i>5__2 + (1))))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_026b;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_026b;
						case 6:
							num2 = ((((BattleSetupData)(self)).TeamDatas[<i>5__2].Item3 == null) ? 2 : 4);
							continue;
						case 2:
							Log.Error((string)(ZString.Format((string)("队伍{0} 数据为空"), (ExprUtility.Add((<i>5__2), (1))))));
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_02f7;
						case 7:
							Log.Error((string)("战斗队伍数据不足两个"));
							flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto IL_0253;
						case 5:
							if (<i>5__2 < 2)
							{
								num2 = 6;
								continue;
							}
							goto IL_0253;
						case 8:
							{
								flag = flag2;
								break;
							}
							IL_0069:
							num2 = 5;
							continue;
							IL_0253:
							num2 = 8;
							continue;
							IL_02f7:
							num2 = 0;
							continue;
							IL_026b:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static void GetScenePskillGraphPathList(this BattleSetupData self, List<int> PSkillGraphIDList, bool bClear)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0088;
			IL_0088:
			num = 5;
			goto IL_0009;
			IL_0009:
			List<int> list4 = default;
			List<int> list2 = default;
			int num3 = default;
			PassiveSkill passiveSkill = default;
			List<int> list5 = default;
			int num4 = default;
			PassiveSkill passiveSkill2 = default;
			TBDungeonSkill tBDungeonSkill2 = default;
			CDungeonConf cDungeonConf = default;
			CDungeonSkill cDungeonSkill = default;
			TBDungeonSkill tBDungeonSkill3 = default;
			int num7 = default;
			while (true)
			{
				List<int> list3;
				switch (num)
				{
				case 6:
					if (((BattleSetupData)(self)).battleSceneInfo.SceneFeatureList != null)
					{
						num = 3;
						continue;
					}
					goto IL_023f;
				case 1:
					list3 = list4;
					TraceRt.WS((279784020));
					goto IL_00d6;
				case 4:
					list4.Clear();
					goto IL_0070;
				case 5:
					if (bClear)
					{
						num = 0;
						continue;
					}
					goto IL_0070;
				case 0:
					list3 = PSkillGraphIDList;
					if (TraceRt.On)
					{
						list4 = list3;
						num = 1;
						continue;
					}
					goto IL_00d6;
				case 3:
					{
						List<int>.Enumerator enumerator = ((BattleSetupData)(self)).battleSceneInfo.SceneFeatureList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ce:
								num = 2;
								while (true)
								{
									List<int> list;
									int num2;
									switch (num)
									{
									case 4:
										list2.Add(num3);
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0106;
									default:
									{
										int current = enumerator.Current;
										passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((current), (ExprUtility.Xor((-2097817526), (-2097817525))));
										if (passiveSkill != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									case 0:
										list = list2;
										num2 = num3;
										TraceRt.WS((383632466));
										goto IL_01ea;
									case 1:
										{
											list = PSkillGraphIDList;
											num2 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill)).GraphId)).GraphId;
											if (TraceRt.On)
											{
												num3 = num2;
												list2 = list;
												num = 0;
												continue;
											}
											goto IL_01ea;
										}
										IL_01ea:
										num3 = num2;
										list2 = list;
										num = 4;
										continue;
									}
									goto IL_01ce;
									continue;
									end_IL_0106:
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
						goto IL_023f;
					}
					IL_023f:
					num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							if (((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList != null)
							{
								goto IL_0248;
							}
							break;
						case 0:
						{
							List<int>.Enumerator enumerator = ((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0300:
									num = 2;
									while (true)
									{
										List<int> list6;
										int num5;
										switch (num)
										{
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0287;
											}
											num = 0;
											continue;
										case 3:
											list5.Add(num4);
											break;
										case 1:
											list6 = PSkillGraphIDList;
											num5 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill2)).GraphId)).GraphId;
											if (TraceRt.On)
											{
												num4 = num5;
												list5 = list6;
												num = 4;
												continue;
											}
											goto IL_0364;
										case 4:
											list6 = list5;
											num5 = num4;
											TraceRt.WS((382430787));
											goto IL_0364;
										default:
											{
												int current2 = enumerator.Current;
												passiveSkill2 = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((current2), (1));
												if (passiveSkill2 != null)
												{
													num = 1;
													continue;
												}
												break;
											}
											IL_0364:
											num4 = num5;
											list5 = list6;
											num = 3;
											continue;
										}
										goto IL_0300;
										continue;
										end_IL_0287:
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
							break;
						}
						}
						break;
						IL_0248:
						num = 0;
					}
					num = 1;
					while (true)
					{
						TBDungeonSkill tBDungeonSkill;
						int num6;
						switch (num)
						{
						case 0:
							tBDungeonSkill = tBDungeonSkill2;
							num6 = (int)((CDungeonConf)(cDungeonConf)).Type;
							goto IL_04a8;
						case 2:
							tBDungeonSkill = tBDungeonSkill2;
							num6 = 0;
							goto IL_04a8;
						case 3:
							cDungeonSkill = ((TBDungeonSkill)(tBDungeonSkill3)).GetOrDefault((EDungeonType)(num7));
							if (cDungeonSkill != null)
							{
								num = 4;
								continue;
							}
							return;
						case 4:
							{
								BattleEntryDataSystem.AddDungeonPassiveGraphs((List<cfg.passiveSkill.PSkillInfo>)(((CDungeonSkill)(cDungeonSkill)).PSkillSelf), (List<int>)(PSkillGraphIDList));
								BattleEntryDataSystem.AddDungeonPassiveGraphs((List<cfg.passiveSkill.PSkillInfo>)(((CDungeonSkill)(cDungeonSkill)).PSkillEnemy), (List<int>)(PSkillGraphIDList));
								return;
							}
							IL_04a8:
							num7 = num6;
							tBDungeonSkill3 = tBDungeonSkill;
							num = 3;
							continue;
						}
						cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((((BattleSetupData)(self)).BattleId));
						TBDungeonSkill tBDungeonSkill4 = ((Tables)(CfgManager.tables)).TBDungeonSkill;
						if (cDungeonConf == null)
						{
							tBDungeonSkill2 = tBDungeonSkill4;
							num = 2;
						}
						else
						{
							tBDungeonSkill2 = tBDungeonSkill4;
							num = 0;
						}
					}
					IL_0070:
					num = 6;
					continue;
					IL_00d6:
					list4 = list3;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((107244542), (bClear ? 1 : 0));
			goto IL_0088;
		}

		private static void AddDungeonPassiveGraphs(List<cfg.passiveSkill.PSkillInfo> skills, List<int> graphIds)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				List<cfg.passiveSkill.PSkillInfo>.Enumerator enumerator = skills.GetEnumerator();
				try
				{
					List<int> list2 = default;
					int num3 = default;
					PassiveSkill passiveSkill = default;
					while (true)
					{
						num = 4;
						while (true)
						{
							List<int> list;
							int num2;
							switch (num)
							{
							case 4:
								if (enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								return;
							case 1:
								list = list2;
								num2 = num3;
								TraceRt.WS((391354138));
								goto IL_016b;
							case 2:
								if (((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill)).GraphId)).GraphId > 0)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								list2.Add(num3);
								break;
							case 3:
								list = graphIds;
								num2 = ((cfg.buff.BuffGraph)(((PassiveSkill)(passiveSkill)).GraphId)).GraphId;
								if (TraceRt.On)
								{
									num3 = num2;
									list2 = list;
									num = 1;
									continue;
								}
								goto IL_016b;
							default:
								{
									cfg.passiveSkill.PSkillInfo current = enumerator.Current;
									passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((cfg.passiveSkill.PSkillInfo)(current)).Id), (((cfg.passiveSkill.PSkillInfo)(current)).Level));
									if (passiveSkill != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								IL_016b:
								num3 = num2;
								list2 = list;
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
			TraceRt.E0((412067025));
			goto IL_002f;
		}

		public static void ClearTeamData(this BattleSetupData self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<(int, bool, TeamSaveData, TeamExtraBuildData)> list = default;
			while (true)
			{
				List<(int, bool, TeamSaveData, TeamExtraBuildData)> list2;
				switch (num)
				{
				case 0:
					list2 = ((BattleSetupData)(self)).TeamDatas;
					if (TraceRt.On)
					{
						list = list2;
						num = 2;
						continue;
					}
					goto IL_008c;
				case 2:
					list2 = list;
					TraceRt.WS((340325645));
					goto IL_008c;
				case 1:
					{
						list.Clear();
						return;
					}
					IL_008c:
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1063136103), (-986993987))));
			goto IL_0046;
		}

		public static void AddTeamData(this BattleSetupData self, (int, bool, TeamSaveData, TeamExtraBuildData) data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0042;
			IL_0042:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<(int, bool, TeamSaveData, TeamExtraBuildData)> list = default;
			(int, bool, TeamSaveData, TeamExtraBuildData) tuple = default;
			while (true)
			{
				List<(int, bool, TeamSaveData, TeamExtraBuildData)> list2;
				(int, bool, TeamSaveData, TeamExtraBuildData) valueTuple;
				switch (num)
				{
				case 2:
					list2 = list;
					valueTuple = tuple;
					TraceRt.WS((146091074));
					goto IL_00a5;
				case 3:
					list2 = ((BattleSetupData)(self)).TeamDatas;
					valueTuple = (data.Item1, data.Item2, data.Item3, data.Item4);
					if (TraceRt.On)
					{
						tuple = valueTuple;
						list = list2;
						num = 2;
						continue;
					}
					goto IL_00a5;
				case 1:
					{
						list.Add(tuple);
						return;
					}
					IL_00a5:
					tuple = valueTuple;
					list = list2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((0x3912EA5C ^ 671653375));
			goto IL_0042;
		}

		public unsafe static BattleEntryData CreateReplayEntry(this DungeonRecord dungeonRecord)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0009;
			}
			goto IL_013e;
			IL_013e:
			num = 2;
			goto IL_0009;
			IL_0009:
			BattleEntryData battleEntryData = default;
			BattleSetupData battleSetupData = default;
			(int, bool, byte[], byte[]) current = default;
			TeamExtraBuildData item2 = default;
			int num3 = default;
			byte[] array = default;
			byte[] array2 = default;
			TeamSaveData item = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					GameScene gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((dungeonRecord.sceneId));
					BattleEntryData battleEntryData2 = new BattleEntryData();
					((BattleEntryData)(battleEntryData2)).Seed = (dungeonRecord.seed);
					battleEntryData = battleEntryData2;
					battleSetupData = ((BattleEntryData)(battleEntryData)).Setup;
					((BattleSetupData)(battleSetupData)).FightType = (dungeonRecord.fightType);
					((BattleSetupData)(battleSetupData)).IsRecordMode = (((byte)(1))) != 0;
					((BattleSetupData)(battleSetupData)).SceneId = (dungeonRecord.sceneId);
					((BattleSetupData)(battleSetupData)).BattleId = (dungeonRecord.battleID);
					((BattleSetupData)(battleSetupData)).EnemyLineupRuleId = (dungeonRecord.enemyLineupRuleId);
					((BattleSetupData)(battleSetupData)).OpeningTacticRoleIds = (dungeonRecord.tacticRoleIds);
					((BattleSetupData)(battleSetupData)).BattleMode = (ePVEMode)(0);
					if (gameScene != null)
					{
						num = 4;
						continue;
					}
					goto IL_0132;
				}
				case 4:
					if (dungeonRecord.teamDatas != null)
					{
						num = 0;
						continue;
					}
					goto IL_0132;
				case 0:
					if (dungeonRecord.teamDatas.Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0132;
				case 1:
					{
						List<(int, bool, byte[], byte[])>.Enumerator enumerator = dungeonRecord.teamDatas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0338:
								num = 11;
								while (true)
								{
									int num5;
									int num2;
									switch (num)
									{
									case 6:
									{
										BattleSetupData battleSetupData2 = battleSetupData;
										SID sID = default;
										((SID*)((nint)(&sID)))->RoleIndex = (((ushort)current.Item1));
										((BattleSetupData)(battleSetupData2)).MyTeamSid = (sID);
										break;
									}
									case 5:
										item2 = MemoryPackSerializeHelper.DeserializeFromBytes<TeamExtraBuildData>((current.Item4), (((byte)(1))) != 0);
										goto IL_0243;
									case 3:
										if (num3 != 0)
										{
											num = 5;
											continue;
										}
										goto IL_0243;
									case 12:
									{
										item2 = null;
										byte[] item3 = current.Item4;
										if (item3 == null)
										{
											array = item3;
											num = 9;
										}
										else
										{
											array = item3;
											num = 4;
										}
										continue;
									}
									case 4:
										num5 = (((nuint)array.LongLength > (nuint)(0)) ? 1 : 0);
										goto IL_038a;
									case 0:
										num2 = (((nuint)array2.LongLength > (nuint)(0)) ? 1 : 0);
										goto IL_0360;
									case 7:
										item = MemoryPackSerializeHelper.DeserializeFromBytes<TeamSaveData>((current.Item3), (((byte)(1))) != 0);
										goto IL_02b7;
									case 9:
										num5 = 0;
										goto IL_038a;
									case 8:
										if (num4 != 0)
										{
											num = 7;
											continue;
										}
										goto IL_02b7;
									case 11:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0185;
									default:
									{
										current = enumerator.Current;
										item = null;
										byte[] item4 = current.Item3;
										if (item4 == null)
										{
											array2 = item4;
											num = 2;
										}
										else
										{
											array2 = item4;
											num = 0;
										}
										continue;
									}
									case 10:
										((BattleSetupData)(battleSetupData)).AddTeamData(((current.Item1, current.Item2, item, item2)));
										if (!current.Item2)
										{
											num = 6;
											continue;
										}
										break;
									case 2:
										{
											num2 = 0;
											goto IL_0360;
										}
										IL_0243:
										num = 10;
										continue;
										IL_02b7:
										num = 12;
										continue;
										IL_0360:
										num4 = num2;
										num = 8;
										continue;
										IL_038a:
										num3 = num5;
										num = 3;
										continue;
									}
									goto IL_0338;
									continue;
									end_IL_0185:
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
							((BattleSetupData)(battleSetupData)).PlayerCount = (((BattleSetupData)(battleSetupData)).TeamDatas.Count);
							((BattleSetupData)(battleSetupData)).InitSceneFeature();
							((BattleSetupData)(battleSetupData)).SetRoundFeature((List<int>)(dungeonRecord.roundFeature));
							return battleEntryData;
						}
					}
					IL_0132:
					return battleEntryData;
				}
				break;
			}
			TraceRt.E0((86213123));
			goto IL_013e;
		}

		public static void InitSceneFeature(this BattleSetupData self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_003f;
			IL_003f:
			num = 1;
			goto IL_000b;
			IL_000b:
			GameScene gameScene = default;
			CDungeonConf cDungeonConf = default;
			BattleSceneInfo battleSceneInfo2 = default;
			List<int> list6 = default;
			int num2 = default;
			List<int> list3 = default;
			int[] array = default;
			List<int> list = default;
			while (true)
			{
				BattleSceneInfo battleSceneInfo;
				List<int> list5;
				List<int> list4;
				int num3;
				List<int> list2;
				int[] array2;
				switch (num)
				{
				case 5:
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault((((CDungeonConf)(cDungeonConf)).LevelID));
					if (gameScene == null)
					{
						return;
					}
					num = 0;
					continue;
				case 6:
					battleSceneInfo = battleSceneInfo2;
					list5 = list6;
					TraceRt.WO((list5), (ExprUtility.Multiply((-2009913723), (1370770031))));
					goto IL_01da;
				case 8:
					battleSceneInfo2.SceneFeatureList = list6;
					list4 = ((BattleSetupData)(self)).battleSceneInfo.SceneFeatureList;
					num3 = 7001;
					if (TraceRt.On)
					{
						num2 = num3;
						list3 = list4;
						num = 4;
						continue;
					}
					goto IL_01f7;
				case 2:
					list3.Add(num2);
					cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((((BattleSetupData)(self)).BattleId));
					if (cDungeonConf == null)
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					battleSceneInfo = ((BattleSetupData)(self)).battleSceneInfo;
					list5 = new List<int>();
					if (TraceRt.On)
					{
						list6 = list5;
						battleSceneInfo2 = battleSceneInfo;
						num = 6;
						continue;
					}
					goto IL_01da;
				case 4:
					list4 = list3;
					num3 = num2;
					TraceRt.WS((ExprUtility.Multiply((1819821691), (1395604067))));
					goto IL_01f7;
				case 0:
					list2 = ((BattleSetupData)(self)).battleSceneInfo.SceneFeatureList;
					array2 = ((GameScene)(gameScene)).SceneFeatures;
					if (TraceRt.On)
					{
						array = array2;
						list = list2;
						num = 7;
						continue;
					}
					goto IL_0215;
				case 7:
					list2 = list;
					array2 = array;
					TraceRt.WS((481762043));
					goto IL_0215;
				case 3:
					{
						list.AddRange(array);
						return;
					}
					IL_01f7:
					num2 = num3;
					list3 = list4;
					num = 2;
					continue;
					IL_0215:
					array = array2;
					list = list2;
					num = 3;
					continue;
					IL_01da:
					list6 = list5;
					battleSceneInfo2 = battleSceneInfo;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((356696858));
			goto IL_003f;
		}

		public static void SetRoundFeature(this BattleSetupData self, Dictionary<int, DungeonExplosionData> RoundFeatures)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0034;
			IL_0034:
			num = 2;
			goto IL_0009;
			IL_0009:
			List<int> list = default;
			int num6 = default;
			List<int> list4 = default;
			int round = default;
			List<int> list3 = default;
			int num5 = default;
			int num4 = default;
			int featureID = default;
			while (true)
			{
				List<int> list6;
				switch (num)
				{
				case 1:
					list6 = list;
					TraceRt.WS((453657885));
					goto IL_009e;
				case 2:
					list6 = ((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList;
					if (TraceRt.On)
					{
						list = list6;
						num = 1;
						continue;
					}
					goto IL_009e;
				case 3:
					{
						list.Clear();
						Dictionary<int, DungeonExplosionData>.Enumerator enumerator = RoundFeatures.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									List<int> list5;
									int num7;
									List<int> list2;
									int num2;
									int num3;
									switch (num)
									{
									case 3:
										list5 = ((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList;
										num7 = 0;
										if (TraceRt.On)
										{
											num6 = num7;
											list4 = list5;
											num = 6;
											continue;
										}
										goto IL_023a;
									case 8:
										list4.Add(num6);
										goto IL_00f6;
									case 1:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 7;
										continue;
									case 4:
										num = ((((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList.Count >= round) ? 0 : 3);
										continue;
									case 5:
										list2 = list3;
										num2 = num5;
										num3 = num4;
										TraceRt.WS((93519081));
										break;
									case 6:
										list5 = list4;
										num7 = num6;
										TraceRt.WS((486849119));
										goto IL_023a;
									case 0:
										list2 = ((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList;
										num2 = round - (1);
										num3 = featureID;
										if (TraceRt.On)
										{
											num4 = num3;
											num5 = num2;
											list3 = list2;
											num = 5;
											continue;
										}
										break;
									case 2:
										goto end_IL_00c6;
									default:
										{
											KeyValuePair<int, DungeonExplosionData> current = enumerator.Current;
											round = current.Value.Round;
											featureID = current.Value.FeatureID;
											goto IL_00f6;
										}
										IL_00f6:
										num = 4;
										continue;
										IL_023a:
										num6 = num7;
										list4 = list5;
										num = 8;
										continue;
									}
									num4 = num3;
									num5 = num2;
									list3 = list2;
									num = 2;
									continue;
									end_IL_00c6:
									break;
								}
								list3[num5] = num4;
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
					IL_009e:
					list = list6;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1177928129), (1749686500))));
			goto IL_0034;
		}

		public static void SetRoundFeature(this BattleSetupData self, List<int> RoundFeatures)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0079;
			IL_0079:
			num = 3;
			goto IL_000b;
			IL_000b:
			List<int> list = default;
			List<int> list2 = default;
			List<int> list3 = default;
			while (true)
			{
				List<int> list4;
				List<int> list5;
				List<int> list6;
				switch (num)
				{
				case 2:
					list4 = list;
					list5 = list2;
					TraceRt.WS((ExprUtility.Xor((-1721556461), (-2041649213))));
					goto IL_00f4;
				case 1:
					list6 = list3;
					TraceRt.WS((395753916));
					goto IL_00db;
				case 3:
					list6 = ((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList;
					if (TraceRt.On)
					{
						list3 = list6;
						num = 1;
						continue;
					}
					goto IL_00db;
				case 0:
					list3.Clear();
					list4 = ((BattleSetupData)(self)).battleSceneInfo.SceneRoundFeatureList;
					list5 = RoundFeatures;
					if (TraceRt.On)
					{
						list2 = list5;
						list = list4;
						num = 2;
						continue;
					}
					goto IL_00f4;
				case 5:
					{
						list.AddRange(list2);
						return;
					}
					IL_00f4:
					list2 = list5;
					list = list4;
					num = 5;
					continue;
					IL_00db:
					list3 = list6;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((357196297));
			goto IL_0079;
		}

		[AsyncStateMachine(typeof(<CheckTeamDatasAsync>d__8))]
		public unsafe static ETTask<bool> CheckTeamDatasAsync(this BattleSetupData self)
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
				<CheckTeamDatasAsync>d__8 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.self = self;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(BattleEntryDataSystem.<CheckTeamDatasAsync>d__8*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((392197972));
			goto IL_0040;
		}
	}
}
