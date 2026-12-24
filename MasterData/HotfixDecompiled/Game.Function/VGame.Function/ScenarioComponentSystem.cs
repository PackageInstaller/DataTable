namespace VGame.Function
{
	[FriendOf(typeof(ScenarioComponent))]
	public static class ScenarioComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_ScenarioComponent_ResetSystem : ResetSystem<ScenarioComponent>
		{
			protected override void Reset(ScenarioComponent self)
			{
				ScenarioComponentSystem.Reset((ScenarioComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CultivationCycleScriptDetailData> <>9__91_0;

			public static Comparison<CultivationStoryScriptDetailData> <>9__91_1;

			public static Func<int, int> <>9__92_0;

			public static Func<int, int> <>9__98_0;

			internal int <SyncFromCultivateScriptInfo>b__91_0(CultivationCycleScriptDetailData lhs, CultivationCycleScriptDetailData rhs)
			{
				return ((CultivationCycleScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationCycleScriptDetailData)(rhs)).ShowOrder);
			}

			internal int <SyncFromCultivateScriptInfo>b__91_1(CultivationStoryScriptDetailData lhs, CultivationStoryScriptDetailData rhs)
			{
				return ((CultivationStoryScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationStoryScriptDetailData)(rhs)).ShowOrder);
			}

			internal int <GetCultivationCycleScriptDetailDataFromServer>b__92_0(int x)
			{
				return x;
			}

			internal int <GetCultivationStoryScriptDetailDataFromServer>b__98_0(int x)
			{
				return x;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyEnterStartup>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool isMatchCommission;

			public CommissionAgainLineup againLineup;

			public int scriptID;

			public ScenarioComponent self;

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
					int num2 = num switch
					{
						2 => 18, 
						0 => 6, 
						3 => 23, 
						1 => 7, 
						_ => 3, 
					};
					CommissionCacheData commissionCacheData = default;
					ETTask eTTask = default;
					int num3 = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 16:
							num2 = (isMatchCommission ? 12 : 13);
							continue;
						case 22:
						{
							CommissionOccupiedData commissionOccupiedData = ((CommissionCacheData)(commissionCacheData)).Occupied;
							List<int> list = ScenarioComponentSystem.ResolveCommissionChessCardIds((ScenarioComponent)(self), (scriptID), (List<int>)(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessCardIds));
							eTTask = ((ETTask)(ScenarioComponentSystem.RestoreStartupLineup((ScenarioComponent)(self), (scriptID), (num3), (List<cfg.ip_character.IPCharacterEnum>)(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedCharacterIpIds), (List<long>)(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedMemoryCardIds), (List<int>)(((CommissionOccupiedData)(commissionOccupiedData)).OccupiedAssistCardIds), (((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessBagId), (List<int>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01db;
						}
						case 12:
							((ScenarioComponent)(self)).SetStartupScript((scriptID));
							eTTask2 = ((ETTask<bool>)(ScenarioComponentSystem.RestoreCommissionStartupFromCache((ScenarioComponent)(self), (scriptID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_041c;
						case 17:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 10:
						{
							((ScenarioComponent)(self)).SetStartupScript((scriptID));
							List<int> list2 = ScenarioComponentSystem.ResolveCommissionChessCardIds((ScenarioComponent)(self), (scriptID), (List<int>)(((CommissionAgainLineup)(againLineup)).ChessCardIds));
							eTTask = ((ETTask)(ScenarioComponentSystem.RestoreStartupLineup((ScenarioComponent)(self), (scriptID), (((CommissionAgainLineup)(againLineup)).Difficulty), (List<cfg.ip_character.IPCharacterEnum>)(((CommissionAgainLineup)(againLineup)).CharacterIpIds), (List<long>)(((CommissionAgainLineup)(againLineup)).MemoryCardIds), (List<int>)(((CommissionAgainLineup)(againLineup)).AssistCardIds), (((CommissionAgainLineup)(againLineup)).ChessBagId), (List<int>)(list2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0466;
						}
						case 9:
							if (againLineup != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_0220;
						case 14:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((ScenarioComponent)(self)).SetStartupScript((scriptID));
							commissionCacheData = ScenarioComponentSystem.GetCommissionCache((ScenarioComponent)(self), (scriptID));
							num3 = 0;
							if (((CommissionCacheData)(commissionCacheData)).Reward != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_00ac;
						default:
							if (isMatchCommission)
							{
								num2 = 9;
								continue;
							}
							goto IL_0220;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0642;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01db;
						case 19:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							num3 = ((CommissionSettlementPreviewReward)(((CommissionCacheData)(commissionCacheData)).Reward)).Difficulty;
							goto IL_00ac;
						case 18:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_041c;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0466;
						case 2:
							if (isMatchCommission)
							{
								num2 = 5;
								continue;
							}
							goto IL_00c4;
						case 15:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							break;
						case 5:
							if (ScenarioComponentSystem.HasCommissionOccupied((ScenarioComponent)(self), (scriptID)))
							{
								num2 = 1;
								continue;
							}
							goto IL_00c4;
						case 20:
							if (((CommissionAgainLineup)(againLineup)).ScriptId == scriptID)
							{
								num2 = 10;
								continue;
							}
							goto IL_0220;
						case 13:
							eTTask = ((ETTask)(((ScenarioComponent)(self)).SetStartupScriptWithCache((scriptID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0642;
						case 8:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 21:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0466:
							num2 = 0;
							continue;
							IL_00c4:
							num2 = 16;
							continue;
							IL_0642:
							num2 = 21;
							continue;
							IL_01db:
							num2 = 8;
							continue;
							IL_041c:
							num2 = 15;
							continue;
							IL_00ac:
							num2 = 22;
							continue;
							IL_0220:
							num2 = 2;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ApplyStartupCache>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent self;

			public ScenarioStartupCacheData cache;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 0);
					ETTask eTTask = default;
					List<ETTask> list = default;
					ScenarioStartupCacheData scenarioStartupCacheData = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0091;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 16;
								continue;
							}
							goto IL_03a0;
						default:
							((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).Difficulty = (((ScenarioStartupCacheData)(cache)).Difficulty);
							scenarioStartupCacheData = ScenarioComponentSystem.CopyCacheWithoutOccupied((ScenarioComponent)(self), (ScenarioStartupCacheData)(cache));
							list = new List<ETTask>();
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_02f2;
						case 15:
							list.Add(ScenarioComponentSystem.RestoreMemoryCards((ScenarioComponent)(self), (ScenarioStartupCacheData)(scenarioStartupCacheData)));
							goto IL_00a3;
						case 6:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_011d;
						case 3:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 8;
								continue;
							}
							goto IL_02f2;
						case 4:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_00a3;
						case 2:
							list.Add(ScenarioComponentSystem.RestoreAssistCards((ScenarioComponent)(self), (ScenarioStartupCacheData)(scenarioStartupCacheData)));
							goto IL_011d;
						case 16:
							list.Add(ScenarioComponentSystem.RestoreChessBag((ScenarioComponent)(self), (((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID), (List<int>)(((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs)));
							goto IL_03a0;
						case 11:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 18;
								continue;
							}
							goto IL_03a0;
						case 14:
							((ETTask)(eTTask)).GetResult();
							goto IL_01db;
						case 18:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_03a0;
						case 8:
							list.Add(ScenarioComponentSystem.RestoreCharacters((ScenarioComponent)(self), (ScenarioStartupCacheData)(scenarioStartupCacheData)));
							goto IL_02f2;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0091;
						case 1:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs.Count > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_011d;
						case 5:
							if (list.Count > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_01db;
						case 17:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs.Count > 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_00a3;
						case 10:
							{
								Log.LogInfo((string)("[Scenario] 已回填剧本 {0} 的缓存配置"), (((ScenarioStartupCacheData)(cache)).ScriptID));
								break;
							}
							IL_00a3:
							num2 = 11;
							continue;
							IL_02f2:
							num2 = 4;
							continue;
							IL_01db:
							num2 = 10;
							continue;
							IL_0091:
							num2 = 14;
							continue;
							IL_03a0:
							num2 = 6;
							continue;
							IL_011d:
							num2 = 5;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureCommissionReward>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommissionSettlementPreviewReward commissionSettlementPreviewReward;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask<bool> eTTask = default;
					CommissionSettlementPreviewReward commissionSettlementPreviewReward2 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 2 : 5);
							continue;
						case 6:
							commissionSettlementPreviewReward = null;
							break;
						default:
							num2 = ((scriptID == 0) ? 6 : 4);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							commissionSettlementPreviewReward = commissionSettlementPreviewReward2;
							break;
						case 5:
							commissionSettlementPreviewReward = null;
							break;
						case 4:
							commissionSettlementPreviewReward2 = ((ScenarioComponent)(self)).GetCommissionReward((scriptID));
							num2 = ((commissionSettlementPreviewReward2 != null) ? 9 : 8);
							continue;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ed;
						case 8:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(self)).RequestCultivateCommissionQuery((scriptID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00ed;
						case 2:
							{
								commissionSettlementPreviewReward = ((ScenarioComponent)(self)).GetCommissionReward((scriptID));
								break;
							}
							IL_00ed:
							num2 = 7;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureScriptDataAsync>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool force;

			public ScenarioComponent self;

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
					int num2 = ((num == 0) ? 5 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (!force)
							{
								num2 = 3;
								continue;
							}
							goto IL_0101;
						case 3:
							if (self.CycleScripts != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0101;
						case 5:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0055;
						case 4:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 2:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(self)).RequestCultivateScriptInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0055;
						case 6:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0055:
							num2 = 6;
							continue;
							IL_0101:
							num2 = 2;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[CompilerGenerated]
		private sealed class <GetCycleScripts>d__32 : IEnumerable<CultivationCycleScriptDetailData>, IEnumerable, IEnumerator<CultivationCycleScriptDetailData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCycleScriptDetailData <>2__current;

			private int <>l__initialThreadId;

			private ScenarioComponent self;

			public ScenarioComponent <>3__self;

			private Func<CultivationCycleScriptDetailData, bool> predicate;

			public Func<CultivationCycleScriptDetailData, bool> <>3__predicate;

			private List<CultivationCycleScriptDetailData>.Enumerator <>7__wrap1;

			CultivationCycleScriptDetailData IEnumerator<CultivationCycleScriptDetailData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetCycleScripts>d__32(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 0:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((ScenarioComponentSystem.<GetCycleScripts>d__32)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 8;
					CultivationCycleScriptDetailData current = default;
					List<CultivationCycleScriptDetailData> cycleScripts = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 0;
								break;
							}
							goto IL_0147;
						case 6:
							Log.LogInfo((string)("[Cultivation] 养成入口循环本列表为空"));
							return (byte)(0) != 0;
						case 3:
							<>7__wrap1 = cycleScripts.GetEnumerator();
							<>1__state = -3;
							goto IL_00b0;
						case 9:
							<>1__state = -1;
							cycleScripts = self.CycleScripts;
							num = ((cycleScripts == null) ? 6 : 3);
							break;
						case 7:
							<>1__state = -3;
							goto IL_00b0;
						case 0:
							if (!predicate(current))
							{
								goto IL_00b0;
							}
							goto IL_0147;
						case 11:
							num = ((num2 == (1)) ? 7 : 10);
							break;
						case 4:
							num = (<>7__wrap1.MoveNext() ? 2 : 1);
							break;
						case 5:
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 9 : 11);
							break;
						case 10:
							return (byte)(0) != 0;
						case 1:
							{
								((ScenarioComponentSystem.<GetCycleScripts>d__32)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0147:
							num = 5;
							break;
							IL_00b0:
							num = 4;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationCycleScriptDetailData> IEnumerable<CultivationCycleScriptDetailData>.GetEnumerator()
			{
				<GetCycleScripts>d__32 obj = default;
								goto __obf_state_141_default;
				__obf_state_141_3:
					obj = new <GetCycleScripts>d__32(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_004e;
				__obf_state_141_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_141_2;
					}
					goto IL_0046;
				__obf_state_141_2:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_004e;
				__obf_state_141_default:
					if (<>1__state == -2)
					{
						goto __obf_state_141_0;
					}
					goto IL_0046;
				__obf_state_141_4:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_004e:
					goto __obf_state_141_4;
				IL_0046:
					goto __obf_state_141_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCycleScriptDetailData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetStoryScripts>d__38 : IEnumerable<CultivationStoryScriptDetailData>, IEnumerable, IEnumerator<CultivationStoryScriptDetailData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationStoryScriptDetailData <>2__current;

			private int <>l__initialThreadId;

			private ScenarioComponent self;

			public ScenarioComponent <>3__self;

			private Func<CultivationStoryScriptDetailData, bool> predicate;

			public Func<CultivationStoryScriptDetailData, bool> <>3__predicate;

			private List<CultivationStoryScriptDetailData>.Enumerator <>7__wrap1;

			CultivationStoryScriptDetailData IEnumerator<CultivationStoryScriptDetailData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetStoryScripts>d__38(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							goto IL_0051;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0051;
						}
						IL_0051:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((ScenarioComponentSystem.<GetStoryScripts>d__38)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 7;
					List<CultivationStoryScriptDetailData> storyScripts = default;
					CultivationStoryScriptDetailData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							<>1__state = -1;
							storyScripts = self.StoryScripts;
							num = ((storyScripts == null) ? 4 : 6);
							break;
						case 6:
							<>7__wrap1 = storyScripts.GetEnumerator();
							<>1__state = -3;
							goto IL_0123;
						case 8:
							<>1__state = -3;
							goto IL_0123;
						case 10:
							if (predicate(current))
							{
								goto IL_0093;
							}
							goto IL_0123;
						case 0:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 1:
							num = (<>7__wrap1.MoveNext() ? 11 : 5);
							break;
						case 9:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 3 : 2);
							break;
						case 4:
							Log.LogInfo((string)("[Cultivation] 养成入口剧情本列表为空"));
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 2:
							num = ((num2 != (1)) ? 9 : 8);
							break;
						case 11:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 10;
								break;
							}
							goto IL_0093;
						case 5:
							{
								((ScenarioComponentSystem.<GetStoryScripts>d__38)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0093:
							num = 0;
							break;
							IL_0123:
							num = 1;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationStoryScriptDetailData> IEnumerable<CultivationStoryScriptDetailData>.GetEnumerator()
			{
				<GetStoryScripts>d__38 obj = default;
								goto __obf_state_142_default;
				__obf_state_142_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_142_3;
					}
					goto IL_0084;
				__obf_state_142_4:
					<>1__state = 0;
					obj = this;
					goto IL_0050;
				__obf_state_142_3:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_142_4;
					}
					goto IL_0084;
				__obf_state_142_0:
					obj = new <GetStoryScripts>d__38(0);
					goto IL_0050;
				__obf_state_142_1:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0084:
					goto __obf_state_142_0;
				IL_0050:
					goto __obf_state_142_1;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationStoryScriptDetailData>)(this)).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCommissionCancel>d__105 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 6 : 2);
					ETTask<NetworkResult<ZoneCultivateCommissionCancelResp>> eTTask = default;
					NetworkResult<ZoneCultivateCommissionCancelResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
						{
							ZoneCultivateCommissionCancelReq zoneCultivateCommissionCancelReq = new ZoneCultivateCommissionCancelReq();
							((ZoneCultivateCommissionCancelReq)(zoneCultivateCommissionCancelReq)).ScriptId = (scriptID);
							ZoneCultivateCommissionCancelReq zoneCultivateCommissionCancelReq2 = zoneCultivateCommissionCancelReq;
							<log>5__2 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388579));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}"), (scriptID));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCommissionCancelResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCommissionCancelResp>(((uint)(51388579)), (IMsg)(zoneCultivateCommissionCancelReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCommissionCancelResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0222;
						}
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCommissionCancelResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCommissionCancelResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0222;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCommissionCancelResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateCommissionCancelResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 3 : 4);
							continue;
						default:
							num2 = ((scriptID == 0) ? 0 : 7);
							continue;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ScenarioComponentSystem.ClearCommissionLocal((ScenarioComponent)(self), (scriptID));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0222:
							num2 = 5;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCommissionClaim>d__106 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 2 : 5);
					ETTask<NetworkResult<ZoneCultivateCommissionClaimResp>> eTTask = default;
					NetworkResult<ZoneCultivateCommissionClaimResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCommissionClaimResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							ZoneCultivateCommissionClaimReq zoneCultivateCommissionClaimReq = new ZoneCultivateCommissionClaimReq();
							((ZoneCultivateCommissionClaimReq)(zoneCultivateCommissionClaimReq)).ScriptId = (scriptID);
							ZoneCultivateCommissionClaimReq zoneCultivateCommissionClaimReq2 = zoneCultivateCommissionClaimReq;
							<log>5__2 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388578));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}"), (scriptID));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCommissionClaimResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCommissionClaimResp>(((uint)51388578), (IMsg)(zoneCultivateCommissionClaimReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCommissionClaimResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01c4;
						}
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 7:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCommissionClaimResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateCommissionClaimResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 6 : 3);
							continue;
						default:
							num2 = ((scriptID != 0) ? 1 : 7);
							continue;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCommissionClaimResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c4;
						case 6:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ScenarioComponentSystem.SyncFromCommissionItem((ScenarioComponent)(self), (ZoneCultivateCommissionItem)(((ZoneCultivateCommissionClaimResp)(((NetworkResult<ZoneCultivateCommissionClaimResp>*)((nint)(&networkResult)))->Data)).CommissionItem));
								flag = (byte)(1) != 0;
								break;
							}
							IL_01c4:
							num2 = 0;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCommissionConfirm>d__107 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public List<CultivateInheritResultData> inheritResult;

			public ScenarioComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num == 0) ? 5 : 3);
					int num4 = default;
					ZoneCultivateCommissionConfirmReq zoneCultivateCommissionConfirmReq = default;
					ETTask<NetworkResult<ZoneCultivateCommissionConfirmResp>> eTTask = default;
					int num3 = default;
					CultivateInheritResultData cultivateInheritResultData = default;
					ZoneCultivateSaveChessCardInfoMsg zoneCultivateSaveChessCardInfoMsg = default;
					NetworkResult<ZoneCultivateCommissionConfirmResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							num4 = 0;
							goto IL_008b;
						case 14:
						{
							ZoneCultivateCommissionConfirmReq zoneCultivateCommissionConfirmReq2 = new ZoneCultivateCommissionConfirmReq();
							((ZoneCultivateCommissionConfirmReq)(zoneCultivateCommissionConfirmReq2)).ScriptId = (scriptID);
							zoneCultivateCommissionConfirmReq = zoneCultivateCommissionConfirmReq2;
							if (inheritResult != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_03d5;
						}
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCommissionConfirmResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							flag = (byte)(0) != 0;
							break;
						case 7:
							if (num3 < cultivateInheritResultData.ChessResults.Count)
							{
								num2 = 13;
								continue;
							}
							goto IL_0318;
						case 9:
							<log>5__2 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388580));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}"), (scriptID));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCommissionConfirmResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCommissionConfirmResp>(((uint)51388580), (IMsg)(zoneCultivateCommissionConfirmReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCommissionConfirmResp>>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0383;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCommissionConfirmResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0383;
						case 4:
							cultivateInheritResultData = inheritResult[num4];
							zoneCultivateSaveChessCardInfoMsg = new ZoneCultivateSaveChessCardInfoMsg();
							((ZoneCultivateSaveChessCardInfoMsg)(zoneCultivateSaveChessCardInfoMsg)).ChessBagId = (cultivateInheritResultData.BagID);
							if (cultivateInheritResultData.ChessResults != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0318;
						case 13:
						{
							RepeatedField<ZoneCultivateSaveChessCardDetailMsg> repeatedField = ((ZoneCultivateSaveChessCardInfoMsg)(zoneCultivateSaveChessCardInfoMsg)).ChessDetailList;
							ZoneCultivateSaveChessCardDetailMsg zoneCultivateSaveChessCardDetailMsg = new ZoneCultivateSaveChessCardDetailMsg();
							((ZoneCultivateSaveChessCardDetailMsg)(zoneCultivateSaveChessCardDetailMsg)).ChessId = (cultivateInheritResultData.ChessResults[num3].ChessID);
							((ZoneCultivateSaveChessCardDetailMsg)(zoneCultivateSaveChessCardDetailMsg)).Level = (cultivateInheritResultData.ChessResults[num3].Level);
							((RepeatedField<ZoneCultivateSaveChessCardDetailMsg>)(repeatedField)).Add((ZoneCultivateSaveChessCardDetailMsg)(zoneCultivateSaveChessCardDetailMsg));
							num3 = ExprUtility.Add((num3), (1));
							goto IL_03c9;
						}
						case 11:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						default:
							num2 = ((scriptID == 0) ? 2 : 14);
							continue;
						case 6:
							if (num4 < inheritResult.Count)
							{
								num2 = 4;
								continue;
							}
							goto IL_03d5;
						case 12:
							((RepeatedField<ZoneCultivateSaveChessCardInfoMsg>)(((ZoneCultivateCommissionConfirmReq)(zoneCultivateCommissionConfirmReq)).SaveInfoList)).Add((ZoneCultivateSaveChessCardInfoMsg)(zoneCultivateSaveChessCardInfoMsg));
							num4 += 1;
							goto IL_008b;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCommissionConfirmResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateCommissionConfirmResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 11 : 10);
							continue;
						case 1:
							num3 = 0;
							goto IL_03c9;
						case 10:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								ScenarioComponentSystem.ClearCommissionLocal((ScenarioComponent)(self), (scriptID));
								((ScenarioComponent)(self)).RemoveClaimableCommissionScript((scriptID));
								((ScenarioComponent)(self)).ClearCommissionRedPoint((scriptID));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0318:
							num2 = 12;
							continue;
							IL_03c9:
							num2 = 7;
							continue;
							IL_008b:
							num2 = 6;
							continue;
							IL_03d5:
							num2 = 9;
							continue;
							IL_0383:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCommissionQuery>d__108 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							List<int> list = new List<int> { scriptID };
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(self)).RequestCultivateCommissionQuery((List<int>)(list)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_005b;
						}
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005b;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_005b:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCommissionQuery>d__109 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<int> scriptIds;

			public ScenarioComponent self;

			private bool <queryAll>5__2;

			private NetLogContext <log>5__3;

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
					int num2 = ((num == 0) ? 20 : 21);
					ref <RequestCultivateCommissionQuery>d__109 reference2 = default;
					NetworkResult<ZoneCultivateCommissionQueryResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateCommissionQueryResp>> eTTask = default;
					HashSet<int> hashSet = default;
					ZoneCultivateCommissionItem zoneCultivateCommissionItem = default;
					ref <RequestCultivateCommissionQuery>d__109 reference3 = default;
					int num7 = default;
					int num5 = default;
					ZoneCultivateCommissionQueryReq zoneCultivateCommissionQueryReq = default;
					int num4 = default;
					List<int> list = default;
					KeyValuePair<int, CommissionCacheData> current = default;
					int num6 = default;
					while (true)
					{
						ref <RequestCultivateCommissionQuery>d__109 reference;
						int num3;
						switch (num2)
						{
						case 0:
							reference = ref reference2;
							num3 = ((scriptIds.Count == 0) ? 1 : 0);
							break;
						case 12:
							if (((ZoneCultivateCommissionQueryResp)(((NetworkResult<ZoneCultivateCommissionQueryResp>*)((nint)(&networkResult)))->Data)).CommissionList != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0237;
						case 20:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCommissionQueryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02af;
						case 5:
							if (<queryAll>5__2)
							{
								num2 = 1;
								continue;
							}
							goto IL_06be;
						case 8:
							reference = ref reference2;
							num3 = 1;
							break;
						case 14:
							((HashSet<int>)(hashSet)).Add((((ZoneCultivateCommissionItem)(zoneCultivateCommissionItem)).ScriptId));
							ScenarioComponentSystem.SyncFromCommissionItem((ScenarioComponent)(self), (ZoneCultivateCommissionItem)(zoneCultivateCommissionItem));
							goto IL_019b;
						case 6:
							reference3.<queryAll>5__2 = (byte)num7 != 0;
							if (!<queryAll>5__2)
							{
								num2 = 2;
								continue;
							}
							goto IL_011e;
						case 13:
							flag = (byte)(1) != 0;
							goto end_IL_0030;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCommissionQueryResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateCommissionQueryResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 12 : 11);
							continue;
						case 17:
							if (num5 >= scriptIds.Count)
							{
								goto IL_011e;
							}
							num2 = 22;
							continue;
						default:
							zoneCultivateCommissionQueryReq = new ZoneCultivateCommissionQueryReq();
							if (scriptIds != null)
							{
								reference2 = ref this;
								num2 = 0;
							}
							else
							{
								reference2 = ref this;
								num2 = 8;
							}
							continue;
						case 10:
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_021f;
						case 1:
							if (((ScenarioCommissionData)(self.CommissionData)).CacheData != null)
							{
								num2 = 19;
								continue;
							}
							goto IL_06be;
						case 2:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_022b;
						case 7:
							if (((RepeatedField<ZoneCultivateCommissionItem>)(((ZoneCultivateCommissionQueryResp)(((NetworkResult<ZoneCultivateCommissionQueryResp>*)((nint)(&networkResult)))->Data)).CommissionList)).Count == 0)
							{
								goto IL_0237;
							}
							num2 = 16;
							continue;
						case 11:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						case 15:
							<log>5__3 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388577));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->RequestStart((string)("QueryAll={0}, Count={1}"), ((<queryAll>5__2 ? ((byte)1) : ((byte)0))) != 0, (((RepeatedField<int>)(((ZoneCultivateCommissionQueryReq)(zoneCultivateCommissionQueryReq)).ScriptIdList)).Count));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCommissionQueryResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCommissionQueryResp>(((uint)51388577), (IMsg)(zoneCultivateCommissionQueryReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCommissionQueryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02af;
						case 4:
							num2 = ((num4 < ((RepeatedField<ZoneCultivateCommissionItem>)(((ZoneCultivateCommissionQueryResp)(((NetworkResult<ZoneCultivateCommissionQueryResp>*)((nint)(&networkResult)))->Data)).CommissionList)).Count) ? 18 : 5);
							continue;
						case 16:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__3)))->ReceiveSuccess((string)("Count={0}"), (((RepeatedField<ZoneCultivateCommissionItem>)(((ZoneCultivateCommissionQueryResp)(((NetworkResult<ZoneCultivateCommissionQueryResp>*)((nint)(&networkResult)))->Data)).CommissionList)).Count));
							hashSet = new HashSet<int>();
							num4 = 0;
							goto IL_021f;
						case 22:
							((RepeatedField<int>)(((ZoneCultivateCommissionQueryReq)(zoneCultivateCommissionQueryReq)).ScriptIdList)).Add((scriptIds[num5]));
							num5 = ExprUtility.Add((num5), (1));
							goto IL_022b;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCommissionQueryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							zoneCultivateCommissionItem = ((RepeatedField<ZoneCultivateCommissionItem>)(((ZoneCultivateCommissionQueryResp)(((NetworkResult<ZoneCultivateCommissionQueryResp>*)((nint)(&networkResult)))->Data)).CommissionList))[(num4)];
							if (zoneCultivateCommissionItem != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_019b;
						case 19:
							{
								list = new List<int>();
								Dictionary<int, CommissionCacheData>.Enumerator enumerator = ((ScenarioCommissionData)(self.CommissionData)).CacheData.GetEnumerator();
								try
								{
									while (true)
									{
										IL_05d5:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (!((HashSet<int>)(hashSet)).Contains((current.Key)))
												{
													num2 = 2;
													continue;
												}
												break;
											case 2:
												list.Add(current.Key);
												break;
											case 0:
												if (enumerator.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_057c;
											}
											goto IL_05d5;
											continue;
											end_IL_057c:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_062b;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_062b:
										num2 = 1;
									}
								}
								num2 = 1;
								goto IL_063c;
							}
							IL_011e:
							num2 = 15;
							continue;
							IL_019b:
							num2 = 10;
							continue;
							IL_022b:
							num2 = 17;
							continue;
							IL_0237:
							num2 = 13;
							continue;
							IL_021f:
							num2 = 4;
							continue;
							IL_06be:
							num2 = 2;
							goto IL_063c;
							IL_063c:
							while (true)
							{
								switch (num2)
								{
								default:
									num6 = 0;
									goto IL_0676;
								case 3:
									((ScenarioCommissionData)(self.CommissionData)).CacheData.Remove(list[num6]);
									num6 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_0676;
								case 0:
									if (num6 < list.Count)
									{
										num2 = 3;
										continue;
									}
									break;
								case 2:
									{
										flag = (byte)(1) != 0;
										goto end_IL_063c;
									}
									IL_0676:
									num2 = 0;
									continue;
								}
								goto IL_06be;
								continue;
								end_IL_063c:
								break;
							}
							goto end_IL_0030;
							IL_02af:
							num2 = 3;
							continue;
						}
						num7 = num3;
						reference3 = ref reference;
						num2 = 6;
						continue;
						end_IL_0030:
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
					<log>5__3 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__3 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateCommissionStart>d__104 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ScenarioComponent self;

			private CultivationStartupData <data>5__2;

			private int <difficulty>5__3;

			private List<int> <characterIds>5__4;

			private List<int> <memoryCardIds>5__5;

			private List<int> <assistCardIds>5__6;

			private List<int> <chessCardIds>5__7;

			private int <chessBagId>5__8;

			private NetLogContext <log>5__9;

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
					int num2 = ((num != 0) ? 14 : 31);
					ETTask<NetworkResult<ZoneCultivateCommissionStartResp>> eTTask = default;
					ZoneCultivateCommissionStartReq zoneCultivateCommissionStartReq2 = default;
					int num9 = default;
					int num7 = default;
					ReflectionBagCardData reflectionBagCardData = default;
					int num3 = default;
					int num6 = default;
					int num4 = default;
					int num8 = default;
					NetworkResult<ZoneCultivateCommissionStartResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 31:
							eTTask = (ETTask<NetworkResult<ZoneCultivateCommissionStartResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b9;
						case 0:
						{
							<difficulty>5__3 = ((CultivationStartupData)(<data>5__2)).Difficulty;
							ZoneCultivateCommissionStartReq zoneCultivateCommissionStartReq = new ZoneCultivateCommissionStartReq();
							((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq)).ScriptId = (((CultivationStartupData)(<data>5__2)).ScriptID);
							((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq)).Difficulty = (<difficulty>5__3);
							zoneCultivateCommissionStartReq2 = zoneCultivateCommissionStartReq;
							<characterIds>5__4 = new List<int>();
							if (((CultivationStartupData)(<data>5__2)).Characters != null)
							{
								num2 = 30;
								continue;
							}
							goto IL_00ea;
						}
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateCommissionStartResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							<log>5__9 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388576));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__9)))->RequestStart((string)("ScriptId={0}, Difficulty={1}"), (((CultivationStartupData)(<data>5__2)).ScriptID), (<difficulty>5__3));
							eTTask = ((ETTask<NetworkResult<ZoneCultivateCommissionStartResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateCommissionStartResp>(((uint)51388576), (IMsg)(zoneCultivateCommissionStartReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateCommissionStartResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02b9;
						case 24:
							((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq2)).ChessBagId = (<chessBagId>5__8);
							num9 = 0;
							goto IL_05dd;
						case 21:
							<chessBagId>5__8 = ((CultivationStartupData)(<data>5__2)).ChessBagID;
							goto IL_00f6;
						case 30:
							num7 = ((CultivationStartupData)(<data>5__2)).Characters.Count;
							if (num7 > TeamEntity.MaxMemberCnt)
							{
								num7 = TeamEntity.MaxMemberCnt;
							}
							num2 = 8;
							continue;
						case 19:
							reflectionBagCardData = ((CultivationStartupData)(<data>5__2)).ChessCards[num3];
							if (reflectionBagCardData != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0102;
						case 3:
							num3 += 1;
							goto IL_06bc;
						case 1:
							if (((CultivationStartupData)(<data>5__2)).ScriptID == 0)
							{
								goto IL_04aa;
							}
							num2 = 0;
							continue;
						case 33:
							num6 = 0;
							goto IL_06a5;
						case 12:
							((RepeatedField<int>)(((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq2)).ChessCardIdList)).Add((<chessCardIds>5__7[num9]));
							num9 = ExprUtility.Add((num9), (ExprUtility.Xor((-2097817526), (-2097817525))));
							goto IL_05dd;
						case 6:
							<chessCardIds>5__7.Add(reflectionBagCardData.ChessID);
							goto IL_0102;
						case 8:
							num4 = 0;
							goto IL_07e3;
						case 28:
							<assistCardIds>5__6 = new List<int>();
							if (((CultivationStartupData)(<data>5__2)).AssistCards != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_0628;
						case 18:
							<chessCardIds>5__7 = new List<int>();
							if (((CultivationStartupData)(<data>5__2)).ChessCards != null)
							{
								num2 = 27;
								continue;
							}
							goto IL_0343;
						case 16:
							if (num8 < ((CultivationStartupData)(<data>5__2)).AssistCards.Count)
							{
								num2 = 32;
								continue;
							}
							goto IL_0628;
						case 10:
							<chessBagId>5__8 = -1;
							if (<chessCardIds>5__7.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 21;
								continue;
							}
							goto IL_00f6;
						case 13:
							<memoryCardIds>5__5 = new List<int>();
							if (((CultivationStartupData)(<data>5__2)).MemoryCards != null)
							{
								num2 = 33;
								continue;
							}
							goto IL_047a;
						case 32:
						{
							int id = ((CultivationStartupData)(<data>5__2)).AssistCards[num8].id;
							((RepeatedField<int>)(((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq2)).AssistCardIdList)).Add((id));
							<assistCardIds>5__6.Add(id);
							num8 = ExprUtility.Add((num8), (1));
							goto IL_07ef;
						}
						case 23:
							num2 = ((num9 >= <chessCardIds>5__7.Count) ? 2 : 12);
							continue;
						case 29:
							if (num6 < ((CultivationStartupData)(<data>5__2)).MemoryCards.Count)
							{
								num2 = 22;
								continue;
							}
							goto IL_047a;
						case 17:
							num8 = 0;
							goto IL_07ef;
						default:
							<data>5__2 = ((ScenarioComponent)(self)).GetStartupData();
							if (<data>5__2 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_04aa;
						case 26:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__9)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 25:
							if (num4 < num7)
							{
								num2 = 7;
								continue;
							}
							goto IL_00ea;
						case 27:
							num3 = 0;
							goto IL_06bc;
						case 22:
						{
							int num5 = ((MemoryCardBriefData)(((CultivationStartupData)(<data>5__2)).MemoryCards[num6])).CardID;
							((RepeatedField<int>)(((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq2)).MemoryCardIdList)).Add((num5));
							<memoryCardIds>5__5.Add(num5);
							num6 += 1;
							goto IL_06a5;
						}
						case 11:
							flag = (byte)(0) != 0;
							break;
						case 7:
						{
							int iP = (int)((CultivationStartupData)(<data>5__2)).Characters[num4].IP;
							((RepeatedField<int>)(((ZoneCultivateCommissionStartReq)(zoneCultivateCommissionStartReq2)).CharacterIpIdList)).Add((iP));
							<characterIds>5__4.Add(iP);
							num4 = ExprUtility.Add((num4), (1));
							goto IL_07e3;
						}
						case 15:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateCommissionStartResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateCommissionStartResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 26 : 20);
							continue;
						case 4:
							if (reflectionBagCardData.ChessID > 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_0102;
						case 5:
							if (num3 < ((CultivationStartupData)(<data>5__2)).ChessCards.Count)
							{
								num2 = 19;
								continue;
							}
							goto IL_0343;
						case 20:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__9)))->ReceiveSuccess();
								((ScenarioComponent)(self)).SaveCommissionStartupToCache((((CultivationStartupData)(<data>5__2)).ScriptID), (<chessBagId>5__8), (<difficulty>5__3), (List<int>)(<memoryCardIds>5__5), (List<int>)(<characterIds>5__4), (List<int>)(<chessCardIds>5__7), (List<int>)(<assistCardIds>5__6));
								((ScenarioComponent)(self)).SetMatchCommission((((byte)(0))) != 0);
								ScenarioComponentSystem.SyncFromCommissionItem((ScenarioComponent)(self), (ZoneCultivateCommissionItem)(((ZoneCultivateCommissionStartResp)(((NetworkResult<ZoneCultivateCommissionStartResp>*)((nint)(&networkResult)))->Data)).CommissionItem));
								flag = (byte)(1) != 0;
								break;
							}
							IL_06bc:
							num2 = 5;
							continue;
							IL_0102:
							num2 = 3;
							continue;
							IL_00ea:
							num2 = 13;
							continue;
							IL_02b9:
							num2 = 15;
							continue;
							IL_07ef:
							num2 = 16;
							continue;
							IL_00f6:
							num2 = 24;
							continue;
							IL_047a:
							num2 = 28;
							continue;
							IL_05dd:
							num2 = 23;
							continue;
							IL_0343:
							num2 = 10;
							continue;
							IL_0628:
							num2 = 18;
							continue;
							IL_07e3:
							num2 = 25;
							continue;
							IL_06a5:
							num2 = 29;
							continue;
							IL_04aa:
							num2 = 11;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<data>5__2 = null;
					<characterIds>5__4 = null;
					<memoryCardIds>5__5 = null;
					<assistCardIds>5__6 = null;
					<chessCardIds>5__7 = null;
					<log>5__9 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<data>5__2 = null;
				<characterIds>5__4 = null;
				<memoryCardIds>5__5 = null;
				<assistCardIds>5__6 = null;
				<chessCardIds>5__7 = null;
				<log>5__9 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptInfo>d__88 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ScenarioComponent self;

			private List<ETTask<bool>> <waiters>5__2;

			private bool <success>5__3;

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
					int num2 = ((num != 0) ? 2 : 6);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016b;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							<waiters>5__2 = new List<ETTask<bool>>();
							self.ScriptInfoReqWaiters = <waiters>5__2;
							<success>5__3 = (byte)(0) != 0;
							break;
						case 5:
						{
							ETTask<bool> eTTask2 = ETTask<bool>.Create((((byte)(0))) != 0);
							<waiters>5__2.Add(eTTask2);
							eTTask = ((ETTask<bool>)(eTTask2)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_016b;
						}
						case 1:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							goto end_IL_0030;
						case 3:
							{
								<waiters>5__2 = self.ScriptInfoReqWaiters;
								num2 = ((<waiters>5__2 != null) ? 5 : 4);
								continue;
							}
							IL_016b:
							num2 = 1;
							continue;
						}
						try
						{
							num2 = 2;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num == (1)) ? 0 : 1);
									continue;
								case 4:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = ((ETTask<bool>)(ScenarioComponentSystem.RequestCultivateScriptInfoSend((ScenarioComponent)(self)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 4;
										continue;
									}
									goto IL_01fa;
								case 0:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_01fa;
								case 3:
									{
										bool flag2 = ((ETTask<bool>)(eTTask)).GetResult();
										<success>5__3 = flag2;
										break;
									}
									IL_01fa:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_02d4;
									}
									break;
								case 0:
									self.ScriptInfoReqWaiters = null;
									ScenarioComponentSystem.BroadcastScriptInfoResult((List<ETTask<bool>>)(<waiters>5__2), ((<success>5__3 ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								break;
								IL_02d4:
								num2 = 0;
							}
						}
						flag = 0 switch
						{
							_ => <success>5__3, 
						};
						break;
						continue;
						end_IL_0030:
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
					<waiters>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<waiters>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptInfoSend>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ScenarioComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 4 : 11);
					ScenarioComponent scenarioComponent3 = default;
					ZoneCultivateScriptInfoMsg zoneCultivateScriptInfoMsg3 = default;
					NetworkResult<ZoneCultivateScriptInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateScriptInfoResp>> eTTask = default;
					ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp2 = default;
					ScenarioComponent scenarioComponent5 = default;
					ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp3 = default;
					object obj4 = default;
					ZoneCultivateScriptInfoMsg zoneCultivateScriptInfoMsg2 = default;
					ScenarioComponent scenarioComponent = default;
					object obj = default;
					while (true)
					{
						ScenarioComponent scenarioComponent2;
						object obj2;
						object obj3;
						switch (num2)
						{
						case 17:
							scenarioComponent2 = scenarioComponent3;
							obj2 = ((ZoneCultivateScriptInfoMsg)(zoneCultivateScriptInfoMsg3)).ScriptPreviewList;
							goto IL_0387;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateScriptInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 3 : 0);
							continue;
						case 3:
						{
							ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp = ((NetworkResult<ZoneCultivateScriptInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateScriptInfoResp == null)
							{
								zoneCultivateScriptInfoResp2 = zoneCultivateScriptInfoResp;
								num2 = 10;
							}
							else
							{
								zoneCultivateScriptInfoResp2 = zoneCultivateScriptInfoResp;
								num2 = 13;
							}
							continue;
						}
						case 9:
						{
							ScenarioComponent scenarioComponent4 = scenarioComponent5;
							ZoneCultivateScriptInfoMsg zoneCultivateScriptInfoMsg4 = ((ZoneCultivateScriptInfoResp)(zoneCultivateScriptInfoResp3)).Info;
							if (zoneCultivateScriptInfoMsg4 == null)
							{
								zoneCultivateScriptInfoMsg3 = zoneCultivateScriptInfoMsg4;
								scenarioComponent3 = scenarioComponent4;
								num2 = 1;
							}
							else
							{
								zoneCultivateScriptInfoMsg3 = zoneCultivateScriptInfoMsg4;
								scenarioComponent3 = scenarioComponent4;
								num2 = 17;
							}
							continue;
						}
						case 16:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ScenarioComponent scenarioComponent6 = self;
							ZoneCultivateScriptInfoResp zoneCultivateScriptInfoResp4 = ((NetworkResult<ZoneCultivateScriptInfoResp>*)((nint)(&networkResult)))->Data;
							if (zoneCultivateScriptInfoResp4 == null)
							{
								zoneCultivateScriptInfoResp3 = zoneCultivateScriptInfoResp4;
								scenarioComponent5 = scenarioComponent6;
								num2 = 2;
							}
							else
							{
								zoneCultivateScriptInfoResp3 = zoneCultivateScriptInfoResp4;
								scenarioComponent5 = scenarioComponent6;
								num2 = 9;
							}
							continue;
						}
						case 6:
							num2 = ((obj4 == null) ? 5 : 16);
							continue;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 14:
							obj3 = ((ZoneCultivateScriptInfoMsg)(zoneCultivateScriptInfoMsg2)).ScriptPreviewList;
							goto IL_0339;
						case 10:
							obj3 = null;
							goto IL_0339;
						case 2:
							scenarioComponent2 = scenarioComponent5;
							obj2 = null;
							goto IL_0387;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
						{
							ZoneCultivateScriptInfoMsg zoneCultivateScriptInfoMsg = ((ZoneCultivateScriptInfoResp)(zoneCultivateScriptInfoResp2)).Info;
							if (zoneCultivateScriptInfoMsg == null)
							{
								zoneCultivateScriptInfoMsg2 = zoneCultivateScriptInfoMsg;
								num2 = 8;
							}
							else
							{
								zoneCultivateScriptInfoMsg2 = zoneCultivateScriptInfoMsg;
								num2 = 14;
							}
							continue;
						}
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388529));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneCultivateScriptInfoReq zoneCultivateScriptInfoReq = new ZoneCultivateScriptInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateScriptInfoResp>(((uint)51388529), (IMsg)(zoneCultivateScriptInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0163;
						}
						case 8:
							obj3 = null;
							goto IL_0339;
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 11:
							eTTask = (ETTask<NetworkResult<ZoneCultivateScriptInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0163;
						case 1:
							scenarioComponent2 = scenarioComponent3;
							obj2 = null;
							goto IL_0387;
						case 12:
							{
								ScenarioComponentSystem.SyncFromCultivateScriptInfo((ScenarioComponent)(scenarioComponent), (IReadOnlyList<ZoneCultivateScriptPreviewMsg>)(obj));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0163:
							num2 = 7;
							continue;
							IL_0339:
							obj4 = obj3;
							num2 = 6;
							continue;
							IL_0387:
							obj = obj2;
							scenarioComponent = scenarioComponent2;
							num2 = 12;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptSelect>d__101 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ScenarioComponent self;

			private int <scriptID>5__2;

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
					int num2 = ((num != 0) ? 5 : 2);
					ETTask<bool> eTTask = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 0:
							num4 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0);
							if (num4 != 0)
							{
								num3 = num4;
								num2 = 4;
								continue;
							}
							goto IL_01bb;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a1;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<scriptID>5__2 = ((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).ScriptID;
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(self)).RequestCultivateScriptSelect((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01a1;
						case 4:
						{
							num4 = num3;
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_LoadAudio evt_LoadAudio = new Evt_LoadAudio
							{
								storyID = <scriptID>5__2
							};
							TraceRt.ViewEnter((520526753));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_LoadAudio));
							TraceRt.ViewExit();
							goto IL_01bb;
						}
						case 1:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_01bb:
							num3 = num4;
							num2 = 1;
							continue;
							IL_01a1:
							num2 = 0;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptSelect>d__102 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationStartupData startupData;

			public ScenarioComponent self;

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
					int num2;
					if (num == 0)
					{
						num2 = 0;
						goto IL_0501;
					}
					num2 = 2;
					cfg.Cultivation.CCultivationScript cCultivationScript = default;
					List<int> list = default;
					List<int> list2 = default;
					List<int> list3 = default;
					List<int> list4 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (((CultivationStartupData)(startupData)).ScriptID == 0)
							{
								goto IL_00ce;
							}
							num2 = 5;
							continue;
						case 1:
							((cfg.Cultivation.CCultivationScript)(cCultivationScript)).TeamPresetID;
							goto IL_0126;
						case 5:
							cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((((CultivationStartupData)(startupData)).ScriptID));
							if (cCultivationScript != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_00f4;
						case 3:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0030;
						case 6:
							if (((cfg.Cultivation.CCultivationScript)(cCultivationScript)).TeamPresetID != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_00f4;
						default:
							if (startupData != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ce;
						case 7:
							if (!CultivationUtil.IsCycleScriptType((cfg.Cultivation.EScriptType)((int)((cfg.Cultivation.CCultivationScript)(cCultivationScript)).Type)))
							{
								num2 = 6;
								continue;
							}
							goto IL_00f4;
						case 8:
							CultivationUtil.GetTeamNameID((List<IPCharacterData>)(((CultivationStartupData)(startupData)).Characters), (((byte)(0))) != 0);
							goto IL_0126;
						case 0:
							{
								list = new List<int>();
								List<MemoryCardBriefData>.Enumerator enumerator = ((CultivationStartupData)(startupData)).MemoryCards.GetEnumerator();
								try
								{
									while (true)
									{
										IL_020e:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_01ca;
											}
											MemoryCardBriefData current = enumerator.Current;
											list.Add(((MemoryCardBriefData)(current)).CardID);
											goto IL_020e;
											continue;
											end_IL_01ca:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_024a;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_024a:
										num2 = 1;
									}
								}
								switch (0)
								{
								}
								list2 = new List<int>();
								List<IPCharacterData>.Enumerator enumerator2 = ((CultivationStartupData)(startupData)).Characters.GetEnumerator();
								try
								{
									while (true)
									{
										IL_02e7:
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 0:
												if (enumerator2.MoveNext())
												{
													num2 = 1;
													continue;
												}
												goto end_IL_02a7;
											}
											IPCharacterData current2 = enumerator2.Current;
											list2.Add((int)current2.IP);
											goto IL_02e7;
											continue;
											end_IL_02a7:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										case 1:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								switch (0)
								{
								}
								list3 = new List<int>();
								List<ReflectionBagCardData>.Enumerator enumerator3 = ((CultivationStartupData)(startupData)).ChessCards.GetEnumerator();
								try
								{
									while (true)
									{
										IL_03b3:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator3.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_0380;
											}
											ReflectionBagCardData current3 = enumerator3.Current;
											list3.Add(current3.ChessID);
											goto IL_03b3;
											continue;
											end_IL_0380:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 0;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_0414;
											}
											break;
										case 1:
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_0414:
										num2 = 1;
									}
								}
								switch (0)
								{
								}
								list4 = new List<int>();
								List<Item_AssistCardData>.Enumerator enumerator4 = ((CultivationStartupData)(startupData)).AssistCards.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0495:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (enumerator4.MoveNext())
												{
													num2 = 0;
													continue;
												}
												goto end_IL_0462;
											}
											Item_AssistCardData current4 = enumerator4.Current;
											list4.Add(current4.id);
											goto IL_0495;
											continue;
											end_IL_0462:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < 0)
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 1;
								break;
							}
							IL_0126:
							num2 = 0;
							continue;
							IL_00ce:
							num2 = 3;
							continue;
							IL_00f4:
							num2 = 8;
							continue;
						}
						goto IL_0501;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_0501:
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							eTTask = ((ETTask<bool>)(((ScenarioComponent)(self)).RequestCultivateScriptSelect((((CultivationStartupData)(startupData)).ScriptID), (List<int>)(list), (List<int>)(list2), (((CultivationStartupData)(startupData)).ChessBagID), (List<int>)(list3), (List<int>)(list4), (((CultivationStartupData)(startupData)).Difficulty)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_05e8;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05e8;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_05e8:
							num2 = 3;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptSelect>d__103 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

			public List<int> memoryCards;

			public int chessBagID;

			public List<int> chessCards;

			public List<int> characters;

			public List<int> assistCards;

			public int difficulty;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 7 : 1);
					NetworkResult<ZoneCultivateSelectScriptResp> networkResult = default;
					ETTask<NetworkResult<ZoneCultivateSelectScriptResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateSelectScriptResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneCultivateSelectScriptResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 3 : 0);
							continue;
						case 2:
						{
							<log>5__2 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388530));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}, SkipConsumePhysical={1}"), (scriptID), (self.SkipConsumePhysical));
							ZoneCultivateSelectScriptReq zoneCultivateSelectScriptReq = new ZoneCultivateSelectScriptReq();
							ZoneCultivateSelectScriptMsg zoneCultivateSelectScriptMsg = new ZoneCultivateSelectScriptMsg();
							((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).ScriptId = (scriptID);
							((RepeatedField<int>)(((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).MemoryCardIdList)).Add((IEnumerable<int>)(memoryCards));
							((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).ChessBagId = (chessBagID);
							((RepeatedField<int>)(((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).ChessCardIdList)).Add((IEnumerable<int>)(chessCards));
							((RepeatedField<int>)(((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).CharacterIpIdList)).Add((IEnumerable<int>)(characters));
							((RepeatedField<int>)(((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).AssistCardList)).Add((IEnumerable<int>)(assistCards));
							((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).SkipConsumePhysical = (self.SkipConsumePhysical);
							((ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg)).Difficulty = (difficulty);
							((ZoneCultivateSelectScriptReq)(zoneCultivateSelectScriptReq)).Info = (ZoneCultivateSelectScriptMsg)(zoneCultivateSelectScriptMsg);
							ZoneCultivateSelectScriptReq zoneCultivateSelectScriptReq2 = zoneCultivateSelectScriptReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateSelectScriptResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateSelectScriptResp>(((uint)51388530), (IMsg)(zoneCultivateSelectScriptReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateSelectScriptResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0203;
						}
						default:
							num2 = ((scriptID == 0) ? 6 : 2);
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateSelectScriptResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneCultivateSelectScriptResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0203;
						case 0:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((ScenarioComponent)(self)).SaveStartupDataToCache((scriptID), (chessBagID), (difficulty), (List<int>)(memoryCards), (List<int>)(characters), (List<int>)(chessCards), (List<int>)(assistCards));
							((ScenarioComponent)(self)).ClearSelectionData();
							((DungeonComponent)(((Entity)(self)).DungeonComp())).Clear((((byte)(1))) != 0);
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((226853941));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((ExprUtility.Multiply((582679335), (1946320571))));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
							TraceRt.ViewExit();
							((CultivationComponent)(((Entity)(self)).CultivationComp())).SyncFromCultivateScriptSelect((ZoneCultivateSelectScriptResp)(((NetworkResult<ZoneCultivateSelectScriptResp>*)((nint)(&networkResult)))->Data));
							flag = (byte)(1) != 0;
							break;
						}
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0203:
							num2 = 4;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCultivateScriptUnlock>d__100 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

			private NetLogContext <log>5__2;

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
					int num2 = ((num != 0) ? 2 : 5);
					ETTask<NetworkResult<ZoneCultivateUnlockScriptResp>> eTTask = default;
					NetworkResult<ZoneCultivateUnlockScriptResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ScenarioComponentSystem.UnlockScript((ScenarioComponent)(self), (scriptID));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 0:
						{
							<log>5__2 = NetLogContext.For((string)("Scenario"), (ZoneClientCmd)(51388423));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("ScriptId={0}"), (scriptID));
							ZoneCultivateUnlockScriptReq zoneCultivateUnlockScriptReq = new ZoneCultivateUnlockScriptReq();
							((ZoneCultivateUnlockScriptReq)(zoneCultivateUnlockScriptReq)).ScriptId = (scriptID);
							ZoneCultivateUnlockScriptReq zoneCultivateUnlockScriptReq2 = zoneCultivateUnlockScriptReq;
							eTTask = ((ETTask<NetworkResult<ZoneCultivateUnlockScriptResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneCultivateUnlockScriptResp>(((uint)(51388423)), (IMsg)(zoneCultivateUnlockScriptReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneCultivateUnlockScriptResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01f2;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneCultivateUnlockScriptResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((scriptID != 0) ? 0 : 4);
							continue;
						case 4:
							flag = (byte)(0) != 0;
							break;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneCultivateUnlockScriptResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f2;
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneCultivateUnlockScriptResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneCultivateUnlockScriptResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 1 : 7);
							continue;
						case 7:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_01f2:
							num2 = 6;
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreAssistCards>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent self;

			public ScenarioStartupCacheData cache;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					ETTask<NetworkResult<ZoneAssistCardInfoResp>> eTTask = default;
					NetworkResult<ZoneAssistCardInfoResp> networkResult = default;
					Item_AssistCardData item_AssistCardData = default;
					int current = default;
					Item_AssistCardData value = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneAssistCardInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0177;
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 1);
							continue;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneAssistCardInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							ZoneAssistCardInfoReq zoneAssistCardInfoReq = new ZoneAssistCardInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneAssistCardInfoResp>(((uint)(51429377)), (IMsg)(zoneAssistCardInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneAssistCardInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0177;
						}
						case 1:
							Log.LogWarning((string)("[Scenario] 拉取协助卡背包失败，跳过协助卡回填"));
							break;
						case 4:
							{
								Dictionary<int, Item_AssistCardData> dictionary = new Dictionary<int, Item_AssistCardData>();
								IEnumerator<ZoneAssistCardCardInfo> enumerator = ((ZoneAssistCardInfo)(((ZoneAssistCardInfoResp)(((NetworkResult<ZoneAssistCardInfoResp>*)((nint)(&networkResult)))->Data)).Info)).CardList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01e4:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01cd;
												}
												num2 = 2;
												continue;
											default:
												item_AssistCardData = ServerDataConverter.GetAssistCardData((ZoneAssistCardCardInfo)(enumerator.Current));
												if (item_AssistCardData != null)
												{
													num2 = 0;
													continue;
												}
												break;
											case 0:
												dictionary[item_AssistCardData.id] = item_AssistCardData;
												break;
											}
											goto IL_01e4;
											continue;
											end_IL_01cd:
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
								switch (0)
								{
								default:
								{
									List<Item_AssistCardData> list = new List<Item_AssistCardData>();
									List<int>.Enumerator enumerator2 = ((ScenarioStartupCacheData)(cache)).AssistCardIDs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0310:
											num2 = 3;
											while (true)
											{
												switch (num2)
												{
												default:
													current = enumerator2.Current;
													num2 = ((!dictionary.TryGetValue(current, out value)) ? 0 : 2);
													continue;
												case 0:
													Log.LogInfo((string)("[Scenario] 缓存协助卡 {0} 已失效，跳过"), (current));
													break;
												case 2:
													list.Add(value);
													break;
												case 3:
													if (enumerator2.MoveNext())
													{
														num2 = 1;
														continue;
													}
													goto end_IL_02c0;
												}
												goto IL_0310;
												continue;
												end_IL_02c0:
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											case 1:
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < 0)
												{
													num2 = 1;
													continue;
												}
												break;
											}
											break;
										}
									}
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_03c5;
											}
											break;
										case 0:
											((ScenarioComponent)(self)).SetStartupAssistCards((List<Item_AssistCardData>)(list));
											break;
										}
										break;
										IL_03c5:
										num2 = 0;
									}
									break;
								}
								}
								break;
							}
							IL_0177:
							num2 = 2;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreCharacters>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioStartupCacheData cache;

			public ScenarioComponent self;

			private CharacterComponent <characterComp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					int current = default;
					IPCharacterData iPCharacterData = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask = ((ETTask<bool>)(((CharacterComponent)(<characterComp>5__2)).RequestCharacterDetailInfoList((List<int>)(((ScenarioStartupCacheData)(cache)).CharacterIPs)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0184;
						default:
							if (((ScenarioStartupCacheData)(cache)).CharacterIPs == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0184;
						case 0:
							<characterComp>5__2 = ((Entity)(self)).CharacterComp();
							if (<characterComp>5__2 == null)
							{
								break;
							}
							num2 = 6;
							continue;
						case 2:
							if (((ScenarioStartupCacheData)(cache)).CharacterIPs.Count != 0)
							{
								num2 = 0;
								continue;
							}
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								List<IPCharacterData> list = new List<IPCharacterData>();
								List<int>.Enumerator enumerator = ((ScenarioStartupCacheData)(cache)).CharacterIPs.GetEnumerator();
								try
								{
									while (true)
									{
										IL_01e9:
										num2 = 2;
										while (true)
										{
											switch (num2)
											{
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01d0;
												}
												num2 = 0;
												continue;
											default:
											{
												current = enumerator.Current;
												cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)current;
												iPCharacterData = ((CharacterComponent)(<characterComp>5__2)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
												num2 = ((iPCharacterData != null) ? 3 : 1);
												continue;
											}
											case 3:
												list.Add(iPCharacterData);
												break;
											case 1:
												Log.LogInfo((string)("[Scenario] 缓存角色 {0} 未解锁或已失效，跳过"), (current));
												break;
											}
											goto IL_01e9;
											continue;
											end_IL_01d0:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												goto IL_02a0;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_02a0:
										num2 = 0;
									}
								}
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									default:
										if (list.Count > 0)
										{
											goto IL_02da;
										}
										break;
									case 1:
										((ScenarioComponent)(self)).SetStartupIPCharacters((List<IPCharacterData>)(list));
										break;
									}
									break;
									IL_02da:
									num2 = 1;
								}
								break;
							}
							IL_0184:
							num2 = 4;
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
					<characterComp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<characterComp>5__2 = null;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreChessBag>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent self;

			public int chessBagId;

			public List<int> chessCardIds;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 17 : 27);
					int num5 = default;
					int num3 = default;
					int num6 = default;
					ReflectionBagCardData reflectionBagCardData2 = default;
					ReflectionBagData reflectionBagData = default;
					NetworkResult<ZoneChessBagInfoResp> networkResult = default;
					List<ReflectionBagCardData> list = default;
					List<ReflectionBagCardData> list2 = default;
					ETTask<NetworkResult<ZoneChessBagInfoResp>> eTTask = default;
					ReflectionBagCardData reflectionBagCardData3 = default;
					cfg.Board.CChess cChess = default;
					int num4 = default;
					ReflectionBagCardData reflectionBagCardData = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							if (num5 >= chessCardIds.Count)
							{
								goto IL_01a1;
							}
							num2 = 23;
							continue;
						case 13:
							num3 += 1;
							goto IL_035a;
						case 23:
							num6 = chessCardIds[num5];
							reflectionBagCardData2 = ScenarioComponentSystem.FindChessCard((List<ReflectionBagCardData>)(reflectionBagData.ChessInfoList), (num6));
							num2 = ((reflectionBagCardData2 == null) ? 15 : 14);
							continue;
						case 3:
							if (((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info == null)
							{
								goto IL_01d3;
							}
							num2 = 18;
							continue;
						case 29:
							((ScenarioComponent)(self)).SetStartupChessBag((chessBagId), (List<ReflectionBagCardData>)(list));
							goto end_IL_0030;
						case 2:
							if (list.Count > 0)
							{
								num2 = 29;
								continue;
							}
							goto end_IL_0030;
						case 9:
							Log.LogInfo((string)("[Scenario] 心得卡背包 {0} 已失效，跳过中继空间回填"), (chessBagId));
							goto end_IL_0030;
						case 16:
							num5 += 1;
							goto IL_00ec;
						case 8:
							list2 = new List<ReflectionBagCardData>();
							num2 = ((chessCardIds == null) ? 22 : 24);
							continue;
						case 6:
							networkResult = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 0;
								continue;
							}
							goto IL_01d3;
						default:
						{
							ZoneChessBagInfoReq zoneChessBagInfoReq = new ZoneChessBagInfoReq();
							eTTask = ((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneChessBagInfoResp>(((uint)(51425281)), (IMsg)(zoneChessBagInfoReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneChessBagInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							break;
						}
						case 15:
							Log.LogInfo((string)("[Scenario] 缓存心得卡 {0} 不在背包 {1} 中，跳过"), (num6), (chessBagId));
							goto IL_022a;
						case 11:
							((ReflectionBagCardData)(reflectionBagCardData3)).SetData((cfg.Board.CChess)(cChess));
							goto IL_056e;
						case 24:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00ec;
						case 21:
							reflectionBagCardData3 = list2[num4];
							cChess = ItemHelper.GetChessCfgByItemID((reflectionBagCardData3.ChessID));
							if (cChess != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_056e;
						case 10:
							list2.Add(reflectionBagCardData);
							goto IL_0333;
						case 7:
							reflectionBagCardData = reflectionBagData.ChessInfoList[num3];
							if (reflectionBagCardData != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0333;
						case 26:
							list.Add(reflectionBagCardData3);
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_01ad;
						case 27:
							eTTask = (ETTask<NetworkResult<ZoneChessBagInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 14:
							list2.Add(reflectionBagCardData2);
							goto IL_022a;
						case 22:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_035a;
						case 4:
							num2 = ((num4 < list2.Count) ? 21 : 2);
							continue;
						case 18:
							reflectionBagData = ScenarioComponentSystem.FindChessBag((List<ReflectionBagData>)(ServerDataConverter.GetReflectionBagDataList((RepeatedField<ZoneChessBagBagInfo>)(((ZoneChessBagInfo)(((ZoneChessBagInfoResp)(((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data)).Info)).BagList), (5))), (chessBagId));
							if (reflectionBagData != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0242;
						case 0:
							if (((NetworkResult<ZoneChessBagInfoResp>*)((nint)(&networkResult)))->Data != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_01d3;
						case 5:
							if (reflectionBagCardData.ChessID > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 10;
								continue;
							}
							goto IL_0333;
						case 1:
							if (reflectionBagData.ChessInfoList != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_0242;
						case 28:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneChessBagInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 25:
							list = new List<ReflectionBagCardData>();
							num4 = 0;
							goto IL_01ad;
						case 19:
							Log.LogWarning((string)("[Scenario] 拉取心得卡背包失败，跳过中继空间回填"));
							goto end_IL_0030;
						case 20:
							{
								if (num3 < reflectionBagData.ChessInfoList.Count)
								{
									num2 = 7;
									continue;
								}
								goto IL_01a1;
							}
							IL_01a1:
							num2 = 25;
							continue;
							IL_00ec:
							num2 = 12;
							continue;
							IL_0242:
							num2 = 9;
							continue;
							IL_01ad:
							num2 = 4;
							continue;
							IL_0333:
							num2 = 13;
							continue;
							IL_01d3:
							num2 = 19;
							continue;
							IL_056e:
							num2 = 26;
							continue;
							IL_022a:
							num2 = 16;
							continue;
							IL_035a:
							num2 = 20;
							continue;
						}
						num2 = 6;
						continue;
						end_IL_0030:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreCommissionStartupFromCache>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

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
					int num2 = ((num == 0) ? 8 : 3);
					ETTask eTTask = default;
					ScenarioStartupCacheBook scenarioStartupCacheBook = default;
					LocalStorageComponent localStorageComponent = default;
					ScenarioStartupCacheData value = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							flag = (byte)(0) != 0;
							break;
						case 5:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
							if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_010e;
						case 0:
							localStorageComponent = ((Entity)(self)).LocalStorageComp();
							num2 = ((localStorageComponent != null) ? 11 : 7);
							continue;
						case 6:
							eTTask = ((ETTask)(ScenarioComponentSystem.ApplyStartupCache((ScenarioComponent)(self), (ScenarioStartupCacheData)(value)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_01ad;
						default:
							num2 = ((scriptID != 0) ? 0 : 5);
							continue;
						case 11:
							scenarioStartupCacheBook = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)(1))) != 0);
							value = null;
							if (scenarioStartupCacheBook != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_010e;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ad;
						case 10:
							flag = (byte)(0) != 0;
							break;
						case 9:
							((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries.TryGetValue(scriptID, out value);
							goto IL_010e;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_010e:
							num2 = ((value != null) ? 6 : 10);
							continue;
							IL_01ad:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreMemoryCards>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent self;

			public ScenarioStartupCacheData cache;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 3);
					ETTask<MemoryCardBriefInfoResult> eTTask = default;
					object obj = default;
					MemoryCardBriefInfoResult memoryCardBriefInfoResult = default;
					int current = default;
					MemoryCardBriefData memoryCardBriefData = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<MemoryCardBriefInfoResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask<MemoryCardBriefInfoResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0118;
						case 2:
							num2 = ((obj == null) ? 4 : 1);
							continue;
						case 4:
							Log.LogWarning((string)("[Scenario] 拉取回忆卡列表失败，跳过回忆卡回填"));
							break;
						default:
							eTTask = ((ETTask<MemoryCardBriefInfoResult>)(((MemoryCardComponent)(((Entity)(self)).MemoryCardComp())).RequestMemoryCardList((0), (ZoneMemoryCardSortType)(1), (-1)))).GetAwaiter();
							if (!((ETTask<MemoryCardBriefInfoResult>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0118;
						case 6:
							memoryCardBriefInfoResult = ((ETTask<MemoryCardBriefInfoResult>)(eTTask)).GetResult();
							obj = memoryCardBriefInfoResult?.List;
							num2 = 2;
							continue;
						case 1:
							{
								List<MemoryCardBriefData> list = new List<MemoryCardBriefData>();
								List<int>.Enumerator enumerator = ((ScenarioStartupCacheData)(cache)).MemoryCardIDs.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0226:
										num2 = 2;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												memoryCardBriefData = ScenarioComponentSystem.FindMemoryCard((List<MemoryCardBriefData>)(memoryCardBriefInfoResult.List), (current));
												num2 = ((memoryCardBriefData != null) ? 1 : 3);
												continue;
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_01c1;
												}
												num2 = 0;
												continue;
											case 1:
												list.Add(memoryCardBriefData);
												break;
											case 3:
												Log.LogInfo((string)("[Scenario] 缓存回忆卡 {0} 已失效，跳过"), (current));
												break;
											}
											goto IL_0226;
											continue;
											end_IL_01c1:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										default:
											if (num < ExprUtility.Multiply((-1691519837), (0)))
											{
												num2 = 0;
												continue;
											}
											break;
										}
										break;
									}
								}
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 0:
										((ScenarioComponent)(self)).SetStartupMemoryCards((List<MemoryCardBriefData>)(list));
										break;
									default:
										if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
										{
											num2 = 0;
											continue;
										}
										break;
									}
									break;
								}
								break;
							}
							IL_0118:
							num2 = 6;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreStartupDataFromCache>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int scriptID;

			public ScenarioComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 9 : 4);
					object obj2 = default;
					ETTask eTTask = default;
					ScenarioStartupCacheBook scenarioStartupCacheBook = default;
					ScenarioStartupCacheData value = default;
					LocalStorageComponent localStorageComponent = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 0:
							if (obj2 == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b8;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries.TryGetValue(scriptID, out value) && value != null)
							{
								num2 = 8;
								continue;
							}
							break;
						default:
							if (scriptID == 0)
							{
								break;
							}
							num2 = 5;
							continue;
						case 6:
							obj = ((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries;
							goto IL_01f7;
						case 5:
							localStorageComponent = ((Entity)(self)).LocalStorageComp();
							if (localStorageComponent == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 8:
							eTTask = ((ETTask)(ScenarioComponentSystem.ApplyStartupCache((ScenarioComponent)(self), (ScenarioStartupCacheData)(value)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01b8;
						case 1:
							scenarioStartupCacheBook = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)(1))) != 0);
							if (scenarioStartupCacheBook == null)
							{
								obj = null;
								goto IL_01f7;
							}
							num2 = 6;
							continue;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01b8:
							num2 = 7;
							continue;
							IL_01f7:
							obj2 = obj;
							num2 = 0;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreStartupLineup>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent self;

			public int difficulty;

			public int scriptID;

			public List<cfg.ip_character.IPCharacterEnum> characterIps;

			public List<long> memoryCardIds;

			public List<int> assistCardIds;

			public int chessBagId;

			public List<int> chessCardIds;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 9);
					ScenarioStartupCacheData scenarioStartupCacheData = default;
					List<ETTask> list = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 3;
								break;
							}
							goto IL_026e;
						case 11:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID >= 0)
							{
								num2 = 12;
								break;
							}
							goto IL_0159;
						case 3:
							list.Add(ScenarioComponentSystem.RestoreAssistCards((ScenarioComponent)(self), (ScenarioStartupCacheData)(scenarioStartupCacheData)));
							goto IL_026e;
						case 10:
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_00cb;
						case 12:
							list.Add(ScenarioComponentSystem.RestoreChessBag((ScenarioComponent)(self), (((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID), (List<int>)(chessCardIds)));
							goto IL_0159;
						case 4:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs != null)
							{
								num2 = 13;
								break;
							}
							goto IL_026e;
						case 6:
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs.Count > 0)
							{
								num2 = 2;
								break;
							}
							goto IL_00a2;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							list.Add(ScenarioComponentSystem.RestoreCharacters((ScenarioComponent)(self), (ScenarioStartupCacheData)(scenarioStartupCacheData)));
							goto IL_0249;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 0:
							if (list.Count > 0)
							{
								num2 = 10;
								break;
							}
							goto end_IL_0030;
						default:
							((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).Difficulty = (difficulty);
							scenarioStartupCacheData = new ScenarioStartupCacheData();
							((ScenarioStartupCacheData)(scenarioStartupCacheData)).ScriptID = (scriptID);
							((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs = (List<int>)(ScenarioComponentSystem.ToCharacterIpList((List<cfg.ip_character.IPCharacterEnum>)(characterIps)));
							((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs = (List<int>)(ScenarioComponentSystem.ToMemoryCardIdList((List<long>)(memoryCardIds)));
							((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs = (List<int>)(assistCardIds);
							((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID = (chessBagId);
							list = new List<ETTask>();
							if (((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs.Count > 0)
							{
								num2 = 1;
								break;
							}
							goto IL_0249;
						case 2:
							{
								list.Add(ScenarioComponentSystem.RestoreMemoryCards((ScenarioComponent)(self), (ScenarioStartupCacheData)(scenarioStartupCacheData)));
								goto IL_00a2;
							}
							IL_0249:
							num2 = 6;
							break;
							IL_026e:
							num2 = 11;
							break;
							IL_00a2:
							num2 = 4;
							break;
							IL_0159:
							num2 = 0;
							break;
							IL_00cb:
							num2 = 8;
							break;
						}
						continue;
						end_IL_0030:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetStartupScriptWithCache>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScenarioComponent self;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((ScenarioComponent)(self)).RestoreStartupDataFromCache((scriptID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fa;
						default:
							((ScenarioComponent)(self)).SetStartupScript((scriptID));
							if (scriptID == 0)
							{
								break;
							}
							num2 = 3;
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fa;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fa:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int ChessBagMaxCount = 5;

		[AsyncStateMachine(typeof(<SetStartupScriptWithCache>d__1))]
		public unsafe static ETTask SetStartupScriptWithCache(this ScenarioComponent self, int scriptID)
		{
			<SetStartupScriptWithCache>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<SetStartupScriptWithCache>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplyEnterStartup>d__2))]
		public unsafe static ETTask<bool> ApplyEnterStartup(this ScenarioComponent self, int scriptID, bool isMatchCommission, CommissionAgainLineup againLineup = null)
		{
			<ApplyEnterStartup>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.isMatchCommission = isMatchCommission;
			obj.againLineup = againLineup;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<ApplyEnterStartup>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<int> ResolveCommissionChessCardIds(this ScenarioComponent self, int scriptID, List<int> serverCardIds)
		{
			int num;
			if (serverCardIds != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ScenarioComponentSystem.GetCommissionStartupChessCardIds((ScenarioComponent)(self), (scriptID));
			}
			if (serverCardIds.Count > 0)
			{
				return serverCardIds;
			}
			goto IL_003c;
		}

		private static List<int> GetCommissionStartupChessCardIds(this ScenarioComponent self, int scriptID)
		{
			if (scriptID == 0)
			{
				return null;
			}
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			ScenarioStartupCacheData value = default;
			LocalStorageComponent localStorageComponent = default;
						goto __obf_state_143_default;
			__obf_state_143_0:
				if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries == null)
				{
					goto IL_00bc;
				}
				goto __obf_state_143_4;
			__obf_state_143_4:
				value = null;
				if (!((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries.TryGetValue(scriptID, out value) || value == null)
				{
					return null;
				}
				goto __obf_state_143_2;
			__obf_state_143_1:
				scenarioStartupCacheBook = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if (scenarioStartupCacheBook != null)
				{
					goto __obf_state_143_0;
				}
				goto IL_00bc;
			__obf_state_143_default:
				localStorageComponent = ((Entity)(self)).LocalStorageComp();
				if (localStorageComponent != null)
				{
					goto __obf_state_143_1;
				}
				return null;
			__obf_state_143_2:
				{
					return ((ScenarioStartupCacheData)(value)).ChessCardIDs;
				}
			IL_00bc:
				return null;


		}

		private static bool HasCommissionOccupied(this ScenarioComponent self, int scriptID)
		{
			CommissionCacheData commissionCacheData = default;
						goto __obf_state_144_default;
			__obf_state_144_2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_144_default:
				commissionCacheData = ScenarioComponentSystem.GetCommissionCache((ScenarioComponent)(self), (scriptID));
				if (commissionCacheData != null)
				{
					goto __obf_state_144_1;
				}
				goto IL_003b;
			__obf_state_144_1:
				if (((CommissionCacheData)(commissionCacheData)).Occupied != null)
				{
					goto __obf_state_144_0;
				}
				goto IL_003b;
			__obf_state_144_0:
				{
					return (byte)(1) != 0;
				}
			IL_003b:
				goto __obf_state_144_2;


		}

		[AsyncStateMachine(typeof(<RestoreStartupLineup>d__6))]
		private unsafe static ETTask RestoreStartupLineup(this ScenarioComponent self, int scriptID, int difficulty, List<cfg.ip_character.IPCharacterEnum> characterIps, List<long> memoryCardIds, List<int> assistCardIds, int chessBagId, List<int> chessCardIds)
		{
			<RestoreStartupLineup>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.difficulty = difficulty;
			obj.characterIps = characterIps;
			obj.memoryCardIds = memoryCardIds;
			obj.assistCardIds = assistCardIds;
			obj.chessBagId = chessBagId;
			obj.chessCardIds = chessCardIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreStartupLineup>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<int> ToCharacterIpList(List<cfg.ip_character.IPCharacterEnum> characterIps)
		{
			int num = 2;
			List<int> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list.Add((int)characterIps[num2]);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006a;
				case 0:
					if (num2 < characterIps.Count)
					{
						num = 3;
						continue;
					}
					return list;
				case 1:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_006a;
					}
					IL_006a:
					num = 0;
					continue;
				}
				list = new List<int>();
				if (characterIps == null)
				{
					return list;
				}
				num = 1;
			}
		}

		private static List<int> ToMemoryCardIdList(List<long> cardIds)
		{
			int num = 6;
			int num2 = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_002a;
				case 0:
					if (cardIds[num2] > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_008a;
				case 5:
					if (num2 < cardIds.Count)
					{
						num = 0;
						continue;
					}
					return list;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				case 3:
					if (cardIds[num2] <= 2147483647)
					{
						num = 1;
						continue;
					}
					goto IL_008a;
				case 1:
					{
						list.Add((int)cardIds[num2]);
						goto IL_008a;
					}
					IL_002a:
					num = 5;
					continue;
					IL_008a:
					num = 4;
					continue;
				}
				list = new List<int>();
				if (cardIds != null)
				{
					num = 2;
					continue;
				}
				return list;
			}
		}

		public static void CleanStoryStartupData(this ScenarioComponent self)
		{
			((ScenarioComponent)(self)).SetStartupIPCharacters((List<IPCharacterData>)(new List<IPCharacterData>()));
			((ScenarioComponent)(self)).SetStartupAssistCards((List<Item_AssistCardData>)(new List<Item_AssistCardData>()));
		}

		public static void SaveStartupDataToCache(this ScenarioComponent self, int scriptID, int chessBagID, int difficulty, List<int> memoryCards, List<int> characters, List<int> chessCards, List<int> assistCards)
		{
			if (scriptID == 0)
			{
				return;
			}
			int num = 6;
			LocalStorageComponent localStorageComponent = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook4 = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook3 = default;
			while (true)
			{
				ScenarioStartupCacheBook scenarioStartupCacheBook2;
				switch (num)
				{
				case 1:
					Log.LogError((string)("[Scenario] 无法缓存剧本启动数据，本地存储组件为空"));
					return;
				case 0:
					scenarioStartupCacheBook2 = new ScenarioStartupCacheBook();
					goto IL_00e5;
				case 4:
					scenarioStartupCacheBook2 = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)(1))) != 0);
					if (scenarioStartupCacheBook2 == null)
					{
						scenarioStartupCacheBook4 = scenarioStartupCacheBook2;
						num = 0;
						break;
					}
					goto IL_00e5;
				case 2:
					scenarioStartupCacheBook = scenarioStartupCacheBook4;
					scenarioStartupCacheBook3 = scenarioStartupCacheBook;
					if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook3)).Entries == null)
					{
						num = 3;
						break;
					}
					goto IL_0054;
				case 3:
				{
					Dictionary<int, ScenarioStartupCacheData> dictionary2;
					((ScenarioStartupCacheBook)(scenarioStartupCacheBook3)).Entries = (Dictionary<int, ScenarioStartupCacheData>)(dictionary2 = new Dictionary<int, ScenarioStartupCacheData>());
					goto IL_0054;
				}
				default:
					localStorageComponent = ((Entity)(self)).LocalStorageComp();
					num = ((localStorageComponent == null) ? 1 : 4);
					break;
				case 5:
					{
						Dictionary<int, ScenarioStartupCacheData> dictionary = ((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries;
						ScenarioStartupCacheData scenarioStartupCacheData = new ScenarioStartupCacheData();
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).ScriptID = (scriptID);
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(memoryCards)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID = (chessBagID);
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(chessCards)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(characters)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(assistCards)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).Difficulty = (difficulty);
						dictionary[scriptID] = scenarioStartupCacheData;
						((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((ScenarioStartupCacheBook)(scenarioStartupCacheBook), (string)("Scenario_StartupData"));
						Log.LogInfo((string)("[Scenario] 已缓存剧本 {0} 的启动数据"), (scriptID));
						return;
					}
					IL_00e5:
					scenarioStartupCacheBook4 = scenarioStartupCacheBook2;
					num = 2;
					break;
					IL_0054:
					num = 5;
					break;
				}
			}
		}

		public static void SaveCommissionStartupToCache(this ScenarioComponent self, int scriptID, int chessBagID, int difficulty, List<int> memoryCards, List<int> characters, List<int> chessCards, List<int> assistCards)
		{
			if (scriptID == 0)
			{
				return;
			}
			int num = 2;
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries == null)
					{
						num = 1;
						break;
					}
					goto IL_00b2;
				case 1:
					((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries = (Dictionary<int, ScenarioStartupCacheData>)(new Dictionary<int, ScenarioStartupCacheData>());
					goto IL_00b2;
				case 4:
					scenarioStartupCacheBook = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (scenarioStartupCacheBook == null)
					{
						scenarioStartupCacheBook = new ScenarioStartupCacheBook();
					}
					num = 0;
					break;
				default:
					localStorageComponent = ((Entity)(self)).LocalStorageComp();
					num = ((localStorageComponent == null) ? 5 : 4);
					break;
				case 5:
					Log.LogError((string)("[Scenario] 无法缓存赛事委托选配，本地存储组件为空"));
					return;
				case 3:
					{
						Dictionary<int, ScenarioStartupCacheData> dictionary = ((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries;
						ScenarioStartupCacheData scenarioStartupCacheData = new ScenarioStartupCacheData();
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).ScriptID = (scriptID);
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(memoryCards)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID = (chessBagID);
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(chessCards)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(characters)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs = (List<int>)(ScenarioComponentSystem.CopyIDs((List<int>)(assistCards)));
						((ScenarioStartupCacheData)(scenarioStartupCacheData)).Difficulty = (difficulty);
						dictionary[scriptID] = scenarioStartupCacheData;
						((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((ScenarioStartupCacheBook)(scenarioStartupCacheBook), (string)("Scenario_StartupData"));
						Log.LogInfo((string)("[Scenario] 已缓存剧本 {0} 的赛事委托选配"), (scriptID));
						return;
					}
					IL_00b2:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RestoreStartupDataFromCache>d__12))]
		public unsafe static ETTask RestoreStartupDataFromCache(this ScenarioComponent self, int scriptID)
		{
			<RestoreStartupDataFromCache>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreStartupDataFromCache>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreCommissionStartupFromCache>d__13))]
		private unsafe static ETTask<bool> RestoreCommissionStartupFromCache(this ScenarioComponent self, int scriptID)
		{
			<RestoreCommissionStartupFromCache>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreCommissionStartupFromCache>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ApplyStartupCache>d__14))]
		private unsafe static ETTask ApplyStartupCache(this ScenarioComponent self, ScenarioStartupCacheData cache)
		{
			<ApplyStartupCache>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.cache = cache;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<ApplyStartupCache>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static ScenarioStartupCacheData CopyCacheWithoutOccupied(this ScenarioComponent self, ScenarioStartupCacheData cache)
		{
			int num = 10;
			int num3 = default;
			int num4 = default;
			ScenarioStartupCacheData scenarioStartupCacheData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					num3 += 1;
					goto IL_042f;
				case 14:
					if (num3 >= ((ScenarioStartupCacheData)(cache)).MemoryCardIDs.Count)
					{
						goto IL_0200;
					}
					num = 8;
					continue;
				case 9:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0344;
				case 2:
					if (!((ScenarioComponent)(self)).IsAssistCardInCommission((((ScenarioStartupCacheData)(cache)).AssistCardIDs[num4])))
					{
						num = 3;
						continue;
					}
					goto IL_0191;
				default:
					scenarioStartupCacheData = new ScenarioStartupCacheData();
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).ScriptID = (((ScenarioStartupCacheData)(cache)).ScriptID);
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).Difficulty = (((ScenarioStartupCacheData)(cache)).Difficulty);
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs = (List<int>)(new List<int>());
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs = (List<int>)(new List<int>());
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs = (List<int>)(new List<int>());
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs = (List<int>)(new List<int>());
					if (((ScenarioStartupCacheData)(cache)).CharacterIPs != null)
					{
						num = 15;
						continue;
					}
					goto IL_01f4;
				case 19:
					if (!((ScenarioComponent)(self)).IsChessBagInCommission((((ScenarioStartupCacheData)(cache)).ChessBagID)))
					{
						num = 12;
						continue;
					}
					break;
				case 1:
					if (num4 < ((ScenarioStartupCacheData)(cache)).AssistCardIDs.Count)
					{
						num = 2;
						continue;
					}
					goto IL_0371;
				case 6:
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).CharacterIPs.Add(((ScenarioStartupCacheData)(cache)).CharacterIPs[num2]);
					goto IL_0218;
				case 17:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ScenarioStartupCacheData)(cache)).CharacterIPs[num2];
					if (!((ScenarioComponent)(self)).IsCharacterInCommission((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum)))
					{
						num = 6;
						continue;
					}
					goto IL_0218;
				}
				case 8:
					if (!((ScenarioComponent)(self)).IsMemoryCardInCommission((((ScenarioStartupCacheData)(cache)).MemoryCardIDs[num3])))
					{
						num = 0;
						continue;
					}
					goto IL_0407;
				case 11:
					if (num2 >= ((ScenarioStartupCacheData)(cache)).CharacterIPs.Count)
					{
						goto IL_01f4;
					}
					num = 17;
					continue;
				case 12:
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessBagID = (((ScenarioStartupCacheData)(cache)).ChessBagID);
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).ChessCardIDs = (List<int>)(new List<int>(((ScenarioStartupCacheData)(cache)).ChessCardIDs));
					break;
				case 20:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_042f;
				case 5:
					if (((ScenarioStartupCacheData)(cache)).ChessCardIDs != null)
					{
						num = 19;
						continue;
					}
					break;
				case 3:
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).AssistCardIDs.Add(((ScenarioStartupCacheData)(cache)).AssistCardIDs[num4]);
					goto IL_0191;
				case 7:
					num4 += 1;
					goto IL_0344;
				case 18:
					if (((ScenarioStartupCacheData)(cache)).AssistCardIDs != null)
					{
						num = 9;
						continue;
					}
					goto IL_0371;
				case 16:
					if (((ScenarioStartupCacheData)(cache)).ChessBagID >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					break;
				case 15:
					num2 = 0;
					goto IL_03cc;
				case 0:
					((ScenarioStartupCacheData)(scenarioStartupCacheData)).MemoryCardIDs.Add(((ScenarioStartupCacheData)(cache)).MemoryCardIDs[num3]);
					goto IL_0407;
				case 13:
					num2 += 1;
					goto IL_03cc;
				case 4:
					{
						if (((ScenarioStartupCacheData)(cache)).MemoryCardIDs != null)
						{
							num = 20;
							continue;
						}
						goto IL_0200;
					}
					IL_042f:
					num = 14;
					continue;
					IL_03cc:
					num = 11;
					continue;
					IL_01f4:
					num = 4;
					continue;
					IL_0191:
					num = 7;
					continue;
					IL_0407:
					num = 21;
					continue;
					IL_0344:
					num = 1;
					continue;
					IL_0218:
					num = 13;
					continue;
					IL_0371:
					num = 16;
					continue;
					IL_0200:
					num = 18;
					continue;
				}
				break;
			}
			return scenarioStartupCacheData;
		}

		public static bool HasStartupCache(this ScenarioComponent self, int scriptID)
		{
			int num = ((scriptID == 0) ? 4 : 0);
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			LocalStorageComponent localStorageComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					scenarioStartupCacheBook = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)(1))) != 0);
					if (scenarioStartupCacheBook == null)
					{
						obj2 = null;
						goto IL_00f6;
					}
					num = 6;
					break;
				case 0:
					localStorageComponent = ((Entity)(self)).LocalStorageComp();
					num = ((localStorageComponent != null) ? 5 : 7);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					obj2 = ((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries;
					goto IL_00f6;
				case 1:
					return ((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries.ContainsKey(scriptID);
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((obj == null) ? 3 : 1);
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00f6:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public static void ClearStartupCache(this ScenarioComponent self, int scriptID)
		{
			bool flag = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			LocalStorageComponent localStorageComponent = default;
						goto __obf_state_145_default;
			__obf_state_145_6:
				flag = (byte)(1) != 0;
				goto IL_00ce;
			__obf_state_145_1:
				scenarioStartupCacheBook = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)(1))) != 0);
				if (scenarioStartupCacheBook != null)
				{
					goto __obf_state_145_2;
				}
				return;
			__obf_state_145_2:
				flag = (byte)(0) != 0;
				if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries != null)
				{
					goto __obf_state_145_4;
				}
				goto IL_003d;
			__obf_state_145_8:
				if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries.Remove(scriptID))
				{
					goto __obf_state_145_6;
				}
				goto IL_00ce;
			__obf_state_145_default:
				localStorageComponent = ((Entity)(self)).LocalStorageComp();
				if (localStorageComponent == null)
				{
					return;
				}
				goto __obf_state_145_1;
			__obf_state_145_4:
				if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).Entries.Remove(scriptID))
				{
					goto __obf_state_145_0;
				}
				goto IL_003d;
			__obf_state_145_7:
				if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).CommissionEntries != null)
				{
					goto __obf_state_145_8;
				}
				goto IL_00ce;
			__obf_state_145_0:
				flag = (byte)(1) != 0;
				goto IL_003d;
			__obf_state_145_3:
				{
					((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((ScenarioStartupCacheBook)(scenarioStartupCacheBook), (string)("Scenario_StartupData"));
					Log.LogInfo((string)("[Scenario] 已清除剧本 {0} 的缓存配置"), (scriptID));
					return;
				}
			IL_003d:
				goto __obf_state_145_7;
			IL_00ce:
				if (!flag)
				{
					return;
				}
				goto __obf_state_145_3;


		}

		public static void ClearAllStartupCache(this ScenarioComponent self)
		{
			int num = 2;
			LocalStorageComponent localStorageComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((LocalStorageComponent)(localStorageComponent)).DeleteAccountFile((string)("Scenario_StartupData"));
					return;
				}
				LocalStorageComponent localStorageComponent2 = ((Entity)(self)).LocalStorageComp();
				if (localStorageComponent2 == null)
				{
					localStorageComponent = localStorageComponent2;
					num = 0;
				}
				else
				{
					localStorageComponent = localStorageComponent2;
					num = 1;
				}
			}
		}

		public static bool GetAutoMaxDifficulty(this ScenarioComponent self)
		{
			int num = 3;
			LocalStorageComponent localStorageComponent = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 4:
				{
					ScenarioStartupCacheBook scenarioStartupCacheBook2 = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)(1))) != 0);
					if (scenarioStartupCacheBook2 == null)
					{
						scenarioStartupCacheBook = scenarioStartupCacheBook2;
						num = 1;
					}
					else
					{
						scenarioStartupCacheBook = scenarioStartupCacheBook2;
						num = 0;
					}
					break;
				}
				default:
					localStorageComponent = ((Entity)(self)).LocalStorageComp();
					num = ((localStorageComponent != null) ? 4 : 2);
					break;
				case 0:
					return ((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).AutoMaxDifficulty;
				}
			}
		}

		public static void SetAutoMaxDifficulty(this ScenarioComponent self, bool value)
		{
			int num = 5;
			LocalStorageComponent localStorageComponent = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook3 = default;
			ScenarioStartupCacheBook scenarioStartupCacheBook = default;
			while (true)
			{
				ScenarioStartupCacheBook scenarioStartupCacheBook2;
				switch (num)
				{
				case 3:
					Log.LogError((string)("[Scenario] 无法保存自动最高难度开关，本地存储组件为空"));
					return;
				case 0:
					scenarioStartupCacheBook2 = new ScenarioStartupCacheBook();
					goto IL_00bb;
				case 2:
					scenarioStartupCacheBook2 = ((LocalStorageComponent)(localStorageComponent)).LoadAccountFile<ScenarioStartupCacheBook>((string)("Scenario_StartupData"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (scenarioStartupCacheBook2 == null)
					{
						scenarioStartupCacheBook3 = scenarioStartupCacheBook2;
						num = 0;
						break;
					}
					goto IL_00bb;
				case 4:
					scenarioStartupCacheBook = scenarioStartupCacheBook3;
					if (((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).AutoMaxDifficulty != value)
					{
						num = 1;
						break;
					}
					return;
				default:
					localStorageComponent = ((Entity)(self)).LocalStorageComp();
					num = ((localStorageComponent == null) ? 3 : 2);
					break;
				case 1:
					{
						((ScenarioStartupCacheBook)(scenarioStartupCacheBook)).AutoMaxDifficulty = ((value ? ((byte)1) : ((byte)0))) != 0;
						((LocalStorageComponent)(localStorageComponent)).SaveAccountFile((ScenarioStartupCacheBook)(scenarioStartupCacheBook), (string)("Scenario_StartupData"));
						return;
					}
					IL_00bb:
					scenarioStartupCacheBook3 = scenarioStartupCacheBook2;
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RestoreCharacters>d__21))]
		private unsafe static ETTask RestoreCharacters(this ScenarioComponent self, ScenarioStartupCacheData cache)
		{
			<RestoreCharacters>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.cache = cache;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreCharacters>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreMemoryCards>d__22))]
		private unsafe static ETTask RestoreMemoryCards(this ScenarioComponent self, ScenarioStartupCacheData cache)
		{
			<RestoreMemoryCards>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.cache = cache;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreMemoryCards>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreChessBag>d__23))]
		private unsafe static ETTask RestoreChessBag(this ScenarioComponent self, int chessBagId, List<int> chessCardIds)
		{
			<RestoreChessBag>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.chessBagId = chessBagId;
			obj.chessCardIds = chessCardIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreChessBag>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreAssistCards>d__24))]
		private unsafe static ETTask RestoreAssistCards(this ScenarioComponent self, ScenarioStartupCacheData cache)
		{
			<RestoreAssistCards>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.cache = cache;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RestoreAssistCards>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static List<int> CopyIDs(List<int> ids)
		{
			if (ids == null)
			{
				return new List<int>();
			}
			return 0 switch
			{
				_ => new List<int>(ids), 
			};
		}

		private static MemoryCardBriefData FindMemoryCard(List<MemoryCardBriefData> cards, int cardID)
		{
			switch (0)
			{
			default:
			{
				List<MemoryCardBriefData>.Enumerator enumerator = cards.GetEnumerator();
				try
				{
					MemoryCardBriefData current = default;
					while (true)
					{
						IL_006d:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return current;
							case 1:
								if (((MemoryCardBriefData)(current)).CardID == cardID)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_0029;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_006d;
							continue;
							end_IL_0029:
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

		private static ReflectionBagData FindChessBag(List<ReflectionBagData> bags, int bagID)
		{
			if (bags == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				List<ReflectionBagData>.Enumerator enumerator = bags.GetEnumerator();
				try
				{
					ReflectionBagData current = default;
					while (true)
					{
						IL_004e:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0032;
								}
								num = 3;
								continue;
							case 4:
								if (current.BagID == bagID)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								if (current.State == 0)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 4;
									continue;
								}
								break;
							case 1:
								return current;
							}
							goto IL_004e;
							continue;
							end_IL_0032:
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

		private static ReflectionBagCardData FindChessCard(List<ReflectionBagCardData> cards, int chessID)
		{
			if (chessID == 0)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				List<ReflectionBagCardData>.Enumerator enumerator = cards.GetEnumerator();
				try
				{
					ReflectionBagCardData current = default;
					while (true)
					{
						IL_007e:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								return current;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0032;
							case 0:
								if (current.ChessID == chessID)
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_007e;
							continue;
							end_IL_0032:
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

		[EntitySystem]
		private static void Reset(this ScenarioComponent self)
		{
			int num = 3;
			RedPointComponent redPointComponent = default;
			List<ETTask<bool>> scriptInfoReqWaiters = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = 0;
					break;
				default:
				{
					RedPointComponent redPointComponent2 = ((Entity)(self)).RedPointComp();
					if (redPointComponent2 == null)
					{
						redPointComponent = redPointComponent2;
						num = 4;
					}
					else
					{
						redPointComponent = redPointComponent2;
						num = 2;
					}
					break;
				}
				case 2:
					((RedPointComponent)(redPointComponent)).UnSubscribeRedPointChange((System.Action)(new System.Action(OnCommissionRedPointChanged)));
					goto case 4;
				case 0:
					self.ScriptInfoLoaded = (byte)(0) != 0;
					scriptInfoReqWaiters = self.ScriptInfoReqWaiters;
					self.ScriptInfoReqWaiters = null;
					if (scriptInfoReqWaiters != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					ScenarioComponentSystem.BroadcastScriptInfoResult((List<ETTask<bool>>)(scriptInfoReqWaiters), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public static bool IsScriptUnlocked(this ScenarioComponent self, int scriptId)
		{
			int num = 6;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetGrandSlamScript((scriptId));
					num = ((cultivationCycleScriptDetailData != null) ? 0 : 2);
					break;
				case 3:
					return ((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)2;
				case 5:
					return ((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData2)).ScriptStatus == (EnumCultivateScriptStatus)2;
				case 1:
					cultivationStoryScriptDetailData = ((ScenarioComponent)(self)).GetStoryScript((scriptId));
					num = ((cultivationStoryScriptDetailData == null) ? 4 : 3);
					break;
				default:
					cultivationCycleScriptDetailData2 = ((ScenarioComponent)(self)).GetCycleScript((scriptId));
					num = ((cultivationCycleScriptDetailData2 == null) ? 1 : 5);
					break;
				case 0:
					return ((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)2;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public static void GetCycleScripts(this ScenarioComponent self, List<CultivationCycleScriptDetailData> scripts, Func<CultivationCycleScriptDetailData, bool> predicate = null)
		{
			switch ((scripts != null) ? 0 : 1)
			{
			default:
				Log.LogError((string)("[Cultivation] 待填充的养成入口循环本列表为空"));
				break;
			case 0:
				scripts.Clear();
				scripts.AddRange(((ScenarioComponent)(self)).GetCycleScripts((Func<CultivationCycleScriptDetailData, bool>)(predicate)));
				break;
			}
		}

		[IteratorStateMachine(typeof(<GetCycleScripts>d__32))]
		public static IEnumerable<CultivationCycleScriptDetailData> GetCycleScripts(this ScenarioComponent self, Func<CultivationCycleScriptDetailData, bool> predicate = null)
		{
			return new <GetCycleScripts>d__32(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static CultivationCycleScriptDetailData GetCycleScript(this ScenarioComponent self, Func<CultivationCycleScriptDetailData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCycleScriptDetailData> enumerator = ((ScenarioComponent)(self)).GetCycleScripts((Func<CultivationCycleScriptDetailData, bool>)(predicate)).GetEnumerator())
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								break;
							}
							goto end_IL_0034;
						default:
							return enumerator.Current;
						}
						num = 0;
						continue;
						end_IL_0034:
						break;
					}
				}
				return null;
			}
			}
		}

		public static CultivationCycleScriptDetailData GetCycleScript(this ScenarioComponent self, int scriptID)
		{
			return ((ScenarioComponent)(self)).GetCycleScript((Func<CultivationCycleScriptDetailData, bool>)((Func<CultivationCycleScriptDetailData, bool>)((CultivationCycleScriptDetailData x) => ((CultivationCycleScriptDetailData)(x)).ScriptID == scriptID)));
		}

		public static bool IsBoardUnlockedInChapterCycleScripts(this ScenarioComponent self, int boardId)
		{
			switch (0)
			{
			default:
			{
				List<cfg.Cultivation.CCultivationChapter>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationChapter)(((Tables)(CfgManager.tables)).TbCultivationChapter)).DataList.GetEnumerator();
				try
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData2 = default;
					List<CultivationScriptBoardPreviewData> list3 = default;
					List<CultivationScriptBoardPreviewData> list2 = default;
					Predicate<CultivationScriptBoardPreviewData> match = default;
					Predicate<CultivationScriptBoardPreviewData> predicate2 = default;
					bool? flag = default;
					int num3 = default;
					while (true)
					{
						IL_013b:
						int num = 10;
						while (true)
						{
							int num2;
							bool? flag2;
							List<CultivationScriptBoardPreviewData> list;
							Predicate<CultivationScriptBoardPreviewData> predicate;
							switch (num)
							{
							case 2:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								break;
							case 0:
								flag2 = null;
								goto IL_020a;
							case 1:
								return (byte)(1) != 0;
							case 3:
								goto IL_00d2;
							case 9:
							{
								List<CultivationScriptBoardPreviewData> list4 = ((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData2)).BoardPreviews;
								if (list4 == null)
								{
									list3 = list4;
									num = 0;
								}
								else
								{
									list3 = list4;
									num = 5;
								}
								continue;
							}
							case 10:
								if (enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								goto end_IL_005a;
							case 8:
								flag2 = list2.Exists(match);
								goto IL_020a;
							case 5:
								list = list3;
								predicate = predicate2;
								if (predicate == null)
								{
									match = predicate;
									list2 = list;
									num = 4;
									continue;
								}
								goto IL_01fa;
							case 4:
								list = list2;
								predicate = (predicate2 = (CultivationScriptBoardPreviewData board) =>
								{
									int num4 = 1;
									while (true)
									{
										switch (num4)
										{
										case 2:
											return ((CultivationScriptBoardPreviewData)(board)).Unlocked;
										default:
											num4 = ((((CultivationScriptBoardPreviewData)(board)).BoardID != boardId) ? 0 : 2);
											break;
										case 0:
											return (byte)(0) != 0;
										}
									}
								});
								goto IL_01fa;
							default:
							{
								cfg.Cultivation.CCultivationChapter current = enumerator.Current;
								CultivationCycleScriptDetailData cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((((cfg.Cultivation.CCultivationChapter)(current)).CultivationScriptID));
								if (cultivationCycleScriptDetailData == null)
								{
									cultivationCycleScriptDetailData2 = cultivationCycleScriptDetailData;
									num = 2;
								}
								else
								{
									cultivationCycleScriptDetailData2 = cultivationCycleScriptDetailData;
									num = 9;
								}
								continue;
							}
							case 7:
								{
									num2 = (((int?)flag == (1)) ? 1 : 0);
									break;
								}
								IL_020a:
								flag = flag2;
								num = 7;
								continue;
								IL_01fa:
								match = predicate;
								list2 = list;
								num = 8;
								continue;
							}
							num3 = num2;
							num = 3;
							continue;
							IL_00d2:
							if (num3 != 0)
							{
								num = 1;
								continue;
							}
							goto IL_013b;
							continue;
							end_IL_005a:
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
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public static CultivationCycleScriptDetailData GetGrandSlamScript(this ScenarioComponent self, int scriptID)
		{
			int num = 1;
			List<CultivationCycleScriptDetailData> grandSlamScripts = default;
			CultivationCycleScriptDetailData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					grandSlamScripts = self.GrandSlamScripts;
					if (grandSlamScripts == null)
					{
						return null;
					}
					break;
				case 0:
				{
					List<CultivationCycleScriptDetailData>.Enumerator enumerator = grandSlamScripts.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0098:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									return current;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0048;
								}
								current = enumerator.Current;
								if (((CultivationCycleScriptDetailData)(current)).ScriptID == scriptID)
								{
									num = 0;
									continue;
								}
								goto IL_0098;
								continue;
								end_IL_0048:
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
				num = 0;
			}
		}

		public static void GetStoryScripts(this ScenarioComponent self, List<CultivationStoryScriptDetailData> scripts, Func<CultivationStoryScriptDetailData, bool> predicate = null)
		{
			switch ((scripts == null) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Cultivation] 待填充的养成入口剧情本列表为空"));
				break;
			case 0:
				scripts.Clear();
				scripts.AddRange(((ScenarioComponent)(self)).GetStoryScripts((Func<CultivationStoryScriptDetailData, bool>)(predicate)));
				break;
			}
		}

		[IteratorStateMachine(typeof(<GetStoryScripts>d__38))]
		public static IEnumerable<CultivationStoryScriptDetailData> GetStoryScripts(this ScenarioComponent self, Func<CultivationStoryScriptDetailData, bool> predicate = null)
		{
			return new <GetStoryScripts>d__38(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static CultivationStoryScriptDetailData GetStoryScript(this ScenarioComponent self, Func<CultivationStoryScriptDetailData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationStoryScriptDetailData> enumerator = ((ScenarioComponent)(self)).GetStoryScripts((Func<CultivationStoryScriptDetailData, bool>)(predicate)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		public static CultivationStoryScriptDetailData GetStoryScript(this ScenarioComponent self, int scriptID)
		{
			return ((ScenarioComponent)(self)).GetStoryScript((Func<CultivationStoryScriptDetailData, bool>)((Func<CultivationStoryScriptDetailData, bool>)((CultivationStoryScriptDetailData x) => ((CultivationStoryScriptDetailData)(x)).ScriptID == scriptID)));
		}

		private static void UnlockScript(this ScenarioComponent self, int scriptID)
		{
			int num = 3;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).ScriptStatus = (EnumCultivateScriptStatus)(2);
					return;
				case 5:
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).ScriptStatus = (EnumCultivateScriptStatus)(2);
					return;
				default:
					cultivationCycleScriptDetailData2 = ((ScenarioComponent)(self)).GetCycleScript((scriptID));
					num = ((cultivationCycleScriptDetailData2 != null) ? 4 : 0);
					break;
				case 4:
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData2)).ScriptStatus = (EnumCultivateScriptStatus)(2);
					return;
				case 0:
					cultivationStoryScriptDetailData = ((ScenarioComponent)(self)).GetStoryScript((scriptID));
					num = ((cultivationStoryScriptDetailData != null) ? 5 : 2);
					break;
				case 2:
					cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetGrandSlamScript((scriptID));
					if (cultivationCycleScriptDetailData != null)
					{
						num = 1;
						break;
					}
					return;
				}
			}
		}

		public static void ClearSelectionData(this ScenarioComponent self)
		{
			self.CycleScripts = null;
			self.StoryScripts = null;
			self.GrandSlamScripts = null;
			self.StartupData = null;
			self.SkipConsumePhysical = 0;
		}

		public static void SetSkipConsumePhysical(this ScenarioComponent self, int skipConsumePhysical)
		{
			self.SkipConsumePhysical = skipConsumePhysical;
		}

		public static void SetMatchCommission(this ScenarioComponent self, bool matchCommission)
		{
			((ScenarioCommissionData)(self.CommissionData)).MatchCommission = ((matchCommission ? ((byte)1) : ((byte)0))) != 0;
		}

		public static bool IsMatchCommission(this ScenarioComponent self)
		{
			return ((ScenarioCommissionData)(self.CommissionData)).MatchCommission;
		}

		public static bool IsCommissionUnlocked(this ScenarioComponent self, int scriptID)
		{
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
						goto __obf_state_146_default;
			__obf_state_146_2:
				if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission != null)
				{
					goto __obf_state_146_0;
				}
				goto IL_0035;
			__obf_state_146_default:
				cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((scriptID));
				if (cultivationCycleScriptDetailData != null)
				{
					goto __obf_state_146_2;
				}
				goto IL_0035;
			__obf_state_146_0:
				return (uint)((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).UnlockState > (uint)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_146_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_0035:
				goto __obf_state_146_3;


		}

		public static EnumCommissionStatus GetCommissionState(this ScenarioComponent self, int scriptID)
		{
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
						goto __obf_state_147_default;
			__obf_state_147_default:
				cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((scriptID));
				if (cultivationCycleScriptDetailData != null)
				{
					goto __obf_state_147_1;
				}
				goto IL_0030;
			__obf_state_147_1:
				if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission != null)
				{
					goto __obf_state_147_0;
				}
				goto IL_0030;
			__obf_state_147_3:
				return (EnumCommissionStatus)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_147_0:
				{
					return ((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).State;
				}
			IL_0030:
				goto __obf_state_147_3;


		}

		public static bool IsCommissionRunning(this ScenarioComponent self, int scriptID)
		{
			return ((ScenarioComponent)(self)).GetCommissionState((scriptID)) == (EnumCommissionStatus)(1);
		}

		public static bool IsAnyCommissionUnlocked(this ScenarioComponent self)
		{
			int num = 1;
			CultivationCycleScriptDetailData current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((self.CycleScripts == null) ? 0 : 2);
					break;
				case 2:
				{
					using (IEnumerator<CultivationCycleScriptDetailData> enumerator = ((ScenarioComponent)(self)).GetCycleScripts((Func<CultivationCycleScriptDetailData, bool>)(null)).GetEnumerator())
					{
						while (true)
						{
							IL_00bf:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 3:
									return (byte)(1) != 0;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 4;
										continue;
									}
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0062;
								case 2:
									if (((ScenarioComponent)(self)).IsCommissionUnlocked((((CultivationCycleScriptDetailData)(current)).ScriptID)))
									{
										num = 3;
										continue;
									}
									break;
								case 4:
									if (((CultivationCycleScriptDetailData)(current)).ScriptStatus == (EnumCultivateScriptStatus)2)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00bf;
								continue;
								end_IL_0062:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		public static bool IsCommissionEntranceGuideDone()
		{
			int num = 7;
			int num2 = default;
			Dictionary<int, CNewbieGuideConf> dictionary = default;
			object obj2 = default;
			Tables tables = default;
			TbNewbieGuideConf tbNewbieGuideConf = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					return ((GuideTriggerScheduler)(GuideTriggerService.Scheduler)).IsGuideCompleted((num2));
				case 8:
					obj = null;
					goto IL_00f4;
				case 6:
					obj = null;
					goto IL_00f4;
				case 4:
					if (dictionary.ContainsKey(num2))
					{
						num = 3;
						continue;
					}
					goto IL_00b7;
				case 1:
					dictionary = (Dictionary<int, CNewbieGuideConf>)obj2;
					if (dictionary != null)
					{
						num = 4;
						continue;
					}
					goto IL_00b7;
				case 5:
				{
					TbNewbieGuideConf tbNewbieGuideConf2 = ((Tables)(tables)).TbNewbieGuideConf;
					if (tbNewbieGuideConf2 == null)
					{
						tbNewbieGuideConf = tbNewbieGuideConf2;
						num = 6;
					}
					else
					{
						tbNewbieGuideConf = tbNewbieGuideConf2;
						num = 0;
					}
					continue;
				}
				case 0:
					obj = ((TbNewbieGuideConf)(tbNewbieGuideConf)).DataMap;
					goto IL_00f4;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00b7:
					num = 2;
					continue;
					IL_00f4:
					obj2 = obj;
					num = 1;
					continue;
				}
				num2 = 3006002;
				Tables tables2 = CfgManager.tables;
				if (tables2 == null)
				{
					tables = tables2;
					num = 8;
				}
				else
				{
					tables = tables2;
					num = 5;
				}
			}
		}

		public static bool IsCommissionUnlockPending(this ScenarioComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((ScenarioComponent)(self)).IsAnyCommissionUnlocked();
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (ScenarioComponentSystem.IsCommissionEntranceGuideDone() ? 2 : 0);
			}
		}

		private static CommissionCacheData GetCommissionCache(this ScenarioComponent self, int scriptID)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					if (!((ScenarioCommissionData)(self.CommissionData)).CacheData.TryGetValue(scriptID, out var value))
					{
						return null;
					}
					return value;
				}
				}
				if (((ScenarioCommissionData)(self.CommissionData)).CacheData != null)
				{
					num = 1;
					continue;
				}
				return null;
			}
		}

		public static CommissionOccupiedData GetCommissionOccupied(this ScenarioComponent self, int scriptID)
		{
			int num = 1;
			CommissionCacheData commissionCacheData = default;
			while (true)
			{
				switch (num)
				{
				default:
					commissionCacheData = ScenarioComponentSystem.GetCommissionCache((ScenarioComponent)(self), (scriptID));
					if (commissionCacheData == null)
					{
						return null;
					}
					break;
				case 0:
					return ((CommissionCacheData)(commissionCacheData)).Occupied;
				}
				num = 0;
			}
		}

		public static CommissionSettlementPreviewReward GetCommissionReward(this ScenarioComponent self, int scriptID)
		{
			int num = 0;
			CommissionCacheData commissionCacheData = default;
			while (true)
			{
				switch (num)
				{
				default:
					commissionCacheData = ScenarioComponentSystem.GetCommissionCache((ScenarioComponent)(self), (scriptID));
					if (commissionCacheData == null)
					{
						return null;
					}
					break;
				case 1:
					return ((CommissionCacheData)(commissionCacheData)).Reward;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<EnsureCommissionReward>d__55))]
		public unsafe static ETTask<CommissionSettlementPreviewReward> EnsureCommissionReward(this ScenarioComponent self, int scriptID)
		{
			<EnsureCommissionReward>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<EnsureCommissionReward>d__55*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<CommissionSettlementPreviewReward>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void RemoveCommissionReward(this ScenarioComponent self, int scriptID)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData == null)
					{
						return;
					}
					break;
				case 0:
					((ScenarioCommissionData)(self.CommissionData)).CacheData.Remove(scriptID);
					return;
				}
				num = 0;
			}
		}

		private static void OnCommissionRedPointChanged()
		{
			int num = 1;
			ScenarioComponent scenarioComponent = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_0072;
				case 4:
					scenarioComponent = (ScenarioComponent)obj2;
					if (scenarioComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					obj = ((Entity)(scene)).ScenarioComp();
					goto IL_0072;
				case 2:
					{
						int num2 = 40;
						RedPointComponent redPointComponent = ((Entity)(scenarioComponent)).RedPointComp();
						((ScenarioComponent)(scenarioComponent)).SyncCommissionClaimableFromRedPoint((((RedPointComponent)(redPointComponent)).GetFlag((num2))), (IEnumerable<int>)(((RedPointComponent)(redPointComponent)).GetSysList((num2))));
						return;
					}
					IL_0072:
					obj2 = obj;
					num = 4;
					continue;
				}
				Scene scene2 = SceneUtil.FirstClientScene();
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
			}
		}

		public static void SyncCommissionClaimableFromLogin(this ScenarioComponent self, RoleLoginCultivateInfoMsg info)
		{
			int num = 0;
			int num2 = default;
			RedPointComponent redPointComponent2 = default;
			RepeatedField<int> repeatedField = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = 0;
					goto IL_00e2;
				case 3:
				{
					RedPointComponent redPointComponent3 = redPointComponent2;
					System.Action action = OnCommissionRedPointChanged;
					int[] array = new int[1];
					array[0] = 40;
					((RedPointComponent)(redPointComponent3)).SubscribeRedPointChange((System.Action)(action), (array));
					goto case 1;
				}
				case 2:
					if (num2 < ((RepeatedField<int>)(repeatedField)).Count)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					((ScenarioCommissionData)(self.CommissionData)).ClaimableScriptIds = (List<int>)(new List<int>());
					repeatedField = ((RoleLoginCultivateInfoMsg)(info)).CommissionClaimableScriptIdList;
					if (repeatedField == null)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					num = 4;
					break;
				default:
				{
					RedPointComponent redPointComponent = ((Entity)(self)).RedPointComp();
					if (redPointComponent == null)
					{
						redPointComponent2 = redPointComponent;
						num = 1;
					}
					else
					{
						redPointComponent2 = redPointComponent;
						num = 3;
					}
					break;
				}
				case 6:
					{
						((ScenarioCommissionData)(self.CommissionData)).ClaimableScriptIds.Add(((RepeatedField<int>)(repeatedField))[(num2)]);
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00e2;
					}
					IL_00e2:
					num = 2;
					break;
				}
			}
		}

		public static void SyncCommissionClaimableFromRedPoint(this ScenarioComponent self, int redFlag, IEnumerable<int> scriptIDs)
		{
			int num = 2;
			List<int> list = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			int current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list.Clear();
					break;
				case 1:
					list = new List<int>();
					((ScenarioCommissionData)(self.CommissionData)).ClaimableScriptIds = (List<int>)(list);
					goto IL_0038;
				case 4:
					if (redFlag <= 0)
					{
						num = 3;
						continue;
					}
					if (scriptIDs != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					list = ((ScenarioCommissionData)(self.CommissionData)).ClaimableScriptIds;
					if (list == null)
					{
						num = 1;
						continue;
					}
					goto IL_0038;
				case 0:
					{
						using (IEnumerator<int> enumerator = scriptIDs.GetEnumerator())
						{
							while (true)
							{
								IL_010e:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 4:
										((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission = (CultivationCommissionData)(new CultivationCommissionData());
										goto IL_018b;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00b9;
										}
										num = 2;
										continue;
									case 6:
										if (!list.Contains(current))
										{
											num = 1;
											continue;
										}
										break;
									case 3:
										if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission == null)
										{
											num = 4;
											continue;
										}
										goto IL_018b;
									case 1:
										list.Add(current);
										cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((current));
										if (cultivationCycleScriptDetailData != null)
										{
											num = 3;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current > 0)
										{
											num = 6;
											continue;
										}
										break;
									case 5:
										{
											((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).State = (EnumCommissionStatus)(2);
											break;
										}
										IL_018b:
										num = 5;
										continue;
									}
									goto IL_010e;
									continue;
									end_IL_00b9:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_0038:
					num = 4;
					continue;
				}
				break;
			}
			num = 4;
			Scene scene2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					return;
				case 3:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					break;
				}
				default:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 2;
					}
					else
					{
						scene2 = scene;
						num = 3;
					}
					break;
				}
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			}
		}

		public static bool IsCommissionOccupyingStatus(this ScenarioComponent self, EnumCommissionStatus status)
		{
			return (uint)status > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsAssistCardInCommission(this ScenarioComponent self, int cardId)
		{
			int num = 2;
			CommissionCacheData value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (cardId > 0)
					{
						num = 1;
						break;
					}
					goto IL_0074;
				case 1:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData != null)
					{
						num = 0;
						break;
					}
					goto IL_0074;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					{
						Dictionary<int, CommissionCacheData>.Enumerator enumerator = ((ScenarioCommissionData)(self.CommissionData)).CacheData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b9:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (((CommissionOccupiedData)(((CommissionCacheData)(value)).Occupied)).OccupiedAssistCardIds.Contains(cardId))
										{
											num = 0;
											continue;
										}
										break;
									default:
										value = enumerator.Current.Value;
										if (value != null)
										{
											num = 4;
											continue;
										}
										break;
									case 4:
										if (((CommissionCacheData)(value)).Occupied != null)
										{
											num = 3;
											continue;
										}
										break;
									case 0:
										return (byte)(1) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_009c;
									}
									goto IL_00b9;
									continue;
									end_IL_009c:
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
							_ => (byte)(0) != 0, 
						};
					}
					IL_0074:
					num = 3;
					break;
				}
			}
		}

		public static bool IsMemoryCardInCommission(this ScenarioComponent self, long cardId)
		{
			int num = 3;
			CommissionCacheData value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData == null)
					{
						goto IL_003d;
					}
					num = 0;
					break;
				default:
					if (cardId > 0)
					{
						num = 2;
						break;
					}
					goto IL_003d;
				case 1:
					return (byte)(0) != 0;
				case 0:
					{
						Dictionary<int, CommissionCacheData>.Enumerator enumerator = ((ScenarioCommissionData)(self.CommissionData)).CacheData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_011f:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (((CommissionOccupiedData)(((CommissionCacheData)(value)).Occupied)).OccupiedMemoryCardIds.Contains(cardId))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										return (byte)(1) != 0;
									case 1:
										if (((CommissionCacheData)(value)).Occupied != null)
										{
											num = 2;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_0097;
									default:
										value = enumerator.Current.Value;
										if (value != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_011f;
									continue;
									end_IL_0097:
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
					IL_003d:
					num = 1;
					break;
				}
			}
		}

		public static bool IsChessBagInCommission(this ScenarioComponent self, int bagId)
		{
			int num = 1;
			CommissionCacheData value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData == null)
					{
						goto IL_0034;
					}
					num = 3;
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					if (bagId >= 0)
					{
						num = 0;
						break;
					}
					goto IL_0034;
				case 3:
					{
						Dictionary<int, CommissionCacheData>.Enumerator enumerator = ((ScenarioCommissionData)(self.CommissionData)).CacheData.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010d:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										value = enumerator.Current.Value;
										if (value != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0093;
										}
										num = 1;
										continue;
									case 0:
										if (((CommissionCacheData)(value)).Occupied != null)
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										return (byte)(1) != 0;
									case 4:
										if (((CommissionOccupiedData)(((CommissionCacheData)(value)).Occupied)).OccupiedChessBagId == bagId)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_010d;
									continue;
									end_IL_0093:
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
							_ => (byte)(0) != 0, 
						};
					}
					IL_0034:
					num = 2;
					break;
				}
			}
		}

		public static bool IsCharacterInCommission(this ScenarioComponent self, cfg.ip_character.IPCharacterEnum characterIp)
		{
			int num;
			if (characterIp != cfg.ip_character.IPCharacterEnum.None)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0030;
			IL_0030:
			num = 2;
			goto IL_0009;
			IL_0009:
			CommissionCacheData value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData == null)
					{
						break;
					}
					num = 3;
					continue;
				default:
					if (characterIp != (cfg.ip_character.IPCharacterEnum)-1)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
				{
					Dictionary<int, CommissionCacheData>.Enumerator enumerator = ((ScenarioCommissionData)(self.CommissionData)).CacheData.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d1:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0094;
									}
									num = 1;
									continue;
								case 2:
									if (((CommissionCacheData)(value)).Occupied != null)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									if (((CommissionOccupiedData)(((CommissionCacheData)(value)).Occupied)).OccupiedCharacterIpIds.Contains(characterIp))
									{
										num = 3;
										continue;
									}
									break;
								case 3:
									return (byte)(1) != 0;
								default:
									value = enumerator.Current.Value;
									if (value != null)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_00d1;
								continue;
								end_IL_0094:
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
						_ => (byte)(0) != 0, 
					};
				}
				}
				break;
			}
			goto IL_0030;
		}

		public static void RemoveClaimableCommissionScript(this ScenarioComponent self, int scriptID)
		{
			int num = 1;
			Scene scene2 = default;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ScenarioCommissionData)(self.CommissionData)).ClaimableScriptIds.Remove(scriptID))
					{
						return;
					}
					num = 3;
					break;
				case 5:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene2)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 2;
					}
					break;
				}
				case 3:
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
						num = 5;
					}
					break;
				}
				case 0:
					return;
				case 4:
					return;
				case 2:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				}
			}
		}

		internal static CultivationStartupData GetStartupData(this ScenarioComponent self)
		{
			ScenarioComponent scenarioComponent2 = default;
						goto __obf_state_148_default;
			__obf_state_148_default:
				scenarioComponent2 = self;
				if (scenarioComponent2.StartupData == null)
				{
					goto __obf_state_148_0;
				}
				goto IL_0036;
			__obf_state_148_0:
				{
					ScenarioComponent scenarioComponent = scenarioComponent2;
					CultivationStartupData cultivationStartupData = new CultivationStartupData();
					((CultivationStartupData)(cultivationStartupData)).ScriptID = (0);
					((CultivationStartupData)(cultivationStartupData)).MemoryCards = (List<MemoryCardBriefData>)(new List<MemoryCardBriefData>());
					((CultivationStartupData)(cultivationStartupData)).ChessBagID = (0);
					((CultivationStartupData)(cultivationStartupData)).ChessCards = (List<ReflectionBagCardData>)(new List<ReflectionBagCardData>());
					((CultivationStartupData)(cultivationStartupData)).Characters = (List<IPCharacterData>)(new List<IPCharacterData>());
					((CultivationStartupData)(cultivationStartupData)).AssistCards = (List<Item_AssistCardData>)(new List<Item_AssistCardData>());
					scenarioComponent.StartupData = cultivationStartupData;
					goto IL_0036;
				}
			__obf_state_148_2:
				{
					return self.StartupData;
				}
			IL_0036:
				goto __obf_state_148_2;


		}

		public static int GetStartupScript(this ScenarioComponent self)
		{
			return ((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).ScriptID;
		}

		public static List<MemoryCardBriefData> GetStartupMemoryCards(this ScenarioComponent self)
		{
			return ((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).MemoryCards;
		}

		public static (int bagID, List<ReflectionBagCardData> chessCards) GetStartupChessBag(this ScenarioComponent self)
		{
			CultivationStartupData cultivationStartupData = ((ScenarioComponent)(self)).GetStartupData();
			return (bagID: ((CultivationStartupData)(cultivationStartupData)).ChessBagID, chessCards: ((CultivationStartupData)(cultivationStartupData)).ChessCards);
		}

		public static List<IPCharacterData> GetStartupIPCharacters(this ScenarioComponent self)
		{
			return ((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).Characters;
		}

		public static List<Item_AssistCardData> GetStartupAssistCards(this ScenarioComponent self)
		{
			return ((CultivationStartupData)(((ScenarioComponent)(self)).GetStartupData())).AssistCards;
		}

		public static void SetStartupScript(this ScenarioComponent self, int scriptID)
		{
			CultivationStartupData cultivationStartupData = ((ScenarioComponent)(self)).GetStartupData();
			((CultivationStartupData)(cultivationStartupData)).ScriptID = (scriptID);
			((CultivationStartupData)(cultivationStartupData)).MemoryCards.Clear();
			((CultivationStartupData)(cultivationStartupData)).ChessBagID = (0);
			((CultivationStartupData)(cultivationStartupData)).ChessCards.Clear();
			((CultivationStartupData)(cultivationStartupData)).Characters.Clear();
			((CultivationStartupData)(cultivationStartupData)).AssistCards.Clear();
			((CultivationStartupData)(cultivationStartupData)).Difficulty = (ExprUtility.Multiply((-1691519837), (0)));
		}

		private static bool IsAnyStartupScriptSelected(this ScenarioComponent self)
		{
			return (uint)((ScenarioComponent)(self)).GetStartupScript() > (uint)(0);
		}

		public static void SetStartupMemoryCards(this ScenarioComponent self, List<MemoryCardBriefData> memoryCards)
		{
			int num = 2;
			CultivationStartupData cultivationStartupData3 = default;
			CultivationStartupData cultivationStartupData = default;
			List<MemoryCardBriefData> list = default;
			while (true)
			{
				CultivationStartupData cultivationStartupData2;
				List<MemoryCardBriefData> list2;
				switch (num)
				{
				case 1:
					cultivationStartupData2 = cultivationStartupData3;
					list2 = new List<MemoryCardBriefData>(memoryCards);
					goto IL_0096;
				case 4:
				{
					CultivationStartupData cultivationStartupData4 = ((ScenarioComponent)(self)).GetStartupData();
					if (memoryCards == null)
					{
						cultivationStartupData3 = cultivationStartupData4;
						num = 0;
					}
					else
					{
						cultivationStartupData3 = cultivationStartupData4;
						num = 1;
					}
					break;
				}
				default:
					num = ((!ScenarioComponentSystem.IsAnyStartupScriptSelected((ScenarioComponent)(self))) ? 5 : 4);
					break;
				case 5:
					Log.LogError((string)("[Cultivation] 未选择启动剧本，无法设置回忆卡"));
					return;
				case 0:
					cultivationStartupData2 = cultivationStartupData3;
					list2 = new List<MemoryCardBriefData>();
					goto IL_0096;
				case 3:
					{
						((CultivationStartupData)(cultivationStartupData)).MemoryCards = (List<MemoryCardBriefData>)(list);
						return;
					}
					IL_0096:
					list = list2;
					cultivationStartupData = cultivationStartupData2;
					num = 3;
					break;
				}
			}
		}

		public static void SetStartupChessBag(this ScenarioComponent self, int chessBagID, List<ReflectionBagCardData> chessCards)
		{
			int num = 0;
			CultivationStartupData cultivationStartupData3 = default;
			CultivationStartupData cultivationStartupData = default;
			List<ReflectionBagCardData> list = default;
			while (true)
			{
				CultivationStartupData cultivationStartupData2;
				List<ReflectionBagCardData> list2;
				switch (num)
				{
				case 1:
					Log.LogError((string)("[Cultivation] 未选择启动剧本，无法设置心得卡背包"));
					return;
				case 4:
					cultivationStartupData2 = cultivationStartupData3;
					list2 = new List<ReflectionBagCardData>();
					goto IL_00a2;
				case 3:
				{
					CultivationStartupData cultivationStartupData4 = ((ScenarioComponent)(self)).GetStartupData();
					((CultivationStartupData)(cultivationStartupData4)).ChessBagID = (chessBagID);
					if (chessCards == null)
					{
						cultivationStartupData3 = cultivationStartupData4;
						num = 4;
					}
					else
					{
						cultivationStartupData3 = cultivationStartupData4;
						num = 5;
					}
					break;
				}
				default:
					num = ((!ScenarioComponentSystem.IsAnyStartupScriptSelected((ScenarioComponent)(self))) ? 1 : 3);
					break;
				case 5:
					cultivationStartupData2 = cultivationStartupData3;
					list2 = new List<ReflectionBagCardData>(chessCards);
					goto IL_00a2;
				case 2:
					{
						((CultivationStartupData)(cultivationStartupData)).ChessCards = (List<ReflectionBagCardData>)(list);
						return;
					}
					IL_00a2:
					list = list2;
					cultivationStartupData = cultivationStartupData2;
					num = 2;
					break;
				}
			}
		}

		public static void SetStartupIPCharacters(this ScenarioComponent self, List<IPCharacterData> characters)
		{
			int num = 4;
			CultivationStartupData cultivationStartupData3 = default;
			CultivationStartupData cultivationStartupData = default;
			List<IPCharacterData> list = default;
			while (true)
			{
				CultivationStartupData cultivationStartupData2;
				List<IPCharacterData> list2;
				switch (num)
				{
				case 0:
					Log.LogError((string)("[Cultivation] 未选择启动剧本，无法设置角色"));
					return;
				case 2:
				{
					CultivationStartupData cultivationStartupData4 = ((ScenarioComponent)(self)).GetStartupData();
					if (characters == null)
					{
						cultivationStartupData3 = cultivationStartupData4;
						num = 3;
					}
					else
					{
						cultivationStartupData3 = cultivationStartupData4;
						num = 1;
					}
					break;
				}
				case 1:
					cultivationStartupData2 = cultivationStartupData3;
					list2 = new List<IPCharacterData>(characters);
					goto IL_0096;
				default:
					num = (ScenarioComponentSystem.IsAnyStartupScriptSelected((ScenarioComponent)(self)) ? 2 : 0);
					break;
				case 3:
					cultivationStartupData2 = cultivationStartupData3;
					list2 = new List<IPCharacterData>();
					goto IL_0096;
				case 5:
					{
						((CultivationStartupData)(cultivationStartupData)).Characters = (List<IPCharacterData>)(list);
						return;
					}
					IL_0096:
					list = list2;
					cultivationStartupData = cultivationStartupData2;
					num = 5;
					break;
				}
			}
		}

		public static void SetStartupAssistCards(this ScenarioComponent self, List<Item_AssistCardData> assistCards)
		{
			int num = 4;
			CultivationStartupData cultivationStartupData3 = default;
			CultivationStartupData cultivationStartupData = default;
			List<Item_AssistCardData> list = default;
			while (true)
			{
				CultivationStartupData cultivationStartupData4;
				List<Item_AssistCardData> list2;
				switch (num)
				{
				case 3:
					cultivationStartupData4 = cultivationStartupData3;
					list2 = new List<Item_AssistCardData>();
					goto IL_0096;
				case 0:
					Log.LogError((string)("[Cultivation] 未选择启动剧本，无法设置协助卡"));
					return;
				case 1:
					cultivationStartupData4 = cultivationStartupData3;
					list2 = new List<Item_AssistCardData>(assistCards);
					goto IL_0096;
				default:
					num = (ScenarioComponentSystem.IsAnyStartupScriptSelected((ScenarioComponent)(self)) ? 2 : 0);
					break;
				case 2:
				{
					CultivationStartupData cultivationStartupData2 = ((ScenarioComponent)(self)).GetStartupData();
					if (assistCards == null)
					{
						cultivationStartupData3 = cultivationStartupData2;
						num = 3;
					}
					else
					{
						cultivationStartupData3 = cultivationStartupData2;
						num = 1;
					}
					break;
				}
				case 5:
					{
						((CultivationStartupData)(cultivationStartupData)).AssistCards = (List<Item_AssistCardData>)(list);
						return;
					}
					IL_0096:
					list = list2;
					cultivationStartupData = cultivationStartupData4;
					num = 5;
					break;
				}
			}
		}

		public static ICultivationScriptDetailData GetScriptDetail(this ScenarioComponent self, int scriptID)
		{
			if (self != null)
			{
				int num = 3;
				ICultivationScriptDetailData cultivationScriptDetailData2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 2:
						obj = ((ScenarioComponent)(self)).GetStoryScript((scriptID));
						goto IL_0094;
					case 0:
					{
						ICultivationScriptDetailData cultivationScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((scriptID));
						obj = cultivationScriptDetailData;
						if (obj == null)
						{
							cultivationScriptDetailData2 = (ICultivationScriptDetailData)obj;
							num = 2;
							continue;
						}
						goto IL_0094;
					}
					case 4:
					{
						ICultivationScriptDetailData cultivationScriptDetailData = cultivationScriptDetailData2;
						if (cultivationScriptDetailData != null)
						{
							return cultivationScriptDetailData;
						}
						num = 1;
						continue;
					}
					case 1:
						{
							return ((ScenarioComponent)(self)).GetGrandSlamScript((scriptID));
						}
						IL_0094:
						cultivationScriptDetailData2 = (ICultivationScriptDetailData)obj;
						num = 4;
						continue;
					}
					if (scriptID > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return null;
		}

		public static bool HasNewScriptRedPoint(this ScenarioComponent self, int scriptID)
		{
			int num;
			if (self != null)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0098;
			IL_0098:
			num = 7;
			goto IL_000b;
			IL_000b:
			ICultivationScriptDetailData cultivationScriptDetailData = default;
			RedPointComponent redPointComponent = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((ICultivationScriptDetailData)(cultivationScriptDetailData)).ScriptStatus == (EnumCultivateScriptStatus)(1);
				case 0:
					if (scriptID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					num = 5;
					continue;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					cultivationScriptDetailData = ((ScenarioComponent)(self)).GetScriptDetail((scriptID));
					num = ((cultivationScriptDetailData != null) ? 4 : 8);
					continue;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					redPointComponent = ((Entity)(self)).RedPointComp();
					if (redPointComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0088;
				case 1:
					if (((RedPointComponent)(redPointComponent)).HasSys((37), (scriptID)))
					{
						num = 2;
						continue;
					}
					goto IL_0088;
				case 8:
					{
						return (byte)(0) != 0;
					}
					IL_0088:
					num = 6;
					continue;
				}
				break;
			}
			goto IL_0098;
		}

		public static bool HasNewScriptRedPoint(this ScenarioComponent self, cfg.Cultivation.CCultivationChapter chapter)
		{
			int num = ((chapter == null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((ScenarioComponent)(self)).HasNewScriptRedPoint((((cfg.Cultivation.CCultivationChapter)(chapter)).StoryScriptID));
				case 0:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
				num = ((!((ScenarioComponent)(self)).HasNewScriptRedPoint((((cfg.Cultivation.CCultivationChapter)(chapter)).CultivationScriptID))) ? 1 : 0);
			}
		}

		public static void ClearNewScriptRedPoint(this ScenarioComponent self, params int[] scriptIDs)
		{
			if (self == null)
			{
				return;
			}
			int num = 11;
			Scene scene2 = default;
			List<int> list2 = default;
			int num3 = default;
			int num4 = default;
			RedPointComponent redPointComponent2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					scene2 = ((Entity)(self)).ClientScene();
					if (scene2 != null)
					{
						num = 14;
						break;
					}
					return;
				case 2:
					if (!list2.Contains(num3))
					{
						num = 13;
						break;
					}
					goto IL_0158;
				case 9:
					num = ((num4 >= scriptIDs.Length) ? 10 : 7);
					break;
				case 4:
					num4 += 1;
					goto IL_0170;
				default:
					if (!((Entity)(self)).IsDisposed && scriptIDs != null)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					((RedPointComponent)(redPointComponent2)).RemoveSysList((num2), (IList<int>)(list2));
					goto case 12;
				case 8:
				{
					num2 = 37;
					RedPointComponent redPointComponent = ((Entity)(self)).RedPointComp();
					if (redPointComponent == null)
					{
						redPointComponent2 = redPointComponent;
						num = 12;
					}
					else
					{
						redPointComponent2 = redPointComponent;
						num = 0;
					}
					break;
				}
				case 3:
					list2 = new List<int>();
					num4 = 0;
					goto IL_0170;
				case 10:
					if (list2.Count != 0)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					if (scriptIDs.Length != 0)
					{
						num = 3;
						break;
					}
					return;
				case 14:
					if (((Entity)(scene2)).IsDisposed)
					{
						return;
					}
					num = 8;
					break;
				case 12:
					num = 15;
					break;
				case 1:
					list2.Add(num3);
					goto IL_0158;
				case 13:
					if (((ScenarioComponent)(self)).HasNewScriptRedPoint((num3)))
					{
						num = 1;
						break;
					}
					goto IL_0158;
				case 7:
					num3 = scriptIDs[num4];
					if (num3 > 0)
					{
						num = 2;
						break;
					}
					goto IL_0158;
				case 15:
					{
						Scene scene = scene2;
						List<ZoneCultivateRedPointClearItem> list = new List<ZoneCultivateRedPointClearItem>();
						ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
						((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (num2);
						((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((IEnumerable<int>)(list2));
						list.Add(zoneCultivateRedPointClearItem);
						((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(scene), (IList<ZoneCultivateRedPointClearItem>)(list)))).Coroutine();
						return;
					}
					IL_0158:
					num = 4;
					break;
					IL_0170:
					num = 9;
					break;
				}
			}
		}

		public static void ClearCommissionRedPoint(this ScenarioComponent self, int scriptID)
		{
			if (self == null)
			{
				return;
			}
			RedPointComponent redPointComponent = default;
			int num2 = default;
			Scene scene2 = default;
						goto __obf_state_149_default;
			__obf_state_149_5:
				if (scriptID <= 0)
				{
					return;
				}
				goto __obf_state_149_1;
			__obf_state_149_6:
				redPointComponent = ((Entity)(self)).RedPointComp();
				if (redPointComponent == null)
				{
					return;
				}
				goto __obf_state_149_2;
			__obf_state_149_2:
				num2 = ExprUtility.Add((878968331), (-878968291));
				if (!((RedPointComponent)(redPointComponent)).HasSys((num2), (scriptID)))
				{
					return;
				}
				goto __obf_state_149_4;
			__obf_state_149_1:
				scene2 = ((Entity)(self)).ClientScene();
				if (scene2 == null)
				{
					return;
				}
				goto __obf_state_149_0;
			__obf_state_149_0:
				if (((Entity)(scene2)).IsDisposed)
				{
					return;
				}
				goto __obf_state_149_6;
			__obf_state_149_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_149_5;
			__obf_state_149_4:
				{
					List<int> list = new List<int>();
					list.Add(scriptID);
					((RedPointComponent)(redPointComponent)).RemoveSysList((num2), (IList<int>)(list));
					Scene scene = scene2;
					List<ZoneCultivateRedPointClearItem> list2 = new List<ZoneCultivateRedPointClearItem>();
					ZoneCultivateRedPointClearItem zoneCultivateRedPointClearItem = new ZoneCultivateRedPointClearItem();
					((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedPointId = (num2);
					((RepeatedField<int>)(((ZoneCultivateRedPointClearItem)(zoneCultivateRedPointClearItem)).RedSysList)).Add((scriptID));
					list2.Add(zoneCultivateRedPointClearItem);
					((ETTask<ZoneCultivateRedPointClearResp>)(RedPointNetworkUtil.RequestCultivateRedPointClear((Scene)(scene), (IList<ZoneCultivateRedPointClearItem>)(list2)))).Coroutine();
					return;
				}


		}

		public static bool HasSurveyRewardCanReceive(CultivationCycleScriptDetailData cycle)
		{
			object obj;
			if (cycle == null)
			{
				obj = null;
				goto IL_01da;
			}
			int num = 10;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			object obj2 = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 >= list.Count) ? 8 : 13);
					continue;
				case 2:
					if (cultivationInquiryBigStoryInfo.RewardList != null)
					{
						num = 12;
						continue;
					}
					goto IL_0187;
				case 0:
					list = (List<CultivationInquiryBigStoryInfo>)obj2;
					num = ((list == null) ? 9 : 11);
					continue;
				case 5:
					obj = null;
					break;
				case 13:
					cultivationInquiryBigStoryInfo = list[num2];
					if (cultivationInquiryBigStoryInfo != null)
					{
						num = 14;
						continue;
					}
					goto IL_0187;
				case 14:
					if (cultivationInquiryBigStoryInfo.Status == 2)
					{
						num = 2;
						continue;
					}
					goto IL_0187;
				case 15:
					return (byte)(1) != 0;
				default:
				{
					CultivationInquiryInfo cultivationInquiryInfo2 = ((CultivationCycleScriptDetailData)(cycle)).InquiryInfo;
					if (cultivationInquiryInfo2 == null)
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 5;
					}
					else
					{
						cultivationInquiryInfo = cultivationInquiryInfo2;
						num = 1;
					}
					continue;
				}
				case 1:
				{
					CultivationInquiryStoryInfo storyInfo = cultivationInquiryInfo.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 3;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 4;
					}
					continue;
				}
				case 3:
					obj = null;
					break;
				case 6:
					num2 += 1;
					goto IL_010d;
				case 12:
					if (cultivationInquiryBigStoryInfo.RewardList.Count > 0)
					{
						num = 15;
						continue;
					}
					goto IL_0187;
				case 11:
					num2 = 0;
					goto IL_010d;
				case 9:
					return (byte)(0) != 0;
				case 4:
					obj = cultivationInquiryStoryInfo.BigStoryInfo;
					break;
				case 8:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_010d:
					num = 7;
					continue;
					IL_0187:
					num = 6;
					continue;
				}
				break;
			}
			goto IL_01da;
			IL_01da:
			obj2 = obj;
			num = 0;
			goto IL_000b;
		}

		public static bool HasSurveyRewardCanReceive(this ScenarioComponent self, int scriptID)
		{
			int num;
			if (self != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002d;
			IL_002d:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					return (byte)(0) != 0;
				case 3:
					if (scriptID > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					return ScenarioComponentSystem.HasSurveyRewardCanReceive((CultivationCycleScriptDetailData)(((ScenarioComponent)(self)).GetCycleScript((scriptID))));
				}
				break;
			}
			goto IL_002d;
		}

		public static bool HasSurveyRewardCanReceive(this ScenarioComponent self, cfg.Cultivation.CCultivationChapter chapter)
		{
			return ((chapter != null) ? 1 : 0) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((ScenarioComponent)(self)).HasSurveyRewardCanReceive((((cfg.Cultivation.CCultivationChapter)(chapter)).CultivationScriptID)), 
			};
		}

		public static bool HasAnySurveyRewardCanReceive(this ScenarioComponent self)
		{
			int num;
			if (self != null)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00f4;
			IL_00f4:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			List<CultivationCycleScriptDetailData> cycleScripts = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num2 < cycleScripts.Count) ? 3 : 7);
					continue;
				case 5:
					return (byte)(1) != 0;
				case 3:
					num = ((!ScenarioComponentSystem.HasSurveyRewardCanReceive((CultivationCycleScriptDetailData)(cycleScripts[num2]))) ? 4 : 5);
					continue;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					cycleScripts = self.CycleScripts;
					num = ((cycleScripts == null) ? 8 : 0);
					continue;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005d;
				case 8:
					return (byte)(0) != 0;
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005d;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_005d:
					num = 6;
					continue;
				}
				if (!((Entity)(self)).IsDisposed)
				{
					num = 9;
					continue;
				}
				break;
			}
			goto IL_00f4;
		}

		[AsyncStateMachine(typeof(<EnsureScriptDataAsync>d__87))]
		public unsafe static ETTask<bool> EnsureScriptDataAsync(this ScenarioComponent self, bool force = false)
		{
			<EnsureScriptDataAsync>d__87 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.force = force;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<EnsureScriptDataAsync>d__87*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptInfo>d__88))]
		public unsafe static ETTask<bool> RequestCultivateScriptInfo(this ScenarioComponent self)
		{
			<RequestCultivateScriptInfo>d__88 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateScriptInfo>d__88*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void BroadcastScriptInfoResult(List<ETTask<bool>> waiters, bool success)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				while (true)
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (num >= waiters.Count)
							{
								return;
							}
							try
							{
								switch (0)
								{
								default:
									((ETTask<bool>)(waiters[num])).SetResult(((success ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									Log.LogError((string)("[Scenario] 唤醒剧本列表等待者异常: {0}"), (Exception)(ex2));
									break;
								}
								}
							}
							num2 = 0;
							continue;
						}
						break;
					}
					num += 1;
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptInfoSend>d__90))]
		private unsafe static ETTask<bool> RequestCultivateScriptInfoSend(this ScenarioComponent self)
		{
			<RequestCultivateScriptInfoSend>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateScriptInfoSend>d__90*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SyncFromCultivateScriptInfo(this ScenarioComponent self, IReadOnlyList<ZoneCultivateScriptPreviewMsg> scripts)
		{
			switch (0)
			{
			default:
			{
				self.CycleScripts = new List<CultivationCycleScriptDetailData>();
				self.StoryScripts = new List<CultivationStoryScriptDetailData>();
				self.GrandSlamScripts = new List<CultivationCycleScriptDetailData>();
				int num;
				using (IEnumerator<ZoneCultivateScriptPreviewMsg> enumerator = scripts.GetEnumerator())
				{
					ZoneCultivateScriptPreviewMsg current = default;
					while (true)
					{
						IL_0140:
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 4:
								self.GrandSlamScripts.Add(ScenarioComponentSystem.GetCultivationCycleScriptDetailDataFromServer((ZoneCultivateScriptPreviewMsg)(current)));
								break;
							case 0:
								switch ((cfg.Cultivation.EScriptType)((ZoneCultivateScriptPreviewMsg)(current)).ScriptType)
								{
								case cfg.Cultivation.EScriptType.GrandSlam:
									num = 4;
									continue;
								case cfg.Cultivation.EScriptType.Cultivation:
									num = 2;
									continue;
								case cfg.Cultivation.EScriptType.Story:
									num = 3;
									continue;
								}
								break;
							case 2:
								self.CycleScripts.Add(ScenarioComponentSystem.GetCultivationCycleScriptDetailDataFromServer((ZoneCultivateScriptPreviewMsg)(current)));
								break;
							case 3:
								self.StoryScripts.Add(ScenarioComponentSystem.GetCultivationStoryScriptDetailDataFromServer((ZoneCultivateScriptPreviewMsg)(current)));
								break;
							default:
								current = enumerator.Current;
								if (((ZoneCultivateScriptPreviewMsg)(current)).Visiable != 0)
								{
									num = 0;
									continue;
								}
								break;
							case 5:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_004e;
							}
							goto IL_0140;
							continue;
							end_IL_004e:
							break;
						}
						break;
					}
				}
				num = 2;
				Comparison<CultivationCycleScriptDetailData> comparison3 = default;
				List<CultivationCycleScriptDetailData> list3 = default;
				List<CultivationStoryScriptDetailData> list = default;
				Comparison<CultivationStoryScriptDetailData> comparison = default;
				while (true)
				{
					List<CultivationCycleScriptDetailData> list2;
					Comparison<CultivationCycleScriptDetailData> comparison2;
					List<CultivationStoryScriptDetailData> list4;
					Comparison<CultivationStoryScriptDetailData> comparison4;
					switch (num)
					{
					default:
						ScenarioComponentSystem.TrimCommissionRewards((ScenarioComponent)(self));
						list2 = self.CycleScripts;
						comparison2 = <>c.<>9__91_0;
						if (comparison2 == null)
						{
							comparison3 = comparison2;
							list3 = list2;
							num = 4;
							break;
						}
						goto IL_020c;
					case 1:
						list4 = list;
						comparison4 = (<>c.<>9__91_1 = (CultivationStoryScriptDetailData lhs, CultivationStoryScriptDetailData rhs) => ((CultivationStoryScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationStoryScriptDetailData)(rhs)).ShowOrder));
						goto IL_022c;
					case 3:
						list3.Sort(Comparer<CultivationCycleScriptDetailData>.Create(comparison3));
						list4 = self.StoryScripts;
						comparison4 = <>c.<>9__91_1;
						if (comparison4 == null)
						{
							comparison = comparison4;
							list = list4;
							num = 1;
							break;
						}
						goto IL_022c;
					case 4:
						list2 = list3;
						comparison2 = (<>c.<>9__91_0 = (CultivationCycleScriptDetailData lhs, CultivationCycleScriptDetailData rhs) => ((CultivationCycleScriptDetailData)(lhs)).ShowOrder.CompareTo(((CultivationCycleScriptDetailData)(rhs)).ShowOrder));
						goto IL_020c;
					case 0:
						{
							list.Sort(Comparer<CultivationStoryScriptDetailData>.Create(comparison));
							self.ScriptInfoLoaded = (byte)(1) != 0;
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((497226131));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							return;
						}
						IL_020c:
						comparison3 = comparison2;
						list3 = list2;
						num = 3;
						break;
						IL_022c:
						comparison = comparison4;
						list = list4;
						num = 0;
						break;
					}
				}
			}
			}
		}

		private static CultivationCycleScriptDetailData GetCultivationCycleScriptDetailDataFromServer(ZoneCultivateScriptPreviewMsg info)
		{
			int num = 8;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData22 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData21 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData28 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData30 = default;
			List<MemoryCardBriefData> list = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg3 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData24 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData26 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg5 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData5 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData7 = default;
			object obj3 = default;
			Func<int, int> func2 = default;
			object obj4 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData8 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData9 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData37 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData36 = default;
			object obj12 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg6 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData34 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData32 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData17 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData16 = default;
			object obj7 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData15 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData13 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData19 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData20 = default;
			object obj8 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData2 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData3 = default;
			object obj = default;
			while (true)
			{
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData11;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData10;
				object obj5;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData27;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData29;
				object obj10;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData23;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData25;
				object obj9;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData4;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData6;
				object obj2;
				Func<int, int> func;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData31;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData33;
				object obj11;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData12;
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData14;
				object obj6;
				switch (num)
				{
				case 5:
					cultivationCycleScriptDetailData11 = cultivationCycleScriptDetailData22;
					cultivationCycleScriptDetailData10 = cultivationCycleScriptDetailData21;
					obj5 = null;
					goto IL_0362;
				case 15:
					cultivationCycleScriptDetailData27 = cultivationCycleScriptDetailData28;
					cultivationCycleScriptDetailData29 = cultivationCycleScriptDetailData30;
					obj10 = list[0];
					goto IL_032f;
				case 0:
					cultivationCycleScriptDetailData11 = cultivationCycleScriptDetailData22;
					cultivationCycleScriptDetailData10 = cultivationCycleScriptDetailData21;
					obj5 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg3)).RewardTypeList;
					goto IL_0362;
				case 3:
					cultivationCycleScriptDetailData23 = cultivationCycleScriptDetailData24;
					cultivationCycleScriptDetailData25 = cultivationCycleScriptDetailData26;
					obj9 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg5)).CellBoxList;
					goto IL_03ee;
				case 13:
					cultivationCycleScriptDetailData23 = cultivationCycleScriptDetailData24;
					cultivationCycleScriptDetailData25 = cultivationCycleScriptDetailData26;
					obj9 = null;
					goto IL_03ee;
				case 7:
					cultivationCycleScriptDetailData4 = cultivationCycleScriptDetailData5;
					cultivationCycleScriptDetailData6 = cultivationCycleScriptDetailData7;
					obj2 = obj3;
					func = <>c.<>9__92_0;
					if (func == null)
					{
						func2 = func;
						obj4 = obj2;
						cultivationCycleScriptDetailData8 = cultivationCycleScriptDetailData6;
						cultivationCycleScriptDetailData9 = cultivationCycleScriptDetailData4;
						num = 14;
						continue;
					}
					goto IL_0386;
				case 12:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData39 = cultivationCycleScriptDetailData37;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData36)).BoardPreviews = (List<CultivationScriptBoardPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptCellBoxPreviewMsg>)(obj12), (Func<ZoneCultivateScriptCellBoxPreviewMsg, CultivationScriptBoardPreviewData>)(new Func<ZoneCultivateScriptCellBoxPreviewMsg, CultivationScriptBoardPreviewData>(GetScriptBoardPreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg8 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg8 == null)
					{
						zoneCultivateScriptRewardPreviewMsg6 = zoneCultivateScriptRewardPreviewMsg8;
						cultivationCycleScriptDetailData34 = cultivationCycleScriptDetailData39;
						cultivationCycleScriptDetailData32 = cultivationCycleScriptDetailData39;
						num = 17;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg6 = zoneCultivateScriptRewardPreviewMsg8;
						cultivationCycleScriptDetailData34 = cultivationCycleScriptDetailData39;
						cultivationCycleScriptDetailData32 = cultivationCycleScriptDetailData39;
						num = 4;
					}
					continue;
				}
				case 11:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData38 = cultivationCycleScriptDetailData17;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData16)).AchievementPreviews = (List<CultivationScriptAchievementPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptAchievementPreviewMsg>)(obj7), (Func<ZoneCultivateScriptAchievementPreviewMsg, CultivationScriptAchievementPreviewData>)(new Func<ZoneCultivateScriptAchievementPreviewMsg, CultivationScriptAchievementPreviewData>(GetScriptAchievementPreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg7 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg7 == null)
					{
						zoneCultivateScriptRewardPreviewMsg5 = zoneCultivateScriptRewardPreviewMsg7;
						cultivationCycleScriptDetailData26 = cultivationCycleScriptDetailData38;
						cultivationCycleScriptDetailData24 = cultivationCycleScriptDetailData38;
						num = 13;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg5 = zoneCultivateScriptRewardPreviewMsg7;
						cultivationCycleScriptDetailData26 = cultivationCycleScriptDetailData38;
						cultivationCycleScriptDetailData24 = cultivationCycleScriptDetailData38;
						num = 3;
					}
					continue;
				}
				case 14:
					cultivationCycleScriptDetailData4 = cultivationCycleScriptDetailData9;
					cultivationCycleScriptDetailData6 = cultivationCycleScriptDetailData8;
					obj2 = obj4;
					func = (<>c.<>9__92_0 = (int x) => x);
					goto IL_0386;
				case 4:
					cultivationCycleScriptDetailData31 = cultivationCycleScriptDetailData32;
					cultivationCycleScriptDetailData33 = cultivationCycleScriptDetailData34;
					obj11 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg6)).ChessList;
					goto IL_0421;
				case 1:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData35 = cultivationCycleScriptDetailData9;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData8)).DropRewardTypes = (List<int>)(ServerDataConverter.ToList((IEnumerable<int>)(obj4), (Func<int, int>)(func2)));
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData35)).SchedulePreviews = (List<CultivationScriptSchedulePreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateSchedulePreviewMsg>)(((ZoneCultivateScriptPreviewMsg)(info)).ScheduleList), (Func<ZoneCultivateSchedulePreviewMsg, CultivationScriptSchedulePreviewData>)(new Func<ZoneCultivateSchedulePreviewMsg, CultivationScriptSchedulePreviewData>(GetScriptSchedulePreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg4 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg4 == null)
					{
						zoneCultivateScriptRewardPreviewMsg = zoneCultivateScriptRewardPreviewMsg4;
						cultivationCycleScriptDetailData15 = cultivationCycleScriptDetailData35;
						cultivationCycleScriptDetailData13 = cultivationCycleScriptDetailData35;
						num = 2;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg = zoneCultivateScriptRewardPreviewMsg4;
						cultivationCycleScriptDetailData15 = cultivationCycleScriptDetailData35;
						cultivationCycleScriptDetailData13 = cultivationCycleScriptDetailData35;
						num = 9;
					}
					continue;
				}
				case 17:
					cultivationCycleScriptDetailData31 = cultivationCycleScriptDetailData32;
					cultivationCycleScriptDetailData33 = cultivationCycleScriptDetailData34;
					obj11 = null;
					goto IL_0421;
				case 6:
					cultivationCycleScriptDetailData27 = cultivationCycleScriptDetailData28;
					cultivationCycleScriptDetailData29 = cultivationCycleScriptDetailData30;
					obj10 = null;
					goto IL_032f;
				case 10:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData18 = cultivationCycleScriptDetailData19;
					((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData20)).MemoryCard = (MemoryCardBriefData)(obj8);
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg2 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg2 == null)
					{
						zoneCultivateScriptRewardPreviewMsg3 = zoneCultivateScriptRewardPreviewMsg2;
						cultivationCycleScriptDetailData21 = cultivationCycleScriptDetailData18;
						cultivationCycleScriptDetailData22 = cultivationCycleScriptDetailData18;
						num = 5;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg3 = zoneCultivateScriptRewardPreviewMsg2;
						cultivationCycleScriptDetailData21 = cultivationCycleScriptDetailData18;
						cultivationCycleScriptDetailData22 = cultivationCycleScriptDetailData18;
						num = 0;
					}
					continue;
				}
				case 9:
					cultivationCycleScriptDetailData12 = cultivationCycleScriptDetailData13;
					cultivationCycleScriptDetailData14 = cultivationCycleScriptDetailData15;
					obj6 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg)).AchievementList;
					goto IL_03bb;
				case 2:
					cultivationCycleScriptDetailData12 = cultivationCycleScriptDetailData13;
					cultivationCycleScriptDetailData14 = cultivationCycleScriptDetailData15;
					obj6 = null;
					goto IL_03bb;
				case 16:
					{
						CultivationCycleScriptDetailData cultivationCycleScriptDetailData = cultivationCycleScriptDetailData2;
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData3)).ChessPreviews = (List<CultivationScriptChessPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptChessPreviewMsg>)(obj), (Func<ZoneCultivateScriptChessPreviewMsg, CultivationScriptChessPreviewData>)(new Func<ZoneCultivateScriptChessPreviewMsg, CultivationScriptChessPreviewData>(GetScriptChessPreviewDataFromServer))));
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).InquiryInfo = (CultivationInquiryInfo)(ServerDataConverter.GetCultivationInquiryInfo((ZoneCultivateInquiryInfo)(((ZoneCultivateScriptPreviewMsg)(info)).InquiryInfo)));
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission = (CultivationCommissionData)(CultivationCommissionData.FromPreview((((ZoneCultivateScriptPreviewMsg)(info)).CommissionState), (((ZoneCultivateScriptPreviewMsg)(info)).CommissionFinishTs), (((ZoneCultivateScriptPreviewMsg)(info)).CommissionUnlockState)));
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).StartCount = (((ZoneCultivateScriptPreviewMsg)(info)).StartCount);
						((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).PassMaxDifficulty = (((ZoneCultivateScriptPreviewMsg)(info)).PassMaxDifficulty);
						return cultivationCycleScriptDetailData;
					}
					IL_0362:
					obj3 = obj5;
					cultivationCycleScriptDetailData7 = cultivationCycleScriptDetailData10;
					cultivationCycleScriptDetailData5 = cultivationCycleScriptDetailData11;
					num = 7;
					continue;
					IL_03bb:
					obj7 = obj6;
					cultivationCycleScriptDetailData16 = cultivationCycleScriptDetailData14;
					cultivationCycleScriptDetailData17 = cultivationCycleScriptDetailData12;
					num = 11;
					continue;
					IL_0386:
					func2 = func;
					obj4 = obj2;
					cultivationCycleScriptDetailData8 = cultivationCycleScriptDetailData6;
					cultivationCycleScriptDetailData9 = cultivationCycleScriptDetailData4;
					num = 1;
					continue;
					IL_03ee:
					obj12 = obj9;
					cultivationCycleScriptDetailData36 = cultivationCycleScriptDetailData25;
					cultivationCycleScriptDetailData37 = cultivationCycleScriptDetailData23;
					num = 12;
					continue;
					IL_0421:
					obj = obj11;
					cultivationCycleScriptDetailData3 = cultivationCycleScriptDetailData33;
					cultivationCycleScriptDetailData2 = cultivationCycleScriptDetailData31;
					num = 16;
					continue;
					IL_032f:
					obj8 = obj10;
					cultivationCycleScriptDetailData20 = cultivationCycleScriptDetailData29;
					cultivationCycleScriptDetailData19 = cultivationCycleScriptDetailData27;
					num = 10;
					continue;
				}
				Log.Info((string)(ZString.Format((string)("{0}_{1}"), (((ZoneCultivateScriptPreviewMsg)(info)).ScriptStatus), (((ZoneCultivateScriptPreviewMsg)(info)).ScriptId))));
				list = ServerDataConverter.ToList((IEnumerable<ZoneMemoryCardBriefInfo>)(((ZoneCultivateScriptPreviewMsg)(info)).MemoryCardBriefList), (Func<ZoneMemoryCardBriefInfo, MemoryCardBriefData>)(new Func<ZoneMemoryCardBriefInfo, MemoryCardBriefData>(ServerDataConverter.GetMemoryCardBriefData)));
				CultivationCycleScriptDetailData cultivationCycleScriptDetailData40 = new CultivationCycleScriptDetailData();
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ScriptID = (((ZoneCultivateScriptPreviewMsg)(info)).ScriptId);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ScriptType = (cfg.Cultivation.EScriptType)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptType);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ScriptStatus = (EnumCultivateScriptStatus)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptStatus);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).ShowOrder = (((ZoneCultivateScriptPreviewMsg)(info)).ShowOrder);
				((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData40)).UnlockTaskId = (((ZoneCultivateScriptPreviewMsg)(info)).UnlockTaskId);
				if (list.Count == 0)
				{
					cultivationCycleScriptDetailData30 = cultivationCycleScriptDetailData40;
					cultivationCycleScriptDetailData28 = cultivationCycleScriptDetailData40;
					num = 6;
				}
				else
				{
					cultivationCycleScriptDetailData30 = cultivationCycleScriptDetailData40;
					cultivationCycleScriptDetailData28 = cultivationCycleScriptDetailData40;
					num = 15;
				}
			}
		}

		private static void TrimCommissionRewards(ScenarioComponent self)
		{
			int num = 1;
			KeyValuePair<int, CommissionCacheData> current = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData == null)
					{
						return;
					}
					break;
				case 0:
				{
					List<int> list = new List<int>();
					Dictionary<int, CommissionCacheData>.Enumerator enumerator = ((ScenarioCommissionData)(self.CommissionData)).CacheData.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0081:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((current.Key));
									if (cultivationCycleScriptDetailData != null)
									{
										num = 4;
										continue;
									}
									goto IL_00aa;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0064;
									}
									num = 2;
									continue;
								case 4:
									if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission != null)
									{
										num = 1;
										continue;
									}
									goto IL_00aa;
								case 3:
									list.Add(current.Key);
									break;
								case 1:
									{
										if (((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).State != EnumCommissionStatus.ECommissionNone)
										{
											break;
										}
										goto IL_00aa;
									}
									IL_00aa:
									num = 3;
									continue;
								}
								goto IL_0081;
								continue;
								end_IL_0064:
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
					while (true)
					{
						switch (num)
						{
						case 1:
							if (num2 < list.Count)
							{
								num = 0;
								continue;
							}
							return;
						case 0:
							((ScenarioCommissionData)(self.CommissionData)).CacheData.Remove(list[num2]);
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
							break;
						default:
							num2 = ExprUtility.Multiply((-1691519837), (0));
							break;
						}
						num = 1;
					}
				}
				}
				num = 0;
			}
		}

		private static CultivationScriptSchedulePreviewData GetScriptSchedulePreviewDataFromServer(ZoneCultivateSchedulePreviewMsg info)
		{
			CultivationScriptSchedulePreviewData cultivationScriptSchedulePreviewData = new CultivationScriptSchedulePreviewData();
			((CultivationScriptSchedulePreviewData)(cultivationScriptSchedulePreviewData)).ScheduleID = (((ZoneCultivateSchedulePreviewMsg)(info)).ScheduleId);
			return cultivationScriptSchedulePreviewData;
		}

		private static CultivationScriptAchievementPreviewData GetScriptAchievementPreviewDataFromServer(ZoneCultivateScriptAchievementPreviewMsg info)
		{
			CultivationScriptAchievementPreviewData cultivationScriptAchievementPreviewData = new CultivationScriptAchievementPreviewData();
			((CultivationScriptAchievementPreviewData)(cultivationScriptAchievementPreviewData)).AchievementID = (((ZoneCultivateScriptAchievementPreviewMsg)(info)).AchievementId);
			((CultivationScriptAchievementPreviewData)(cultivationScriptAchievementPreviewData)).CompeteTimestamp = (((ZoneCultivateScriptAchievementPreviewMsg)(info)).CompleteTs);
			return cultivationScriptAchievementPreviewData;
		}

		private static CultivationScriptBoardPreviewData GetScriptBoardPreviewDataFromServer(ZoneCultivateScriptCellBoxPreviewMsg info)
		{
			CultivationScriptBoardPreviewData cultivationScriptBoardPreviewData = new CultivationScriptBoardPreviewData();
			((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData)).BoardID = (((ZoneCultivateScriptCellBoxPreviewMsg)(info)).CellBoxId);
			((CultivationScriptBoardPreviewData)(cultivationScriptBoardPreviewData)).Unlocked = ((((ZoneCultivateScriptCellBoxPreviewMsg)(info)).IsUnlock ? ((byte)1) : ((byte)0))) != 0;
			return cultivationScriptBoardPreviewData;
		}

		private static CultivationScriptChessPreviewData GetScriptChessPreviewDataFromServer(ZoneCultivateScriptChessPreviewMsg info)
		{
			CultivationScriptChessPreviewData cultivationScriptChessPreviewData = new CultivationScriptChessPreviewData();
			((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).ChessID = (((ZoneCultivateScriptChessPreviewMsg)(info)).ChessId);
			((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).ChessRarity = (cfg.Board.ERarityType)(((ZoneCultivateScriptChessPreviewMsg)(info)).Rarity);
			((CultivationScriptChessPreviewData)(cultivationScriptChessPreviewData)).Unlocked = ((((ZoneCultivateScriptChessPreviewMsg)(info)).IsUnlock ? ((byte)1) : ((byte)0))) != 0;
			return cultivationScriptChessPreviewData;
		}

		private static CultivationStoryScriptDetailData GetCultivationStoryScriptDetailDataFromServer(ZoneCultivateScriptPreviewMsg info)
		{
			int num = 7;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData18 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData19 = default;
			object obj5 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg5 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData11 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData9 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData13 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData14 = default;
			object obj4 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData38 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData39 = default;
			object obj12 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg6 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData33 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData31 = default;
			Func<int, int> func = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg3 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData15 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData16 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData29 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData28 = default;
			object obj9 = default;
			ZoneCultivatePlotScriptRewardPreviewMsg zoneCultivatePlotScriptRewardPreviewMsg = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData25 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData23 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData21 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData20 = default;
			object obj6 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData5 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData7 = default;
			ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData2 = default;
			CultivationStoryScriptDetailData cultivationStoryScriptDetailData3 = default;
			object obj = default;
			while (true)
			{
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData26;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData27;
				object obj8;
				Func<int, int> func2;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData30;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData32;
				object obj10;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData34;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData35;
				object obj11;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData8;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData10;
				object obj3;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData22;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData24;
				object obj7;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData4;
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData6;
				object obj2;
				switch (num)
				{
				case 1:
				{
					CultivationStoryScriptDetailData cultivationStoryScriptDetailData17 = cultivationStoryScriptDetailData18;
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData19)).BoardPreviews = (List<CultivationScriptBoardPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptCellBoxPreviewMsg>)(obj5), (Func<ZoneCultivateScriptCellBoxPreviewMsg, CultivationScriptBoardPreviewData>)(new Func<ZoneCultivateScriptCellBoxPreviewMsg, CultivationScriptBoardPreviewData>(GetScriptBoardPreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg4 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg4 == null)
					{
						zoneCultivateScriptRewardPreviewMsg5 = zoneCultivateScriptRewardPreviewMsg4;
						cultivationStoryScriptDetailData11 = cultivationStoryScriptDetailData17;
						cultivationStoryScriptDetailData9 = cultivationStoryScriptDetailData17;
						num = 13;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg5 = zoneCultivateScriptRewardPreviewMsg4;
						cultivationStoryScriptDetailData11 = cultivationStoryScriptDetailData17;
						cultivationStoryScriptDetailData9 = cultivationStoryScriptDetailData17;
						num = 14;
					}
					continue;
				}
				case 15:
					cultivationStoryScriptDetailData26 = cultivationStoryScriptDetailData13;
					cultivationStoryScriptDetailData27 = cultivationStoryScriptDetailData14;
					obj8 = obj4;
					func2 = (<>c.<>9__98_0 = (int x) => x);
					goto IL_0339;
				case 8:
				{
					CultivationStoryScriptDetailData cultivationStoryScriptDetailData37 = cultivationStoryScriptDetailData38;
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData39)).AchievementPreviews = (List<CultivationScriptAchievementPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptAchievementPreviewMsg>)(obj12), (Func<ZoneCultivateScriptAchievementPreviewMsg, CultivationScriptAchievementPreviewData>)(new Func<ZoneCultivateScriptAchievementPreviewMsg, CultivationScriptAchievementPreviewData>(GetScriptAchievementPreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg7 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg7 == null)
					{
						zoneCultivateScriptRewardPreviewMsg6 = zoneCultivateScriptRewardPreviewMsg7;
						cultivationStoryScriptDetailData33 = cultivationStoryScriptDetailData37;
						cultivationStoryScriptDetailData31 = cultivationStoryScriptDetailData37;
						num = 9;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg6 = zoneCultivateScriptRewardPreviewMsg7;
						cultivationStoryScriptDetailData33 = cultivationStoryScriptDetailData37;
						cultivationStoryScriptDetailData31 = cultivationStoryScriptDetailData37;
						num = 10;
					}
					continue;
				}
				case 11:
				{
					CultivationStoryScriptDetailData cultivationStoryScriptDetailData12 = cultivationStoryScriptDetailData13;
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData14)).DropRewardTypes = (List<int>)(ServerDataConverter.ToList((IEnumerable<int>)(obj4), (Func<int, int>)(func)));
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData12)).SchedulePreviews = (List<CultivationScriptSchedulePreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateSchedulePreviewMsg>)(((ZoneCultivateScriptPreviewMsg)(info)).ScheduleList), (Func<ZoneCultivateSchedulePreviewMsg, CultivationScriptSchedulePreviewData>)(new Func<ZoneCultivateSchedulePreviewMsg, CultivationScriptSchedulePreviewData>(GetScriptSchedulePreviewDataFromServer))));
					ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg2 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
					if (zoneCultivateScriptRewardPreviewMsg2 == null)
					{
						zoneCultivateScriptRewardPreviewMsg3 = zoneCultivateScriptRewardPreviewMsg2;
						cultivationStoryScriptDetailData15 = cultivationStoryScriptDetailData12;
						cultivationStoryScriptDetailData16 = cultivationStoryScriptDetailData12;
						num = 4;
					}
					else
					{
						zoneCultivateScriptRewardPreviewMsg3 = zoneCultivateScriptRewardPreviewMsg2;
						cultivationStoryScriptDetailData15 = cultivationStoryScriptDetailData12;
						cultivationStoryScriptDetailData16 = cultivationStoryScriptDetailData12;
						num = 5;
					}
					continue;
				}
				case 9:
					cultivationStoryScriptDetailData30 = cultivationStoryScriptDetailData31;
					cultivationStoryScriptDetailData32 = cultivationStoryScriptDetailData33;
					obj10 = null;
					goto IL_03a1;
				case 4:
					cultivationStoryScriptDetailData34 = cultivationStoryScriptDetailData16;
					cultivationStoryScriptDetailData35 = cultivationStoryScriptDetailData15;
					obj11 = null;
					goto IL_036e;
				case 6:
				{
					CultivationStoryScriptDetailData cultivationStoryScriptDetailData36 = cultivationStoryScriptDetailData29;
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData28)).ChessPreviews = (List<CultivationScriptChessPreviewData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateScriptChessPreviewMsg>)(obj9), (Func<ZoneCultivateScriptChessPreviewMsg, CultivationScriptChessPreviewData>)(new Func<ZoneCultivateScriptChessPreviewMsg, CultivationScriptChessPreviewData>(GetScriptChessPreviewDataFromServer))));
					((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData36)).InquiryInfo = (CultivationInquiryInfo)(ServerDataConverter.GetCultivationInquiryInfo((ZoneCultivateInquiryInfo)(((ZoneCultivateScriptPreviewMsg)(info)).InquiryInfo)));
					ZoneCultivatePlotScriptRewardPreviewMsg zoneCultivatePlotScriptRewardPreviewMsg2 = ((ZoneCultivateScriptPreviewMsg)(info)).PlotRewardList;
					if (zoneCultivatePlotScriptRewardPreviewMsg2 == null)
					{
						zoneCultivatePlotScriptRewardPreviewMsg = zoneCultivatePlotScriptRewardPreviewMsg2;
						cultivationStoryScriptDetailData25 = cultivationStoryScriptDetailData36;
						cultivationStoryScriptDetailData23 = cultivationStoryScriptDetailData36;
						num = 12;
					}
					else
					{
						zoneCultivatePlotScriptRewardPreviewMsg = zoneCultivatePlotScriptRewardPreviewMsg2;
						cultivationStoryScriptDetailData25 = cultivationStoryScriptDetailData36;
						cultivationStoryScriptDetailData23 = cultivationStoryScriptDetailData36;
						num = 2;
					}
					continue;
				}
				case 5:
					cultivationStoryScriptDetailData34 = cultivationStoryScriptDetailData16;
					cultivationStoryScriptDetailData35 = cultivationStoryScriptDetailData15;
					obj11 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg3)).AchievementList;
					goto IL_036e;
				case 10:
					cultivationStoryScriptDetailData30 = cultivationStoryScriptDetailData31;
					cultivationStoryScriptDetailData32 = cultivationStoryScriptDetailData33;
					obj10 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg6)).CellBoxList;
					goto IL_03a1;
				case 14:
					cultivationStoryScriptDetailData8 = cultivationStoryScriptDetailData9;
					cultivationStoryScriptDetailData10 = cultivationStoryScriptDetailData11;
					obj3 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg5)).ChessList;
					goto IL_03d4;
				case 12:
					cultivationStoryScriptDetailData22 = cultivationStoryScriptDetailData23;
					cultivationStoryScriptDetailData24 = cultivationStoryScriptDetailData25;
					obj7 = null;
					goto IL_0407;
				case 17:
					cultivationStoryScriptDetailData26 = cultivationStoryScriptDetailData21;
					cultivationStoryScriptDetailData27 = cultivationStoryScriptDetailData20;
					obj8 = obj6;
					func2 = <>c.<>9__98_0;
					if (func2 == null)
					{
						func = func2;
						obj4 = obj8;
						cultivationStoryScriptDetailData14 = cultivationStoryScriptDetailData27;
						cultivationStoryScriptDetailData13 = cultivationStoryScriptDetailData26;
						num = 15;
						continue;
					}
					goto IL_0339;
				case 2:
					cultivationStoryScriptDetailData22 = cultivationStoryScriptDetailData23;
					cultivationStoryScriptDetailData24 = cultivationStoryScriptDetailData25;
					obj7 = ((ZoneCultivatePlotScriptRewardPreviewMsg)(zoneCultivatePlotScriptRewardPreviewMsg)).RewardPreview;
					goto IL_0407;
				case 16:
					cultivationStoryScriptDetailData4 = cultivationStoryScriptDetailData5;
					cultivationStoryScriptDetailData6 = cultivationStoryScriptDetailData7;
					obj2 = null;
					goto IL_0315;
				case 13:
					cultivationStoryScriptDetailData8 = cultivationStoryScriptDetailData9;
					cultivationStoryScriptDetailData10 = cultivationStoryScriptDetailData11;
					obj3 = null;
					goto IL_03d4;
				case 0:
					cultivationStoryScriptDetailData4 = cultivationStoryScriptDetailData5;
					cultivationStoryScriptDetailData6 = cultivationStoryScriptDetailData7;
					obj2 = ((ZoneCultivateScriptRewardPreviewMsg)(zoneCultivateScriptRewardPreviewMsg)).RewardTypeList;
					goto IL_0315;
				case 3:
					{
						CultivationStoryScriptDetailData cultivationStoryScriptDetailData = cultivationStoryScriptDetailData2;
						((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData3)).Rewards = (List<CultivationStoryScriptRewardData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivatePlotScriptResultRewardPreviewMsg>)(obj), (Func<ZoneCultivatePlotScriptResultRewardPreviewMsg, CultivationStoryScriptRewardData>)(new Func<ZoneCultivatePlotScriptResultRewardPreviewMsg, CultivationStoryScriptRewardData>(GetCultivationStoryScriptRewardDataFromServer))));
						((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).CycleStoryInitInfo = (CCultivationCycleStoryInitInfo)(((ZoneCultivateScriptPreviewMsg)(info)).CycleStoryInitInfo);
						((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).StartCount = (((ZoneCultivateScriptPreviewMsg)(info)).StartCount);
						((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData)).InitAssistCards = (List<Item_AssistCardData>)(ServerDataConverter.ToList((IEnumerable<ZoneAssistCardCardInfo>)(((ZoneCultivateScriptPreviewMsg)(info)).InitAssistCardList), (Func<ZoneAssistCardCardInfo, Item_AssistCardData>)(new Func<ZoneAssistCardCardInfo, Item_AssistCardData>(ServerDataConverter.GetAssistCardData))));
						return cultivationStoryScriptDetailData;
					}
					IL_0315:
					obj6 = obj2;
					cultivationStoryScriptDetailData20 = cultivationStoryScriptDetailData6;
					cultivationStoryScriptDetailData21 = cultivationStoryScriptDetailData4;
					num = 17;
					continue;
					IL_0407:
					obj = obj7;
					cultivationStoryScriptDetailData3 = cultivationStoryScriptDetailData24;
					cultivationStoryScriptDetailData2 = cultivationStoryScriptDetailData22;
					num = 3;
					continue;
					IL_03d4:
					obj9 = obj3;
					cultivationStoryScriptDetailData28 = cultivationStoryScriptDetailData10;
					cultivationStoryScriptDetailData29 = cultivationStoryScriptDetailData8;
					num = 6;
					continue;
					IL_0339:
					func = func2;
					obj4 = obj8;
					cultivationStoryScriptDetailData14 = cultivationStoryScriptDetailData27;
					cultivationStoryScriptDetailData13 = cultivationStoryScriptDetailData26;
					num = 11;
					continue;
					IL_036e:
					obj12 = obj11;
					cultivationStoryScriptDetailData39 = cultivationStoryScriptDetailData35;
					cultivationStoryScriptDetailData38 = cultivationStoryScriptDetailData34;
					num = 8;
					continue;
					IL_03a1:
					obj5 = obj10;
					cultivationStoryScriptDetailData19 = cultivationStoryScriptDetailData32;
					cultivationStoryScriptDetailData18 = cultivationStoryScriptDetailData30;
					num = 1;
					continue;
				}
				CultivationStoryScriptDetailData cultivationStoryScriptDetailData40 = new CultivationStoryScriptDetailData();
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData40)).ScriptID = (((ZoneCultivateScriptPreviewMsg)(info)).ScriptId);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData40)).ScriptType = (cfg.Cultivation.EScriptType)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptType);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData40)).ScriptStatus = (EnumCultivateScriptStatus)(((ZoneCultivateScriptPreviewMsg)(info)).ScriptStatus);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData40)).ShowOrder = (((ZoneCultivateScriptPreviewMsg)(info)).ShowOrder);
				((CultivationStoryScriptDetailData)(cultivationStoryScriptDetailData40)).UnlockTaskId = (((ZoneCultivateScriptPreviewMsg)(info)).UnlockTaskId);
				ZoneCultivateScriptRewardPreviewMsg zoneCultivateScriptRewardPreviewMsg8 = ((ZoneCultivateScriptPreviewMsg)(info)).RewardList;
				if (zoneCultivateScriptRewardPreviewMsg8 == null)
				{
					zoneCultivateScriptRewardPreviewMsg = zoneCultivateScriptRewardPreviewMsg8;
					cultivationStoryScriptDetailData7 = cultivationStoryScriptDetailData40;
					cultivationStoryScriptDetailData5 = cultivationStoryScriptDetailData40;
					num = 16;
				}
				else
				{
					zoneCultivateScriptRewardPreviewMsg = zoneCultivateScriptRewardPreviewMsg8;
					cultivationStoryScriptDetailData7 = cultivationStoryScriptDetailData40;
					cultivationStoryScriptDetailData5 = cultivationStoryScriptDetailData40;
					num = 0;
				}
			}
		}

		private static CultivationStoryScriptRewardData GetCultivationStoryScriptRewardDataFromServer(ZoneCultivatePlotScriptResultRewardPreviewMsg info)
		{
			CultivationStoryScriptRewardData cultivationStoryScriptRewardData = new CultivationStoryScriptRewardData();
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).EndType = (cfg.Cultivation.ScriptEndType)(((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ResultType);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).ItemID = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ItemId);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).EndTagDesc = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).RewardTagDesc);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).IpId = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).IpId);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).ItemCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ItemCount);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).ScriptEndCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).ResultCount);
			((CultivationStoryScriptRewardData)(cultivationStoryScriptRewardData)).RewardGainCount = (((ZoneCultivatePlotScriptResultRewardPreviewMsg)(info)).RewardGainCount);
			return cultivationStoryScriptRewardData;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptUnlock>d__100))]
		public unsafe static ETTask<bool> RequestCultivateScriptUnlock(this ScenarioComponent self, int scriptID)
		{
			<RequestCultivateScriptUnlock>d__100 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateScriptUnlock>d__100*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptSelect>d__101))]
		public unsafe static ETTask<bool> RequestCultivateScriptSelect(this ScenarioComponent self)
		{
			<RequestCultivateScriptSelect>d__101 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateScriptSelect>d__101*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptSelect>d__102))]
		public unsafe static ETTask<bool> RequestCultivateScriptSelect(this ScenarioComponent self, CultivationStartupData startupData)
		{
			<RequestCultivateScriptSelect>d__102 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.startupData = startupData;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateScriptSelect>d__102*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateScriptSelect>d__103))]
		public unsafe static ETTask<bool> RequestCultivateScriptSelect(this ScenarioComponent self, int scriptID, List<int> memoryCards, List<int> characters, int chessBagID, List<int> chessCards, List<int> assistCards, int difficulty)
		{
			<RequestCultivateScriptSelect>d__103 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.memoryCards = memoryCards;
			obj.characters = characters;
			obj.chessBagID = chessBagID;
			obj.chessCards = chessCards;
			obj.assistCards = assistCards;
			obj.difficulty = difficulty;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateScriptSelect>d__103*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCommissionStart>d__104))]
		public unsafe static ETTask<bool> RequestCultivateCommissionStart(this ScenarioComponent self)
		{
			<RequestCultivateCommissionStart>d__104 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateCommissionStart>d__104*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCommissionCancel>d__105))]
		public unsafe static ETTask<bool> RequestCultivateCommissionCancel(this ScenarioComponent self, int scriptID)
		{
			<RequestCultivateCommissionCancel>d__105 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateCommissionCancel>d__105*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCommissionClaim>d__106))]
		public unsafe static ETTask<bool> RequestCultivateCommissionClaim(this ScenarioComponent self, int scriptID)
		{
			<RequestCultivateCommissionClaim>d__106 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateCommissionClaim>d__106*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCommissionConfirm>d__107))]
		public unsafe static ETTask<bool> RequestCultivateCommissionConfirm(this ScenarioComponent self, int scriptID, List<CultivateInheritResultData> inheritResult = null)
		{
			<RequestCultivateCommissionConfirm>d__107 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.inheritResult = inheritResult;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateCommissionConfirm>d__107*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCommissionQuery>d__108))]
		public unsafe static ETTask<bool> RequestCultivateCommissionQuery(this ScenarioComponent self, int scriptID)
		{
			<RequestCultivateCommissionQuery>d__108 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateCommissionQuery>d__108*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestCultivateCommissionQuery>d__109))]
		public unsafe static ETTask<bool> RequestCultivateCommissionQuery(this ScenarioComponent self, List<int> scriptIds)
		{
			<RequestCultivateCommissionQuery>d__109 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.scriptIds = scriptIds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(ScenarioComponentSystem.<RequestCultivateCommissionQuery>d__109*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SyncFromCommissionItem(this ScenarioComponent self, ZoneCultivateCommissionItem item)
		{
			int num = ((item != null) ? 9 : 13);
			CommissionSettlementPreviewReward commissionSettlementPreviewReward = default;
			ZoneCommissionUpgradeResult zoneCommissionUpgradeResult = default;
			int num2 = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			CommissionCacheData commissionCacheData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).ChessAwards.Add(new CultivationInheritChessData
					{
						ChessID = ((ZoneCommissionUpgradeResult)(zoneCommissionUpgradeResult)).ChessCardId,
						Level = ((ZoneCommissionUpgradeResult)(zoneCommissionUpgradeResult)).NewLevel
					});
					goto IL_0058;
				case 8:
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).MaxChessNum = (((Cfg.Cultivation.CultivationRating)(((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).Rating)).MaxNum);
					goto IL_02a8;
				case 2:
					zoneCommissionUpgradeResult = ((RepeatedField<ZoneCommissionUpgradeResult>)(((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).AwardList))[(num2)];
					if (zoneCommissionUpgradeResult != null)
					{
						num = 0;
						break;
					}
					goto IL_0058;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				case 9:
					cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((((ZoneCultivateCommissionItem)(item)).ScriptId));
					if (cultivationCycleScriptDetailData != null)
					{
						num = 3;
						break;
					}
					goto IL_01bb;
				case 3:
					((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).State = (EnumCommissionStatus)(((ZoneCultivateCommissionItem)(item)).Status);
					((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).FinishTs = (((ZoneCultivateCommissionItem)(item)).FinishTs);
					goto IL_01bb;
				case 1:
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).ChessAwards.Clear();
					if (((ZoneCultivateCommissionItem)(item)).PregenReward != null)
					{
						num = 7;
						break;
					}
					goto IL_01af;
				case 10:
					num2 = 0;
					goto IL_0061;
				case 15:
					commissionSettlementPreviewReward = ((CommissionCacheData)(commissionCacheData)).Reward;
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).ScriptId = (((ZoneCultivateCommissionItem)(item)).ScriptId);
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).Difficulty = (((ZoneCultivateCommissionItem)(item)).Difficulty);
					if (((ZoneCultivateCommissionItem)(item)).PregenReward != null)
					{
						num = 5;
						break;
					}
					goto IL_02a8;
				default:
					Log.LogError((string)("[Scenario][Network] 委托回包没有CommissionItem"));
					return;
				case 7:
					if (((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).AwardList != null)
					{
						num = 10;
						break;
					}
					goto IL_01af;
				case 4:
					commissionCacheData = ScenarioComponentSystem.EnsureCommissionCache((ScenarioComponent)(self), (((ZoneCultivateCommissionItem)(item)).ScriptId));
					if (((CommissionCacheData)(commissionCacheData)).Reward == null)
					{
						num = 14;
						break;
					}
					goto IL_0102;
				case 14:
					((CommissionCacheData)(commissionCacheData)).Reward = (CommissionSettlementPreviewReward)(new CommissionSettlementPreviewReward());
					goto IL_0102;
				case 5:
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).AssistExp = (((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).AssistExp);
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).RewardGrade = (((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).Grade);
					((CommissionSettlementPreviewReward)(commissionSettlementPreviewReward)).RewardPoint = (((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).Point);
					if (((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).Rating != null)
					{
						num = 8;
						break;
					}
					goto IL_02a8;
				case 11:
					if (num2 < ((RepeatedField<ZoneCommissionUpgradeResult>)(((ZoneCommissionPregenReward)(((ZoneCultivateCommissionItem)(item)).PregenReward)).AwardList)).Count)
					{
						num = 2;
						break;
					}
					goto IL_01af;
				case 12:
					{
						ScenarioComponentSystem.SyncCommissionOccupied((ScenarioComponent)(self), (ZoneCultivateCommissionItem)(item));
						return;
					}
					IL_0061:
					num = 11;
					break;
					IL_0102:
					num = 15;
					break;
					IL_0058:
					num = 6;
					break;
					IL_02a8:
					num = 1;
					break;
					IL_01af:
					num = 12;
					break;
					IL_01bb:
					num = 4;
					break;
				}
			}
		}

		private static CommissionCacheData EnsureCommissionCache(this ScenarioComponent self, int scriptID)
		{
			int num = 3;
			CommissionCacheData value;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((ScenarioCommissionData)(self.CommissionData)).CacheData.TryGetValue(scriptID, out value) || value == null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					if (((ScenarioCommissionData)(self.CommissionData)).CacheData == null)
					{
						num = 2;
						continue;
					}
					goto IL_004e;
				case 0:
					value = new CommissionCacheData();
					((ScenarioCommissionData)(self.CommissionData)).CacheData[scriptID] = value;
					break;
				case 2:
					{
						((ScenarioCommissionData)(self.CommissionData)).CacheData = (Dictionary<int, CommissionCacheData>)(new Dictionary<int, CommissionCacheData>());
						goto IL_004e;
					}
					IL_004e:
					num = 1;
					continue;
				}
				break;
			}
			return value;
		}

		private static void SyncCommissionOccupied(this ScenarioComponent self, ZoneCultivateCommissionItem item)
		{
			int num5 = default;
			int num4 = default;
			CommissionCacheData commissionCacheData = default;
			int num3 = default;
			CommissionOccupiedData commissionOccupiedData = default;
			int num2 = default;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_150_default;
			__obf_state_150_6:
				if (num5 >= ((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).CharacterIpIdList)).Count)
				{
					return;
				}
				goto __obf_state_150_2;
			__obf_state_150_10:
				if (num4 >= ((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).AssistCardIdList)).Count)
				{
					goto IL_02c4;
				}
				goto __obf_state_150_29;
			__obf_state_150_29:
				if (((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).AssistCardIdList))[(num4)] > 0)
				{
					goto __obf_state_150_27;
				}
				goto IL_0593;
			__obf_state_150_default:
				{
					EnumCommissionStatus enumCommissionStatus = (EnumCommissionStatus)((ZoneCultivateCommissionItem)(item)).Status;
					commissionCacheData = ScenarioComponentSystem.GetCommissionCache((ScenarioComponent)(self), (((ZoneCultivateCommissionItem)(item)).ScriptId));
					if (!((ScenarioComponent)(self)).IsCommissionOccupyingStatus((EnumCommissionStatus)((int)enumCommissionStatus)))
					{
						if (commissionCacheData == null)
						{
							return;
						}
						goto __obf_state_150_20;
					}
					if (commissionCacheData == null)
					{
						goto __obf_state_150_11;
					}
					goto IL_04ad;
				}
			__obf_state_150_12:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0446;
			__obf_state_150_0:
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessBagId = (((ZoneCultivateCommissionItem)(item)).ChessBagId);
				goto IL_0222;
			__obf_state_150_11:
				commissionCacheData = ScenarioComponentSystem.EnsureCommissionCache((ScenarioComponent)(self), (((ZoneCultivateCommissionItem)(item)).ScriptId));
				goto IL_04ad;
			__obf_state_150_23:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_055e;
			__obf_state_150_13:
				num5 += 1;
				goto IL_02d0;
			__obf_state_150_22:
				if (num3 >= ((RepeatedField<long>)(((ZoneCultivateCommissionItem)(item)).MemoryCardIdList)).Count)
				{
					goto IL_0149;
				}
				goto __obf_state_150_3;
			__obf_state_150_21:
				if (num2 < ((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).ChessCardIdList)).Count)
				{
					goto __obf_state_150_25;
				}
				goto IL_02ac;
			__obf_state_150_27:
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedAssistCardIds.Add(((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).AssistCardIdList))[(num4)]);
				goto IL_0593;
			__obf_state_150_17:
				if (((ZoneCultivateCommissionItem)(item)).ChessBagId >= 0)
				{
					goto __obf_state_150_0;
				}
				goto IL_0222;
			__obf_state_150_31:
				if (((ZoneCultivateCommissionItem)(item)).CharacterIpIdList != null)
				{
					goto __obf_state_150_28;
				}
				return;
			__obf_state_150_20:
				((CommissionCacheData)(commissionCacheData)).Occupied = (CommissionOccupiedData)(null);
				return;
			__obf_state_150_28:
				num5 = 0;
				goto IL_02d0;
			__obf_state_150_30:
				commissionOccupiedData = ((CommissionCacheData)(commissionCacheData)).Occupied;
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedAssistCardIds.Clear();
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedMemoryCardIds.Clear();
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedCharacterIpIds.Clear();
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessCardIds.Clear();
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessBagId = (-1);
				if (((ZoneCultivateCommissionItem)(item)).AssistCardIdList != null)
				{
					goto __obf_state_150_18;
				}
				goto IL_02c4;
			__obf_state_150_16:
				if (((ZoneCultivateCommissionItem)(item)).MemoryCardIdList != null)
				{
					goto __obf_state_150_15;
				}
				goto IL_0149;
			__obf_state_150_26:
				if (((ZoneCultivateCommissionItem)(item)).ChessCardIdList != null)
				{
					goto __obf_state_150_1;
				}
				goto IL_02ac;
			__obf_state_150_2:
				iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).CharacterIpIdList))[(num5)];
				if (iPCharacterEnum != cfg.ip_character.IPCharacterEnum.None)
				{
					goto __obf_state_150_24;
				}
				goto IL_042a;
			__obf_state_150_4:
				num4 += 1;
				goto IL_04b9;
			__obf_state_150_25:
				if (((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).ChessCardIdList))[(num2)] > 0)
				{
					goto __obf_state_150_8;
				}
				goto IL_01e9;
			__obf_state_150_19:
				if (((CommissionCacheData)(commissionCacheData)).Occupied == null)
				{
					goto __obf_state_150_14;
				}
				goto IL_01dd;
			__obf_state_150_24:
				if (iPCharacterEnum != (cfg.ip_character.IPCharacterEnum)-1)
				{
					goto __obf_state_150_5;
				}
				goto IL_042a;
			__obf_state_150_15:
				num3 = 0;
				goto IL_0446;
			__obf_state_150_14:
				((CommissionCacheData)(commissionCacheData)).Occupied = (CommissionOccupiedData)(new CommissionOccupiedData());
				goto IL_01dd;
			__obf_state_150_3:
				if (((RepeatedField<long>)(((ZoneCultivateCommissionItem)(item)).MemoryCardIdList))[(num3)] > 0)
				{
					goto __obf_state_150_9;
				}
				goto IL_04d7;
			__obf_state_150_5:
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedCharacterIpIds.Add(iPCharacterEnum);
				goto IL_042a;
			__obf_state_150_18:
				num4 = 0;
				goto IL_04b9;
			__obf_state_150_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_055e;
			__obf_state_150_9:
				((CommissionOccupiedData)(commissionOccupiedData)).OccupiedMemoryCardIds.Add(((RepeatedField<long>)(((ZoneCultivateCommissionItem)(item)).MemoryCardIdList))[(num3)]);
				goto IL_04d7;
			__obf_state_150_8:
				{
					((CommissionOccupiedData)(commissionOccupiedData)).OccupiedChessCardIds.Add(((RepeatedField<int>)(((ZoneCultivateCommissionItem)(item)).ChessCardIdList))[(num2)]);
					goto IL_01e9;
				}
			IL_04d7:
				goto __obf_state_150_12;
			IL_0222:
				goto __obf_state_150_26;
			IL_01dd:
				goto __obf_state_150_30;
			IL_01e9:
				goto __obf_state_150_23;
			IL_04b9:
				goto __obf_state_150_10;
			IL_0446:
				goto __obf_state_150_22;
			IL_042a:
				goto __obf_state_150_13;
			IL_0593:
				goto __obf_state_150_4;
			IL_02c4:
				goto __obf_state_150_16;
			IL_02ac:
				goto __obf_state_150_31;
			IL_04ad:
				goto __obf_state_150_19;
			IL_0149:
				goto __obf_state_150_17;
			IL_02d0:
				goto __obf_state_150_6;
			IL_055e:
				goto __obf_state_150_21;


		}

		private static void ClearCommissionLocal(this ScenarioComponent self, int scriptID)
		{
			int num = 1;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).ClearState();
					return;
				}
				((ScenarioComponent)(self)).RemoveCommissionReward((scriptID));
				cultivationCycleScriptDetailData = ((ScenarioComponent)(self)).GetCycleScript((scriptID));
				if (cultivationCycleScriptDetailData != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static ScenarioComponent ScenarioComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<ScenarioComponent>();
		}

		public static void AssembleDomainComponents(this ScenarioComponent self)
		{
			CrossDomainStagingComponent crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
			((CrossDomainStagingComponent)(crossDomainStagingComponent)).BeginStaging((ESystemDomainType)(6));
			((Entity)(crossDomainStagingComponent)).AddComponent<PlotRecapComponent>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		public static void DisassembleDomainComponents(this ScenarioComponent self)
		{
			((Entity)(((Entity)(self)).CrossDomainComp())).RemoveComponent<PlotRecapComponent>();
		}
	}
}
