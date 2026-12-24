namespace VGame.Battle.Function
{
	[FriendOf(typeof(TerrainComponent))]
	public static class TerrainComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitTerrain>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TerrainComponent self;

			private unsafe void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
						((TerrainComponent)(self)).SpawnTerrainInfo();
						((TerrainComponent)(self)).SetupTerrainForBattle();
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).CurrentScene()), (default));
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InitTerrainBasic>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TerrainComponent self;

			private unsafe void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
						((TerrainComponent)(self)).SpawnTerrainInfo();
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).CurrentScene()), (default));
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<InitTerrain>d__0))]
		public unsafe static ETTask InitTerrain(this TerrainComponent self)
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
				<InitTerrain>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TerrainComponentSystem.<InitTerrain>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Multiply((2059544959), (-52351324))));
			goto IL_0021;
		}

		[AsyncStateMachine(typeof(<InitTerrainBasic>d__1))]
		public unsafe static ETTask InitTerrainBasic(this TerrainComponent self)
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
				<InitTerrainBasic>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TerrainComponentSystem.<InitTerrainBasic>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((326156242));
			goto IL_003a;
		}

		public static void SetupTerrainForBattle(this TerrainComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000c;
			}
			goto IL_002d;
			IL_002d:
			num = 2;
			goto IL_000c;
			IL_000c:
			Scene scene = default;
			TeamComponent teamComponent = default;
			Unit unit = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					scene = ((Entity)(self)).CurrentScene();
					teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
					if (teamComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_0089;
				case 4:
					UnitFactory.SetupForBattle((Scene)(scene), (Unit)(unit), (UnitInfo)(null));
					return;
				case 5:
					unit = ((BattleScriptComponent)(battleScriptComponent)).GetDirector();
					if (unit != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					((TeamComponent)(teamComponent)).SetupAllTeamForBattle();
					goto IL_0089;
				case 1:
					{
						battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
						if (battleScriptComponent != null)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_0089:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((506323894));
			goto IL_002d;
		}

		public static void SpawnTerrainInfo(this TerrainComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_0220;
			IL_0220:
			num = 1;
			goto IL_0009;
			IL_0009:
			int num5 = default;
			BattleStateComponent battleStateComponent = default;
			int num4 = default;
			Scene scene = default;
			GameScene gameScene = default;
			UnitInfo unitInfo3 = default;
			int num3 = default;
			BattleScriptComponent battleScriptComponent = default;
			Unit unit = default;
			UnitInfo unitInfo = default;
			while (true)
			{
				UnitInfo unitInfo2;
				int num2;
				switch (num)
				{
				case 10:
					if (num5 >= ((BattleStateComponent)(battleStateComponent)).TeamDatas.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 8:
				{
					(int, bool, TeamSaveData, TeamExtraBuildData) tuple = ((BattleStateComponent)(battleStateComponent)).TeamDatas[num4];
					bool item = tuple.Item2;
					TerrainComponentSystem.CreateTeamBasic((Scene)(scene), (GameScene)(gameScene), (((num4 == 0) ? ((byte)1) : ((byte)0))) != 0, ((item ? ((byte)1) : ((byte)0))) != 0, (1), (tuple.Item1), (num4), (TeamSaveData)(tuple.Item3), (TeamExtraBuildData)(tuple.Item4));
					num4 = ExprUtility.Add((num4), (1));
					goto IL_007a;
				}
				case 11:
					unitInfo2 = unitInfo3;
					num2 = TraceRt.WI((num3), (178856382));
					goto IL_0351;
				case 5:
					num5 = 0;
					goto IL_00ff;
				case 3:
					((BattleScriptComponent)(battleScriptComponent)).SetDirector((Unit)(unit));
					goto IL_0252;
				case 2:
				{
					(int, bool, TeamSaveData, TeamExtraBuildData) tuple2 = ((BattleStateComponent)(battleStateComponent)).TeamDatas[num5];
					bool item2 = tuple2.Item2;
					TerrainComponentSystem.CreateTeamBasic((Scene)(scene), (GameScene)(gameScene), (((byte)(1))) != 0, ((item2 ? ((byte)1) : ((byte)0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))), (tuple2.Item1), (num5), (TeamSaveData)(tuple2.Item3), (TeamExtraBuildData)(tuple2.Item4));
					num5 = ExprUtility.Add((num5), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00ff;
				}
				case 0:
					num4 = 0;
					goto IL_007a;
				case 9:
					if (num4 < ((BattleStateComponent)(battleStateComponent)).TeamDatas.Count)
					{
						num = 8;
						continue;
					}
					return;
				case 6:
					battleStateComponent = ((Entity)(((Entity)(self)).DomainScene())).GetComponent<BattleStateComponent>();
					gameScene = ((TbGameScene)(((Tables)(CfgManager.tables)).TbGameScene)).GetOrDefault(((int)((Entity)(((Entity)(self)).CurrentScene())).Id));
					num = (((BattleStateComponent)(battleStateComponent)).IsPvp() ? 5 : 0);
					continue;
				case 7:
					unitInfo3.Group = num3;
					unit = UnitFactory.CreateBasic((Scene)(scene), (UnitInfo)(unitInfo), (((byte)(0))) != 0);
					battleScriptComponent = ((Entity)(scene)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 3;
						continue;
					}
					goto IL_0252;
				case 1:
					{
						scene = ((Entity)(self)).CurrentScene();
						unitInfo = new UnitInfo();
						((UnitInfo)(unitInfo)).Type = (ExprUtility.Add((2018297415), (-2018297411)));
						unitInfo2 = unitInfo;
						num2 = 0;
						if (TraceRt.On)
						{
							num3 = num2;
							unitInfo3 = unitInfo2;
							num = 11;
							continue;
						}
						goto IL_0351;
					}
					IL_0351:
					num3 = num2;
					unitInfo3 = unitInfo2;
					num = 7;
					continue;
					IL_007a:
					num = 9;
					continue;
					IL_0252:
					num = 6;
					continue;
					IL_00ff:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((155875593));
			goto IL_0220;
		}

		private unsafe static void CreateTeamBasic(Scene currentScene, GameScene sceneConf, bool isPlayerTeam, bool isEnemy, int entityType, int teamId, int teamIndex, TeamSaveData saveData, TeamExtraBuildData extraData)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0292;
			IL_0292:
			num = 4;
			goto IL_000c;
			IL_000c:
			TSVector tSVector4 = default;
			BattleSetupData battleSetupData2 = default;
			int? num9 = default;
			TeamEntity teamEntity = default;
			int? num8 = default;
			TeamComponent teamComponent = default;
			BattleStateComponent battleStateComponent = default;
			int? num13 = default;
			TSVector tSVector6 = default;
			DungeonRecord dungeonRecord = default;
			BattleSetupData battleSetupData4 = default;
			int num12 = default;
			BattleBuildConf battleBuildConf = default;
			List<Vector2_Int> list = default;
			Dictionary<Vector2_Int, BattleCharacterConf> dictionary = default;
			Dictionary<Vector2_Int, Unit> dictionary2 = default;
			Vector2_Int vector2_Int2 = default;
			Vector2_Int vector2_Int3 = default;
			List<Vector2_Int> list2 = default;
			BattleCharacterConf current = default;
			BattleCharacterConf battleCharacterConf = default;
			Vector2_Int vector2_Int = default;
			Dictionary<Vector2_Int, BattleCharacterConf> dictionary3 = default;
			UnitInfo unitInfo9 = default;
			UnitInfo unitInfo10 = default;
			TSVector tSVector = default;
			int num3 = default;
			UnitInfo unitInfo4 = default;
			UnitInfo unitInfo2 = default;
			UnitInfo unitInfo22 = default;
			UnitInfo unitInfo21 = default;
			int num7 = default;
			BattleCharacterConf battleCharacterConf3 = default;
			int num4 = default;
			UnitInfo unitInfo7 = default;
			UnitInfo unitInfo6 = default;
			UnitInfo unitInfo12 = default;
			UnitInfo unitInfo13 = default;
			TSVector tSVector2 = default;
			Vector2_Int current2 = default;
			Dictionary<Vector2_Int, Unit> dictionary6 = default;
			Vector2_Int vector2_Int7 = default;
			Unit unit2 = default;
			Vector2_Int key = default;
			while (true)
			{
				BattleSetupData battleSetupData3;
				int num11;
				int? num10;
				switch (num)
				{
				case 20:
				{
					TSVector tSVector7 = tSVector6;
					tSVector7.x = (tSVector7.x) * ((-1));
					tSVector4 = (tSVector7) - (tSVector6);
					((TSVector*)((nint)(&tSVector4)))->Normalize();
					goto IL_02f0;
				}
				case 13:
					battleSetupData3 = battleSetupData2;
					num11 = num9.GetValueOrDefault();
					goto IL_0507;
				case 3:
					((TeamEntity)(teamEntity)).SetHumanTeam();
					goto IL_0423;
				case 1:
					((TeamEntity)(teamEntity)).SetDataSource((TeamSaveData)(saveData), (TeamExtraBuildData)(extraData), (num8));
					if (!isPlayerTeam)
					{
						num = 10;
						continue;
					}
					goto IL_00d8;
				case 11:
					if ((tSVector6.x) != ((0)))
					{
						num = 20;
						continue;
					}
					goto IL_02f0;
				case 4:
					teamComponent = ((Entity)(currentScene)).GetComponent<TeamComponent>();
					teamEntity = ((TeamComponent)(teamComponent)).CreateNewTeam((teamId));
					num = ((!isPlayerTeam) ? 5 : 3);
					continue;
				case 19:
					if (((BattleStateComponent)(battleStateComponent)).BattleMode == (ePVEMode)3)
					{
						num = 8;
						continue;
					}
					goto IL_017a;
				case 25:
					num8 = num13;
					if (!num8.HasValue)
					{
						num = 19;
						continue;
					}
					goto IL_017a;
				case 0:
					tSVector6 = TSVector.zero;
					tSVector4 = new TSVector(1, ExprUtility.Multiply((-1691519837), (0)), 0);
					tSVector6 = ((tSVector4) * (((GameScene)(sceneConf)).TeamDistance)) / ((2));
					if (teamIndex == (1))
					{
						num = 18;
						continue;
					}
					goto IL_0286;
				case 22:
				{
					DungeonRecord dungeonRecord2 = ((BattleStateComponent)(battleStateComponent)).DungeonRecord;
					if (dungeonRecord2 == null)
					{
						dungeonRecord = dungeonRecord2;
						num = 15;
					}
					else
					{
						dungeonRecord = dungeonRecord2;
						num = 17;
					}
					continue;
				}
				case 6:
					battleSetupData3 = battleSetupData2;
					num11 = ((EnemyTeamChangeComponent)(((Entity)(teamEntity)).GetComponent<EnemyTeamChangeComponent>())).ResolveChallengeTeamId();
					goto IL_0507;
				case 15:
					num9 = null;
					num10 = num9;
					goto IL_04dd;
				case 21:
					((BattleSetupData)(battleSetupData4)).EnemyLineupRuleId = (num12);
					goto IL_00d8;
				case 18:
					tSVector6.x = (tSVector6.x) * ((-1));
					goto IL_0286;
				case 8:
					if (((BattleSetupData)(((BattleStateComponent)(battleStateComponent)).Setup)).EnemyLineupRuleId > 0)
					{
						num = 7;
						continue;
					}
					goto IL_017a;
				case 23:
					battleStateComponent = ((Entity)(currentScene)).GetComponent<BattleStateComponent>();
					num = ((!((BattleStateComponent)(battleStateComponent)).IsRecordMode) ? 22 : 16);
					continue;
				case 9:
					battleBuildConf = ((TeamEntity)(teamEntity)).GetBattleConf();
					if (battleBuildConf != null)
					{
						num = 14;
						continue;
					}
					goto IL_0126;
				case 16:
					num10 = ((BattleSetupData)(((BattleStateComponent)(battleStateComponent)).Setup)).EnemyLineupRuleId;
					goto IL_04dd;
				case 5:
				{
					CChallengeTeamConf cChallengeTeamConf = ((TBChallengeTeamConf)(((Tables)(CfgManager.tables)).TBChallengeTeamConf)).GetOrDefault((((GameScene)(sceneConf)).ChallengeTeamID));
					((TeamEntity)(teamEntity)).SetChallengeTeamConf((CChallengeTeamConf)(cChallengeTeamConf));
					goto IL_0423;
				}
				case 14:
					if (battleBuildConf.CharacterConfs.Count != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0126;
				case 2:
					Log.Error((string)("队伍数据异常，缺少上场人员"));
					return;
				case 17:
					num10 = dungeonRecord.enemyLineupRuleId;
					goto IL_04dd;
				case 10:
				{
					BattleSetupData battleSetupData = ((BattleStateComponent)(battleStateComponent)).Setup;
					num9 = num8;
					if (!num9.HasValue)
					{
						battleSetupData2 = battleSetupData;
						num = 6;
					}
					else
					{
						battleSetupData2 = battleSetupData;
						num = 13;
					}
					continue;
				}
				case 7:
					num8 = ((BattleSetupData)(((BattleStateComponent)(battleStateComponent)).Setup)).EnemyLineupRuleId;
					goto IL_017a;
				case 24:
					{
						PooledObject<List<Vector2_Int>> pooledObject = ListPool<Vector2_Int>.Get(out *(List<Vector2_Int>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							}
							PooledObject<Dictionary<Vector2_Int, BattleCharacterConf>> pooledObject2 = DictionaryPool<Vector2_Int, BattleCharacterConf>.Get(out *(Dictionary<Vector2_Int, BattleCharacterConf>*)((UIntPtr)(&dictionary)));
							try
							{
								switch (0)
								{
								}
								PooledObject<Dictionary<Vector2_Int, Unit>> pooledObject3 = DictionaryPool<Vector2_Int, Unit>.Get(out *(Dictionary<Vector2_Int, Unit>*)((UIntPtr)(&dictionary2)));
								try
								{
									switch (0)
									{
									}
									List<BattleCharacterConf>.Enumerator enumerator = battleBuildConf.CharacterConfs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_05de:
											num = 1;
											while (true)
											{
												List<Vector2_Int> list3;
												Vector2_Int vector2_Int4;
												Dictionary<Vector2_Int, BattleCharacterConf> dictionary4;
												Vector2_Int vector2_Int5;
												BattleCharacterConf battleCharacterConf2;
												switch (num)
												{
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_05b2;
													}
													num = 2;
													continue;
												case 6:
													Log.Error((string)("存在重复ChessID且VtypeID相同的角色"));
													break;
												case 3:
													list3 = list;
													vector2_Int4 = vector2_Int2;
													if (TraceRt.On)
													{
														vector2_Int3 = vector2_Int4;
														list2 = list3;
														num = 5;
														continue;
													}
													goto IL_06eb;
												case 5:
													list3 = list2;
													vector2_Int4 = vector2_Int3;
													TraceRt.WS((506561706));
													goto IL_06eb;
												case 7:
													list2.Add(vector2_Int3);
													dictionary4 = dictionary;
													vector2_Int5 = vector2_Int2;
													battleCharacterConf2 = current;
													if (TraceRt.On)
													{
														battleCharacterConf = battleCharacterConf2;
														vector2_Int = vector2_Int5;
														dictionary3 = dictionary4;
														num = 4;
														continue;
													}
													goto IL_070d;
												case 4:
													dictionary4 = dictionary3;
													vector2_Int5 = vector2_Int;
													battleCharacterConf2 = battleCharacterConf;
													TraceRt.WS((384079093));
													goto IL_070d;
												default:
													current = enumerator.Current;
													vector2_Int2 = new Vector2_Int(current.ChessID, ((BattleCharacterConf)(current)).ID);
													num = ((!dictionary.ContainsKey(vector2_Int2)) ? 3 : 6);
													continue;
												case 0:
													{
														dictionary3[vector2_Int] = battleCharacterConf;
														break;
													}
													IL_06eb:
													vector2_Int3 = vector2_Int4;
													list2 = list3;
													num = 7;
													continue;
													IL_070d:
													battleCharacterConf = battleCharacterConf2;
													vector2_Int = vector2_Int5;
													dictionary3 = dictionary4;
													num = 0;
													continue;
												}
												goto IL_05de;
												continue;
												end_IL_05b2:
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
									InsertionSort.Sort<Vector2_Int, CompareVector2Int>((IList<Vector2_Int>)(list));
									List<Vector2_Int>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_07f9:
											num = 4;
											while (true)
											{
												UnitInfo unitInfo11;
												UnitInfo unitInfo14;
												TSVector tSVector3;
												UnitInfo unitInfo;
												UnitInfo unitInfo3;
												int num2;
												UnitInfo unitInfo19;
												UnitInfo unitInfo20;
												int num6;
												UnitInfo unitInfo15;
												UnitInfo unitInfo16;
												int num5;
												UnitInfo unitInfo17;
												UnitInfo unitInfo18;
												TSVector tSVector5;
												Dictionary<Vector2_Int, Unit> dictionary5;
												Vector2_Int vector2_Int6;
												Unit unit;
												switch (num)
												{
												case 4:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_078a;
													}
													num = 12;
													continue;
												case 8:
													unitInfo11 = unitInfo9;
													unitInfo14 = unitInfo10;
													tSVector3 = __TraceHelpers.W_TSVector((tSVector), (468421746));
													goto IL_0a31;
												case 13:
													unitInfo = unitInfo9;
													unitInfo10.Forward = tSVector;
													unitInfo3 = unitInfo;
													num2 = teamId;
													if (TraceRt.On)
													{
														num3 = num2;
														unitInfo4 = unitInfo3;
														unitInfo2 = unitInfo;
														num = 2;
														continue;
													}
													goto IL_0a55;
												case 11:
													goto IL_081f;
												case 6:
													unitInfo19 = unitInfo22;
													unitInfo20 = unitInfo21;
													num6 = TraceRt.WI((num7), (ExprUtility.Add((2124217684), (-1800372601))));
													goto IL_0a79;
												case 9:
													unitInfo15 = unitInfo22;
													unitInfo21.TeamCode = num7;
													unitInfo16 = unitInfo15;
													num5 = battleCharacterConf3.Info.StyleID;
													if (TraceRt.On)
													{
														num4 = num5;
														unitInfo7 = unitInfo16;
														unitInfo6 = unitInfo15;
														num = 10;
														continue;
													}
													goto IL_0a9d;
												case 0:
													unitInfo19 = unitInfo2;
													unitInfo4.Group = num3;
													unitInfo20 = unitInfo19;
													num6 = battleCharacterConf3.TeamCode;
													if (TraceRt.On)
													{
														num7 = num6;
														unitInfo21 = unitInfo20;
														unitInfo22 = unitInfo19;
														num = 6;
														continue;
													}
													goto IL_0a79;
												case 1:
													unitInfo17 = unitInfo12;
													unitInfo18 = unitInfo13;
													tSVector5 = __TraceHelpers.W_TSVector((tSVector2), (381606941));
													goto IL_0a0d;
												default:
													current2 = enumerator2.Current;
													battleCharacterConf3 = dictionary[current2];
													unitInfo17 = new UnitInfo();
													((UnitInfo)(unitInfo17)).Type = (entityType);
													((UnitInfo)(unitInfo17)).ConfigId = (((BattleCharacterConf)(battleCharacterConf3)).ID);
													unitInfo18 = unitInfo17;
													tSVector5 = tSVector6;
													if (TraceRt.On)
													{
														tSVector2 = tSVector5;
														unitInfo13 = unitInfo18;
														unitInfo12 = unitInfo17;
														num = 1;
														continue;
													}
													goto IL_0a0d;
												case 3:
													dictionary5 = dictionary6;
													vector2_Int6 = vector2_Int7;
													unit = unit2;
													TraceRt.WS((ExprUtility.Xor((121997615), (240833411))));
													break;
												case 10:
													unitInfo15 = unitInfo6;
													unitInfo16 = unitInfo7;
													num5 = TraceRt.WI((num4), (87272506));
													goto IL_0a9d;
												case 5:
													unitInfo11 = unitInfo12;
													unitInfo13.Pos = tSVector2;
													unitInfo14 = unitInfo11;
													tSVector3 = tSVector4;
													if (TraceRt.On)
													{
														tSVector = tSVector3;
														unitInfo10 = unitInfo14;
														unitInfo9 = unitInfo11;
														num = 8;
														continue;
													}
													goto IL_0a31;
												case 7:
												{
													UnitInfo unitInfo5 = unitInfo6;
													unitInfo7.Style = num4;
													UnitInfo unitInfo8 = unitInfo5;
													dictionary5 = dictionary2;
													vector2_Int6 = current2;
													unit = UnitFactory.CreateBasic((Scene)(currentScene), (UnitInfo)(unitInfo8), (((byte)(0))) != 0);
													if (TraceRt.On)
													{
														unit2 = unit;
														vector2_Int7 = vector2_Int6;
														dictionary6 = dictionary5;
														num = 3;
														continue;
													}
													break;
												}
												case 2:
													{
														unitInfo = unitInfo2;
														unitInfo3 = unitInfo4;
														num2 = TraceRt.WI((num3), (ExprUtility.Add((-65259665), (274771837))));
														goto IL_0a55;
													}
													IL_0a55:
													num3 = num2;
													unitInfo4 = unitInfo3;
													unitInfo2 = unitInfo;
													num = 0;
													continue;
													IL_0a0d:
													tSVector2 = tSVector5;
													unitInfo13 = unitInfo18;
													unitInfo12 = unitInfo17;
													num = 5;
													continue;
													IL_0a31:
													tSVector = tSVector3;
													unitInfo10 = unitInfo14;
													unitInfo9 = unitInfo11;
													num = 13;
													continue;
													IL_0a9d:
													num4 = num5;
													unitInfo7 = unitInfo16;
													unitInfo6 = unitInfo15;
													num = 7;
													continue;
													IL_0a79:
													num7 = num6;
													unitInfo21 = unitInfo20;
													unitInfo22 = unitInfo19;
													num = 9;
													continue;
												}
												unit2 = unit;
												vector2_Int7 = vector2_Int6;
												dictionary6 = dictionary5;
												num = 11;
												continue;
												IL_081f:
												dictionary6[vector2_Int7] = unit2;
												BattleUtil.ChangeMaterial2P((Scene)(((Entity)(currentScene)).DomainScene()), (Unit)(dictionary2[current2]), ((isEnemy ? ((byte)1) : ((byte)0))) != 0);
												goto IL_07f9;
												continue;
												end_IL_078a:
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
									enumerator = battleBuildConf.CharacterConfs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0b52:
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 2:
													((TeamComponent)(teamComponent)).RegisterNewUnit((Unit)(dictionary2[key]), (teamId), (((byte)(0))) != 0);
													break;
												default:
												{
													BattleCharacterConf current3 = enumerator.Current;
													key = new Vector2_Int(current3.ChessID, ((BattleCharacterConf)(current3)).ID);
													if (dictionary[key] == current3)
													{
														num = 2;
														continue;
													}
													break;
												}
												case 0:
													if (enumerator.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_0b34;
												}
												goto IL_0b52;
												continue;
												end_IL_0b34:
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
									((TeamEntity)(teamEntity)).ResetAttr();
									return;
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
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
					IL_0423:
					num = 23;
					continue;
					IL_017a:
					num = 1;
					continue;
					IL_0126:
					num = 2;
					continue;
					IL_0507:
					num12 = num11;
					battleSetupData4 = battleSetupData3;
					num = 21;
					continue;
					IL_04dd:
					num13 = num10;
					num = 25;
					continue;
					IL_02f0:
					num = 24;
					continue;
					IL_00d8:
					num = 9;
					continue;
					IL_0286:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E5((498413630), (isPlayerTeam ? 1 : 0), (isEnemy ? 1 : 0), (entityType), (teamId), (teamIndex));
			goto IL_0292;
		}
	}
}
