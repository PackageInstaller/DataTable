namespace VGame.Battle.Function
{
	[FriendOf(typeof(BattleStateComponent))]
	public static class BattleStateComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_BattleStateComponent_VGame_Battle_Model_BattleEntryData_AwakeSystem : AwakeSystem<BattleStateComponent, BattleEntryData>
		{
			protected override void Awake(BattleStateComponent self, BattleEntryData entry)
			{
				BattleStateComponentSystem.Awake((BattleStateComponent)(self), (BattleEntryData)(entry));
			}
		}

		[EntitySystem]
		private static void Awake(this BattleStateComponent self, BattleEntryData entry)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_005c;
			IL_005c:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleStateComponent battleStateComponent = default;
			BattleSetupData battleSetupData = default;
			while (true)
			{
				BattleStateComponent battleStateComponent2;
				BattleSetupData battleSetupData2;
				switch (num)
				{
				case 0:
					battleStateComponent2 = battleStateComponent;
					battleSetupData2 = battleSetupData;
					TraceRt.WO((battleSetupData2), (174549628));
					goto IL_0084;
				case 3:
					battleStateComponent2 = self;
					battleSetupData2 = ((BattleEntryData)(entry)).Setup;
					if (TraceRt.On)
					{
						battleSetupData = battleSetupData2;
						battleStateComponent = battleStateComponent2;
						num = 0;
						continue;
					}
					goto IL_0084;
				case 1:
					{
						battleStateComponent.setup = battleSetupData;
						((BattleStateComponent)(self)).ExecutionMode = (BattleExecutionMode)((int)((BattleEntryData)(entry)).ExecutionMode);
						((BattleStateComponent)(self)).Seed = (((BattleEntryData)(entry)).Seed);
						((BattleStateComponent)(self)).InitFakeSptName = (string)(((BattleEntryData)(entry)).InitFakeSptName);
						((BattleStateComponent)(self)).IsReconnectMode = ((((BattleEntryData)(entry)).IsReconnectMode ? ((byte)1) : ((byte)0))) != 0;
						((BattleStateComponent)(self)).DungeonRecord = (DungeonRecord)(((BattleEntryData)(entry)).DungeonRecord);
						((BattleStateComponent)(self)).bFail = ((((BattleStateComponent)(self)).IsDungeonRecordBrokenOrTooLong() ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_0084:
					battleSetupData = battleSetupData2;
					battleStateComponent = battleStateComponent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((345734093));
			goto IL_005c;
		}

		public static bool IsFrameSyncClientRole(this BattleStateComponent self, int roleIndex)
		{
						goto __obf_state_9_default;
			__obf_state_9_1:
				if (((HashSet<int>)(((BattleStateComponent)(self)).FrameSyncClientRoleIds)).Count != 0)
				{
					goto __obf_state_9_2;
				}
				goto IL_005e;
			__obf_state_9_2:
				return ((HashSet<int>)(((BattleStateComponent)(self)).FrameSyncClientRoleIds)).Contains((roleIndex));
			__obf_state_9_default:
				if (((BattleStateComponent)(self)).ExecutionMode == (BattleExecutionMode)(1))
				{
					goto __obf_state_9_1;
				}
				goto IL_005e;
			__obf_state_9_0:
				{
					return (byte)(1) != 0;
				}
			IL_005e:
				goto __obf_state_9_0;


		}

		public static bool IsFrameSyncBarrierComplete(this BattleStateComponent self, HashSet<int> receivedRoleIds)
		{
						goto __obf_state_10_default;
			__obf_state_10_1:
				return ((((HashSet<int>)(receivedRoleIds)).Count < ((BattleStateComponent)(self)).PlayerCount) ? 1 : 0) == 0;
			__obf_state_10_default:
				if (((BattleStateComponent)(self)).ExecutionMode == (BattleExecutionMode)(1))
				{
					goto __obf_state_10_2;
				}
				goto IL_004c;
			__obf_state_10_2:
				if (((HashSet<int>)(((BattleStateComponent)(self)).FrameSyncClientRoleIds)).Count != 0)
				{
					goto __obf_state_10_0;
				}
				goto IL_004c;
			__obf_state_10_0:
				{
					return ((HashSet<int>)(((BattleStateComponent)(self)).FrameSyncClientRoleIds)).IsSubsetOf((IEnumerable<int>)(receivedRoleIds));
				}
			IL_004c:
				goto __obf_state_10_1;


		}

		public unsafe static bool IsFrameSyncRemoteBarrierComplete(this BattleStateComponent self, HashSet<int> receivedRoleIds, int localRoleIndex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0044;
			IL_0044:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((HashSet<int>)(((BattleStateComponent)(self)).FrameSyncClientRoleIds)).Count != 0) ? 2 : 4);
					continue;
				case 5:
					return (byte)(1) != 0;
				case 1:
					num = ((((BattleStateComponent)(self)).ExecutionMode != (BattleExecutionMode)(1)) ? 5 : 3);
					continue;
				case 4:
					return (byte)(0) != 0;
				case 2:
				{
					HashSet<int>.Enumerator enumerator = ((BattleStateComponent)(self)).FrameSyncClientRoleIds.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00fe:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<int>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_00de;
									}
									num = 1;
									continue;
								default:
									num2 = ((HashSet<int>.Enumerator*)((nint)(&enumerator)))->Current;
									if (num2 != localRoleIndex)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									return (byte)(0) != 0;
								case 2:
									if (!((HashSet<int>)(receivedRoleIds)).Contains((num2)))
									{
										num = 3;
										continue;
									}
									break;
								}
								goto IL_00fe;
								continue;
								end_IL_00de:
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
				break;
			}
			TraceRt.E1((82702941), (localRoleIndex));
			goto IL_0044;
		}

		public unsafe static bool IsTacticChangeComplete(this BattleStateComponent self, HashSet<int> confirmed)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((BattleStateComponent)(self)).ExecutionMode == (BattleExecutionMode)2) ? 2 : 1);
					break;
				case 2:
				{
					SID sID = ((BattleStateComponent)(self)).MyTeamSid;
					return ((HashSet<int>)(confirmed)).Contains((((SID*)((nint)(&sID)))->RoleIndex));
				}
				case 1:
					return ((HashSet<int>)(confirmed)).IsSupersetOf((IEnumerable<int>)(((BattleSetupData)(((BattleStateComponent)(self)).Setup)).OpeningTacticRoleIds));
				}
			}
		}

		public static int GetSceneRoundFeature(this BattleStateComponent self, int idx)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((BattleStateComponent)(self)).battleSceneInfo.SceneRoundFeatureList[idx];
				case 1:
					return 0;
				}
				num = ((((BattleStateComponent)(self)).battleSceneInfo.SceneRoundFeatureList.Count <= idx) ? 1 : 2);
			}
		}

		public static List<int> GetSceneRoundFeatures(this BattleStateComponent self)
		{
			return ((BattleStateComponent)(self)).battleSceneInfo.SceneRoundFeatureList;
		}
	}
}
