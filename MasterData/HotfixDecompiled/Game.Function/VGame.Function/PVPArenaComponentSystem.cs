namespace VGame.Function
{
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPBalanceComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPBalanceComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPPeakComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPBalanceComponent))]
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPBalanceComponent))]
	public static class PVPArenaComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_PVPArenaComponent_ResetSystem : ResetSystem<PVPArenaComponent>
		{
			protected override void Reset(PVPArenaComponent self)
			{
				PVPArenaComponentSystem.Reset((PVPArenaComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCoreBoxSelected>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int idx;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0121;
						default:
							num2 = ((num != (1)) ? 0 : 4);
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(5)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0121;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f0;
						case 0:
							Log.Info((string)(ZString.Format((string)("[PVPArena] CoreBox Selected: idx={0}"), (idx))));
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).PVPArenaSelectCellBoxReq((idx)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01f0;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01f0:
							num2 = 6;
							continue;
							IL_0121:
							num2 = 3;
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
		private struct <OnFinalSettlementStart>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 6);
					EventSystem eventSystem4 = default;
					Scene scene4 = default;
					ref PVPFinalSettlementEvent reference2 = default;
					object obj = default;
					int num3 = default;
					ZoneArenaMainInfo zoneArenaMainInfo2 = default;
					ETTask eTTask = default;
					ZoneArenaMainInfo zoneArenaMainInfo4 = default;
					object obj3 = default;
					int num7 = default;
					int num6 = default;
					PVPFinalSettlementEvent pVPFinalSettlementEvent = default;
					EventSystem eventSystem2 = default;
					Scene scene2 = default;
					ref PVPFinalSettlementEvent reference = default;
					int totalBattleCount = default;
					while (true)
					{
						EventSystem eventSystem5;
						Scene scene5;
						ref PVPFinalSettlementEvent reference3;
						int num8;
						object obj2;
						int num4;
						int num5;
						switch (num2)
						{
						case 8:
							eventSystem5 = eventSystem4;
							scene5 = scene4;
							reference3 = ref reference2;
							num8 = 0;
							goto IL_02f6;
						case 2:
							obj2 = obj;
							num4 = num3;
							num5 = ((ZoneArenaMainInfo)(zoneArenaMainInfo2)).TotalBattleCnt;
							goto IL_02bc;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ec;
						case 1:
							eventSystem5 = eventSystem4;
							scene5 = scene4;
							reference3 = ref reference2;
							num8 = ((ZoneArenaMainInfo)(zoneArenaMainInfo4)).TotalBattleCnt;
							goto IL_02f6;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0104;
						case 11:
							obj2 = obj;
							num4 = num3;
							num5 = 0;
							goto IL_02bc;
						case 7:
						{
							Log.Info((string)(ZString.Format((string)(obj3), (num7), (num6), ((self.HasGiveUp ? ((byte)1) : ((byte)0))) != 0)));
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							pVPFinalSettlementEvent = new PVPFinalSettlementEvent
							{
								RewardData = ((PVPBalanceComponent)(((PVPArenaComponent)(self)).BalanceComp())).SettleReward,
								TotalWinCount = self.CurWinCount
							};
							ZoneArenaMainInfo zoneArenaMainInfo3 = ((PVPArenaComponent)(self)).ArenaMainInfo;
							if (zoneArenaMainInfo3 == null)
							{
								zoneArenaMainInfo4 = zoneArenaMainInfo3;
								reference2 = ref pVPFinalSettlementEvent;
								scene4 = scene3;
								eventSystem4 = eventSystem3;
								num2 = 8;
							}
							else
							{
								zoneArenaMainInfo4 = zoneArenaMainInfo3;
								reference2 = ref pVPFinalSettlementEvent;
								scene4 = scene3;
								eventSystem4 = eventSystem3;
								num2 = 1;
							}
							continue;
						}
						default:
							Log.Info((string)("[PVPArena] Final Settlement Start —— Request Settle"));
							if (((PVPBalanceComponent)(((PVPArenaComponent)(self)).BalanceComp())).SettleReward == null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0104;
						case 9:
						{
							int curWinCount = self.CurWinCount;
							ZoneArenaMainInfo zoneArenaMainInfo = ((PVPArenaComponent)(self)).ArenaMainInfo;
							if (zoneArenaMainInfo == null)
							{
								zoneArenaMainInfo2 = zoneArenaMainInfo;
								num3 = curWinCount;
								obj = "[PVPArena] Final Settlement Complete: Win={0}/{1}, GiveUp={2}";
								num2 = 11;
							}
							else
							{
								zoneArenaMainInfo2 = zoneArenaMainInfo;
								num3 = curWinCount;
								obj = "[PVPArena] Final Settlement Complete: Win={0}/{1}, GiveUp={2}";
								num2 = 2;
							}
							continue;
						}
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).PVPArenaSettleReq())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ec;
						case 0:
							{
								EventSystem eventSystem = eventSystem2;
								Scene scene = scene2;
								reference.TotalBattleCount = totalBattleCount;
								pVPFinalSettlementEvent.IsGiveUp = self.HasGiveUp;
								PVPFinalSettlementEvent pVPFinalSettlementEvent2 = pVPFinalSettlementEvent;
								TraceRt.ViewEnter((297459255));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPFinalSettlementEvent2));
								TraceRt.ViewExit();
								break;
							}
							IL_00ec:
							num2 = 4;
							continue;
							IL_02bc:
							num6 = num5;
							num7 = num4;
							obj3 = obj2;
							num2 = 7;
							continue;
							IL_02f6:
							totalBattleCount = num8;
							reference = ref reference3;
							scene2 = scene5;
							eventSystem2 = eventSystem5;
							num2 = 0;
							continue;
							IL_0104:
							num2 = 9;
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
		private struct <OnGiveUp>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							Log.Info((string)("[PVPArena] Player Give Up"));
							self.HasGiveUp = (byte)(1) != 0;
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).PVPArenaSettleReq())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0105;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0105;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0105:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnMatchSuccess>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(7)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_006b;
						default:
							num2 = ((num != (1)) ? 4 : 7);
							continue;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							Log.Info((string)("[PVPArena] Match Success"));
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PVPMatchResult
							{
								Result = (EPVPMatchResult)(0)
							}));
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_020d;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020d;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_020d:
							num2 = 0;
							continue;
							IL_006b:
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
		private struct <OnStartMatch>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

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
						2 => 10, 
						1 => 9, 
						0 => 5, 
						_ => 6, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0209;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(6)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00a3;
						default:
							Log.Info((string)("[PVPArena] Start Match"));
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(self)).ReportAbandonedBattleAsync())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0155;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 7 : 3);
							continue;
						case 4:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(self)).RequestStartMatch())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0209;
						case 5:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0155;
						case 3:
							flag = (byte)(0) != 0;
							break;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a3;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0209:
							num2 = 1;
							continue;
							IL_00a3:
							num2 = 2;
							continue;
							IL_0155:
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
		private struct <PVPArenaEnterConfirm>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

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
					int num2 = ((num != 0) ? 4 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((PVPArenaComponent)(self)).EnterNoReward = (((byte)(0))) != 0;
							flag = (byte)(1) != 0;
							break;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010c;
						case 2:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 0 : 1);
							continue;
						default:
							Log.Info((string)("[PVPArena] ShowEntry Confirm —— Enter Arena"));
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(self)).PVPArenaEnterReq(((((PVPArenaComponent)(self)).EnterNoReward ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_010c;
						case 0:
							{
								Log.Error((string)("[PVPArena] EnterReq failed, abort entry flow"));
								((PVPArenaComponent)(self)).ExitArena();
								flag = (byte)(0) != 0;
								break;
							}
							IL_010c:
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
		private struct <PVPArenaEnterReq>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool noReward;

			public PVPArenaComponent self;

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
					int num2 = ((num != 0) ? 1 : 0);
					ETTask<NetworkResult<ZoneArenaEnterResp>> eTTask = default;
					NetworkResult<ZoneArenaEnterResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ZoneArenaEnterReq zoneArenaEnterReq = new ZoneArenaEnterReq();
							((ZoneArenaEnterReq)(zoneArenaEnterReq)).IsNoReward = ((noReward ? ((byte)1) : ((byte)0))) != 0;
							ZoneArenaEnterReq zoneArenaEnterReq2 = zoneArenaEnterReq;
							Scene scene = ((Entity)(self)).ClientScene();
							Log.LogInfo((string)("[PVP][Network] ArenaEnterReq noReward={0}"), ((noReward ? ((byte)1) : ((byte)0))) != 0);
							eTTask = ((ETTask<NetworkResult<ZoneArenaEnterResp>>)(((NetworkComponent)(((Entity)(scene)).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaEnterResp>(((uint)51408898), (IMsg)(zoneArenaEnterReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaEnterResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0158;
						}
						case 2:
							if (((NetworkResult<ZoneArenaEnterResp>*)((nint)(&networkResult)))->Data == null)
							{
								goto IL_012c;
							}
							num2 = 6;
							continue;
						case 4:
							Log.Error((string)("[PVP][Network] ArenaEnterReq failed"));
							flag = (byte)(0) != 0;
							break;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneArenaEnterResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneArenaEnterResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 2;
								continue;
							}
							goto IL_012c;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneArenaEnterResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0158;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaEnterResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							{
								PVPArenaComponentSystem.PVPArenaEnterResp((PVPArenaComponent)(self), (ZoneArenaEnterResp)(((NetworkResult<ZoneArenaEnterResp>*)((nint)(&networkResult)))->Data));
								flag = (byte)(1) != 0;
								break;
							}
							IL_012c:
							num2 = 4;
							continue;
							IL_0158:
							num2 = 3;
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
		private struct <PVPArenaMainInfoReq>d__76 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

			public bool silently;

			private Scene <scene>5__2;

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
					int num2 = ((num == 0) ? 6 : 2);
					int num4 = default;
					RetInfo retInfo2 = default;
					NetworkResult<ZoneArenaMainInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneArenaMainInfoResp>> eTTask = default;
					int num5 = default;
					ZoneArenaMainInfoResp zoneArenaMainInfoResp = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 11:
							Log.LogWarning((string)("[PVP][Network] ArenaMainInfoResp 失败, retCode: {0}"), (num4));
							if (!silently)
							{
								num2 = 9;
								continue;
							}
							goto IL_0094;
						case 5:
							num3 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_02c8;
						case 9:
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num4), (Scene)(<scene>5__2), (System.Action)(null));
							goto IL_0094;
						case 12:
							flag = (byte)(0) != 0;
							break;
						case 10:
							networkResult = ((ETTask<NetworkResult<ZoneArenaMainInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneArenaMainInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 3 : 12);
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaMainInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							num4 = num5;
							num2 = ((num4 != 0) ? 11 : 7);
							continue;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneArenaMainInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017d;
						case 3:
						{
							zoneArenaMainInfoResp = ((NetworkResult<ZoneArenaMainInfoResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo = ((ZoneArenaMainInfoResp)(zoneArenaMainInfoResp)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 1;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 5;
							}
							continue;
						}
						default:
						{
							ZoneArenaMainInfoReq zoneArenaMainInfoReq = new ZoneArenaMainInfoReq();
							<scene>5__2 = ((Entity)(self)).ClientScene();
							eTTask = ((ETTask<NetworkResult<ZoneArenaMainInfoResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaMainInfoResp>(((uint)ExprUtility.Add((283060298), (-231651401))), (IMsg)(zoneArenaMainInfoReq), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaMainInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_017d;
						}
						case 4:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 1:
							num3 = 0;
							goto IL_02c8;
						case 7:
							{
								PVPArenaComponentSystem.PVPArenaMainInfoResp((PVPArenaComponent)(self), (ZoneArenaMainInfoResp)(zoneArenaMainInfoResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_0094:
							num2 = 4;
							continue;
							IL_017d:
							num2 = 10;
							continue;
							IL_02c8:
							num5 = num3;
							num2 = 8;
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <PVPArenaRoundRewardReq>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>> <>t__builder;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				IList<ZoneArenaRoundRewardInfo> list;
				try
				{
					int num2 = ((num != 0) ? 9 : 7);
					ETTask<NetworkResult<ZoneArenaGetRoundRewardResp>> eTTask = default;
					object obj3 = default;
					RepeatedField<ZoneArenaRoundRewardInfo> repeatedField = default;
					ZoneArenaGetRoundRewardResp zoneArenaGetRoundRewardResp2 = default;
					RetInfo retInfo = default;
					int? num7 = default;
					int valueOrDefault = default;
					NetworkResult<ZoneArenaGetRoundRewardResp> networkResult = default;
					object obj = default;
					int num3 = default;
					while (true)
					{
						int? num4;
						object obj2;
						int num5;
						switch (num2)
						{
						case 1:
							num4 = null;
							goto IL_02c5;
						default:
						{
							ZoneArenaGetRoundRewardReq zoneArenaGetRoundRewardReq = new ZoneArenaGetRoundRewardReq();
							eTTask = ((ETTask<NetworkResult<ZoneArenaGetRoundRewardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaGetRoundRewardResp>(((uint)ExprUtility.Xor((-1286495253), (-1337863197))), (IMsg)(zoneArenaGetRoundRewardReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaGetRoundRewardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01d6;
						}
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaGetRoundRewardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneArenaGetRoundRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d6;
						case 11:
							obj2 = obj3;
							num5 = ((RepeatedField<ZoneArenaRoundRewardInfo>)(repeatedField)).Count;
							goto IL_02f3;
						case 5:
						{
							RetInfo retInfo2 = ((ZoneArenaGetRoundRewardResp)(zoneArenaGetRoundRewardResp2)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 0;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 8;
							}
							continue;
						}
						case 4:
							obj2 = obj3;
							num5 = 0;
							goto IL_02f3;
						case 8:
							num4 = ((RetInfo)(retInfo)).RetCode;
							goto IL_02c5;
						case 12:
						{
							int? num6 = num7;
							valueOrDefault = num6.GetValueOrDefault();
							num2 = ((!((NetworkResult<ZoneArenaGetRoundRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess || valueOrDefault != 0) ? 13 : 6);
							continue;
						}
						case 6:
						{
							RepeatedField<ZoneArenaRoundRewardInfo> repeatedField2 = ((ZoneArenaGetRoundRewardResp)(((NetworkResult<ZoneArenaGetRoundRewardResp>*)((nint)(&networkResult)))->Data)).RoundRewardList;
							if (repeatedField2 == null)
							{
								repeatedField = repeatedField2;
								obj3 = "[PVP][Network] ArenaGetRoundRewardResp: {0} 档";
								num2 = 4;
							}
							else
							{
								repeatedField = repeatedField2;
								obj3 = "[PVP][Network] ArenaGetRoundRewardResp: {0} 档";
								num2 = 11;
							}
							continue;
						}
						case 10:
						{
							networkResult = ((ETTask<NetworkResult<ZoneArenaGetRoundRewardResp>>)(eTTask)).GetResult();
							ZoneArenaGetRoundRewardResp zoneArenaGetRoundRewardResp = ((NetworkResult<ZoneArenaGetRoundRewardResp>*)((nint)(&networkResult)))->Data;
							if (zoneArenaGetRoundRewardResp == null)
							{
								zoneArenaGetRoundRewardResp2 = zoneArenaGetRoundRewardResp;
								num2 = 1;
							}
							else
							{
								zoneArenaGetRoundRewardResp2 = zoneArenaGetRoundRewardResp;
								num2 = 5;
							}
							continue;
						}
						case 13:
							Log.LogWarning((string)("[PVP][Network] ArenaGetRoundRewardResp 失败, retCode: {0}"), (valueOrDefault));
							list = null;
							break;
						case 0:
							num4 = null;
							goto IL_02c5;
						case 2:
							{
								Log.LogInfo((string)(obj), (num3));
								list = ((ZoneArenaGetRoundRewardResp)(((NetworkResult<ZoneArenaGetRoundRewardResp>*)((nint)(&networkResult)))->Data)).RoundRewardList;
								break;
							}
							IL_02f3:
							num3 = num5;
							obj = obj2;
							num2 = 2;
							continue;
							IL_02c5:
							num7 = num4;
							num2 = 12;
							continue;
							IL_01d6:
							num2 = 10;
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
					((ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((IList<ZoneArenaRoundRewardInfo>)(list));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PVPArenaSelectCellBoxReq>d__78 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int idx;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 1);
					NetworkResult<ZoneArenaSelectCellBoxResp> networkResult = default;
					ETTask<NetworkResult<ZoneArenaSelectCellBoxResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							PVPArenaComponentSystem.PVPArenaSelectCellBoxResp((PVPArenaComponent)(self), (ZoneArenaSelectCellBoxResp)(((NetworkResult<ZoneArenaSelectCellBoxResp>*)((nint)(&networkResult)))->Data));
							goto end_IL_0030;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaSelectCellBoxResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneArenaSelectCellBoxResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneArenaSelectCellBoxResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneArenaSelectCellBoxResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0030;
						default:
						{
							ZoneArenaSelectCellBoxReq zoneArenaSelectCellBoxReq = new ZoneArenaSelectCellBoxReq();
							((ZoneArenaSelectCellBoxReq)(zoneArenaSelectCellBoxReq)).Idx = (idx);
							eTTask = ((ETTask<NetworkResult<ZoneArenaSelectCellBoxResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaSelectCellBoxResp>(((uint)51408901), (IMsg)(zoneArenaSelectCellBoxReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaSelectCellBoxResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						}
						num2 = 3;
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
		private struct <PVPArenaSettleReq>d__81 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask<NetworkResult<ZoneArenaSettleResp>> eTTask = default;
					NetworkResult<ZoneArenaSettleResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ZoneArenaSettleReq zoneArenaSettleReq = new ZoneArenaSettleReq();
							eTTask = ((ETTask<NetworkResult<ZoneArenaSettleResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaSettleResp>(((uint)ExprUtility.Xor((-1953891264), (-2003203001))), (IMsg)(zoneArenaSettleReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaSettleResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneArenaSettleResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaSettleResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							PVPArenaComponentSystem.PVPArenaSettleResp((PVPArenaComponent)(self), (ZoneArenaSettleResp)(((NetworkResult<ZoneArenaSettleResp>*)((nint)(&networkResult)))->Data));
							goto end_IL_0030;
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneArenaSettleResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneArenaSettleResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0030;
						}
						num2 = 4;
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
		private struct <PVPFightPvpEndReportReq>d__83 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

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
					int num2 = ((num == 0) ? 27 : 15);
					PvpEndRespExtraParam pvpEndRespExtraParam = default;
					object obj31 = default;
					object obj4 = default;
					object obj15 = default;
					int num37 = default;
					int num36 = default;
					int num28 = default;
					int num26 = default;
					object obj11 = default;
					object obj22 = default;
					int num53 = default;
					int num55 = default;
					int num57 = default;
					int num59 = default;
					ZoneFightPvpGameEndResp zoneFightPvpGameEndResp4 = default;
					RepeatedField<ItemMsg> repeatedField3 = default;
					int num47 = default;
					int num45 = default;
					int num43 = default;
					int num41 = default;
					object obj19 = default;
					NetworkResult<ZoneFightPvpGameEndResp> networkResult = default;
					ETTask<NetworkResult<ZoneFightPvpGameEndResp>> eTTask = default;
					object obj20 = default;
					int num51 = default;
					int num50 = default;
					int num49 = default;
					ZoneFightPvpGameEndResp zoneFightPvpGameEndResp = default;
					int num19 = default;
					int num17 = default;
					int num15 = default;
					object obj6 = default;
					object obj17 = default;
					int num39 = default;
					int num34 = default;
					object obj14 = default;
					object obj9 = default;
					RetInfo retInfo2 = default;
					PVPBattleReportCache pVPBattleReportCache = default;
					ZoneFightPvpGameEndResp zoneFightPvpGameEndResp3 = default;
					object obj29 = default;
					ZoneFightPvpGameEndResp zoneFightPvpGameEndResp8 = default;
					object obj28 = default;
					int? num70 = default;
					object obj7 = default;
					int num21 = default;
					int num22 = default;
					int num23 = default;
					RepeatedField<ItemMsg> repeatedField2 = default;
					object obj24 = default;
					int num61 = default;
					int num63 = default;
					int num65 = default;
					int? num66 = default;
					object obj2 = default;
					int num4 = default;
					int num6 = default;
					int num8 = default;
					int num10 = default;
					int? num12 = default;
					while (true)
					{
						object obj18;
						int num40;
						int num42;
						int num44;
						int num46;
						int? num48;
						object obj10;
						int num25;
						int num27;
						int num29;
						object obj13;
						int num33;
						int num35;
						object obj8;
						int? num24;
						object obj26;
						object obj3;
						int num13;
						object obj5;
						int num14;
						int num16;
						int num18;
						int? num20;
						switch (num2)
						{
						case 1:
							pvpEndRespExtraParam = (PvpEndRespExtraParam)obj31;
							if (pvpEndRespExtraParam == null)
							{
								obj4 = "[PVP][Network] FightPvpGameEndResp: end_type={0} win={1}(+{2}) bonus={3} groupBonus={4}";
								num2 = 23;
							}
							else
							{
								obj4 = "[PVP][Network] FightPvpGameEndResp: end_type={0} win={1}(+{2}) bonus={3} groupBonus={4}";
								num2 = 17;
							}
							continue;
						case 33:
						{
							object obj30 = obj15;
							int num71 = num37;
							int num72 = num36;
							if (pvpEndRespExtraParam == null)
							{
								num28 = num72;
								num26 = num71;
								obj11 = obj30;
								num2 = 18;
							}
							else
							{
								num28 = num72;
								num26 = num71;
								obj11 = obj30;
								num2 = 4;
							}
							continue;
						}
						case 11:
							obj18 = obj22;
							num40 = num53;
							num42 = num55;
							num44 = num57;
							num46 = num59;
							num48 = null;
							goto IL_078b;
						case 30:
						{
							object obj21 = obj22;
							int num52 = num53;
							int num54 = num55;
							int num56 = num57;
							int num58 = num59;
							RepeatedField<ItemMsg> repeatedField4 = ((ZoneFightPvpGameEndResp)(zoneFightPvpGameEndResp4)).GroupBonus;
							if (repeatedField4 == null)
							{
								repeatedField3 = repeatedField4;
								num47 = num58;
								num45 = num56;
								num43 = num54;
								num41 = num52;
								obj19 = obj21;
								num2 = 22;
							}
							else
							{
								repeatedField3 = repeatedField4;
								num47 = num58;
								num45 = num56;
								num43 = num54;
								num41 = num52;
								obj19 = obj21;
								num2 = 19;
							}
							continue;
						}
						case 18:
							obj10 = obj11;
							num25 = num26;
							num27 = num28;
							num29 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_06a9;
						case 29:
							networkResult = ((ETTask<NetworkResult<ZoneFightPvpGameEndResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPvpGameEndResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 8 : 3);
							continue;
						case 5:
						{
							object obj25 = obj20;
							int num67 = num51;
							int num68 = num50;
							int num69 = num49;
							ZoneFightPvpGameEndResp zoneFightPvpGameEndResp6 = ((NetworkResult<ZoneFightPvpGameEndResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPvpGameEndResp6 == null)
							{
								zoneFightPvpGameEndResp = zoneFightPvpGameEndResp6;
								num19 = num69;
								num17 = num68;
								num15 = num67;
								obj6 = obj25;
								num2 = 24;
							}
							else
							{
								zoneFightPvpGameEndResp = zoneFightPvpGameEndResp6;
								num19 = num69;
								num17 = num68;
								num15 = num67;
								obj6 = obj25;
								num2 = 14;
							}
							continue;
						}
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPvpGameEndResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 34:
						{
							object obj16 = obj17;
							int num38 = num39;
							if (pvpEndRespExtraParam == null)
							{
								num34 = num38;
								obj14 = obj16;
								num2 = 16;
							}
							else
							{
								num34 = num38;
								obj14 = obj16;
								num2 = 32;
							}
							continue;
						}
						case 16:
							obj13 = obj14;
							num33 = num34;
							num35 = 0;
							goto IL_0673;
						case 26:
							obj8 = obj9;
							num24 = ((RetInfo)(retInfo2)).RetCode;
							goto IL_05ed;
						default:
							pVPBattleReportCache = ((PVPArenaComponent)(self)).BattleReport;
							num2 = ((pVPBattleReportCache == null) ? 10 : 31);
							continue;
						case 6:
							obj26 = ((ZoneFightPvpGameEndResp)(zoneFightPvpGameEndResp3)).ExtraParam;
							goto IL_0619;
						case 22:
							obj18 = obj19;
							num40 = num41;
							num42 = num43;
							num44 = num45;
							num46 = num47;
							num48 = null;
							goto IL_078b;
						case 28:
							obj8 = obj29;
							num24 = null;
							goto IL_05ed;
						case 0:
						{
							object obj32 = obj29;
							RetInfo retInfo = ((ZoneFightPvpGameEndResp)(zoneFightPvpGameEndResp8)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								obj9 = obj32;
								num2 = 21;
							}
							else
							{
								retInfo2 = retInfo;
								obj9 = obj32;
								num2 = 26;
							}
							continue;
						}
						case 3:
						{
							ZoneFightPvpGameEndResp zoneFightPvpGameEndResp7 = ((NetworkResult<ZoneFightPvpGameEndResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPvpGameEndResp7 == null)
							{
								zoneFightPvpGameEndResp8 = zoneFightPvpGameEndResp7;
								obj29 = "[PVP][Network] FightPvpGameEndResp 失败, retCode={0}";
								num2 = 28;
							}
							else
							{
								zoneFightPvpGameEndResp8 = zoneFightPvpGameEndResp7;
								obj29 = "[PVP][Network] FightPvpGameEndResp 失败, retCode={0}";
								num2 = 0;
							}
							continue;
						}
						case 23:
							obj3 = obj4;
							num13 = 0;
							goto IL_0643;
						case 20:
						{
							object obj27 = obj28;
							int? num11 = num70;
							Log.LogWarning((string)(obj27), (num11.GetValueOrDefault()));
							flag = (byte)(0) != 0;
							break;
						}
						case 2:
							obj5 = obj7;
							num14 = num21;
							num16 = num22;
							num18 = num23;
							num20 = ((RepeatedField<ItemMsg>)(repeatedField2)).Count;
							goto IL_0715;
						case 25:
							obj26 = null;
							goto IL_0619;
						case 10:
							Log.Warning((string)("[PVP][Network] FightPvpEnd 上报跳过：对局数据为空"));
							flag = (byte)(0) != 0;
							break;
						case 13:
						{
							object obj23 = obj24;
							int num60 = num61;
							int num62 = num63;
							int num64 = num65;
							int? num11 = num66;
							int valueOrDefault = num11.GetValueOrDefault();
							ZoneFightPvpGameEndResp zoneFightPvpGameEndResp5 = ((NetworkResult<ZoneFightPvpGameEndResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPvpGameEndResp5 == null)
							{
								zoneFightPvpGameEndResp4 = zoneFightPvpGameEndResp5;
								num59 = valueOrDefault;
								num57 = num64;
								num55 = num62;
								num53 = num60;
								obj22 = obj23;
								num2 = 11;
							}
							else
							{
								zoneFightPvpGameEndResp4 = zoneFightPvpGameEndResp5;
								num59 = valueOrDefault;
								num57 = num64;
								num55 = num62;
								num53 = num60;
								obj22 = obj23;
								num2 = 30;
							}
							continue;
						}
						case 8:
						{
							ZoneFightPvpGameEndResp zoneFightPvpGameEndResp2 = ((NetworkResult<ZoneFightPvpGameEndResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPvpGameEndResp2 == null)
							{
								zoneFightPvpGameEndResp3 = zoneFightPvpGameEndResp2;
								num2 = 25;
							}
							else
							{
								zoneFightPvpGameEndResp3 = zoneFightPvpGameEndResp2;
								num2 = 6;
							}
							continue;
						}
						case 32:
							obj13 = obj14;
							num33 = num34;
							num35 = ((PvpEndRespExtraParam)(pvpEndRespExtraParam)).WinCnt;
							goto IL_0673;
						case 19:
							obj18 = obj19;
							num40 = num41;
							num42 = num43;
							num44 = num45;
							num46 = num47;
							num48 = ((RepeatedField<ItemMsg>)(repeatedField3)).Count;
							goto IL_078b;
						case 31:
						{
							ZoneFightPvpGameEndReq zoneFightPvpGameEndReq = new ZoneFightPvpGameEndReq();
							((ZoneFightPvpGameEndReq)(zoneFightPvpGameEndReq)).DungeonId = (pVPBattleReportCache.DungeonId);
							((ZoneFightPvpGameEndReq)(zoneFightPvpGameEndReq)).RandomSeed = (pVPBattleReportCache.RandomSeed);
							((ZoneFightPvpGameEndReq)(zoneFightPvpGameEndReq)).GameId = (pVPBattleReportCache.GameId);
							((ZoneFightPvpGameEndReq)(zoneFightPvpGameEndReq)).BattleTimeMs = (pVPBattleReportCache.BattleTimeMs);
							((ZoneFightPvpGameEndReq)(zoneFightPvpGameEndReq)).MvpScore = (pVPBattleReportCache.MvpScore);
							ZoneFightPvpGameEndReq zoneFightPvpGameEndReq2 = zoneFightPvpGameEndReq;
							((RepeatedField<PvpGameResult>)(((ZoneFightPvpGameEndReq)(zoneFightPvpGameEndReq2)).ResultList)).AddRange((IEnumerable<PvpGameResult>)(pVPBattleReportCache.Results));
							Log.LogInfo((string)("[PVP][Network] FightPvpGameEndReq: dungeon={0} game={1} mvpScore={2} results={3}"), (pVPBattleReportCache.DungeonId), (pVPBattleReportCache.GameId), (pVPBattleReportCache.MvpScore), (pVPBattleReportCache.Results.Count));
							eTTask = ((ETTask<NetworkResult<ZoneFightPvpGameEndResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPvpGameEndResp>(((uint)ExprUtility.Add((28316651), (23079965))), (IMsg)(zoneFightPvpGameEndReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPvpGameEndResp>>)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0500;
						}
						case 14:
						{
							object obj12 = obj6;
							int num30 = num15;
							int num31 = num17;
							int num32 = num19;
							RepeatedField<ItemMsg> repeatedField = ((ZoneFightPvpGameEndResp)(zoneFightPvpGameEndResp)).Bonus;
							if (repeatedField == null)
							{
								repeatedField2 = repeatedField;
								num23 = num32;
								num22 = num31;
								num21 = num30;
								obj7 = obj12;
								num2 = 7;
							}
							else
							{
								repeatedField2 = repeatedField;
								num23 = num32;
								num22 = num31;
								num21 = num30;
								obj7 = obj12;
								num2 = 2;
							}
							continue;
						}
						case 4:
							obj10 = obj11;
							num25 = num26;
							num27 = num28;
							num29 = ((PvpEndRespExtraParam)(pvpEndRespExtraParam)).WinCntChange;
							goto IL_06a9;
						case 21:
							obj8 = obj9;
							num24 = null;
							goto IL_05ed;
						case 27:
							eTTask = (ETTask<NetworkResult<ZoneFightPvpGameEndResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0500;
						case 7:
							obj5 = obj7;
							num14 = num21;
							num16 = num22;
							num18 = num23;
							num20 = null;
							goto IL_0715;
						case 24:
							obj5 = obj6;
							num14 = num15;
							num16 = num17;
							num18 = num19;
							num20 = null;
							goto IL_0715;
						case 17:
							obj3 = obj4;
							num13 = ((PvpEndRespExtraParam)(pvpEndRespExtraParam)).EndType;
							goto IL_0643;
						case 12:
							{
								object obj = obj2;
								int num3 = num4;
								int num5 = num6;
								int num7 = num8;
								int num9 = num10;
								int? num11 = num12;
								Log.LogInfo((string)(obj), (num3), (num5), (num7), (num9), (num11.GetValueOrDefault()));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0673:
							num36 = num35;
							num37 = num33;
							obj15 = obj13;
							num2 = 33;
							continue;
							IL_0500:
							num2 = 29;
							continue;
							IL_06a9:
							num49 = num29;
							num50 = num27;
							num51 = num25;
							obj20 = obj10;
							num2 = 5;
							continue;
							IL_0715:
							num66 = num20;
							num65 = num18;
							num63 = num16;
							num61 = num14;
							obj24 = obj5;
							num2 = 13;
							continue;
							IL_0643:
							num39 = num13;
							obj17 = obj3;
							num2 = 34;
							continue;
							IL_0619:
							obj31 = obj26;
							num2 = 1;
							continue;
							IL_078b:
							num12 = num48;
							num10 = num46;
							num8 = num44;
							num6 = num42;
							num4 = num40;
							obj2 = obj18;
							num2 = 12;
							continue;
							IL_05ed:
							num70 = num24;
							obj28 = obj8;
							num2 = 20;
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
		private struct <PVPHistoryDetailReq>d__56 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPPeakComponent self;

			public long id;

			private long <inFlightId>5__2;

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
					int num2 = ((num != 0) ? 10 : 7);
					bool flag2 = default;
					ETTask<bool> eTTask = default;
					ETTask<bool> detailReqTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							flag = flag2;
							break;
						default:
							num2 = ((num == (1)) ? 9 : 1);
							continue;
						case 2:
							<inFlightId>5__2 = self.DetailReqId;
							eTTask = ((ETTask<bool>)(detailReqTask)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e9;
						case 1:
							detailReqTask = self.DetailReqTask;
							if (detailReqTask != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_013f;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f5;
						case 6:
							if (!((ETTask<bool>)(detailReqTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_013f;
						case 3:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							if (<inFlightId>5__2 == id)
							{
								num2 = 5;
								continue;
							}
							goto IL_013f;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e9;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
						{
							self.DetailReqId = id;
							ETTask<bool> eTTask2 = PVPArenaComponentSystem.PVPHistoryDetailReqSend((PVPPeakComponent)(self), (id));
							self.DetailReqTask = eTTask2;
							eTTask = ((ETTask<bool>)(eTTask2)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00f5;
						}
						case 4:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00e9:
							num2 = 3;
							continue;
							IL_00f5:
							num2 = 4;
							continue;
							IL_013f:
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
		private struct <PVPHistoryDetailReqSend>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public long id;

			public PVPPeakComponent self;

			private Scene <scene>5__2;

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
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 2 : 10);
							ETTask<NetworkResult<ZoneFightPvpHisotryDetailResp>> eTTask = default;
							NetworkResult<ZoneFightPvpHisotryDetailResp> networkResult = default;
							int num3 = default;
							int num5 = default;
							RetInfo retInfo2 = default;
							ZoneFightPvpHisotryDetailResp zoneFightPvpHisotryDetailResp = default;
							while (true)
							{
								int num4;
								switch (num2)
								{
								default:
								{
									ZoneFightPvpHisotryDetailReq zoneFightPvpHisotryDetailReq = new ZoneFightPvpHisotryDetailReq();
									((ZoneFightPvpHisotryDetailReq)(zoneFightPvpHisotryDetailReq)).Id = (id);
									Log.LogInfo((string)("[PVP][Network] PVPHistoryDetailReq: id={0}"), (id));
									<scene>5__2 = ((Entity)(((PVPPeakComponent)(self)).PVPArenaComp())).ClientScene();
									eTTask = ((ETTask<NetworkResult<ZoneFightPvpHisotryDetailResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPvpHisotryDetailResp>(((uint)51396615), (IMsg)(zoneFightPvpHisotryDetailReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
									if (!((ETTask<NetworkResult<ZoneFightPvpHisotryDetailResp>>)(eTTask)).IsCompleted)
									{
										num2 = 8;
										continue;
									}
									goto IL_015a;
								}
								case 8:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPvpHisotryDetailResp>>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 10:
									eTTask = (ETTask<NetworkResult<ZoneFightPvpHisotryDetailResp>>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_015a;
								case 3:
									networkResult = ((ETTask<NetworkResult<ZoneFightPvpHisotryDetailResp>>)(eTTask)).GetResult();
									num2 = (((NetworkResult<ZoneFightPvpHisotryDetailResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 6);
									continue;
								case 0:
									num3 = num5;
									num2 = ((num3 == 0) ? 7 : 1);
									continue;
								case 9:
									num4 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_02dd;
								case 4:
									num4 = ((RetInfo)(retInfo2)).RetCode;
									goto IL_02dd;
								case 5:
								{
									zoneFightPvpHisotryDetailResp = ((NetworkResult<ZoneFightPvpHisotryDetailResp>*)((nint)(&networkResult)))->Data;
									RetInfo retInfo = ((ZoneFightPvpHisotryDetailResp)(zoneFightPvpHisotryDetailResp)).RetInfo;
									if (retInfo == null)
									{
										retInfo2 = retInfo;
										num2 = 9;
									}
									else
									{
										retInfo2 = retInfo;
										num2 = 4;
									}
									continue;
								}
								case 1:
									Log.LogWarning((string)("[PVP][Network] PVPHistoryDetailResp 失败, retCode: {0}"), (num3));
									NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num3), (Scene)(<scene>5__2), (System.Action)(null));
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									break;
								case 6:
									flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									break;
								case 7:
									{
										PVPArenaComponentSystem.PVPHistoryDetailResp((PVPPeakComponent)(self), (ZoneFightPvpHisotryDetailResp)(zoneFightPvpHisotryDetailResp));
										flag = (byte)(1) != 0;
										break;
									}
									IL_015a:
									num2 = 3;
									continue;
									IL_02dd:
									num5 = num4;
									num2 = 0;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									self.DetailReqTask = null;
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 2:
									if (self.DetailReqId == id)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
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
		private struct <PVPHistoryListReq>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int offset;

			public int limit;

			public PVPPeakComponent self;

			private Scene <scene>5__2;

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
					int num2 = ((num == 0) ? 9 : 10);
					RetInfo retInfo = default;
					ETTask<NetworkResult<ZoneFightPvpHistoryListResp>> eTTask = default;
					NetworkResult<ZoneFightPvpHistoryListResp> networkResult = default;
					ZoneFightPvpHistoryListResp zoneFightPvpHistoryListResp = default;
					int num4 = default;
					int num5 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 0:
							num3 = ((RetInfo)(retInfo)).RetCode;
							goto IL_02cb;
						case 9:
							eTTask = (ETTask<NetworkResult<ZoneFightPvpHistoryListResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0292;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneFightPvpHistoryListResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneFightPvpHistoryListResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 6 : 8);
							continue;
						case 8:
						{
							zoneFightPvpHistoryListResp = ((NetworkResult<ZoneFightPvpHistoryListResp>*)((nint)(&networkResult)))->Data;
							RetInfo retInfo2 = ((ZoneFightPvpHistoryListResp)(zoneFightPvpHistoryListResp)).RetInfo;
							if (retInfo2 == null)
							{
								retInfo = retInfo2;
								num2 = 7;
							}
							else
							{
								retInfo = retInfo2;
								num2 = 0;
							}
							continue;
						}
						case 2:
							Log.LogWarning((string)("[PVP][Network] PVPHistoryListResp 失败, retCode: {0}"), (num4));
							NetWorkUtils.ShowErrorMessageFromServer((string)(""), (num4), (Scene)(<scene>5__2), (System.Action)(null));
							flag = (byte)(0) != 0;
							break;
						default:
						{
							ZoneFightPvpHistoryListReq zoneFightPvpHistoryListReq = new ZoneFightPvpHistoryListReq();
							((ZoneFightPvpHistoryListReq)(zoneFightPvpHistoryListReq)).Offset = (offset);
							((ZoneFightPvpHistoryListReq)(zoneFightPvpHistoryListReq)).Limit = (limit);
							Log.LogInfo((string)("[PVP][Network] PVPHistoryListReq: offset={0} limit={1}"), (offset), (limit));
							<scene>5__2 = ((Entity)(((PVPPeakComponent)(self)).PVPArenaComp())).ClientScene();
							eTTask = ((ETTask<NetworkResult<ZoneFightPvpHistoryListResp>>)(((NetworkComponent)(((Entity)(<scene>5__2)).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPvpHistoryListResp>(((uint)51396614), (IMsg)(zoneFightPvpHistoryListReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPvpHistoryListResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0292;
						}
						case 3:
							num4 = num5;
							num2 = ((num4 != 0) ? 2 : 1);
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPvpHistoryListResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_02cb;
						case 6:
							flag = (byte)(0) != 0;
							break;
						case 1:
							{
								PVPArenaComponentSystem.PVPHistoryListResp((PVPPeakComponent)(self), (ZoneFightPvpHistoryListResp)(zoneFightPvpHistoryListResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_02cb:
							num5 = num3;
							num2 = 3;
							continue;
							IL_0292:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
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
		private struct <PVPSelectStyleReq>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int ipId;

			public int vtypeId;

			public int styleId;

			public PVPArenaComponent self;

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
					int num2 = ((num == 0) ? 0 : 5);
					ETTask<NetworkResult<ZoneArenaSelectStyleResp>> eTTask = default;
					NetworkResult<ZoneArenaSelectStyleResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneArenaSelectStyleResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0077;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneArenaSelectStyleResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							PVPArenaComponentSystem.PVPSelectStyleResp((PVPArenaComponent)(self), (ZoneArenaSelectStyleResp)(((NetworkResult<ZoneArenaSelectStyleResp>*)((nint)(&networkResult)))->Data));
							flag = (byte)(1) != 0;
							break;
						default:
						{
							ZoneArenaSelectStyleReq zoneArenaSelectStyleReq = new ZoneArenaSelectStyleReq();
							((ZoneArenaSelectStyleReq)(zoneArenaSelectStyleReq)).IpId = (ipId);
							((ZoneArenaSelectStyleReq)(zoneArenaSelectStyleReq)).VtypeId = (vtypeId);
							((ZoneArenaSelectStyleReq)(zoneArenaSelectStyleReq)).StyleId = (styleId);
							Log.LogInfo((string)("[PVP][Network] PVPSelectStyleReq: ip={0} vtype={1} style={2}"), (ipId), (vtypeId), (styleId));
							eTTask = ((ETTask<NetworkResult<ZoneArenaSelectStyleResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneArenaSelectStyleResp>(((uint)ExprUtility.Add((-835267001), (886675901))), (IMsg)(zoneArenaSelectStyleReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneArenaSelectStyleResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0077;
						}
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneArenaSelectStyleResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneArenaSelectStyleResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 2 : 3);
							continue;
						case 2:
							{
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							IL_0077:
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
		private struct <PVPTempSyncCellboxReq>d__71 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private unsafe void MoveNext()
			{
				try
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							if (self.CurrentPhase == (EPVPArenaPhase)8)
							{
								goto IL_001b;
							}
							break;
						case 0:
							((PVPArenaComponent)(self)).IsOpponentRobot;
							_ = 1;
							break;
						}
						break;
						IL_001b:
						num = 0;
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
		private struct <RecoverFromEntryFailureAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private Scene <scene>5__2;

			private PVPInviteComponent <invite>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						3 => 10, 
						0 => 20, 
						1 => 15, 
						2 => 29, 
						_ => 14, 
					};
					ZoneSession zoneSession = default;
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					EPVPGameMode ePVPGameMode = default;
					int num7 = default;
					int num5 = default;
					while (true)
					{
						int num6;
						bool flag;
						int num3;
						switch (num2)
						{
						case 27:
							if (((ZoneSession)(zoneSession)).IsConnOK)
							{
								num2 = 4;
								continue;
							}
							goto IL_03c1;
						case 28:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 2:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 1:
							num6 = 0;
							goto IL_066e;
						case 10:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0325;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 15:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 23:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_0663;
						case 22:
							num3 = ((<invite>5__3 != null) ? 1 : 0);
							break;
						case 25:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							break;
						case 26:
							eTTask2 = ((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(5)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0325;
						default:
							if (self.CurrentPhase != (EPVPArenaPhase)7)
							{
								num2 = 13;
								continue;
							}
							goto IL_0600;
						case 20:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0578;
						case 29:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0377;
						case 17:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = <scene>5__2;
							TraceRt.ViewEnter((536824015));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene2), (default));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 12:
							<scene>5__2 = ((Entity)(self)).ClientScene();
							num2 = (SceneUtil.IsInBattle() ? 17 : 24);
							continue;
						case 19:
							ePVPGameMode = ((PVPArenaComponent)(self)).GameMode;
							num2 = ((ePVPGameMode != (EPVPGameMode)2) ? 0 : 11);
							continue;
						case 9:
							flag = (byte)num7 != 0;
							if (flag)
							{
								num2 = 21;
								continue;
							}
							goto IL_0663;
						case 7:
							eTTask2 = ((ETTask)(((PVPInviteComponent)(<invite>5__3)).EnterExistingRoom())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00cd;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							goto end_IL_0030;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 11:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = <scene>5__2;
							TraceRt.ViewEnter((319097362));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (default));
							TraceRt.ViewExit();
							goto end_IL_0030;
						}
						case 4:
							num6 = (((((ZoneSession)(zoneSession)).IsConnectReconnecting() ? 1 : 0) == 0) ? 1 : 0);
							goto IL_066e;
						case 0:
							num2 = ((ePVPGameMode != (EPVPGameMode)3) ? 26 : 18);
							continue;
						case 5:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 16:
						{
							int num4 = num5;
							<invite>5__3 = ((Entity)(self)).GetComponent<PVPInviteComponent>();
							num2 = ((num4 != 0) ? 22 : 25);
							continue;
						}
						case 24:
							zoneSession = ((Entity)(<scene>5__2)).GetComponent<ZoneSession>();
							if (zoneSession != null)
							{
								num2 = 27;
								continue;
							}
							goto IL_03c1;
						case 18:
							eTTask2 = ((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(12)))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0377;
						case 13:
							if (self.CurrentPhase != (EPVPArenaPhase)8)
							{
								goto end_IL_0030;
							}
							goto IL_0600;
						case 21:
							eTTask = ((ETTask<bool>)(((PVPInviteComponent)(<invite>5__3)).RequestRoomInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_0578;
						case 30:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_0663:
							num2 = (flag ? 7 : 19);
							continue;
							IL_03c1:
							num2 = 1;
							continue;
							IL_00cd:
							num2 = 3;
							continue;
							IL_0325:
							num2 = 28;
							continue;
							IL_066e:
							num5 = num6;
							num2 = 16;
							continue;
							IL_0377:
							num2 = 6;
							continue;
							IL_0578:
							num2 = 23;
							continue;
							IL_0600:
							num2 = 12;
							continue;
						}
						num7 = num3;
						num2 = 9;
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
					<scene>5__2 = null;
					<invite>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				<invite>5__3 = null;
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
		private struct <ReportAbandonedBattleAsync>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

			private PvpGameSetting <setting>5__2;

			private int <dungeonId>5__3;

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
					int num2 = ((num == 0) ? 4 : 14);
					ETTask<bool> eTTask = default;
					ref <ReportAbandonedBattleAsync>d__45 reference3 = default;
					PvpGameDungeonSetting pvpGameDungeonSetting2 = default;
					ref <ReportAbandonedBattleAsync>d__45 reference = default;
					int num5 = default;
					int num3 = default;
					while (true)
					{
						ref <ReportAbandonedBattleAsync>d__45 reference2;
						int num6;
						int num4;
						switch (num2)
						{
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_031a;
						case 8:
							reference2 = ref reference3;
							num6 = ((PvpGameDungeonSetting)(pvpGameDungeonSetting2)).DungeonId;
							goto IL_0346;
						case 0:
							reference.<dungeonId>5__3 = num5;
							if (<dungeonId>5__3 != 0)
							{
								num2 = 13;
								continue;
							}
							goto IL_0216;
						case 12:
							num4 = (((ETTask<bool>)(eTTask)).GetResult() ? 1 : 0);
							if (num4 == 0)
							{
								num3 = num4;
								num2 = 1;
								continue;
							}
							goto IL_0364;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							num4 = num3;
							((PVPArenaComponent)(self)).BattleReport = (PVPBattleReportCache)(null);
							Log.LogWarning((string)("[PVPArena] 弃权补上报失败，等待下次重试 dungeon={0} game={1}"), (<dungeonId>5__3), (((PvpGameSetting)(<setting>5__2)).GameId));
							goto IL_0364;
						case 2:
						{
							<setting>5__2 = ((PvpGameFightInfo)(((PVPArenaComponent)(self)).GameBeginFight)).Setting;
							PvpGameDungeonSetting pvpGameDungeonSetting = ((PvpGameSetting)(<setting>5__2)).DungeonSetting;
							if (pvpGameDungeonSetting == null)
							{
								pvpGameDungeonSetting2 = pvpGameDungeonSetting;
								reference3 = ref this;
								num2 = 6;
							}
							else
							{
								pvpGameDungeonSetting2 = pvpGameDungeonSetting;
								reference3 = ref this;
								num2 = 8;
							}
							continue;
						}
						case 11:
							flag = (byte)(0) != 0;
							break;
						case 13:
							if (((PvpGameSetting)(<setting>5__2)).GameId != 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_0216;
						case 6:
							reference2 = ref reference3;
							num6 = ((DungeonComponent)(((Entity)(((Entity)(self)).ClientScene())).DungeonComp())).GetDungeonID();
							goto IL_0346;
						case 7:
							if (((PVPArenaComponent)(self)).BattleReport == null)
							{
								num2 = 2;
								continue;
							}
							goto IL_01c5;
						case 9:
							Log.LogWarning((string)("[PVPArena] 中断战斗兜底上报跳过：缺少对局标识"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						default:
							if (((PVPArenaComponent)(self)).GameBeginReceived)
							{
								num2 = 7;
								continue;
							}
							goto IL_01c5;
						case 3:
							Log.LogWarning((string)("[PVPArena] 战斗未结算即离开，按弃权补上报 dungeon={0} game={1}"), (<dungeonId>5__3), (((PvpGameSetting)(<setting>5__2)).GameId));
							((PVPArenaComponent)(self)).CaptureBattleReport((0), (((byte)(1))) != 0);
							eTTask = ((ETTask<bool>)(((PVPArenaComponent)(self)).PVPFightPvpEndReportReq())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_031a;
						case 10:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_0364:
							num3 = num4;
							num2 = 10;
							continue;
							IL_01c5:
							num2 = 11;
							continue;
							IL_031a:
							num2 = 12;
							continue;
							IL_0216:
							num2 = 9;
							continue;
							IL_0346:
							num5 = num6;
							reference = ref reference2;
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
					<setting>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<setting>5__2 = null;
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
		private struct <SettleBackToMain>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = num switch
					{
						5 => 14, 
						2 => 25, 
						6 => 9, 
						1 => 27, 
						4 => 18, 
						0 => 15, 
						3 => 10, 
						_ => 26, 
					};
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					EPVPGameMode ePVPGameMode = default;
					PVPInviteComponent pVPInviteComponent = default;
					while (true)
					{
						bool flag;
						switch (num2)
						{
						case 7:
							((ETTask)(eTTask)).GetResult();
							if (self.CurrentPhase != (EPVPArenaPhase)(11))
							{
								num2 = 23;
								continue;
							}
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010e;
						case 29:
							num = (<>1__state = 5);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 10:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02dc;
						case 2:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 19:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "PeakTeamEditorPanel"
							};
							TraceRt.ViewEnter((487528267));
							ETTask eTTask4 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene2), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_06d8;
						}
						case 12:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 27:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0791;
						case 22:
							((ETTask)(eTTask)).GetResult();
							num2 = ((self.CurrentPhase == (EPVPArenaPhase)(12)) ? 11 : 0);
							continue;
						case 31:
							num2 = ((ePVPGameMode == (EPVPGameMode)3) ? 4 : 28);
							continue;
						case 16:
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(self)).TrySwitchPhase((EPVPArenaPhase)(11)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 29;
								continue;
							}
							goto IL_0709;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0676;
						case 11:
						{
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene4 = ((Entity)(self)).ClientScene();
							TraceRt.ViewEnter((289545554));
							((EventSystem)(eventSystem2)).Publish((Scene)(scene4), (default));
							TraceRt.ViewExit();
							break;
						}
						case 17:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 20:
							((ETTask)(eTTask)).GetResult();
							((PVPArenaComponent)(self)).ExitArena();
							break;
						case 28:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(((Entity)(self)).ClientScene()), (ESystemDomainType)(5), (string)(""), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_010e;
						case 21:
						{
							((PVPArenaComponent)(self)).CurBattleIsWin = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							Scene scene3 = ((Entity)(self)).ClientScene();
							PanelOpenOptions panelOpenOptions2 = new PanelOpenOptions
							{
								PanelName = "PeakTeamEditorPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Xor((279832372), (457504143))));
							ETTask eTTask5 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(scene3), (panelOpenOptions2), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_0682;
						}
						case 0:
							eTTask2 = ((ETTask<bool>)(((PVPArenaComponent)(self)).TrySwitchPhase((EPVPArenaPhase)(12)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0791;
						case 24:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0709;
						case 3:
							eTTask2 = ((ETTask<bool>)(((PVPInviteComponent)(pVPInviteComponent)).RequestRoomInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_02dc;
						case 13:
							((ETTask<bool>)(eTTask2)).GetResult();
							break;
						case 5:
							num = (<>1__state = 6);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0682;
						case 6:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 18:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_06d8;
						case 8:
							((ETTask<bool>)(eTTask2)).GetResult();
							break;
						default:
							ePVPGameMode = ((PVPArenaComponent)(self)).GameMode;
							num2 = ((ePVPGameMode != (EPVPGameMode)2) ? 31 : 21);
							continue;
						case 23:
							pVPInviteComponent = ((PVPArenaComponent)(self)).InviteComp();
							flag = pVPInviteComponent == null;
							if (!flag)
							{
								num2 = 3;
								continue;
							}
							goto IL_07e0;
						case 4:
						{
							((PVPArenaComponent)(self)).ClearPeakOpponentPreview();
							((PVPArenaComponent)(self)).CurBattleIsWin = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
							Scene scene = ((Entity)(self)).ClientScene();
							PanelOpenOptions panelOpenOptions = new PanelOpenOptions
							{
								PanelName = "PeakTeamEditorPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((624353241), (826787734))));
							ETTask eTTask3 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(scene), (panelOpenOptions), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_0676;
						}
						case 30:
							flag = (((ETTask<bool>)(eTTask2)).GetResult() ? 1 : 0) == 0;
							goto IL_07e0;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_07e0:
							num2 = ((!flag) ? 16 : 19);
							continue;
							IL_010e:
							num2 = 1;
							continue;
							IL_0791:
							num2 = 13;
							continue;
							IL_06d8:
							num2 = 20;
							continue;
							IL_0682:
							num2 = 7;
							continue;
							IL_0676:
							num2 = 22;
							continue;
							IL_0709:
							num2 = 8;
							continue;
							IL_02dc:
							num2 = 30;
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
		private struct <SwitchPhase>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PVPArenaComponent self;

			public EPVPArenaPhase toPhase;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 8 : 2);
					ETTask eTTask = default;
					EPVPArenaPhase currentPhase = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (toPhase != (EPVPArenaPhase)8)
							{
								goto IL_02b8;
							}
							goto IL_02e9;
						case 1:
							Log.Warning((string)(ZString.Format((string)("[PVPArena] Already in phase: {0}"), (EPVPArenaPhase)((int)toPhase))));
							break;
						case 4:
							((PVPArenaComponent)(self)).TryReportAbandonedBattle();
							goto IL_02e9;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							currentPhase = self.CurrentPhase;
							Log.Info((string)(ZString.Format((string)("[PVPArena] Switch Phase: {0} -> {1}"), (EPVPArenaPhase)((int)currentPhase), (EPVPArenaPhase)((int)toPhase))));
							num2 = ((currentPhase == toPhase) ? 1 : 5);
							continue;
						case 7:
							if (currentPhase == (EPVPArenaPhase)7)
							{
								num2 = 6;
								continue;
							}
							goto IL_02e9;
						case 3:
						{
							PVPArenaComponentSystem.ExitPhase((PVPArenaComponent)(self), (EPVPArenaPhase)((int)currentPhase));
							self.PreviousPhase = currentPhase;
							self.CurrentPhase = toPhase;
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							PVPArenaPhaseChangeEvent pVPArenaPhaseChangeEvent = new PVPArenaPhaseChangeEvent
							{
								FromPhase = currentPhase,
								ToPhase = toPhase
							};
							TraceRt.ViewEnter((170788911));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPArenaPhaseChangeEvent));
							TraceRt.ViewExit();
							PVPArenaComponentSystem.EnterPhase((PVPArenaComponent)(self), (EPVPArenaPhase)((int)toPhase));
							PVPArenaComponentSystem.OnPostEnterPhase((PVPArenaComponent)(self), (EPVPArenaPhase)((int)toPhase));
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							PVPShowPanelArenaPhaseChangeEvent pVPShowPanelArenaPhaseChangeEvent = new PVPShowPanelArenaPhaseChangeEvent
							{
								FromPhase = currentPhase,
								ToPhase = toPhase
							};
							TraceRt.ViewEnter((148243187));
							ETTask eTTask2 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (pVPShowPanelArenaPhaseChangeEvent));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0116;
						}
						case 5:
							if (currentPhase != (EPVPArenaPhase)8)
							{
								num2 = 7;
								continue;
							}
							goto IL_02b8;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0116;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0116:
							num2 = 9;
							continue;
							IL_02b8:
							num2 = 4;
							continue;
							IL_02e9:
							num2 = 3;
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
		private struct <TrySwitchPhase>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PVPArenaComponent self;

			public EPVPArenaPhase toPhase;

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
					int num2 = ((num != 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = ((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)((int)toPhase)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_017d;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_017d;
						default:
							num2 = ((!((PVPArenaComponent)(self)).CanSwitchToPhase((EPVPArenaPhase)((int)toPhase))) ? 2 : 3);
							continue;
						case 2:
							Log.Error((string)(ZString.Format((string)("[PVPArena] TrySwitchPhase 被拒: {0} -> {1}（不在转换表中）"), (EPVPArenaPhase)((int)self.CurrentPhase), (EPVPArenaPhase)((int)toPhase))));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_017d:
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

		private static readonly Dictionary<EPVPArenaPhase, EPVPArenaPhase[]> TransitionMap;

		public static List<PVPBattleCharacterData> GetConfirmedSelectCharacters(this PVPArenaComponent self)
		{
			int num = 3;
			List<PVPBattleCharacterData> list = default;
			PVPBalanceComponent pVPBalanceComponent = default;
			object obj2 = default;
			PVPIPCharacterData pVPIPCharacterData = default;
			int num5 = default;
			List<PVPIPCharacterData> iPCharacters = default;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			List<PVPCharacterSelectSlotData> selectedSlots = default;
			PVPBattleCharacterData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					list = new List<PVPBattleCharacterData>();
					pVPBalanceComponent = ((PVPArenaComponent)(self)).BalanceComp();
					if (pVPBalanceComponent != null)
					{
						num = 6;
						break;
					}
					return list;
				case 7:
					if (obj2 != null)
					{
						num = 1;
						break;
					}
					goto IL_029a;
				case 5:
					obj = ((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters;
					goto IL_0156;
				case 4:
					if (num5 < iPCharacters.Count)
					{
						num = 0;
						break;
					}
					goto IL_029a;
				case 2:
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num4 = 0;
					if (iPCharacters != null)
					{
						num = 4;
						break;
					}
					goto IL_029a;
				case 6:
					iPCharacters = pVPBalanceComponent.IPCharacters;
					selectedSlots = pVPBalanceComponent.SelectedSlots;
					num5 = 0;
					goto IL_03a9;
				case 0:
					pVPIPCharacterData = iPCharacters[num5];
					num2 = PVPArenaComponentSystem.GetIpSlotVtypeId((PVPIPCharacterData)(pVPIPCharacterData));
					if (num2 > 0)
					{
						if (pVPIPCharacterData != null)
						{
							num = 5;
							break;
						}
						obj = null;
						goto IL_0156;
					}
					goto IL_029a;
				case 1:
					{
						List<PVPBattleCharacterData>.Enumerator enumerator = ((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01fa:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										num3 = ((PVPBattleCharacterData)(current)).GetSelectedOrFirstUnlockedStyleId();
										num4 = ((PVPBattleCharacterData)(current)).Logic;
										goto end_IL_0180;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0180;
										}
										num = 1;
										continue;
									case 0:
										if (((PVPBattleCharacterData)(current)).CharacterID == num2)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_01fa;
									continue;
									end_IL_0180:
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
						goto IL_029a;
					}
					IL_029a:
					num = 7;
					goto IL_0249;
					IL_0249:
					while (true)
					{
						switch (num)
						{
						case 5:
							if (((PVPCharacterSelectSlotData)(selectedSlots[num5])).IsFilled)
							{
								num = 3;
								continue;
							}
							goto IL_0391;
						case 6:
							if (num2 > 0)
							{
								num = 10;
								continue;
							}
							goto IL_0318;
						case 3:
							num2 = selectedSlots[num5].VtypeId;
							num3 = selectedSlots[num5].StyleId;
							goto IL_0391;
						case 1:
							break;
						case 9:
						{
							List<PVPBattleCharacterData> list2 = list;
							PVPBattleCharacterData pVPBattleCharacterData = new PVPBattleCharacterData();
							((PVPBattleCharacterData)(pVPBattleCharacterData)).CharacterID = (num2);
							((PVPBattleCharacterData)(pVPBattleCharacterData)).StyleID = (num3);
							((PVPBattleCharacterData)(pVPBattleCharacterData)).Logic = (num4);
							list2.Add(pVPBattleCharacterData);
							goto IL_0318;
						}
						case 8:
							if (num5 < selectedSlots.Count)
							{
								num = 2;
								continue;
							}
							goto IL_0391;
						case 2:
							if (selectedSlots[num5] != null)
							{
								num = 5;
								continue;
							}
							goto IL_0391;
						default:
							if (num2 <= 0 && selectedSlots != null)
							{
								num = 8;
								continue;
							}
							goto IL_0391;
						case 4:
							num4 = ((PVPArenaComponent)(self)).GetLoginValue((num2));
							goto IL_0324;
						case 10:
							if (num4 <= 0)
							{
								num = 4;
								continue;
							}
							goto IL_0324;
						case 0:
							goto IL_03f4;
							IL_0324:
							num = 9;
							continue;
							IL_0391:
							num = 6;
							continue;
							IL_0318:
							num = 1;
							continue;
						}
						break;
					}
					num5 += 1;
					goto IL_03a9;
					IL_03f4:
					if (num5 < 3)
					{
						num = 2;
						break;
					}
					return list;
					IL_03a9:
					num = 0;
					goto IL_0249;
					IL_0156:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		public static List<PVPBattleCharacterData> GetRoundCandidateCharacters(this PVPArenaComponent self)
		{
			int num = 2;
			PVPBalanceComponent pVPBalanceComponent2 = default;
			List<PVPIPCharacterData> list = default;
			object obj2 = default;
			List<PVPBattleCharacterData> list3 = default;
			PVPIPCharacterData current = default;
			int num2 = default;
			int num3 = default;
			PVPBattleCharacterData current2 = default;
			int num4 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = pVPBalanceComponent2.RandomCharacters;
					goto IL_007b;
				case 1:
					list = (List<PVPIPCharacterData>)obj2;
					if (list != null)
					{
						num = 3;
						break;
					}
					return list3;
				default:
				{
					list3 = new List<PVPBattleCharacterData>();
					PVPBalanceComponent pVPBalanceComponent = ((PVPArenaComponent)(self)).BalanceComp();
					if (pVPBalanceComponent == null)
					{
						pVPBalanceComponent2 = pVPBalanceComponent;
						num = 0;
					}
					else
					{
						pVPBalanceComponent2 = pVPBalanceComponent;
						num = 4;
					}
					break;
				}
				case 0:
					obj = null;
					goto IL_007b;
				case 3:
					{
						List<PVPIPCharacterData>.Enumerator enumerator = list.GetEnumerator();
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
											while (true)
											{
												switch (num)
												{
												case 0:
													goto IL_00f4;
												case 2:
													goto IL_0129;
												}
												current = enumerator.Current;
												num2 = PVPArenaComponentSystem.GetIpSlotVtypeId((PVPIPCharacterData)(current));
												if (num2 <= 0)
												{
													goto end_IL_0206;
												}
												num = 0;
												continue;
												IL_0129:
												List<PVPBattleCharacterData>.Enumerator enumerator2 = ((PVPIPCharacterData)(current)).BattleCharacters.GetEnumerator();
												try
												{
													while (true)
													{
														IL_019b:
														num = 3;
														while (true)
														{
															switch (num)
															{
															case 3:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_0144;
																}
																num = 1;
																continue;
															case 2:
																num3 = ((PVPBattleCharacterData)(current2)).GetSelectedOrFirstUnlockedStyleId();
																num4 = ((PVPBattleCharacterData)(current2)).Logic;
																goto end_IL_0144;
															case 0:
																if (((PVPBattleCharacterData)(current2)).CharacterID == num2)
																{
																	num = 2;
																	continue;
																}
																break;
															default:
																current2 = enumerator2.Current;
																if (current2 != null)
																{
																	num = 0;
																	continue;
																}
																break;
															}
															goto IL_019b;
															continue;
															end_IL_0144:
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
												goto IL_021d;
												IL_00f4:
												num3 = ExprUtility.Multiply((-1691519837), (0));
												num4 = 0;
												if (((PVPIPCharacterData)(current)).BattleCharacters != null)
												{
													num = 2;
													continue;
												}
												goto IL_021d;
												IL_021d:
												num = 2;
												break;
											}
											continue;
										}
										return list3;
									default:
										if (num4 <= 0)
										{
											num = 1;
											continue;
										}
										goto IL_02a2;
									case 1:
										num4 = ((PVPArenaComponent)(self)).GetLoginValue((num2));
										goto IL_02a2;
									case 3:
										{
											List<PVPBattleCharacterData> list2 = list3;
											PVPBattleCharacterData pVPBattleCharacterData = new PVPBattleCharacterData();
											((PVPBattleCharacterData)(pVPBattleCharacterData)).CharacterID = (num2);
											((PVPBattleCharacterData)(pVPBattleCharacterData)).StyleID = (num3);
											((PVPBattleCharacterData)(pVPBattleCharacterData)).Logic = (num4);
											list2.Add(pVPBattleCharacterData);
											break;
										}
										IL_02a2:
										num = 3;
										continue;
										end_IL_0206:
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
					IL_007b:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static int GetIpSlotVtypeId(PVPIPCharacterData data)
		{
			int num = ((data != null) ? 6 : 2);
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((PVPIPCharacterData)(data)).BattleCharacters.Count > 0)
					{
						num = 4;
						break;
					}
					goto IL_007d;
				case 5:
					return ((PVPIPCharacterData)(data)).BattleCharacterID;
				case 6:
					num = ((((PVPIPCharacterData)(data)).BattleCharacterID > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 0);
					break;
				case 0:
					if (((PVPIPCharacterData)(data)).BattleCharacters != null)
					{
						num = 3;
						break;
					}
					goto IL_007d;
				default:
					return 0;
				case 4:
					return ((PVPBattleCharacterData)(((PVPIPCharacterData)(data)).BattleCharacters[0])).CharacterID;
				case 1:
					{
						return 0;
					}
					IL_007d:
					num = 1;
					break;
				}
			}
		}

		public static void GetCharacterList(this PVPArenaComponent self, ZoneArenaMainInfo info)
		{
			object obj;
			if (info == null)
			{
				obj = null;
				goto IL_0104;
			}
			int num = 4;
			goto IL_000b;
			IL_000b:
			RepeatedField<ZoneArenaIpCharacterInfo> repeatedField = default;
			object obj2 = default;
			ReflectionCardShopComponent reflectionCardShopComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					repeatedField = (RepeatedField<ZoneArenaIpCharacterInfo>)obj2;
					num = ((repeatedField == null) ? 1 : 3);
					continue;
				case 1:
					Log.LogError((string)("[PVP][Network] 协议 {0}({1}) 返回的 IP 角色列表为空"), (string)("ZoneCsLogin"), ((uint)(51384321)));
					return;
				case 6:
					return;
				case 3:
					((PVPArenaComponent)(self)).BalanceComp().IPCharacters = ServerDataConverter.ToList((IEnumerable<ZoneArenaIpCharacterInfo>)(repeatedField), (Func<ZoneArenaIpCharacterInfo, PVPIPCharacterData>)(new Func<ZoneArenaIpCharacterInfo, PVPIPCharacterData>(self.GetIPCharacterData)));
					if (((ZoneArenaMainInfo)(info)).ShopInfo != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					((PVPArenaComponent)(self)).SetPoints((((ChessCardShopInfo)(((ZoneArenaMainInfo)(info)).ShopInfo)).Points));
					ReflectionCardShopComponent reflectionCardShopComponent2 = ((PVPArenaComponent)(self)).ReflectionCardShopComp();
					if (reflectionCardShopComponent2 == null)
					{
						reflectionCardShopComponent = reflectionCardShopComponent2;
						num = 6;
					}
					else
					{
						reflectionCardShopComponent = reflectionCardShopComponent2;
						num = 0;
					}
					continue;
				}
				case 0:
					((ReflectionCardShopComponent)(reflectionCardShopComponent)).SyncFromCultivateShopInfo((ChessCardShopInfo)(((ZoneArenaMainInfo)(info)).ShopInfo));
					return;
				}
				break;
			}
			obj = ((ZoneArenaMainInfo)(info)).CharacterList;
			goto IL_0104;
			IL_0104:
			obj2 = obj;
			num = 5;
			goto IL_000b;
		}

		public static void GetRandomCharacterList(this PVPArenaComponent self, ZoneArenaMainInfo info)
		{
			int num = 4;
			RepeatedField<ZoneArenaIpCharacterInfo> repeatedField = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((ZoneArenaMainInfo)(info)).RandomCharacterList;
					goto IL_00ae;
				default:
					if (((PVPArenaComponent)(self)).BalanceComp().RandomCharacters == null)
					{
						num = 5;
						break;
					}
					goto IL_005e;
				case 2:
					repeatedField = (RepeatedField<ZoneArenaIpCharacterInfo>)obj2;
					if (repeatedField == null)
					{
						return;
					}
					num = 0;
					break;
				case 3:
					((PVPArenaComponent)(self)).BalanceComp().RandomCharacters.Clear();
					if (info != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_00ae;
				case 5:
					((PVPArenaComponent)(self)).BalanceComp().RandomCharacters = new List<PVPIPCharacterData>();
					goto IL_005e;
				case 0:
					{
						((PVPArenaComponent)(self)).BalanceComp().RandomCharacters = ServerDataConverter.ToList((IEnumerable<ZoneArenaIpCharacterInfo>)(repeatedField), (Func<ZoneArenaIpCharacterInfo, PVPIPCharacterData>)(new Func<ZoneArenaIpCharacterInfo, PVPIPCharacterData>(self.GetIPCharacterData)));
						return;
					}
					IL_00ae:
					obj2 = obj;
					num = 2;
					break;
					IL_005e:
					num = 3;
					break;
				}
			}
		}

		public static void GetRandomCoreBoxList(this PVPArenaComponent self, ZoneArenaMainInfo info)
		{
			int num = 23;
			List<PVPRandomCoreBoxOption> randomCoreBoxOptions = default;
			int num6 = default;
			RepeatedField<ZoneArenaRandomCellBoxItem> repeatedField = default;
			object obj2 = default;
			PVPRandomCoreBoxOption pVPRandomCoreBoxOption = default;
			int num4 = default;
			ZoneArenaRandomCellBoxItem zoneArenaRandomCellBoxItem = default;
			RepeatedField<ItemMsg> repeatedField2 = default;
			ItemMsg itemMsg = default;
			List<PVPRandomCoreBoxChess> list4 = default;
			PVPRandomCoreBoxChess pVPRandomCoreBoxChess6 = default;
			PVPRandomCoreBoxChess pVPRandomCoreBoxChess7 = default;
			int level = default;
			int num5 = default;
			int num7 = default;
			PVPRandomCoreBoxChess pVPRandomCoreBoxChess4 = default;
			PVPRandomCoreBoxChess pVPRandomCoreBoxChess2 = default;
			List<PVPRandomCoreBoxChess> list2 = default;
			while (true)
			{
				int num2;
				List<PVPRandomCoreBoxChess> list;
				PVPRandomCoreBoxChess pVPRandomCoreBoxChess;
				PVPRandomCoreBoxChess pVPRandomCoreBoxChess3;
				int num3;
				object obj;
				switch (num)
				{
				case 2:
					randomCoreBoxOptions = ((PVPArenaComponent)(self)).BalanceComp().RandomCoreBoxOptions;
					randomCoreBoxOptions.Clear();
					num6 = 0;
					goto IL_0182;
				case 17:
					repeatedField = (RepeatedField<ZoneArenaRandomCellBoxItem>)obj2;
					if (repeatedField == null)
					{
						return;
					}
					num = 0;
					continue;
				default:
					if (((PVPArenaComponent)(self)).BalanceComp().RandomCoreBoxOptions == null)
					{
						num = 1;
						continue;
					}
					goto IL_0319;
				case 1:
					((PVPArenaComponent)(self)).BalanceComp().RandomCoreBoxOptions = new List<PVPRandomCoreBoxOption>();
					goto IL_0319;
				case 21:
					randomCoreBoxOptions.Add(pVPRandomCoreBoxOption);
					goto IL_034e;
				case 9:
					num4 = 0;
					goto IL_0151;
				case 14:
					pVPRandomCoreBoxOption = new PVPRandomCoreBoxOption
					{
						CellBoxId = ((ZoneArenaRandomCellBoxItem)(zoneArenaRandomCellBoxItem)).CellBoxId,
						ChessCards = new List<PVPRandomCoreBoxChess>()
					};
					repeatedField2 = ((ZoneArenaRandomCellBoxItem)(zoneArenaRandomCellBoxItem)).ChessCardItem;
					if (repeatedField2 != null)
					{
						num = 9;
						continue;
					}
					goto IL_02cf;
				case 19:
					itemMsg = ((RepeatedField<ItemMsg>)(repeatedField2))[(num4)];
					if (itemMsg != null)
					{
						num = 6;
						continue;
					}
					goto IL_02ad;
				case 4:
					num2 = 0;
					goto IL_03e4;
				case 12:
				{
					List<PVPRandomCoreBoxChess> list3 = list4;
					PVPRandomCoreBoxChess item = pVPRandomCoreBoxChess6;
					pVPRandomCoreBoxChess7.Level = level;
					list3.Add(item);
					goto IL_02ad;
				}
				case 5:
					zoneArenaRandomCellBoxItem = ((RepeatedField<ZoneArenaRandomCellBoxItem>)(repeatedField))[(num6)];
					num = ((zoneArenaRandomCellBoxItem != null) ? 14 : 13);
					continue;
				case 10:
				{
					num5 = num7;
					List<PVPRandomCoreBoxChess> chessCards = pVPRandomCoreBoxOption.ChessCards;
					PVPRandomCoreBoxChess pVPRandomCoreBoxChess5 = new PVPRandomCoreBoxChess
					{
						ItemId = ((ItemMsg)(itemMsg)).Id
					};
					if (num5 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						pVPRandomCoreBoxChess4 = pVPRandomCoreBoxChess5;
						pVPRandomCoreBoxChess2 = pVPRandomCoreBoxChess5;
						list2 = chessCards;
						num = 8;
					}
					else
					{
						pVPRandomCoreBoxChess4 = pVPRandomCoreBoxChess5;
						pVPRandomCoreBoxChess2 = pVPRandomCoreBoxChess5;
						list2 = chessCards;
						num = 18;
					}
					continue;
				}
				case 15:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0151;
				case 3:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0182;
				case 11:
					num = ((((ItemMsg)(itemMsg)).ChessCard != null) ? 20 : 4);
					continue;
				case 13:
					randomCoreBoxOptions.Add(new PVPRandomCoreBoxOption
					{
						CellBoxId = 0,
						ChessCards = new List<PVPRandomCoreBoxChess>()
					});
					goto IL_034e;
				case 16:
					if (num6 < ((RepeatedField<ZoneArenaRandomCellBoxItem>)(repeatedField)).Count)
					{
						num = 5;
						continue;
					}
					return;
				case 22:
					if (num4 >= ((RepeatedField<ItemMsg>)(repeatedField2)).Count)
					{
						goto IL_02cf;
					}
					num = 19;
					continue;
				case 18:
					list = list2;
					pVPRandomCoreBoxChess = pVPRandomCoreBoxChess2;
					pVPRandomCoreBoxChess3 = pVPRandomCoreBoxChess4;
					num3 = num5;
					break;
				case 7:
					obj = ((ZoneArenaMainInfo)(info)).RandomCellBoxList;
					goto IL_03d6;
				case 6:
					if (((ItemMsg)(itemMsg)).Id > 0)
					{
						num = 11;
						continue;
					}
					goto IL_02ad;
				case 8:
					list = list2;
					pVPRandomCoreBoxChess = pVPRandomCoreBoxChess2;
					pVPRandomCoreBoxChess3 = pVPRandomCoreBoxChess4;
					num3 = 1;
					break;
				case 20:
					num2 = ((ItemChessCardMsg)(((ItemMsg)(itemMsg)).ChessCard)).Level;
					goto IL_03e4;
				case 0:
					{
						if (((RepeatedField<ZoneArenaRandomCellBoxItem>)(repeatedField)).Count == 0)
						{
							return;
						}
						num = 2;
						continue;
					}
					IL_02cf:
					num = 21;
					continue;
					IL_0151:
					num = 22;
					continue;
					IL_034e:
					num = 3;
					continue;
					IL_0319:
					if (info == null)
					{
						obj = null;
						goto IL_03d6;
					}
					num = 7;
					continue;
					IL_0182:
					num = 16;
					continue;
					IL_03e4:
					num7 = num2;
					num = 10;
					continue;
					IL_03d6:
					obj2 = obj;
					num = 17;
					continue;
					IL_02ad:
					num = 15;
					continue;
				}
				level = num3;
				pVPRandomCoreBoxChess7 = pVPRandomCoreBoxChess3;
				pVPRandomCoreBoxChess6 = pVPRandomCoreBoxChess;
				list4 = list;
				num = 12;
			}
		}

		public static void RebuildBalanceRuntimeData(this PVPArenaComponent self)
		{
			int num = 0;
			ZoneArenaMainInfo zoneArenaMainInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					zoneArenaMainInfo = ((PVPArenaComponent)(self)).ArenaMainInfo;
					num = ((zoneArenaMainInfo == null) ? 2 : 1);
					break;
				case 2:
					Log.LogWarning((string)("[PVP] ArenaMainInfo 为空，无法重建天平赛运行时数据"));
					return;
				case 1:
					((PVPArenaComponent)(self)).GetCharacterList((ZoneArenaMainInfo)(zoneArenaMainInfo));
					((PVPArenaComponent)(self)).GetRandomCharacterList((ZoneArenaMainInfo)(zoneArenaMainInfo));
					((PVPArenaComponent)(self)).GetRandomCoreBoxList((ZoneArenaMainInfo)(zoneArenaMainInfo));
					return;
				}
			}
		}

		public static PVPIPCharacterData GetIPCharacterData(this PVPArenaComponent self, ZoneArenaIpCharacterInfo info)
		{
			int num = 1;
			PVPIPCharacterData pVPIPCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(((ZoneArenaIpCharacterInfo)(info)).VtypeList)).Count > 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b9;
				case 4:
					((ZoneArenaIpCharacterInfo)(info)).SelectVtypeId = (((ZoneArenaIpCharacterVtypeInfo)(((RepeatedField<ZoneArenaIpCharacterVtypeInfo>)(((ZoneArenaIpCharacterInfo)(info)).VtypeList))[(0)])).VtypeId);
					goto IL_00b9;
				default:
					if (((ZoneArenaIpCharacterInfo)(info)).SelectVtypeId == 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b9;
				case 5:
				{
					PVPIPCharacterData pVPIPCharacterData2 = new PVPIPCharacterData();
					((PVPIPCharacterData)(pVPIPCharacterData2)).IP = (cfg.ip_character.IPCharacterEnum)(((ZoneArenaIpCharacterInfo)(info)).IpId);
					((PVPIPCharacterData)(pVPIPCharacterData2)).Attributes = (Dictionary<int, int>)(ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneArenaIpCharacterInfo)(info)).AttrList)));
					((PVPIPCharacterData)(pVPIPCharacterData2)).BattleCharacterID = (((ZoneArenaIpCharacterInfo)(info)).SelectVtypeId);
					((PVPIPCharacterData)(pVPIPCharacterData2)).BattleCharacters = (List<PVPBattleCharacterData>)(ServerDataConverter.ToList((IEnumerable<ZoneArenaIpCharacterVtypeInfo>)(((ZoneArenaIpCharacterInfo)(info)).VtypeList), (Func<ZoneArenaIpCharacterVtypeInfo, PVPBattleCharacterData>)(new Func<ZoneArenaIpCharacterVtypeInfo, PVPBattleCharacterData>(self.GetBattleCharacterData))));
					pVPIPCharacterData = pVPIPCharacterData2;
					if (((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacterID == 0)
					{
						num = 3;
						continue;
					}
					break;
				}
				case 3:
					if (((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacterID = (((PVPBattleCharacterData)(((PVPIPCharacterData)(pVPIPCharacterData)).BattleCharacters[0])).CharacterID);
						break;
					}
					IL_00b9:
					num = 5;
					continue;
				}
				break;
			}
			return pVPIPCharacterData;
		}

		public static PVPBattleCharacterData GetBattleCharacterData(this PVPArenaComponent self, ZoneArenaIpCharacterVtypeInfo info)
		{
			PVPBattleCharacterData pVPBattleCharacterData = new PVPBattleCharacterData();
			((PVPBattleCharacterData)(pVPBattleCharacterData)).CharacterID = (((ZoneArenaIpCharacterVtypeInfo)(info)).VtypeId);
			((PVPBattleCharacterData)(pVPBattleCharacterData)).Logic = (((PVPArenaComponent)(self)).GetLoginValue((((ZoneArenaIpCharacterVtypeInfo)(info)).VtypeId)));
			((PVPBattleCharacterData)(pVPBattleCharacterData)).StyleID = (((ZoneArenaIpCharacterVtypeInfo)(info)).SelectStyleId);
			((PVPBattleCharacterData)(pVPBattleCharacterData)).Styles = (List<PVPBattleCharacterStyleData>)(ServerDataConverter.ToList((IEnumerable<ZoneArenaIpCharacterVtypeStyleInfo>)(((ZoneArenaIpCharacterVtypeInfo)(info)).StyleList), (Func<ZoneArenaIpCharacterVtypeStyleInfo, PVPBattleCharacterStyleData>)(new Func<ZoneArenaIpCharacterVtypeStyleInfo, PVPBattleCharacterStyleData>(self.GetBattleCharacterStyleData))));
			((PVPBattleCharacterData)(pVPBattleCharacterData)).NumericCfg = (Cfg.Numeric.CCharacterNumeric)(((ZoneArenaIpCharacterVtypeInfo)(info)).NumericCfg);
			PVPBattleCharacterData pVPBattleCharacterData2 = pVPBattleCharacterData;
			((PVPBattleCharacterData)(pVPBattleCharacterData2)).StyleID = (((PVPBattleCharacterData)(pVPBattleCharacterData2)).GetSelectedOrFirstUnlockedStyleId());
			Log.LogInfo((string)("[PVP][lOGION]{0}"), (((PVPBattleCharacterData)(pVPBattleCharacterData2)).Logic));
			return pVPBattleCharacterData2;
		}

		public static int GetLoginValue(this PVPArenaComponent self, int vtypeId)
		{
			int num = 2;
			CCharacter cCharacter = default;
			ZoneArenaIpCharacterInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return 0;
				default:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((vtypeId));
					num = ((cCharacter == null) ? 1 : 3);
					break;
				case 1:
					Log.LogError((string)("[Pvp]{0}数据为空"), (vtypeId));
					return 0;
				case 3:
					num = ((((PVPArenaComponent)(self)).ArenaMainInfo != null) ? 0 : 4);
					break;
				case 0:
				{
					using (IEnumerator<ZoneArenaIpCharacterInfo> enumerator = ((ZoneArenaMainInfo)(((PVPArenaComponent)(self)).ArenaMainInfo)).CharacterList.GetEnumerator())
					{
						while (true)
						{
							IL_0101:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 5:
									return 0;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00dd;
									}
									num = 1;
									continue;
								case 3:
									if (((ZoneArenaIpCharacterInfo)(current)).AttrList != null)
									{
										num = 4;
										continue;
									}
									goto IL_0155;
								case 4:
									if (((RepeatedField<IntKV>)(((ZoneArenaIpCharacterInfo)(current)).AttrList)).Count >= 2)
									{
										num = 0;
										continue;
									}
									goto IL_0155;
								case 0:
									{
										return ((IntKV)(((RepeatedField<IntKV>)(((ZoneArenaIpCharacterInfo)(current)).AttrList))[(1)])).Value;
									}
									IL_0155:
									num = 5;
									continue;
								}
								current = enumerator.Current;
								if (((ZoneArenaIpCharacterInfo)(current)).IpId == (int)((CCharacter)(cCharacter)).IpId)
								{
									num = 3;
									continue;
								}
								goto IL_0101;
								continue;
								end_IL_00dd:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => ExprUtility.Multiply((-1691519837), (0)), 
					};
				}
				}
			}
		}

		public static PVPBattleCharacterStyleData GetBattleCharacterStyleData(this PVPArenaComponent self, ZoneArenaIpCharacterVtypeStyleInfo info)
		{
			int num = 0;
			int num2 = default;
			PVPBattleCharacterStyleData pVPBattleCharacterStyleData2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = 0;
					goto IL_00a7;
				case 1:
				{
					ChessNumericPair chessNumericPair = ((RepeatedField<ChessNumericPair>)(((ZoneArenaIpCharacterVtypeStyleInfo)(info)).ExtraNumericList))[(num2)];
					((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData2)).ExtraNumericList.Add(new PVPStyleExtraNumeric
					{
						Type = (int)((ChessNumericPair)(chessNumericPair)).Type,
						Value = ((ChessNumericPair)(chessNumericPair)).Value
					});
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a7;
				}
				default:
				{
					PVPBattleCharacterStyleData pVPBattleCharacterStyleData = new PVPBattleCharacterStyleData();
					((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).StyleID = (((ZoneArenaIpCharacterVtypeStyleInfo)(info)).StyleId);
					((PVPBattleCharacterStyleData)(pVPBattleCharacterStyleData)).ExtraNumericList = (List<PVPStyleExtraNumeric>)(new List<PVPStyleExtraNumeric>());
					pVPBattleCharacterStyleData2 = pVPBattleCharacterStyleData;
					if (((ZoneArenaIpCharacterVtypeStyleInfo)(info)).ExtraNumericList != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				case 2:
					{
						if (num2 >= ((RepeatedField<ChessNumericPair>)(((ZoneArenaIpCharacterVtypeStyleInfo)(info)).ExtraNumericList)).Count)
						{
							break;
						}
						num = 1;
						continue;
					}
					IL_00a7:
					num = 2;
					continue;
				}
				break;
			}
			return pVPBattleCharacterStyleData2;
		}

		public static bool IsExistIp(this PVPArenaComponent self, int vtypeId)
		{
			switch (0)
			{
			default:
			{
				List<PVPIPCharacterData>.Enumerator enumerator = ((PVPArenaComponent)(self)).BalanceComp().IPCharacters.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0067:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0038;
							}
							if (((PVPIPCharacterData)(enumerator.Current)).BattleCharacterID == vtypeId)
							{
								num = 0;
								continue;
							}
							goto IL_0067;
							continue;
							end_IL_0038:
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

		public static void SetCharacterData(this PVPArenaComponent self, PVPIPCharacterData preData)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PVPArenaComponent)(self)).BalanceComp().IPCharacters[num2] = preData;
					goto IL_00c9;
				case 3:
					num2 += 1;
					goto IL_004f;
				case 5:
					num = ((((PVPIPCharacterData)(((PVPArenaComponent)(self)).BalanceComp().IPCharacters[num2])).IP != ((PVPIPCharacterData)(preData)).IP) ? 3 : 4);
					break;
				default:
					num2 = 0;
					goto IL_004f;
				case 1:
					if (num2 < ((PVPArenaComponent)(self)).BalanceComp().IPCharacters.Count)
					{
						num = 5;
						break;
					}
					goto IL_00c9;
				case 2:
					{
						((PVPArenaComponent)(self)).FreshTeamExtraBuildData();
						return;
					}
					IL_004f:
					num = 1;
					break;
					IL_00c9:
					num = 2;
					break;
				}
			}
		}

		public static void FreshTeamExtraBuildData(this PVPArenaComponent self)
		{
			int num = 2;
			int key = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					key = (int)((PVPIPCharacterData)(((PVPArenaComponent)(self)).BalanceComp().IPCharacters[num2])).IP;
					if (!((PVPArenaComponent)(self)).TeamExtraBuildData.data.ContainsKey(key))
					{
						num = 1;
						break;
					}
					goto IL_0169;
				case 0:
					((PVPArenaComponent)(self)).TeamExtraBuildData.data[key].Attributes.Clear();
					((ICollection<KeyValuePair<int, int>>)(((PVPArenaComponent)(self)).TeamExtraBuildData.data[key].Attributes)).AddRange((IEnumerable<KeyValuePair<int, int>>)(((PVPIPCharacterData)(((PVPArenaComponent)(self)).BalanceComp().IPCharacters[num2])).Attributes));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0100;
				case 3:
					num2 = 0;
					goto IL_0100;
				case 6:
					((PVPArenaComponent)(self)).TeamExtraBuildData = (VGame.Battle.Model.TeamExtraBuildData)(new VGame.Battle.Model.TeamExtraBuildData());
					goto IL_0186;
				case 1:
					((PVPArenaComponent)(self)).TeamExtraBuildData.data[key] = new VGame.Battle.Model.CharacterExtraBuildData();
					goto IL_0169;
				default:
					if (((PVPArenaComponent)(self)).TeamExtraBuildData == null)
					{
						num = 6;
						break;
					}
					goto IL_0186;
				case 4:
					num = ((num2 >= ((PVPArenaComponent)(self)).BalanceComp().IPCharacters.Count) ? 5 : 7);
					break;
				case 5:
					{
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ((PVPArenaComponent)(self)).TeamExtraBuildData;
						int fans = (int)((PVPArenaComponent)(self)).BalanceComp().Fans;
						TraceRt.ViewDirect((270222529));
						teamExtraBuildData.fans = fans;
						return;
					}
					IL_0100:
					num = 4;
					break;
					IL_0169:
					num = 0;
					break;
					IL_0186:
					num = 3;
					break;
				}
			}
		}

		public static bool IsHasVtypePoints(this PVPArenaComponent self)
		{
			switch (0)
			{
			default:
			{
				List<PVPIPCharacterData>.Enumerator enumerator = ((PVPArenaComponent)(self)).BalanceComp().IPCharacters.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0068:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0038;
								}
								num = 0;
								continue;
							case 1:
								return (byte)(1) != 0;
							}
							if (((PVPIPCharacterData)(enumerator.Current)).AttributePoint > 0)
							{
								num = 1;
								continue;
							}
							goto IL_0068;
							continue;
							end_IL_0038:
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
		}

		public static bool GetCharacterStyle(this PVPArenaComponent self, int id, int styleId)
		{
			switch (0)
			{
			default:
			{
				List<PVPIPCharacterData>.Enumerator enumerator = ((PVPArenaComponent)(self)).BalanceComp().IPCharacters.GetEnumerator();
				try
				{
					PVPIPCharacterData current = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (((PVPIPCharacterData)(current)).BattleCharacters.Count > 0)
									{
										num = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (((PVPIPCharacterData)(current)).BattleCharacterID == id)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
								{
									List<PVPBattleCharacterStyleData>.Enumerator enumerator2 = ((PVPBattleCharacterData)(((PVPIPCharacterData)(current)).BattleCharacters[0])).Styles.GetEnumerator();
									try
									{
										while (true)
										{
											IL_013d:
											num = 0;
											while (true)
											{
												switch (num)
												{
												case 0:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_00e2;
													}
													num = 2;
													continue;
												case 1:
													return (byte)(1) != 0;
												}
												if (((PVPBattleCharacterStyleData)(enumerator2.Current)).StyleID == styleId)
												{
													num = 1;
													continue;
												}
												goto IL_013d;
												continue;
												end_IL_00e2:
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
									break;
								}
								}
								break;
							}
							continue;
						}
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

		private static PVPArenaRewardData ConvertAwardToRewardData(AwardNotify awardNotify, PVPArenaRewardType rewardType, string title)
		{
			int num = 1;
			PVPArenaRewardData pVPArenaRewardData = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					PVPArenaRewardData pVPArenaRewardData2 = new PVPArenaRewardData();
					((PVPArenaRewardData)(pVPArenaRewardData2)).RewardType = (PVPArenaRewardType)((int)rewardType);
					((PVPArenaRewardData)(pVPArenaRewardData2)).Title = (string)(title);
					pVPArenaRewardData = pVPArenaRewardData2;
					if (awardNotify == null)
					{
						return pVPArenaRewardData;
					}
					break;
				}
				case 0:
					PVPArenaComponentSystem.AppendAwardItems((List<PVPAwardItem>)(((PVPArenaRewardData)(pVPArenaRewardData)).Items), (IReadOnlyList<ItemMsg>)(((AwardNotify)(awardNotify)).AwardItem));
					PVPArenaComponentSystem.AppendAwardItems((List<PVPAwardItem>)(((PVPArenaRewardData)(pVPArenaRewardData)).Items), (IReadOnlyList<ItemMsg>)(((AwardNotify)(awardNotify)).MailItem));
					PVPArenaComponentSystem.AppendAwardItems((List<PVPAwardItem>)(((PVPArenaRewardData)(pVPArenaRewardData)).Items), (IReadOnlyList<ItemMsg>)(((AwardNotify)(awardNotify)).ShowItem));
					return pVPArenaRewardData;
				}
				num = 0;
			}
		}

		private static void AppendAwardItems(List<PVPAwardItem> target, IReadOnlyList<ItemMsg> items)
		{
			if (items == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				using IEnumerator<ItemMsg> enumerator = items.GetEnumerator();
				long num2 = default;
				ItemMsg current = default;
				long num3 = default;
				while (true)
				{
					int num = 2;
					while (true)
					{
						long num4;
						switch (num)
						{
						case 1:
							if (num2 > ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 6;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							num = ((((ItemMsg)(current)).ChangeCount <= 0) ? 0 : 5);
							continue;
						case 5:
							num4 = ((ItemMsg)(current)).ChangeCount;
							goto IL_014e;
						case 0:
							num4 = ((ItemMsg)(current)).Count;
							goto IL_014e;
						case 3:
							num2 = num3;
							if (((ItemMsg)(current)).Id > 0)
							{
								num = 1;
								continue;
							}
							break;
						case 2:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 4;
							continue;
						case 6:
							{
								PVPAwardItem pVPAwardItem = new PVPAwardItem();
								((PVPAwardItem)(pVPAwardItem)).ItemId = (((ItemMsg)(current)).Id);
								((PVPAwardItem)(pVPAwardItem)).Count = (num2);
								target.Add(pVPAwardItem);
								break;
							}
							IL_014e:
							num3 = num4;
							num = 3;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		public static ZoneArenaMainInfo.Types.Status GetArenaStatus(this PVPArenaComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (ZoneArenaMainInfo.Types.Status)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (ZoneArenaMainInfo.Types.Status)((ZoneArenaMainInfo)(((PVPArenaComponent)(self)).ArenaMainInfo)).Status;
				}
				num = ((((PVPArenaComponent)(self)).ArenaMainInfo != null) ? 2 : 0);
			}
		}

		public static bool IsArenaInit(this PVPArenaComponent self)
		{
			return ((PVPArenaComponent)(self)).GetArenaStatus() == (ZoneArenaMainInfo.Types.Status)ExprUtility.Multiply((-1691519837), (0));
		}

		public static bool IsNoRewardMode(this PVPArenaComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((ZoneArenaMainInfo)(((PVPArenaComponent)(self)).ArenaMainInfo)).IsNoReward;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((PVPArenaComponent)(self)).ArenaMainInfo != null) ? 2 : 1);
			}
		}

		[EntitySystem]
		private static void Reset(this PVPArenaComponent self)
		{
		}

		public static void StartArena(this PVPArenaComponent self)
		{
			Log.Info((string)("Start Arena"));
		}

		public static EPVPArenaPhase GetCurrentPhase(this PVPArenaComponent self)
		{
			return self.CurrentPhase;
		}

		[AsyncStateMachine(typeof(<PVPArenaEnterConfirm>d__24))]
		public unsafe static ETTask<bool> PVPArenaEnterConfirm(this PVPArenaComponent self)
		{
			<PVPArenaEnterConfirm>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPArenaEnterConfirm>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCoreBoxSelected>d__25))]
		public unsafe static ETTask OnCoreBoxSelected(this PVPArenaComponent self, int idx)
		{
			<OnCoreBoxSelected>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.idx = idx;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<OnCoreBoxSelected>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnFinalSettlementStart>d__26))]
		public unsafe static ETTask OnFinalSettlementStart(this PVPArenaComponent self)
		{
			<OnFinalSettlementStart>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<OnFinalSettlementStart>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnFinalSettlementExit(this PVPArenaComponent self)
		{
			Log.Info((string)("[PVPArena] Final Settlement Exit —— Leave Arena"));
			((PVPArenaComponent)(self)).ExitArena();
		}

		public static void OnCharacterSelectComplete(this PVPArenaComponent self, int ip, int characterId, int characterStyleId, List<int> initialCardIds)
		{
			Log.Info((string)(ZString.Format((string)("[PVPArena] Character Select Complete: {0}"), (characterId))));
			PVPBalanceComponent pVPBalanceComponent = ((PVPArenaComponent)(self)).BalanceComp();
			pVPBalanceComponent.SelectedCharacterId = characterId;
			pVPBalanceComponent.SelectedStyleId = characterStyleId;
			pVPBalanceComponent.InitialCardIds = initialCardIds;
		}

		public static void SetNeedSelectCard(this PVPArenaComponent self, bool needSelect)
		{
		}

		public static void OnSelectCard(this PVPArenaComponent self, int cardId)
		{
		}

		public static TeamSaveData PVPGetTeamSaveDataFromMsg(this PVPArenaComponent self, CellBoxInfoMsg info)
		{
			int num = 1;
			TeamSaveData teamSaveData = default;
			CellBoxBoardChessInfoMsg current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					Log.Info((string)("[PVPArena] Get Team Save Data From Msg: Info is null"));
					List<BoardInfo> list = new List<BoardInfo>();
					BoardInfo boardInfo = new BoardInfo();
					List<ChessBoardData> list2 = new List<ChessBoardData>();
					ChessBoardData item = new ChessBoardData
					{
						idx = ExprUtility.Xor((-2097817526), (-2097817525)),
						pos = new Vector2_Int(0, 3),
						info = new ChessSaveInfo
						{
							id = (90004001),
							level = 50
						}
					};
					list2.Add(item);
					boardInfo.ChessData = list2;
					boardInfo.boardID = 11001;
					list.Add(boardInfo);
					teamSaveData.boardList = list;
					List<ChessSaveInfo> list3 = new List<ChessSaveInfo>();
					ChessSaveInfo item2 = new ChessSaveInfo
					{
						id = ExprUtility.Xor((-789456534), (-710114485)),
						level = ExprUtility.Multiply((204414885), (71198922))
					};
					list3.Add(item2);
					teamSaveData.allChess = list3;
					return teamSaveData;
				}
				default:
					teamSaveData = new TeamSaveData();
					teamSaveData.dataSource = (ESaveDataSource)3;
					num = ((info == null) ? 0 : 2);
					break;
				case 2:
				{
					using (IEnumerator<CellBoxBoardInfoMsg> enumerator = ((CellBoxInfoMsg)(info)).BoardList.GetEnumerator())
					{
						while (true)
						{
							switch (0)
							{
							default:
							{
								if (!enumerator.MoveNext())
								{
									break;
								}
								switch (0)
								{
								}
								using (IEnumerator<CellBoxBoardChessInfoMsg> enumerator2 = ((CellBoxBoardInfoMsg)(enumerator.Current)).ChessList.GetEnumerator())
								{
									while (true)
									{
										IL_033e:
										num = 0;
										while (true)
										{
											switch (num)
											{
											default:
											{
												RepeatedField<CellBoxChessInfoMsg> repeatedField = ((CellBoxInfoMsg)(info)).ChessList;
												CellBoxChessInfoMsg cellBoxChessInfoMsg = new CellBoxChessInfoMsg();
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).ChessId = (((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current)).Info)).ChessId);
												((CellBoxChessInfoMsg)(cellBoxChessInfoMsg)).Level = (((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current)).Info)).Level);
												((RepeatedField<CellBoxChessInfoMsg>)(repeatedField)).Add((CellBoxChessInfoMsg)(cellBoxChessInfoMsg));
												break;
											}
											case 0:
											{
												if (!enumerator2.MoveNext())
												{
													goto end_IL_02b2;
												}
												switch (0)
												{
												}
												current = enumerator2.Current;
												bool flag = (byte)(0) != 0;
												using (IEnumerator<CellBoxChessInfoMsg> enumerator3 = ((CellBoxInfoMsg)(info)).ChessList.GetEnumerator())
												{
													while (true)
													{
														IL_026d:
														num = 0;
														while (true)
														{
															switch (num)
															{
															case 0:
																if (!enumerator3.MoveNext())
																{
																	goto end_IL_0217;
																}
																num = 1;
																continue;
															case 2:
																flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																goto end_IL_0217;
															}
															if (((CellBoxChessInfoMsg)(enumerator3.Current)).ChessId == ((CellBoxChessInfoMsg)(((CellBoxBoardChessInfoMsg)(current)).Info)).ChessId)
															{
																num = 2;
																continue;
															}
															goto IL_026d;
															continue;
															end_IL_0217:
															break;
														}
														break;
													}
												}
												if (!flag)
												{
													goto IL_02c3;
												}
												break;
											}
											}
											goto IL_033e;
											IL_02c3:
											num = 1;
											continue;
											end_IL_02b2:
											break;
										}
										break;
									}
								}
								continue;
							}
							}
							break;
						}
					}
					switch (0)
					{
					default:
						((TeamSaveData)(teamSaveData)).GetDataFromServer((CellBoxInfoMsg)(info));
						return teamSaveData;
					}
				}
				}
			}
		}

		public static void ApplyPVPTeamData(this PVPArenaComponent self, CellBoxTeamInfo boxTeamInfo)
		{
			int num = 7;
			int valueOrDefault = default;
			TeamPresetComponent teamPresetComponent2 = default;
			BattleBuildConf battleBuildConf = default;
			TeamSaveData teamSaveData = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			int? num3 = default;
			List<BoardInfo> list = default;
			while (true)
			{
				int? num2;
				switch (num)
				{
				case 0:
					if (valueOrDefault > 0)
					{
						num = 1;
						break;
					}
					goto IL_0041;
				case 1:
				{
					TeamPresetComponent teamPresetComponent = teamPresetComponent2;
					BattleBuildConf battleBuildConf2 = battleBuildConf;
					TeamSaveData teamSaveData2 = teamSaveData;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData;
					TraceRt.ViewEnter((242336628));
					((TeamPresetComponent)(teamPresetComponent)).Build((BattleBuildConf)(battleBuildConf2), (TeamSaveData)(teamSaveData2), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData2), (List<ChessBuildResult>)(null));
					TraceRt.ViewExit();
					goto IL_0038;
				}
				case 9:
				{
					int? num4 = num3;
					valueOrDefault = num4.GetValueOrDefault();
					if (teamPresetComponent2 != null)
					{
						num = 0;
						break;
					}
					goto IL_0041;
				}
				default:
				{
					CellBoxInfoMsg cellBoxInfoMsg = ((CellBoxTeamInfo)(boxTeamInfo)).Info;
					Cfg.TeamExtraBuildData teamExtraBuildData3 = ((CellBoxTeamInfo)(boxTeamInfo)).TeamExtraBuildData;
					teamPresetComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
					teamSaveData = ((PVPArenaComponent)(self)).PVPGetTeamSaveDataFromMsg((CellBoxInfoMsg)(cellBoxInfoMsg));
					battleBuildConf = new BattleBuildConf();
					teamExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(teamExtraBuildData3));
					PVPArenaComponentSystem.FillUnsetStyleFromUnlockList((TeamSaveData)(teamSaveData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
					num = ((teamSaveData != null) ? 4 : 8);
					break;
				}
				case 6:
					num2 = list.Count;
					goto IL_01b3;
				case 5:
					Log.Warning((string)(ZString.Format((string)("[PVPArena] ApplyPVPTeamData skip Build: preset={0} boardCount={1}"), (((teamPresetComponent2 != null) ? ((byte)1) : ((byte)0))) != 0, (valueOrDefault))));
					goto IL_0038;
				case 4:
				{
					List<BoardInfo> boardList = teamSaveData.boardList;
					if (boardList == null)
					{
						list = boardList;
						num = 3;
					}
					else
					{
						list = boardList;
						num = 6;
					}
					break;
				}
				case 8:
					num2 = null;
					goto IL_01b3;
				case 3:
					num2 = null;
					goto IL_01b3;
				case 2:
					{
						((PVPArenaComponent)(self)).TeamSaveData = (TeamSaveData)(teamSaveData);
						((PVPArenaComponent)(self)).TeamExtraBuildData = (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData);
						((PVPArenaComponent)(self)).BattleBuildConf = (BattleBuildConf)(battleBuildConf);
						return;
					}
					IL_0041:
					num = 5;
					break;
					IL_01b3:
					num3 = num2;
					num = 9;
					break;
					IL_0038:
					num = 2;
					break;
				}
			}
		}

		private static void FillUnsetStyleFromUnlockList(TeamSaveData saveData, VGame.Battle.Model.TeamExtraBuildData extra)
		{
			object obj = saveData?.boardList;
			int num = 5;
			object obj7 = default;
			Dictionary<int, CharacterBuildInfo> dictionary = default;
			object obj8 = default;
			int num3 = default;
			BoardInfo boardInfo = default;
			KeyValuePair<int, CharacterBuildInfo> current2 = default;
			VGame.Battle.Model.CharacterExtraBuildData value3 = default;
			object obj5 = default;
			CharacterBuildInfo characterBuildInfo = default;
			Dictionary<int, CharacterVTypeInfo> dictionary2 = default;
			object obj4 = default;
			object obj2 = default;
			int num2 = default;
			VGame.Battle.Model.CharacterStyleInfo value = default;
			KeyValuePair<int, CharacterVTypeInfo> current = default;
			CharacterVTypeInfo value2 = default;
			while (true)
			{
				object obj6;
				switch (num)
				{
				default:
					if (obj == null)
					{
						return;
					}
					obj7 = extra?.data;
					num = 7;
					break;
				case 3:
					dictionary = (Dictionary<int, CharacterBuildInfo>)obj8;
					if (dictionary != null)
					{
						num = 2;
						break;
					}
					goto IL_0452;
				case 4:
					obj6 = null;
					goto IL_00f1;
				case 7:
					if (obj7 == null)
					{
						return;
					}
					num = 0;
					break;
				case 6:
				{
					BoardInfo boardInfo2 = saveData.boardList[num3];
					if (boardInfo2 == null)
					{
						boardInfo = boardInfo2;
						num = 4;
					}
					else
					{
						boardInfo = boardInfo2;
						num = 1;
					}
					break;
				}
				case 0:
					num3 = 0;
					goto IL_0449;
				case 1:
					obj6 = boardInfo.characterBuildData;
					goto IL_00f1;
				case 2:
					{
						Dictionary<int, CharacterBuildInfo>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										object obj3;
										switch (num)
										{
										default:
											current2 = enumerator.Current;
											if (extra.data.TryGetValue(current2.Key, out value3))
											{
												obj5 = value3?.StyleList;
												num = 1;
												continue;
											}
											break;
										case 2:
											obj3 = null;
											goto IL_01e4;
										case 3:
											obj3 = characterBuildInfo.vTypeList;
											goto IL_01e4;
										case 1:
											if (obj5 != null)
											{
												num = 5;
												continue;
											}
											break;
										case 4:
											dictionary2 = (Dictionary<int, CharacterVTypeInfo>)obj4;
											if (dictionary2 != null)
											{
												num = 6;
												continue;
											}
											break;
										case 5:
										{
											CharacterBuildInfo value4 = current2.Value;
											if (value4 == null)
											{
												characterBuildInfo = value4;
												num = 2;
											}
											else
											{
												characterBuildInfo = value4;
												num = 3;
											}
											continue;
										}
										case 6:
											{
												Dictionary<int, CharacterVTypeInfo>.Enumerator enumerator2 = dictionary2.GetEnumerator();
												try
												{
													while (true)
													{
														IL_02a6:
														num = 9;
														while (true)
														{
															switch (num)
															{
															case 8:
																if (obj2 != null)
																{
																	num = 1;
																	continue;
																}
																break;
															case 0:
																if (num2 >= value.styleID.Count)
																{
																	break;
																}
																num = 6;
																continue;
															default:
																current = enumerator2.Current;
																value2 = current.Value;
																if (value2 != null)
																{
																	num = 5;
																	continue;
																}
																break;
															case 9:
																if (enumerator2.MoveNext())
																{
																	num = 3;
																	continue;
																}
																goto end_IL_0207;
															case 5:
																if (value2.curStyleID <= 0)
																{
																	num = 2;
																	continue;
																}
																break;
															case 2:
																if (value3.StyleList.TryGetValue(current.Key, out value))
																{
																	obj2 = value?.styleID;
																	num = 8;
																	continue;
																}
																break;
															case 4:
																num2 += 1;
																goto IL_0256;
															case 1:
																num2 = 0;
																goto IL_0256;
															case 7:
															{
																CharacterVTypeInfo characterVTypeInfo = value2;
																int curStyleID = value.styleID[num2];
																TraceRt.ViewDirect((451648671));
																characterVTypeInfo.curStyleID = curStyleID;
																break;
															}
															case 6:
																{
																	num = ((value.styleID[num2] > 0) ? 7 : 4);
																	continue;
																}
																IL_0256:
																num = 0;
																continue;
															}
															goto IL_02a6;
															continue;
															end_IL_0207:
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
												break;
											}
											IL_01e4:
											obj4 = obj3;
											num = 4;
											continue;
										}
										break;
									}
									continue;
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
						goto IL_0452;
					}
					IL_0438:
					switch (num)
					{
					case 1:
						break;
					default:
						goto IL_046e;
					}
					if (num3 < saveData.boardList.Count)
					{
						num = 6;
						break;
					}
					return;
					IL_046e:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0449;
					IL_0449:
					num = 1;
					goto IL_0438;
					IL_00f1:
					obj8 = obj6;
					num = 3;
					break;
					IL_0452:
					num = 0;
					goto IL_0438;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnStartMatch>d__34))]
		public unsafe static ETTask<bool> OnStartMatch(this PVPArenaComponent self)
		{
			<OnStartMatch>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<OnStartMatch>d__34*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnMatchSuccess>d__35))]
		public unsafe static ETTask OnMatchSuccess(this PVPArenaComponent self)
		{
			<OnMatchSuccess>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<OnMatchSuccess>d__35*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void OnMatchFailed(this PVPArenaComponent self, string reason)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Warning((string)("[PVPArena] Match Failed, return to entry"));
					((PVPArenaComponent)(self)).MatchOpponentRole = (RoomSvrRoleInfo)(null);
					((PVPArenaComponent)(self)).OpponentGid = ((ulong)(0));
					((PVPArenaComponent)(self)).IsOpponentRobot = (0);
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PVPMatchResult
					{
						Result = (EPVPMatchResult)(1),
						Reason = reason
					}));
					if (!((PVPArenaComponent)(self)).IsMatching())
					{
						return;
					}
					break;
				case 1:
					((ETTask<bool>)(((PVPArenaComponent)(self)).TrySwitchPhase((EPVPArenaPhase)((int)PVPArenaComponentSystem.GetMatchFailFallbackPhase((PVPArenaComponent)(self)))))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		public static void OnMatchCanceled(this PVPArenaComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					Log.Warning((string)("[PVPArena] Match Canceled, return to entry"));
					((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PVPMatchResult
					{
						Result = (EPVPMatchResult)2
					}));
					if (!((PVPArenaComponent)(self)).IsMatching())
					{
						return;
					}
					break;
				case 0:
					((ETTask<bool>)(((PVPArenaComponent)(self)).TrySwitchPhase((EPVPArenaPhase)((int)PVPArenaComponentSystem.GetMatchFailFallbackPhase((PVPArenaComponent)(self)))))).Coroutine();
					return;
				}
				num = 0;
			}
		}

		private static EPVPArenaPhase GetMatchFailFallbackPhase(this PVPArenaComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PVPArenaComponent)(self)).GameMode != (EPVPGameMode)3)
					{
						return (EPVPArenaPhase)5;
					}
					break;
				case 0:
					return (EPVPArenaPhase)(12);
				}
				num = 0;
			}
		}

		public static bool IsPVPMain(this PVPArenaComponent self)
		{
			return self.CurrentPhase == (EPVPArenaPhase)5;
		}

		public static bool IsPVPBattle(this PVPArenaComponent self)
		{
			return self.CurrentPhase == (EPVPArenaPhase)8;
		}

		public static void StopLockStepAndFSP(this PVPArenaComponent self)
		{
			int num = 1;
			FSPComponent fSPComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((105937064));
					BattleAPI.EndLockstepGame((Scene)(scene));
					TraceRt.ViewExit();
					fSPComponent = ((Entity)(((Entity)(self)).CurrentScene())).GetComponent<FSPComponent>();
					if (fSPComponent != null)
					{
						break;
					}
					return;
				}
				case 0:
					((FSPComponent)(fSPComponent)).Close();
					return;
				}
				num = 0;
			}
		}

		public static void OnBattleSettleStart(this PVPArenaComponent self)
		{
			int num = 4;
			PVPArenaComponent pVPArenaComponent4 = default;
			BattleWorldSnapshot battleWorldSnapshot2 = default;
			PVPArenaComponent pVPArenaComponent7 = default;
			BattleSettleSource battleSettleSource = default;
			PVPArenaComponent pVPArenaComponent11 = default;
			int num5 = default;
			int num7 = default;
			int num6 = default;
			PVPArenaComponent pVPArenaComponent9 = default;
			PVPArenaComponent pVPArenaComponent3 = default;
			object obj = default;
			PVPArenaComponent pVPArenaComponent = default;
			int num2 = default;
			while (true)
			{
				PVPArenaComponent pVPArenaComponent6;
				int num3;
				PVPArenaComponent pVPArenaComponent5;
				object obj2;
				PVPArenaComponent pVPArenaComponent8;
				int num4;
				switch (num)
				{
				case 1:
					pVPArenaComponent6 = pVPArenaComponent4;
					num3 = -1;
					goto IL_0198;
				case 0:
				{
					PVPArenaComponent pVPArenaComponent12 = ((Entity)(((Entity)(self)).ClientScene())).PVPArenaComp();
					Scene scene = ((Entity)(self)).CurrentScene();
					TraceRt.ViewEnter((ExprUtility.Multiply((613398949), (1339329199))));
					BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
					TraceRt.ViewExit();
					if (battleWorldSnapshot == null)
					{
						battleWorldSnapshot2 = battleWorldSnapshot;
						pVPArenaComponent7 = pVPArenaComponent12;
						num = 7;
					}
					else
					{
						battleWorldSnapshot2 = battleWorldSnapshot;
						pVPArenaComponent7 = pVPArenaComponent12;
						num = 5;
					}
					break;
				}
				case 2:
					pVPArenaComponent6 = pVPArenaComponent4;
					num3 = battleSettleSource.WinnerTeamId;
					goto IL_0198;
				case 5:
					pVPArenaComponent5 = pVPArenaComponent7;
					obj2 = ((BattleWorldSnapshot)(battleWorldSnapshot2)).Settle;
					goto IL_016f;
				default:
					if (self.CurrentPhase != (EPVPArenaPhase)8)
					{
						return;
					}
					num = 0;
					break;
				case 3:
				{
					PVPArenaComponent pVPArenaComponent10 = pVPArenaComponent11;
					num5 = num7;
					num6 = ((PVPArenaComponent)(pVPArenaComponent10)).MyTeamId;
					Log.LogInfo((string)("[PVPArena] winId: {0}, myId: {1}"), (num5), (num6));
					if (battleSettleSource != null)
					{
						pVPArenaComponent9 = pVPArenaComponent10;
						num = 9;
					}
					else
					{
						pVPArenaComponent9 = pVPArenaComponent10;
						num = 8;
					}
					break;
				}
				case 9:
					pVPArenaComponent8 = pVPArenaComponent9;
					num4 = ((num5 == num6) ? 1 : 0);
					goto IL_01c1;
				case 8:
					pVPArenaComponent8 = pVPArenaComponent9;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01c1;
				case 7:
					pVPArenaComponent5 = pVPArenaComponent7;
					obj2 = null;
					goto IL_016f;
				case 6:
				{
					PVPArenaComponent pVPArenaComponent2 = pVPArenaComponent3;
					battleSettleSource = (BattleSettleSource)obj;
					if (battleSettleSource == null)
					{
						pVPArenaComponent4 = pVPArenaComponent2;
						num = 1;
					}
					else
					{
						pVPArenaComponent4 = pVPArenaComponent2;
						num = 2;
					}
					break;
				}
				case 10:
					{
						((PVPArenaComponent)(pVPArenaComponent)).CurBattleIsWin = (((byte)num2)) != 0;
						((ETTask<bool>)(((PVPArenaComponent)(self)).TrySwitchPhase((EPVPArenaPhase)(9)))).Coroutine();
						((PVPArenaComponent)(self)).StopLockStepAndFSP();
						return;
					}
					IL_016f:
					obj = obj2;
					pVPArenaComponent3 = pVPArenaComponent5;
					num = 6;
					break;
					IL_01c1:
					num2 = num4;
					pVPArenaComponent = pVPArenaComponent8;
					num = 10;
					break;
					IL_0198:
					num7 = num3;
					pVPArenaComponent11 = pVPArenaComponent6;
					num = 3;
					break;
				}
			}
		}

		public unsafe static void CaptureBattleReport(this PVPArenaComponent self, int mvpScore = 0, bool abandoned = false)
		{
			int num = 24;
			List<PvpGameResult> list12 = default;
			PvpGameResult pvpGameResult22 = default;
			PvpGameResult pvpGameResult23 = default;
			int num21 = default;
			FightDetail fightDetail = default;
			int num2 = default;
			PVPBattleReportCache pVPBattleReportCache13 = default;
			PVPBattleReportCache pVPBattleReportCache12 = default;
			PvpGameSetting pvpGameSetting = default;
			PvpGameDungeonSetting pvpGameDungeonSetting2 = default;
			PVPBattleReportCache pVPBattleReportCache18 = default;
			PVPBattleReportCache pVPBattleReportCache17 = default;
			BattleStateComponent battleStateComponent = default;
			PVPBattleReportCache pVPBattleReportCache = default;
			object obj5 = default;
			List<PvpGameResult> list3 = default;
			PvpGameResult pvpGameResult5 = default;
			PvpGameResult pvpGameResult4 = default;
			PVPBattleReportCache pVPBattleReportCache20 = default;
			PVPBattleReportCache pVPBattleReportCache19 = default;
			int? num8 = default;
			int? num6 = default;
			PVPBattleReportCache pVPBattleReportCache24 = default;
			PVPBattleReportCache pVPBattleReportCache22 = default;
			PVPBattleReportCache pVPBattleReportCache39 = default;
			PVPBattleReportCache pVPBattleReportCache40 = default;
			int dungeonId = default;
			PVPBattleReportCache pVPBattleReportCache5 = default;
			PVPBattleReportCache pVPBattleReportCache3 = default;
			PVPBattleReportCache pVPBattleReportCache9 = default;
			PVPBattleReportCache pVPBattleReportCache11 = default;
			Scene scene = default;
			PvpGameFightInfo pvpGameFightInfo = default;
			object obj2 = default;
			List<BattleSettleTeam> teams = default;
			BattleSettleSource battleSettleSource = default;
			int num4 = default;
			int num17 = default;
			PVPBattleReportCache pVPBattleReportCache37 = default;
			PVPBattleReportCache pVPBattleReportCache36 = default;
			PVPBattleReportCache pVPBattleReportCache28 = default;
			PVPBattleReportCache pVPBattleReportCache26 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			List<PvpGameResult> list8 = default;
			PvpGameResult pvpGameResult15 = default;
			PvpGameResult pvpGameResult14 = default;
			PVPBattleReportCache pVPBattleReportCache42 = default;
			PVPBattleReportCache pVPBattleReportCache43 = default;
			int gameId = default;
			object obj6 = default;
			uint? num13 = default;
			uint? num20 = default;
			PVPBattleReportCache pVPBattleReportCache7 = default;
			PVPBattleReportCache pVPBattleReportCache6 = default;
			PVPBattleReportCache pVPBattleReportCache34 = default;
			PVPBattleReportCache pVPBattleReportCache35 = default;
			int randomSeed = default;
			bool flag = default;
			PvpGameResult pvpGameResult10 = default;
			PvpGameResult pvpGameResult8 = default;
			List<PvpGameResult> list5 = default;
			uint? num14 = default;
			List<PvpGameResult> list7 = default;
			PvpGameResult pvpGameResult12 = default;
			PvpGameResult pvpGameResult13 = default;
			int num12 = default;
			List<PvpGameResult> list2 = default;
			PvpGameResult pvpGameResult2 = default;
			PvpGameResult pvpGameResult3 = default;
			long num5 = default;
			bool flag2 = default;
			while (true)
			{
				PVPBattleReportCache pVPBattleReportCache15;
				PVPBattleReportCache pVPBattleReportCache16;
				int? num3;
				uint? num22;
				List<PvpGameResult> list10;
				PvpGameResult pvpGameResult19;
				PvpGameResult pvpGameResult20;
				int num19;
				PVPBattleReportCache pVPBattleReportCache21;
				PVPBattleReportCache pVPBattleReportCache23;
				int num7;
				object obj4;
				object obj;
				PVPBattleReportCache pVPBattleReportCache31;
				PVPBattleReportCache pVPBattleReportCache32;
				int num16;
				PVPBattleReportCache pVPBattleReportCache25;
				PVPBattleReportCache pVPBattleReportCache27;
				int num10;
				List<PvpGameResult> list9;
				PvpGameResult pvpGameResult17;
				PvpGameResult pvpGameResult18;
				int num15;
				object obj3;
				uint? num18;
				int num9;
				List<PvpGameResult> list4;
				PvpGameResult pvpGameResult7;
				PvpGameResult pvpGameResult9;
				ulong num11;
				switch (num)
				{
				case 56:
				{
					List<PvpGameResult> list11 = list12;
					PvpGameResult pvpGameResult21 = pvpGameResult22;
					((PvpGameResult)(pvpGameResult23)).IsRobot = (num21);
					((PvpGameResult)(pvpGameResult21)).FightDetail = (FightDetail)(fightDetail);
					list11.Add(pvpGameResult21);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_05c4;
				}
				case 4:
				{
					PVPBattleReportCache pVPBattleReportCache29 = pVPBattleReportCache13;
					PVPBattleReportCache pVPBattleReportCache30 = pVPBattleReportCache12;
					PvpGameDungeonSetting pvpGameDungeonSetting = ((PvpGameSetting)(pvpGameSetting)).DungeonSetting;
					if (pvpGameDungeonSetting == null)
					{
						pvpGameDungeonSetting2 = pvpGameDungeonSetting;
						pVPBattleReportCache18 = pVPBattleReportCache30;
						pVPBattleReportCache17 = pVPBattleReportCache29;
						num = 42;
					}
					else
					{
						pvpGameDungeonSetting2 = pvpGameDungeonSetting;
						pVPBattleReportCache18 = pVPBattleReportCache30;
						pVPBattleReportCache17 = pVPBattleReportCache29;
						num = 23;
					}
					break;
				}
				case 42:
					pVPBattleReportCache15 = pVPBattleReportCache17;
					pVPBattleReportCache16 = pVPBattleReportCache18;
					num3 = null;
					goto IL_086d;
				case 26:
					num22 = ((BattleStateComponent)(battleStateComponent)).DungeonBattleId;
					goto IL_07d3;
				case 5:
					if (((FightDetail)(fightDetail)).BattleTimeMs > pVPBattleReportCache.BattleTimeMs)
					{
						num = 15;
						break;
					}
					goto IL_04e7;
				case 17:
					battleStateComponent = (BattleStateComponent)obj5;
					if (abandoned)
					{
						num = ((battleStateComponent == null) ? 0 : 26);
						break;
					}
					goto IL_05a6;
				case 53:
					list10 = list3;
					pvpGameResult19 = pvpGameResult5;
					pvpGameResult20 = pvpGameResult4;
					num19 = 2;
					goto IL_09cf;
				case 18:
				{
					PVPBattleReportCache pVPBattleReportCache44 = pVPBattleReportCache20;
					PVPBattleReportCache pVPBattleReportCache45 = pVPBattleReportCache19;
					num8 = num6;
					if (!num8.HasValue)
					{
						pVPBattleReportCache24 = pVPBattleReportCache45;
						pVPBattleReportCache22 = pVPBattleReportCache44;
						num = 2;
					}
					else
					{
						pVPBattleReportCache24 = pVPBattleReportCache45;
						pVPBattleReportCache22 = pVPBattleReportCache44;
						num = 10;
					}
					break;
				}
				case 48:
				{
					PVPBattleReportCache pVPBattleReportCache38 = pVPBattleReportCache39;
					pVPBattleReportCache40.DungeonId = dungeonId;
					if (battleStateComponent == null)
					{
						pVPBattleReportCache5 = pVPBattleReportCache38;
						pVPBattleReportCache3 = pVPBattleReportCache38;
						num = 52;
					}
					else
					{
						pVPBattleReportCache5 = pVPBattleReportCache38;
						pVPBattleReportCache3 = pVPBattleReportCache38;
						num = 38;
					}
					break;
				}
				case 23:
					pVPBattleReportCache15 = pVPBattleReportCache17;
					pVPBattleReportCache16 = pVPBattleReportCache18;
					num3 = ((PvpGameDungeonSetting)(pvpGameDungeonSetting2)).DungeonId;
					goto IL_086d;
				case 44:
					pVPBattleReportCache21 = pVPBattleReportCache9;
					pVPBattleReportCache23 = pVPBattleReportCache11;
					num7 = ((BattleStateComponent)(battleStateComponent)).BattleId;
					goto IL_08af;
				default:
				{
					scene = ((Entity)(self)).CurrentScene();
					PvpGameFightInfo pvpGameFightInfo2 = ((PVPArenaComponent)(self)).GameBeginFight;
					if (pvpGameFightInfo2 == null)
					{
						pvpGameFightInfo = pvpGameFightInfo2;
						num = 16;
					}
					else
					{
						pvpGameFightInfo = pvpGameFightInfo2;
						num = 21;
					}
					break;
				}
				case 50:
					pvpGameSetting = (PvpGameSetting)obj2;
					if (scene == null)
					{
						obj4 = null;
						goto IL_07c5;
					}
					num = 46;
					break;
				case 49:
				{
					List<PvpGameResult> results = pVPBattleReportCache.Results;
					PvpGameResult pvpGameResult6 = new PvpGameResult();
					((PvpGameResult)(pvpGameResult6)).Gid = (((PlayerComponent)(((Entity)(((Entity)(self)).ClientScene())).PlayerComp())).GID);
					((PvpGameResult)(pvpGameResult6)).Result = (2);
					((PvpGameResult)(pvpGameResult6)).IsRobot = (ExprUtility.Multiply((-1691519837), (0)));
					results.Add(pvpGameResult6);
					goto IL_0447;
				}
				case 51:
				{
					PVPBattleReportCache pVPBattleReportCache14 = new PVPBattleReportCache();
					if (battleStateComponent == null)
					{
						pVPBattleReportCache11 = pVPBattleReportCache14;
						pVPBattleReportCache9 = pVPBattleReportCache14;
						num = 6;
					}
					else
					{
						pVPBattleReportCache11 = pVPBattleReportCache14;
						pVPBattleReportCache9 = pVPBattleReportCache14;
						num = 44;
					}
					break;
				}
				case 21:
					obj = ((PvpGameFightInfo)(pvpGameFightInfo)).Setting;
					goto IL_07b7;
				case 37:
					teams = battleSettleSource.Teams;
					num2 = 0;
					goto IL_05c4;
				case 55:
					num4 = num17;
					num = ((battleSettleSource == null) ? 49 : 37);
					break;
				case 0:
					num22 = null;
					goto IL_07d3;
				case 45:
				{
					PVPBattleReportCache pVPBattleReportCache46 = pVPBattleReportCache37;
					PVPBattleReportCache pVPBattleReportCache47 = pVPBattleReportCache36;
					if (pvpGameSetting == null)
					{
						pVPBattleReportCache28 = pVPBattleReportCache47;
						pVPBattleReportCache26 = pVPBattleReportCache46;
						num = 36;
					}
					else
					{
						pVPBattleReportCache28 = pVPBattleReportCache47;
						pVPBattleReportCache26 = pVPBattleReportCache46;
						num = 29;
					}
					break;
				}
				case 38:
					pVPBattleReportCache31 = pVPBattleReportCache3;
					pVPBattleReportCache32 = pVPBattleReportCache5;
					num16 = ((BattleStateComponent)(battleStateComponent)).Seed;
					goto IL_0901;
				case 43:
				{
					Scene scene2 = scene;
					TraceRt.ViewEnter((334760202));
					BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene2));
					TraceRt.ViewExit();
					if (battleWorldSnapshot2 == null)
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 7;
					}
					else
					{
						battleWorldSnapshot = battleWorldSnapshot2;
						num = 30;
					}
					break;
				}
				case 2:
					pVPBattleReportCache21 = pVPBattleReportCache22;
					pVPBattleReportCache23 = pVPBattleReportCache24;
					num7 = ((DungeonComponent)(((Entity)(((Entity)(self)).ClientScene())).DungeonComp())).GetDungeonID();
					goto IL_08af;
				case 3:
					pVPBattleReportCache25 = pVPBattleReportCache37;
					pVPBattleReportCache27 = pVPBattleReportCache36;
					num10 = (int)((BattleStateComponent)(battleStateComponent)).DungeonBattleId;
					goto IL_0953;
				case 1:
					list9 = list8;
					pvpGameResult17 = pvpGameResult15;
					pvpGameResult18 = pvpGameResult14;
					num15 = ((PVPArenaComponent)(self)).IsOpponentRobot;
					goto IL_0a07;
				case 35:
					if (num2 >= teams.Count)
					{
						goto IL_0447;
					}
					num = 20;
					break;
				case 31:
				{
					PVPBattleReportCache pVPBattleReportCache41 = pVPBattleReportCache42;
					pVPBattleReportCache43.GameId = gameId;
					pVPBattleReportCache41.MvpScore = mvpScore;
					pVPBattleReportCache = pVPBattleReportCache41;
					num = ((battleStateComponent != null) ? 57 : 27);
					break;
				}
				case 32:
					battleSettleSource = (BattleSettleSource)obj6;
					num = ((battleSettleSource != null || abandoned) ? 51 : 39);
					break;
				case 39:
					Log.Error((string)("[PVPArena] CaptureBattleReport: 战斗场景或结算数据缺失，本局无法上报"));
					return;
				case 28:
					num13 = num20;
					num = ((pvpGameSetting == null) ? 22 : 14);
					break;
				case 16:
					obj = null;
					goto IL_07b7;
				case 7:
					obj3 = null;
					goto IL_080b;
				case 22:
					num18 = null;
					goto IL_07e1;
				case 12:
					pVPBattleReportCache31 = pVPBattleReportCache7;
					pVPBattleReportCache32 = pVPBattleReportCache6;
					num16 = 0;
					goto IL_0901;
				case 36:
					pVPBattleReportCache25 = pVPBattleReportCache26;
					pVPBattleReportCache27 = pVPBattleReportCache28;
					num10 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0953;
				case 19:
				{
					PVPBattleReportCache pVPBattleReportCache33 = pVPBattleReportCache34;
					pVPBattleReportCache35.RandomSeed = randomSeed;
					if (battleStateComponent == null)
					{
						pVPBattleReportCache36 = pVPBattleReportCache33;
						pVPBattleReportCache37 = pVPBattleReportCache33;
						num = 45;
					}
					else
					{
						pVPBattleReportCache36 = pVPBattleReportCache33;
						pVPBattleReportCache37 = pVPBattleReportCache33;
						num = 3;
					}
					break;
				}
				case 47:
					list10 = list3;
					pvpGameResult19 = pvpGameResult5;
					pvpGameResult20 = pvpGameResult4;
					num19 = 1;
					goto IL_09cf;
				case 14:
					num18 = ((PvpGameSetting)(pvpGameSetting)).GameId;
					goto IL_07e1;
				case 27:
					num9 = ((PVPArenaComponent)(self)).MyTeamId;
					goto IL_0965;
				case 9:
					pVPBattleReportCache31 = pVPBattleReportCache7;
					pVPBattleReportCache32 = pVPBattleReportCache6;
					num16 = ((PvpGameSetting)(pvpGameSetting)).RandomSeed;
					goto IL_0901;
				case 15:
					pVPBattleReportCache.BattleTimeMs = ((FightDetail)(fightDetail)).BattleTimeMs;
					goto IL_04e7;
				case 11:
					list9 = list8;
					pvpGameResult17 = pvpGameResult15;
					pvpGameResult18 = pvpGameResult14;
					num15 = 0;
					goto IL_0a07;
				case 13:
				{
					List<PvpGameResult> results2 = pVPBattleReportCache.Results;
					PvpGameResult pvpGameResult16 = new PvpGameResult();
					if (!flag)
					{
						pvpGameResult10 = pvpGameResult16;
						pvpGameResult8 = pvpGameResult16;
						list5 = results2;
						num = 25;
					}
					else
					{
						pvpGameResult10 = pvpGameResult16;
						pvpGameResult8 = pvpGameResult16;
						list5 = results2;
						num = 34;
					}
					break;
				}
				case 33:
					if (num13 != num14)
					{
						battleStateComponent = null;
					}
					goto IL_05a6;
				case 46:
					obj4 = ((Entity)(scene)).GetComponent<BattleStateComponent>();
					goto IL_07c5;
				case 8:
				{
					List<PvpGameResult> list6 = list7;
					PvpGameResult pvpGameResult11 = pvpGameResult12;
					((PvpGameResult)(pvpGameResult13)).Result = (num12);
					if (!flag)
					{
						pvpGameResult14 = pvpGameResult11;
						pvpGameResult15 = pvpGameResult11;
						list8 = list6;
						num = 1;
					}
					else
					{
						pvpGameResult14 = pvpGameResult11;
						pvpGameResult15 = pvpGameResult11;
						list8 = list6;
						num = 11;
					}
					break;
				}
				case 25:
					list4 = list5;
					pvpGameResult7 = pvpGameResult8;
					pvpGameResult9 = pvpGameResult10;
					num11 = ((PVPArenaComponent)(self)).OpponentGid;
					goto IL_0997;
				case 34:
					list4 = list5;
					pvpGameResult7 = pvpGameResult8;
					pvpGameResult9 = pvpGameResult10;
					num11 = ((PlayerComponent)(((Entity)(scene)).PlayerComp())).GID;
					goto IL_0997;
				case 29:
					pVPBattleReportCache25 = pVPBattleReportCache26;
					pVPBattleReportCache27 = pVPBattleReportCache28;
					num10 = (int)((PvpGameSetting)(pvpGameSetting)).GameId;
					goto IL_0953;
				case 30:
					obj3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).Settle;
					goto IL_080b;
				case 57:
				{
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					num9 = ((SID*)((nint)(&sID)))->RoleIndex;
					goto IL_0965;
				}
				case 10:
					pVPBattleReportCache21 = pVPBattleReportCache22;
					pVPBattleReportCache23 = pVPBattleReportCache24;
					num7 = num8.GetValueOrDefault();
					goto IL_08af;
				case 41:
				{
					List<PvpGameResult> list = list2;
					PvpGameResult pvpGameResult = pvpGameResult2;
					((PvpGameResult)(pvpGameResult3)).Gid = ((ulong)num5);
					if (!flag2)
					{
						pvpGameResult4 = pvpGameResult;
						pvpGameResult5 = pvpGameResult;
						list3 = list;
						num = 53;
					}
					else
					{
						pvpGameResult4 = pvpGameResult;
						pvpGameResult5 = pvpGameResult;
						list3 = list;
						num = 47;
					}
					break;
				}
				case 20:
				{
					BattleSettleTeam battleSettleTeam = teams[num2];
					fightDetail = BattleStatisticComponentNetWorkSystem.GetFightDetail((BattleSettleSource)(battleSettleSource), (battleSettleTeam.TeamId));
					flag = battleSettleTeam.TeamId == num4;
					flag2 = battleSettleTeam.TeamId == battleSettleSource.WinnerTeamId;
					if (fightDetail != null)
					{
						num = 5;
						break;
					}
					goto IL_04e7;
				}
				case 40:
					pVPBattleReportCache15 = pVPBattleReportCache13;
					pVPBattleReportCache16 = pVPBattleReportCache12;
					num3 = null;
					goto IL_086d;
				case 6:
				{
					PVPBattleReportCache pVPBattleReportCache8 = pVPBattleReportCache9;
					PVPBattleReportCache pVPBattleReportCache10 = pVPBattleReportCache11;
					if (pvpGameSetting == null)
					{
						pVPBattleReportCache12 = pVPBattleReportCache10;
						pVPBattleReportCache13 = pVPBattleReportCache8;
						num = 40;
					}
					else
					{
						pVPBattleReportCache12 = pVPBattleReportCache10;
						pVPBattleReportCache13 = pVPBattleReportCache8;
						num = 4;
					}
					break;
				}
				case 52:
				{
					PVPBattleReportCache pVPBattleReportCache2 = pVPBattleReportCache3;
					PVPBattleReportCache pVPBattleReportCache4 = pVPBattleReportCache5;
					if (pvpGameSetting == null)
					{
						pVPBattleReportCache6 = pVPBattleReportCache4;
						pVPBattleReportCache7 = pVPBattleReportCache2;
						num = 12;
					}
					else
					{
						pVPBattleReportCache6 = pVPBattleReportCache4;
						pVPBattleReportCache7 = pVPBattleReportCache2;
						num = 9;
					}
					break;
				}
				case 54:
					{
						((PVPArenaComponent)(self)).BattleReport = (PVPBattleReportCache)(pVPBattleReportCache);
						Log.LogInfo((string)(ZString.Format((string)("[PVPArena] CaptureBattleReport dungeon={0} game={1} seed={2} timeMs={3} mvpScore={4} results={5}"), (pVPBattleReportCache.DungeonId), (pVPBattleReportCache.GameId), (pVPBattleReportCache.RandomSeed), (pVPBattleReportCache.BattleTimeMs), (pVPBattleReportCache.MvpScore), (pVPBattleReportCache.Results.Count))));
						return;
					}
					IL_07b7:
					obj2 = obj;
					num = 50;
					break;
					IL_086d:
					num6 = num3;
					pVPBattleReportCache19 = pVPBattleReportCache16;
					pVPBattleReportCache20 = pVPBattleReportCache15;
					num = 18;
					break;
					IL_0997:
					num5 = (long)num11;
					pvpGameResult3 = pvpGameResult9;
					pvpGameResult2 = pvpGameResult7;
					list2 = list4;
					num = 41;
					break;
					IL_0447:
					num = 54;
					break;
					IL_05a6:
					if (battleStateComponent == null)
					{
						obj3 = null;
						goto IL_080b;
					}
					num = 43;
					break;
					IL_07c5:
					obj5 = obj4;
					num = 17;
					break;
					IL_0965:
					num17 = num9;
					num = 55;
					break;
					IL_080b:
					obj6 = obj3;
					num = 32;
					break;
					IL_07e1:
					num14 = num18;
					num = 33;
					break;
					IL_08af:
					dungeonId = num7;
					pVPBattleReportCache40 = pVPBattleReportCache23;
					pVPBattleReportCache39 = pVPBattleReportCache21;
					num = 48;
					break;
					IL_05c4:
					num = 35;
					break;
					IL_0a07:
					num21 = num15;
					pvpGameResult23 = pvpGameResult18;
					pvpGameResult22 = pvpGameResult17;
					list12 = list9;
					num = 56;
					break;
					IL_0953:
					gameId = num10;
					pVPBattleReportCache43 = pVPBattleReportCache27;
					pVPBattleReportCache42 = pVPBattleReportCache25;
					num = 31;
					break;
					IL_04e7:
					num = 13;
					break;
					IL_0901:
					randomSeed = num16;
					pVPBattleReportCache35 = pVPBattleReportCache32;
					pVPBattleReportCache34 = pVPBattleReportCache31;
					num = 19;
					break;
					IL_09cf:
					num12 = num19;
					pvpGameResult13 = pvpGameResult20;
					pvpGameResult12 = pvpGameResult19;
					list7 = list10;
					num = 8;
					break;
					IL_07d3:
					num20 = num22;
					num = 28;
					break;
				}
			}
		}

		public static void TryReportAbandonedBattle(this PVPArenaComponent self)
		{
						goto __obf_state_127_default;
			__obf_state_127_1:
				if (((PVPArenaComponent)(self)).BattleReport != null)
				{
					return;
				}
				goto __obf_state_127_2;
			__obf_state_127_default:
				if (((PVPArenaComponent)(self)).GameBeginReceived)
				{
					goto __obf_state_127_1;
				}
				return;
			__obf_state_127_2:
				((ETTask<bool>)(((PVPArenaComponent)(self)).ReportAbandonedBattleAsync())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<ReportAbandonedBattleAsync>d__45))]
		public unsafe static ETTask<bool> ReportAbandonedBattleAsync(this PVPArenaComponent self)
		{
			<ReportAbandonedBattleAsync>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<ReportAbandonedBattleAsync>d__45*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SettleBackToMain>d__46))]
		public unsafe static ETTask SettleBackToMain(this PVPArenaComponent self)
		{
			<SettleBackToMain>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<SettleBackToMain>d__46*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnGiveUp>d__47))]
		public unsafe static ETTask OnGiveUp(this PVPArenaComponent self)
		{
			<OnGiveUp>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<OnGiveUp>d__47*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ExitArena(this PVPArenaComponent self)
		{
			Log.Info((string)("[PVPArena] Exit Arena"));
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Scene scene = ((Entity)(self)).ClientScene();
			PVPArenaExitEvent pVPArenaExitEvent = new PVPArenaExitEvent
			{
				CurrentPhase = self.CurrentPhase
			};
			TraceRt.ViewEnter((459331725));
			((EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPArenaExitEvent));
			TraceRt.ViewExit();
			((PVPArenaComponent)(self)).ResetArenaData();
		}

		public static void OnPvpResumeAbnormal(this PVPArenaComponent self)
		{
			int num = 8;
			PVPInviteComponent pVPInviteComponent = default;
			EPVPGameMode ePVPGameMode = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PVPInviteComponent)(pVPInviteComponent)).ClearRoomState();
					goto case 4;
				case 5:
					((PVPArenaComponent)(self)).ExitArena();
					return;
				case 1:
					num = ((ePVPGameMode != (EPVPGameMode)3) ? 3 : 9);
					continue;
				case 0:
					ePVPGameMode = ((PVPArenaComponent)(self)).GameMode;
					num = ((ePVPGameMode == (EPVPGameMode)2) ? 5 : 1);
					continue;
				case 9:
					((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(12)))).Coroutine();
					return;
				case 6:
					if (self.CurrentPhase != (EPVPArenaPhase)6)
					{
						num = 7;
						continue;
					}
					goto IL_0065;
				case 7:
					if (self.CurrentPhase != (EPVPArenaPhase)7)
					{
						return;
					}
					goto IL_0065;
				case 4:
					num = 6;
					continue;
				case 3:
					{
						((ETTask)(((PVPArenaComponent)(self)).SwitchPhase((EPVPArenaPhase)(5)))).Coroutine();
						return;
					}
					IL_0065:
					num = 0;
					continue;
				}
				Log.LogWarning((string)("[PVPResume] 上局异常结算，清理残留 phase={0} mode={1}"), ((int)self.CurrentPhase), (EPVPGameMode)((int)((PVPArenaComponent)(self)).GameMode));
				((PVPArenaComponent)(self)).ClearPvpDungeonTeams();
				PVPInviteComponent pVPInviteComponent2 = ((Entity)(self)).GetComponent<PVPInviteComponent>();
				if (pVPInviteComponent2 == null)
				{
					pVPInviteComponent = pVPInviteComponent2;
					num = 4;
				}
				else
				{
					pVPInviteComponent = pVPInviteComponent2;
					num = 2;
				}
			}
		}

		[AsyncStateMachine(typeof(<RecoverFromEntryFailureAsync>d__50))]
		public unsafe static ETTask RecoverFromEntryFailureAsync(this PVPArenaComponent self)
		{
			<RecoverFromEntryFailureAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<RecoverFromEntryFailureAsync>d__50*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void ResetArenaData(this PVPArenaComponent self)
		{
			int num = 8;
			List<int> list = default;
			PVPPhaseEntity pVPPhaseEntity2 = default;
			List<int> list2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((PVPArenaComponent)(self)).CurrentPhaseEntityId = (0);
					goto IL_01e1;
				case 5:
					num = 2;
					break;
				case 6:
					num = 7;
					break;
				case 0:
					list.Clear();
					goto case 6;
				case 4:
				{
					PVPPhaseEntity pVPPhaseEntity3 = pVPPhaseEntity2;
					TraceRt.ViewEnter((211201814));
					((DisposeObject)(pVPPhaseEntity3)).Dispose();
					TraceRt.ViewExit();
					goto case 11;
				}
				case 9:
				{
					TraceRt.ViewEnter((156179960));
					((Entity)(self)).RemoveComponent<PVPBalanceComponent>();
					TraceRt.ViewExit();
					TraceRt.ViewEnter((342432939));
					((Entity)(self)).RemoveComponent<PVPInviteComponent>();
					TraceRt.ViewExit();
					TraceRt.ViewEnter((ExprUtility.Xor((-712165395), (-714261289))));
					((Entity)(self)).RemoveComponent<PVPPeakComponent>();
					TraceRt.ViewExit();
					self.CurrentPhase = (EPVPArenaPhase)(0);
					self.PreviousPhase = (EPVPArenaPhase)(0);
					((PVPArenaComponent)(self)).GameMode = (EPVPGameMode)(0);
					List<int> playerTeamCharacterIds = self.PlayerTeamCharacterIds;
					if (playerTeamCharacterIds == null)
					{
						list = playerTeamCharacterIds;
						num = 6;
					}
					else
					{
						list = playerTeamCharacterIds;
						num = 0;
					}
					break;
				}
				case 10:
					list2.Clear();
					goto case 5;
				case 11:
					num = 3;
					break;
				case 7:
				{
					List<int> opponentTeamCharacterIds = self.OpponentTeamCharacterIds;
					if (opponentTeamCharacterIds == null)
					{
						list2 = opponentTeamCharacterIds;
						num = 5;
					}
					else
					{
						list2 = opponentTeamCharacterIds;
						num = 10;
					}
					break;
				}
				default:
					if (((PVPArenaComponent)(self)).CurrentPhaseEntityId != 0L)
					{
						num = 1;
						break;
					}
					goto IL_01e1;
				case 1:
				{
					PVPPhaseEntity pVPPhaseEntity = ((Entity)(self)).GetChild<PVPPhaseEntity>((((PVPArenaComponent)(self)).CurrentPhaseEntityId));
					if (pVPPhaseEntity == null)
					{
						pVPPhaseEntity2 = pVPPhaseEntity;
						num = 11;
					}
					else
					{
						pVPPhaseEntity2 = pVPPhaseEntity;
						num = 4;
					}
					break;
				}
				case 2:
					{
						((PVPArenaComponent)(self)).OpponentGid = ((ulong)(0));
						((PVPArenaComponent)(self)).IsOpponentRobot = (0);
						((PVPArenaComponent)(self)).MatchOpponentRole = (RoomSvrRoleInfo)(null);
						((PVPArenaComponent)(self)).ClearPvpDungeonTeams();
						self.CurWinCount = 0;
						self.HasGiveUp = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						((PVPArenaComponent)(self)).BattleReport = (PVPBattleReportCache)(null);
						((PVPArenaComponent)(self)).GameBeginFight = (PvpGameFightInfo)(null);
						return;
					}
					IL_01e1:
					num = 9;
					break;
				}
			}
		}

		public static void ClearPeakOpponentPreview(this PVPArenaComponent self)
		{
			int num = 6;
			object obj8 = default;
			object obj7 = default;
			object obj3 = default;
			Scene scene = default;
			List<int> list = default;
			object obj6 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				object obj4;
				switch (num)
				{
				case 8:
				{
					object obj9 = obj8;
					if (obj9 == null)
					{
						obj7 = obj9;
						obj3 = obj9;
						num = 2;
					}
					else
					{
						obj7 = obj9;
						obj3 = obj9;
						num = 1;
					}
					continue;
				}
				case 7:
					return;
				case 1:
					obj2 = obj3;
					((DungeonComponent)(obj7)).SetDungeonTeamData((DungeonTeamData)(null), (((byte)(0))) != 0);
					goto IL_015e;
				case 4:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 5;
					}
					else
					{
						scene = scene2;
						num = 11;
					}
					continue;
				}
				case 10:
					num = 4;
					continue;
				case 11:
					obj4 = ((Entity)(scene)).DungeonComp();
					goto IL_0134;
				case 0:
					list.Clear();
					goto case 10;
				case 3:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj = obj5;
						num = 7;
					}
					else
					{
						obj = obj5;
						num = 9;
					}
					continue;
				}
				case 5:
					obj4 = null;
					goto IL_0134;
				case 2:
					obj2 = obj3;
					goto IL_015e;
				case 9:
					{
						((DungeonComponent)(obj)).SetExplosionData((List<DungeonExplosionData>)(null));
						return;
					}
					IL_015e:
					obj6 = obj2;
					num = 3;
					continue;
					IL_0134:
					obj8 = obj4;
					num = 8;
					continue;
				}
				((PVPArenaComponent)(self)).MatchOpponentRole = (RoomSvrRoleInfo)(null);
				((PVPArenaComponent)(self)).OpponentGid = ((ulong)(0));
				((PVPArenaComponent)(self)).IsOpponentRobot = (0);
				List<int> opponentTeamCharacterIds = self.OpponentTeamCharacterIds;
				if (opponentTeamCharacterIds == null)
				{
					list = opponentTeamCharacterIds;
					num = 10;
				}
				else
				{
					list = opponentTeamCharacterIds;
					num = 0;
				}
			}
		}

		public static void ClearPvpDungeonTeams(this PVPArenaComponent self)
		{
			int num = 0;
			Scene scene = default;
			DungeonComponent dungeonComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					obj = ((Entity)(scene)).DungeonComp();
					goto IL_006e;
				case 3:
					dungeonComponent = (DungeonComponent)obj2;
					if (dungeonComponent != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					obj = null;
					goto IL_006e;
				case 2:
					{
						((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((DungeonComponent)(dungeonComponent)).SetDungeonTeamData((DungeonTeamData)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return;
					}
					IL_006e:
					obj2 = obj;
					num = 3;
					continue;
				}
				Scene scene2 = ((Entity)(self)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 1;
				}
				else
				{
					scene = scene2;
					num = 4;
				}
			}
		}

		[AsyncStateMachine(typeof(<PVPHistoryListReq>d__54))]
		public unsafe static ETTask<bool> PVPHistoryListReq(this PVPPeakComponent self, int offset, int limit)
		{
			<PVPHistoryListReq>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.offset = offset;
			obj.limit = limit;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPHistoryListReq>d__54*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPHistoryListResp(this PVPPeakComponent self, ZoneFightPvpHistoryListResp data)
		{
			Log.LogInfo((string)("[PVP][Network] PVPHistoryListResp: offset={0} limit={1} total={2} count={3}"), (((ZoneFightPvpHistoryListResp)(data)).Offset), (((ZoneFightPvpHistoryListResp)(data)).Limint), (((ZoneFightPvpHistoryListResp)(data)).TotalCnt), (((RepeatedField<PvpHistoryBriefInfo>)(((ZoneFightPvpHistoryListResp)(data)).BriefList)).Count));
			self.PvpHistoryOffset = ((ZoneFightPvpHistoryListResp)(data)).Offset;
			self.PvpHistoryTotalCnt = ((ZoneFightPvpHistoryListResp)(data)).TotalCnt;
			self.PvpHistoryBriefList = new List<PvpHistoryBriefInfo>(((ZoneFightPvpHistoryListResp)(data)).BriefList);
			Log.LogInfo((string)("[ZoneFightPvpHistoryListResp] {0}||{1}"), (((RepeatedField<PvpHistoryBriefInfo>)(((ZoneFightPvpHistoryListResp)(data)).BriefList)).Count), (RepeatedField<PvpHistoryBriefInfo>)(((ZoneFightPvpHistoryListResp)(data)).BriefList));
		}

		[AsyncStateMachine(typeof(<PVPHistoryDetailReq>d__56))]
		public unsafe static ETTask<bool> PVPHistoryDetailReq(this PVPPeakComponent self, long id)
		{
			<PVPHistoryDetailReq>d__56 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPHistoryDetailReq>d__56*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PVPHistoryDetailReqSend>d__57))]
		private unsafe static ETTask<bool> PVPHistoryDetailReqSend(this PVPPeakComponent self, long id)
		{
			<PVPHistoryDetailReqSend>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPHistoryDetailReqSend>d__57*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPHistoryDetailResp(this PVPPeakComponent self, ZoneFightPvpHisotryDetailResp data)
		{
			int num = 2;
			object obj3 = default;
			PvpHistoryDetailInfo pvpHistoryDetailInfo = default;
			object obj = default;
			long num2 = default;
			while (true)
			{
				object obj2;
				long num3;
				switch (num)
				{
				case 3:
					obj2 = obj3;
					num3 = 0;
					goto IL_006e;
				case 1:
					obj2 = obj3;
					num3 = (long)((PvpHistoryDetailInfo)(pvpHistoryDetailInfo)).Id;
					goto IL_006e;
				case 0:
					{
						Log.LogInfo((string)(obj), ((ulong)num2));
						self.CurPvpHistoryDetail = ((ZoneFightPvpHisotryDetailResp)(data)).DetailInfo;
						return;
					}
					IL_006e:
					num2 = num3;
					obj = obj2;
					num = 0;
					continue;
				}
				PvpHistoryDetailInfo pvpHistoryDetailInfo2 = ((ZoneFightPvpHisotryDetailResp)(data)).DetailInfo;
				if (pvpHistoryDetailInfo2 == null)
				{
					pvpHistoryDetailInfo = pvpHistoryDetailInfo2;
					obj3 = "[PVP][Network] PVPHistoryDetailResp: id={0}";
					num = 3;
				}
				else
				{
					pvpHistoryDetailInfo = pvpHistoryDetailInfo2;
					obj3 = "[PVP][Network] PVPHistoryDetailResp: id={0}";
					num = 1;
				}
			}
		}

		public static T GetCurrentPhaseComponent<T>(this PVPArenaComponent self) where T : Entity
		{
			Entity entity = ((Entity)(self)).GetChild<Entity>((((PVPArenaComponent)(self)).CurrentPhaseEntityId));
			if (entity == null)
			{
				return null;
			}
			return ((Entity)(entity)).GetComponent((System.Type)(typeof(T))) as T;
		}

		public static bool IsMatching(this PVPArenaComponent self)
		{
			return self.CurrentPhase == (EPVPArenaPhase)6;
		}

		[AsyncStateMachine(typeof(<SwitchPhase>d__61))]
		public unsafe static ETTask SwitchPhase(this PVPArenaComponent self, EPVPArenaPhase toPhase)
		{
			<SwitchPhase>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.toPhase = toPhase;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<SwitchPhase>d__61*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void EnterPhase(this PVPArenaComponent self, EPVPArenaPhase phase)
		{
			int num = 7;
			PVPPhaseEntity pVPPhaseEntity2 = default;
			Entity entity2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
				{
					PVPPhaseEntity pVPPhaseEntity7 = pVPPhaseEntity2;
					int num8 = 0;
					TraceRt.ViewEnter((307907596));
					((Entity)(pVPPhaseEntity7)).AddComponent<PVPBattleComponent>((((byte)num8)) != 0);
					TraceRt.ViewExit();
					return;
				}
				case 22:
				{
					((PVPArenaComponent)(self)).GameMode = (EPVPGameMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
					PVPPhaseEntity pVPPhaseEntity9 = pVPPhaseEntity2;
					int num11 = 0;
					TraceRt.ViewEnter((209881871));
					((Entity)(pVPPhaseEntity9)).AddComponent<PVPMainMenuComponent>((((byte)num11)) != 0);
					TraceRt.ViewExit();
					((ETTask<bool>)(((PVPArenaComponent)(self)).PVPArenaMainInfoReq((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				case 17:
				{
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((391604297));
					PVPPhaseEntity pVPPhaseEntity6 = ((Entity)(self)).AddChild<PVPPhaseEntity, EPVPArenaPhase>((EPVPArenaPhase)((int)phase), (((byte)num7)) != 0);
					TraceRt.ViewExit();
					pVPPhaseEntity2 = pVPPhaseEntity6;
					((PVPArenaComponent)(self)).CurrentPhaseEntityId = (((Entity)(pVPPhaseEntity2)).Id);
					if (phase != (EPVPArenaPhase)6)
					{
						num = 14;
						break;
					}
					goto IL_0242;
				}
				default:
					Log.Info((string)(ZString.Format((string)("[PVPArena] Enter Phase: {0}"), (EPVPArenaPhase)((int)phase))));
					if (phase != (EPVPArenaPhase)6)
					{
						num = 5;
						break;
					}
					goto IL_0199;
				case 19:
				{
					PVPPhaseEntity pVPPhaseEntity8 = pVPPhaseEntity2;
					int num10 = 0;
					TraceRt.ViewEnter((431792592));
					PVPMatchComponent pVPMatchComponent = ((Entity)(pVPPhaseEntity8)).AddComponent<PVPMatchComponent>((((byte)num10)) != 0);
					TraceRt.ViewExit();
					((PVPMatchComponent)(pVPMatchComponent)).FightType = (EnumPvpFightType)((int)((PVPArenaComponent)(self)).GetFightType());
					((PVPMatchComponent)(pVPMatchComponent)).BeginLocalMatch();
					return;
				}
				case 1:
					if (phase == (EPVPArenaPhase)(12))
					{
						goto IL_0199;
					}
					goto IL_0364;
				case 18:
					switch (phase - (1))
					{
					case EPVPArenaPhase.FinalSettlement:
						num = 4;
						break;
					case EPVPArenaPhase.RoomHall:
						num = 3;
						break;
					case EPVPArenaPhase.CoreBoxSelect:
						num = 15;
						break;
					case EPVPArenaPhase.None:
						num = 16;
						break;
					default:
						return;
					case EPVPArenaPhase.Matching:
						num = 2;
						break;
					case EPVPArenaPhase.Battle:
						num = 0;
						break;
					case EPVPArenaPhase.PreBattle:
						num = 11;
						break;
					case EPVPArenaPhase.CoreBoxMain:
						num = 19;
						break;
					case EPVPArenaPhase.RoundSettlement:
						num = 8;
						break;
					case EPVPArenaPhase.CharacterSelect:
						num = 22;
						break;
					case EPVPArenaPhase.ShowEntry:
					case EPVPArenaPhase.PlayEntryAnim:
						return;
					}
					break;
				case 3:
				{
					((PVPArenaComponent)(self)).GameMode = (EPVPGameMode)(3);
					TraceRt.ViewEnter((137005830));
					((Entity)(self)).RemoveComponent<PVPPeakComponent>();
					TraceRt.ViewExit();
					int num9 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Add((1757530890), (-1362004041))));
					((Entity)(self)).AddComponent<PVPPeakComponent>((((byte)num9)) != 0);
					TraceRt.ViewExit();
					((PVPArenaComponent)(self)).ClearPeakOpponentPreview();
					return;
				}
				case 4:
					((PVPArenaComponent)(self)).GameMode = (EPVPGameMode)(2);
					((PVPArenaComponent)(self)).InviteComp();
					return;
				case 21:
				{
					Entity entity3 = ((Entity)(self)).GetChild<Entity>((((PVPArenaComponent)(self)).CurrentPhaseEntityId));
					if (entity3 == null)
					{
						entity2 = entity3;
						num = 12;
					}
					else
					{
						entity2 = entity3;
						num = 20;
					}
					break;
				}
				case 5:
					if (phase != (EPVPArenaPhase)(11))
					{
						num = 1;
						break;
					}
					goto IL_0199;
				case 6:
					((PVPArenaComponent)(self)).CurrentPhaseEntityId = (0);
					goto IL_0564;
				case 16:
				{
					((PVPArenaComponent)(self)).GameMode = (EPVPGameMode)(1);
					TraceRt.ViewEnter((110209143));
					((Entity)(self)).RemoveComponent<PVPBalanceComponent>();
					TraceRt.ViewExit();
					int num6 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((-1391333839), (1127355422))));
					((Entity)(self)).AddComponent<PVPBalanceComponent>((((byte)num6)) != 0);
					TraceRt.ViewExit();
					return;
				}
				case 12:
					num = 6;
					break;
				case 14:
					if (phase != (EPVPArenaPhase)ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						goto IL_00af;
					}
					goto IL_0242;
				case 10:
					((PVPArenaComponent)(self)).GameBeginFight = (PvpGameFightInfo)(null);
					goto IL_00af;
				case 0:
				{
					PVPPhaseEntity pVPPhaseEntity5 = pVPPhaseEntity2;
					int num5 = 0;
					TraceRt.ViewEnter((104051448));
					((Entity)(pVPPhaseEntity5)).AddComponent<PVPSettlementComponent>((((byte)num5)) != 0);
					TraceRt.ViewExit();
					return;
				}
				case 8:
				{
					PVPPhaseEntity pVPPhaseEntity4 = pVPPhaseEntity2;
					int num4 = 0;
					TraceRt.ViewEnter((388093553));
					((Entity)(pVPPhaseEntity4)).AddComponent<PVPSettlementComponent>((((byte)num4)) != 0);
					TraceRt.ViewExit();
					return;
				}
				case 20:
				{
					Entity entity = entity2;
					TraceRt.ViewEnter((226219375));
					((DisposeObject)(entity)).Dispose();
					TraceRt.ViewExit();
					goto case 12;
				}
				case 15:
				{
					((PVPArenaComponent)(self)).GameMode = (EPVPGameMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
					PVPPhaseEntity pVPPhaseEntity3 = pVPPhaseEntity2;
					int num3 = 0;
					TraceRt.ViewEnter((376802396));
					PVPCharacterSelectComponent pVPCharacterSelectComponent = ((Entity)(pVPPhaseEntity3)).AddComponent<PVPCharacterSelectComponent>((((byte)num3)) != 0);
					TraceRt.ViewExit();
					((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).StartSelect();
					return;
				}
				case 2:
				{
					PVPPhaseEntity pVPPhaseEntity = pVPPhaseEntity2;
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Xor((-114434412), (-118510961))));
					((Entity)(pVPPhaseEntity)).AddComponent<PVPBattlePrepareComponent>((((byte)num2)) != 0);
					TraceRt.ViewExit();
					return;
				}
				case 9:
					if (((PVPArenaComponent)(self)).CurrentPhaseEntityId != 0L)
					{
						num = 21;
						break;
					}
					goto IL_0564;
				case 13:
					{
						((PVPArenaComponent)(self)).TryReportAbandonedBattle();
						goto IL_0364;
					}
					IL_0199:
					num = 13;
					break;
					IL_00af:
					num = 18;
					break;
					IL_0564:
					num = 17;
					break;
					IL_0242:
					num = 10;
					break;
					IL_0364:
					num = 9;
					break;
				}
			}
		}

		private static void ExitPhase(this PVPArenaComponent self, EPVPArenaPhase phase)
		{
			if (phase == EPVPArenaPhase.None)
			{
				return;
			}
			int num = 15;
			PVPPhaseEntity pVPPhaseEntity = default;
			PVPMatchComponent pVPMatchComponent = default;
			PVPBalanceComponent pVPBalanceComponent8 = default;
			PVPBalanceComponent pVPBalanceComponent9 = default;
			int selectedCharacterId = default;
			PVPCharacterSelectComponent pVPCharacterSelectComponent = default;
			PVPBalanceComponent pVPBalanceComponent14 = default;
			PVPBalanceComponent pVPBalanceComponent13 = default;
			List<PVPCharacterSelectSlotData> list2 = default;
			PVPBalanceComponent pVPBalanceComponent6 = default;
			PVPBalanceComponent pVPBalanceComponent5 = default;
			PVPBalanceComponent pVPBalanceComponent2 = default;
			PVPBalanceComponent pVPBalanceComponent4 = default;
			int num2 = default;
			while (true)
			{
				PVPBalanceComponent pVPBalanceComponent15;
				PVPBalanceComponent pVPBalanceComponent16;
				int num4;
				PVPBalanceComponent pVPBalanceComponent10;
				PVPBalanceComponent pVPBalanceComponent11;
				int num3;
				switch (num)
				{
				case 6:
					switch (phase - (1))
					{
					case EPVPArenaPhase.CoreBoxSelect:
						num = 13;
						goto end_IL_000c;
					case EPVPArenaPhase.CoreBoxMain:
						num = 8;
						goto end_IL_000c;
					case EPVPArenaPhase.PreBattle:
						num = 11;
						goto end_IL_000c;
					}
					goto IL_024a;
				case 11:
					((Entity)(pVPPhaseEntity)).GetComponent<PVPBattleComponent>();
					goto IL_024a;
				case 0:
					self.OpponentTeamCharacterIds = ((PVPMatchComponent)(pVPMatchComponent)).OpponentTeamCharacterIds;
					goto IL_024a;
				default:
					Log.Info((string)(ZString.Format((string)("[PVPArena] Exit Phase: {0}"), (EPVPArenaPhase)((int)phase))));
					if (((PVPArenaComponent)(self)).CurrentPhaseEntityId != 0L)
					{
						num = 9;
						break;
					}
					return;
				case 12:
				{
					PVPBalanceComponent pVPBalanceComponent7 = pVPBalanceComponent8;
					pVPBalanceComponent9.SelectedCharacterId = selectedCharacterId;
					pVPBalanceComponent7.SelectedSlots = ((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).SelectedSlots;
					pVPBalanceComponent7.CurrentSelectSlotIndex = ((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).CurrentSlotIndex;
					goto IL_024a;
				}
				case 9:
					pVPPhaseEntity = ((Entity)(self)).GetChild<PVPPhaseEntity>((((PVPArenaComponent)(self)).CurrentPhaseEntityId));
					if (pVPPhaseEntity != null)
					{
						num = 6;
						break;
					}
					return;
				case 5:
					pVPBalanceComponent15 = pVPBalanceComponent14;
					pVPBalanceComponent16 = pVPBalanceComponent13;
					num4 = ((list2.Count > 0) ? 1 : 0);
					goto IL_02c4;
				case 13:
					pVPCharacterSelectComponent = ((Entity)(pVPPhaseEntity)).GetComponent<PVPCharacterSelectComponent>();
					if (pVPCharacterSelectComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_024a;
				case 7:
					pVPBalanceComponent15 = pVPBalanceComponent14;
					pVPBalanceComponent16 = pVPBalanceComponent13;
					num4 = 0;
					goto IL_02c4;
				case 2:
				{
					PVPPhaseEntity pVPPhaseEntity2 = pVPPhaseEntity;
					TraceRt.ViewEnter((506034184));
					((DisposeObject)(pVPPhaseEntity2)).Dispose();
					TraceRt.ViewExit();
					goto IL_0203;
				}
				case 4:
				{
					PVPBalanceComponent pVPBalanceComponent12 = ((PVPArenaComponent)(self)).BalanceComp();
					List<PVPCharacterSelectSlotData> list = ((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).SelectedSlots;
					if (list == null)
					{
						list2 = list;
						pVPBalanceComponent13 = pVPBalanceComponent12;
						pVPBalanceComponent14 = pVPBalanceComponent12;
						num = 7;
					}
					else
					{
						list2 = list;
						pVPBalanceComponent13 = pVPBalanceComponent12;
						pVPBalanceComponent14 = pVPBalanceComponent12;
						num = 5;
					}
					break;
				}
				case 14:
					pVPBalanceComponent10 = pVPBalanceComponent6;
					pVPBalanceComponent11 = pVPBalanceComponent5;
					num3 = ((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).SelectedSlots[0].VtypeId;
					goto IL_02f3;
				case 8:
					pVPMatchComponent = ((Entity)(pVPPhaseEntity)).GetComponent<PVPMatchComponent>();
					if (pVPMatchComponent != null)
					{
						num = 0;
						break;
					}
					goto IL_024a;
				case 10:
					pVPBalanceComponent10 = pVPBalanceComponent6;
					pVPBalanceComponent11 = pVPBalanceComponent5;
					num3 = 0;
					goto IL_02f3;
				case 1:
				{
					PVPBalanceComponent pVPBalanceComponent = pVPBalanceComponent2;
					PVPBalanceComponent pVPBalanceComponent3 = pVPBalanceComponent4;
					if (num2 == 0)
					{
						pVPBalanceComponent5 = pVPBalanceComponent3;
						pVPBalanceComponent6 = pVPBalanceComponent;
						num = 10;
					}
					else
					{
						pVPBalanceComponent5 = pVPBalanceComponent3;
						pVPBalanceComponent6 = pVPBalanceComponent;
						num = 14;
					}
					break;
				}
				case 3:
					{
						((PVPArenaComponent)(self)).CurrentPhaseEntityId = (ExprUtility.Multiply((-1691519837), (0)));
						return;
					}
					IL_0203:
					num = 3;
					break;
					IL_02f3:
					selectedCharacterId = num3;
					pVPBalanceComponent9 = pVPBalanceComponent11;
					pVPBalanceComponent8 = pVPBalanceComponent10;
					num = 12;
					break;
					IL_02c4:
					num2 = num4;
					pVPBalanceComponent4 = pVPBalanceComponent16;
					pVPBalanceComponent2 = pVPBalanceComponent15;
					num = 1;
					break;
					IL_024a:
					if (pVPPhaseEntity != null)
					{
						num = 2;
						break;
					}
					goto IL_0203;
					end_IL_000c:
					break;
				}
			}
		}

		private static void OnPostEnterPhase(this PVPArenaComponent self, EPVPArenaPhase phase)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((PVPArenaComponent)(self)).OnFinalSettlementStart())).Coroutine();
					return;
				}
				if (phase == (EPVPArenaPhase)(10))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static bool CanSwitchToPhase(this PVPArenaComponent self, EPVPArenaPhase toPhase)
		{
			int num = 0;
			EPVPArenaPhase[] value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Array.IndexOf(value, toPhase) < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0) == 0;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!TransitionMap.TryGetValue(self.CurrentPhase, out value)) ? 1 : 2);
			}
		}

		[AsyncStateMachine(typeof(<TrySwitchPhase>d__67))]
		public unsafe static ETTask<bool> TrySwitchPhase(this PVPArenaComponent self, EPVPArenaPhase toPhase)
		{
			<TrySwitchPhase>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.toPhase = toPhase;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<TrySwitchPhase>d__67*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static EnumPvpFightType GetFightType(this PVPArenaComponent self)
		{
			int num = 1;
			EPVPGameMode ePVPGameMode = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (EnumPvpFightType)(1);
				case 3:
					if (ePVPGameMode == (EPVPGameMode)3)
					{
						return (EnumPvpFightType)2;
					}
					num = 2;
					break;
				default:
					ePVPGameMode = ((PVPArenaComponent)(self)).GameMode;
					num = ((ePVPGameMode == (EPVPGameMode)(1)) ? 0 : 3);
					break;
				case 2:
					return (EnumPvpFightType)(0);
				}
			}
		}

		[AsyncStateMachine(typeof(<PVPSelectStyleReq>d__69))]
		public unsafe static ETTask<bool> PVPSelectStyleReq(this PVPArenaComponent self, int ipId, int vtypeId, int styleId)
		{
			<PVPSelectStyleReq>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.vtypeId = vtypeId;
			obj.styleId = styleId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPSelectStyleReq>d__69*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPSelectStyleResp(this PVPArenaComponent self, ZoneArenaSelectStyleResp data)
		{
			int num = 4;
			ZoneArenaMainInfo zoneArenaMainInfo = default;
			PVPCharacterSelectComponent pVPCharacterSelectComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					((PVPArenaComponent)(self)).ApplyPVPTeamData((CellBoxTeamInfo)(((ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(data)).MainInfo)).CellBoxTeam));
					goto IL_0058;
				case 5:
					obj = ((ZoneArenaMainInfo)(zoneArenaMainInfo)).CellBoxTeam;
					goto IL_0135;
				case 3:
					return;
				case 0:
				{
					PVPArenaComponentSystem.NotifyMainInfoRefreshed((PVPArenaComponent)(self));
					PVPCharacterSelectComponent pVPCharacterSelectComponent2 = ((PVPArenaComponent)(self)).GetCurrentPhaseComponent<PVPCharacterSelectComponent>();
					if (pVPCharacterSelectComponent2 == null)
					{
						pVPCharacterSelectComponent = pVPCharacterSelectComponent2;
						num = 3;
					}
					else
					{
						pVPCharacterSelectComponent = pVPCharacterSelectComponent2;
						num = 6;
					}
					continue;
				}
				case 7:
					if (obj2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0058;
				case 1:
					obj = null;
					goto IL_0135;
				case 6:
					{
						((PVPCharacterSelectComponent)(pVPCharacterSelectComponent)).OnSelectConfirmed();
						return;
					}
					IL_0058:
					num = 0;
					continue;
					IL_0135:
					obj2 = obj;
					num = 7;
					continue;
				}
				Log.LogInfo((string)("[PVP][Network] PVPSelectStyleResp"));
				((PVPArenaComponent)(self)).ArenaMainInfo = (ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(data)).MainInfo);
				((PVPArenaComponent)(self)).GetCharacterList((ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(data)).MainInfo));
				((PVPArenaComponent)(self)).GetRandomCharacterList((ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(data)).MainInfo));
				((PVPArenaComponent)(self)).GetRandomCoreBoxList((ZoneArenaMainInfo)(((ZoneArenaSelectStyleResp)(data)).MainInfo));
				ZoneArenaMainInfo zoneArenaMainInfo2 = ((ZoneArenaSelectStyleResp)(data)).MainInfo;
				if (zoneArenaMainInfo2 == null)
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					num = 1;
				}
				else
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					num = 5;
				}
			}
		}

		[AsyncStateMachine(typeof(<PVPTempSyncCellboxReq>d__71))]
		public unsafe static ETTask PVPTempSyncCellboxReq(this PVPArenaComponent self, CellBoxTeamInfo cellBoxTeam)
		{
			<PVPTempSyncCellboxReq>d__71 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPTempSyncCellboxReq>d__71*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void SetPoints(this PVPArenaComponent self, int points)
		{
			int num = 1;
			PVPBalanceComponent pVPBalanceComponent = default;
			long num2 = default;
			long points2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					pVPBalanceComponent.AddPoints = num2;
					goto IL_008f;
				default:
					pVPBalanceComponent = ((PVPArenaComponent)(self)).BalanceComp();
					points2 = pVPBalanceComponent.Points;
					num2 = ExprUtility.Subtract((points), (points2));
					num = ((pVPBalanceComponent.AddPoints != -1) ? 2 : 3);
					break;
				case 2:
					if (num2 > 0)
					{
						num = 4;
						break;
					}
					goto IL_008f;
				case 3:
					pVPBalanceComponent.AddPoints = 0;
					goto IL_008f;
				case 0:
					{
						((PVPArenaComponent)(self)).BalanceComp().Points = points;
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_PvpPointChange
						{
							OldPoints = points2,
							NewPoints = pVPBalanceComponent.Points
						}));
						return;
					}
					IL_008f:
					num = 0;
					break;
				}
			}
		}

		public static void SetFans(this PVPArenaComponent self, long fans)
		{
			int num = 1;
			PVPBalanceComponent pVPBalanceComponent = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					pVPBalanceComponent.AddFans = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008a;
				default:
				{
					pVPBalanceComponent = ((PVPArenaComponent)(self)).BalanceComp();
					long fans2 = pVPBalanceComponent.Fans;
					num2 = fans - fans2;
					num = ((pVPBalanceComponent.AddFans != -1) ? 0 : 2);
					break;
				}
				case 3:
					pVPBalanceComponent.AddFans = num2;
					goto IL_008a;
				case 0:
					if (num2 > 0)
					{
						num = 3;
						break;
					}
					goto IL_008a;
				case 4:
					{
						((PVPArenaComponent)(self)).BalanceComp().Fans = fans;
						((PVPArenaComponent)(self)).FreshTeamExtraBuildData();
						return;
					}
					IL_008a:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PVPArenaEnterReq>d__74))]
		public unsafe static ETTask<bool> PVPArenaEnterReq(this PVPArenaComponent self, bool noReward = false)
		{
			<PVPArenaEnterReq>d__74 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.noReward = noReward;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPArenaEnterReq>d__74*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPArenaEnterResp(this PVPArenaComponent self, ZoneArenaEnterResp data)
		{
			Log.LogInfo((string)("[PVP][Network] ArenaEnterResp: {0}"), (ZoneArenaEnterResp)(data));
			((PVPArenaComponent)(self)).ArenaMainInfo = (ZoneArenaMainInfo)(((ZoneArenaEnterResp)(data)).MainInfo);
			((PVPArenaComponent)(self)).GetCharacterList((ZoneArenaMainInfo)(((ZoneArenaEnterResp)(data)).MainInfo));
			((PVPArenaComponent)(self)).GetRandomCharacterList((ZoneArenaMainInfo)(((ZoneArenaEnterResp)(data)).MainInfo));
			((PVPArenaComponent)(self)).GetRandomCoreBoxList((ZoneArenaMainInfo)(((ZoneArenaEnterResp)(data)).MainInfo));
			((PVPBalanceComponent)(((PVPArenaComponent)(self)).BalanceComp())).EnterReward = (PVPArenaRewardData)(PVPArenaComponentSystem.ConvertAwardToRewardData((AwardNotify)(((ZoneArenaEnterResp)(data)).AwardNotify), (PVPArenaRewardType)(1), (string)("入场奖励")));
			self.CurWinCount = ((ZoneArenaMainInfo)(((ZoneArenaEnterResp)(data)).MainInfo)).WinBattleCnt;
			PVPArenaComponentSystem.NotifyMainInfoRefreshed((PVPArenaComponent)(self));
		}

		[AsyncStateMachine(typeof(<PVPArenaMainInfoReq>d__76))]
		public unsafe static ETTask<bool> PVPArenaMainInfoReq(this PVPArenaComponent self, bool silently = false)
		{
			<PVPArenaMainInfoReq>d__76 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.silently = silently;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPArenaMainInfoReq>d__76*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPArenaMainInfoResp(this PVPArenaComponent self, ZoneArenaMainInfoResp data)
		{
			int num = 3;
			CellBoxTeamInfo cellBoxTeamInfo = default;
			CellBoxInfoMsg cellBoxInfoMsg = default;
			ZoneArenaMainInfo zoneArenaMainInfo = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj4;
				switch (num)
				{
				case 1:
					Log.LogWarning((string)("[PVP][Network] status=FIGHT 但服务端未下发有效芯盒队伍（CellBoxTeam 为空或无 board），队伍数据无法恢复"));
					goto IL_0115;
				case 5:
					if (((PVPArenaComponent)(self)).GetArenaStatus() == (ZoneArenaMainInfo.Types.Status)2)
					{
						num = 1;
						continue;
					}
					goto IL_0115;
				case 8:
				{
					CellBoxInfoMsg cellBoxInfoMsg2 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).Info;
					if (cellBoxInfoMsg2 == null)
					{
						cellBoxInfoMsg = cellBoxInfoMsg2;
						num = 2;
					}
					else
					{
						cellBoxInfoMsg = cellBoxInfoMsg2;
						num = 10;
					}
					continue;
				}
				case 10:
					obj = ((CellBoxInfoMsg)(cellBoxInfoMsg)).BoardList;
					goto IL_020f;
				case 0:
					obj4 = null;
					goto IL_01e9;
				case 11:
					if (((RepeatedField<CellBoxBoardInfoMsg>)(((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBoxTeamInfo)).Info)).BoardList)).Count > 0)
					{
						num = 12;
						continue;
					}
					goto IL_0120;
				case 2:
					obj = null;
					goto IL_020f;
				case 12:
					((PVPArenaComponent)(self)).ApplyPVPTeamData((CellBoxTeamInfo)(cellBoxTeamInfo));
					goto IL_0115;
				case 4:
					obj4 = ((ZoneArenaMainInfo)(zoneArenaMainInfo)).CellBoxTeam;
					goto IL_01e9;
				case 6:
					if (obj2 != null)
					{
						num = 11;
						continue;
					}
					goto IL_0120;
				case 7:
					cellBoxTeamInfo = (CellBoxTeamInfo)obj3;
					if (cellBoxTeamInfo != null)
					{
						num = 8;
						continue;
					}
					obj = null;
					goto IL_020f;
				case 9:
					{
						self.CurWinCount = ((ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(data)).MainInfo)).WinBattleCnt;
						PVPArenaComponentSystem.NotifyMainInfoRefreshed((PVPArenaComponent)(self));
						return;
					}
					IL_020f:
					obj2 = obj;
					num = 6;
					continue;
					IL_0115:
					num = 9;
					continue;
					IL_0120:
					num = 5;
					continue;
					IL_01e9:
					obj3 = obj4;
					num = 7;
					continue;
				}
				Log.LogInfo((string)("[PVP][Network] ArenaMainInfoResp"));
				((PVPArenaComponent)(self)).ArenaMainInfo = (ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(data)).MainInfo);
				((PVPArenaComponent)(self)).GetCharacterList((ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(data)).MainInfo));
				((PVPArenaComponent)(self)).GetRandomCharacterList((ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(data)).MainInfo));
				((PVPArenaComponent)(self)).GetRandomCoreBoxList((ZoneArenaMainInfo)(((ZoneArenaMainInfoResp)(data)).MainInfo));
				ZoneArenaMainInfo zoneArenaMainInfo2 = ((ZoneArenaMainInfoResp)(data)).MainInfo;
				if (zoneArenaMainInfo2 == null)
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					num = 0;
				}
				else
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					num = 4;
				}
			}
		}

		[AsyncStateMachine(typeof(<PVPArenaSelectCellBoxReq>d__78))]
		public unsafe static ETTask PVPArenaSelectCellBoxReq(this PVPArenaComponent self, int idx)
		{
			<PVPArenaSelectCellBoxReq>d__78 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.idx = idx;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPArenaSelectCellBoxReq>d__78*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPArenaSelectCellBoxResp(this PVPArenaComponent self, ZoneArenaSelectCellBoxResp data)
		{
			int num = 4;
			ZoneArenaMainInfo zoneArenaMainInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = null;
					goto IL_00e1;
				case 2:
					((PVPArenaComponent)(self)).ApplyPVPTeamData((CellBoxTeamInfo)(((ZoneArenaMainInfo)(((ZoneArenaSelectCellBoxResp)(data)).MainInfo)).CellBoxTeam));
					goto IL_0026;
				case 1:
					obj = ((ZoneArenaMainInfo)(zoneArenaMainInfo)).CellBoxTeam;
					goto IL_00e1;
				case 3:
					if (obj2 != null)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 0:
					{
						PVPArenaComponentSystem.NotifyMainInfoRefreshed((PVPArenaComponent)(self));
						return;
					}
					IL_0026:
					num = 0;
					continue;
					IL_00e1:
					obj2 = obj;
					num = 3;
					continue;
				}
				Log.LogInfo((string)("[PVP][Network] ArenaSelectCellBoxResp: {0}"), (ZoneArenaSelectCellBoxResp)(data));
				((PVPArenaComponent)(self)).ArenaMainInfo = (ZoneArenaMainInfo)(((ZoneArenaSelectCellBoxResp)(data)).MainInfo);
				((PVPArenaComponent)(self)).GetCharacterList((ZoneArenaMainInfo)(((ZoneArenaSelectCellBoxResp)(data)).MainInfo));
				ZoneArenaMainInfo zoneArenaMainInfo2 = ((ZoneArenaSelectCellBoxResp)(data)).MainInfo;
				if (zoneArenaMainInfo2 == null)
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					num = 5;
				}
				else
				{
					zoneArenaMainInfo = zoneArenaMainInfo2;
					num = 1;
				}
			}
		}

		private static void NotifyMainInfoRefreshed(this PVPArenaComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PVPArenaComponent)(self)).ArenaMainInfo == null)
					{
						return;
					}
					break;
				case 1:
				{
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					PVPMainInfoRefreshedEvent pVPMainInfoRefreshedEvent = new PVPMainInfoRefreshedEvent
					{
						zoneArenaMainInfo = ((PVPArenaComponent)(self)).ArenaMainInfo
					};
					TraceRt.ViewEnter((351764897));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (pVPMainInfoRefreshedEvent));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PVPArenaSettleReq>d__81))]
		public unsafe static ETTask PVPArenaSettleReq(this PVPArenaComponent self)
		{
			<PVPArenaSettleReq>d__81 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPArenaSettleReq>d__81*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void PVPArenaSettleResp(this PVPArenaComponent self, ZoneArenaSettleResp data)
		{
			Log.LogInfo((string)("[PVP][Network] ArenaSettleResp: {0}"), (ZoneArenaSettleResp)(data));
			((PVPBalanceComponent)(((PVPArenaComponent)(self)).BalanceComp())).SettleReward = (PVPArenaRewardData)(PVPArenaComponentSystem.ConvertAwardToRewardData((AwardNotify)(((ZoneArenaSettleResp)(data)).AwardNotify), (PVPArenaRewardType)(3), (string)("最终结算奖励")));
		}

		[AsyncStateMachine(typeof(<PVPFightPvpEndReportReq>d__83))]
		public unsafe static ETTask<bool> PVPFightPvpEndReportReq(this PVPArenaComponent self)
		{
			<PVPFightPvpEndReportReq>d__83 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPFightPvpEndReportReq>d__83*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PVPArenaRoundRewardReq>d__84))]
		public unsafe static ETTask<IList<ZoneArenaRoundRewardInfo>> PVPArenaRoundRewardReq(this PVPArenaComponent self)
		{
			<PVPArenaRoundRewardReq>d__84 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>*)((nint)(&obj.<>t__builder)))->Start(ref *(PVPArenaComponentSystem.<PVPArenaRoundRewardReq>d__84*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<IList<ZoneArenaRoundRewardInfo>>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static PVPBalanceComponent BalanceComp(this PVPArenaComponent self)
		{
			TraceRt.ViewEnter((503609169));
			PVPBalanceComponent result = ((Entity)(self)).GetOrAddComponent<PVPBalanceComponent>();
			TraceRt.ViewExit();
			return result;
		}

		public static PVPInviteComponent InviteComp(this PVPArenaComponent self)
		{
			TraceRt.ViewEnter((267495844));
			PVPInviteComponent result = ((Entity)(self)).GetOrAddComponent<PVPInviteComponent>();
			TraceRt.ViewExit();
			return result;
		}

		public static PVPPeakComponent PeakComp(this PVPArenaComponent self)
		{
			TraceRt.ViewEnter((483274883));
			PVPPeakComponent result = ((Entity)(self)).GetOrAddComponent<PVPPeakComponent>();
			TraceRt.ViewExit();
			return result;
		}

		public static PVPBattlePrepareComponent BattlePrepareComp(this PVPArenaComponent self)
		{
			return ((PVPArenaComponent)(self)).GetCurrentPhaseComponent<PVPBattlePrepareComponent>();
		}

		public static PVPArenaComponent PVPArenaComp(this PVPBalanceComponent self)
		{
			return ((Entity)(self)).GetParent<PVPArenaComponent>();
		}

		public static PVPArenaComponent PVPArenaComp(this PVPInviteComponent self)
		{
			return ((Entity)(self)).GetParent<PVPArenaComponent>();
		}

		public static PVPArenaComponent PVPArenaComp(this PVPPeakComponent self)
		{
			return ((Entity)(self)).GetParent<PVPArenaComponent>();
		}

		public static PVPArenaComponent PVPArenaComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<PVPArenaComponent>();
		}

		public static void AssembleDomainComponents(this PVPArenaComponent self)
		{
			CrossDomainStagingComponent crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
			((CrossDomainStagingComponent)(crossDomainStagingComponent)).BeginStaging((ESystemDomainType)(5));
			((Entity)(crossDomainStagingComponent)).AddComponent<ReflectionCardShopComponent>((((byte)(0))) != 0);
		}

		public static void DisassembleDomainComponents(this PVPArenaComponent self)
		{
			((Entity)(((Entity)(self)).CrossDomainComp())).RemoveComponent<ReflectionCardShopComponent>();
		}

		static PVPArenaComponentSystem()
		{
			Dictionary<EPVPArenaPhase, EPVPArenaPhase[]> dictionary = new Dictionary<EPVPArenaPhase, EPVPArenaPhase[]>();
			int key = ExprUtility.Multiply((-1691519837), (0));
			EPVPArenaPhase[] array = new EPVPArenaPhase[ExprUtility.Add((2018297415), (-2018297411))];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.1ACBC6CE42C7E7D0105679D2F04764F90EB14196DCA0584D1262182C5BFEA0A5), 16, 155, 1086337527);
			dictionary.Add((EPVPArenaPhase)key, array);
			int key2 = ExprUtility.Xor((-2097817526), (-2097817525));
			EPVPArenaPhase[] array2 = new EPVPArenaPhase[1];
			array2[0] = (EPVPArenaPhase)(4);
			dictionary.Add((EPVPArenaPhase)key2, array2);
			int key3 = 4;
			EPVPArenaPhase[] array3 = new EPVPArenaPhase[1];
			array3[0] = (EPVPArenaPhase)3;
			dictionary.Add((EPVPArenaPhase)key3, array3);
			int key4 = 3;
			EPVPArenaPhase[] array4 = new EPVPArenaPhase[1];
			array4[0] = (EPVPArenaPhase)5;
			dictionary.Add((EPVPArenaPhase)key4, array4);
			int key5 = 5;
			EPVPArenaPhase[] array5 = new EPVPArenaPhase[2];
			array5[0] = (EPVPArenaPhase)6;
			array5[1] = (EPVPArenaPhase)(10);
			dictionary.Add((EPVPArenaPhase)key5, array5);
			int key6 = 6;
			EPVPArenaPhase[] array6 = new EPVPArenaPhase[3];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array6, __ldtoken(<PrivateImplementationDetails>.51D3E347A47C1E60917E7A7B2B5CABCB5B2A300BC0568AB44058245C7601B746), 12, 42, 1517199828);
			dictionary.Add((EPVPArenaPhase)key6, array6);
			int key7 = 7;
			EPVPArenaPhase[] array7 = new EPVPArenaPhase[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = (EPVPArenaPhase)8;
			dictionary.Add((EPVPArenaPhase)key7, array7);
			int key8 = 8;
			EPVPArenaPhase[] array8 = new EPVPArenaPhase[1];
			array8[ExprUtility.Multiply((-1691519837), (0))] = (EPVPArenaPhase)9;
			dictionary.Add((EPVPArenaPhase)key8, array8);
			int key9 = 9;
			EPVPArenaPhase[] array9 = new EPVPArenaPhase[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array9, __ldtoken(<PrivateImplementationDetails>.1A702572ECC67A5110F84680F6C9A20AF55466A741215E97787734BD1A675709), 16, 78, -665629029);
			dictionary.Add((EPVPArenaPhase)key9, array9);
			int key10 = 11;
			EPVPArenaPhase[] array10 = new EPVPArenaPhase[2];
			array10[0] = (EPVPArenaPhase)7;
			dictionary.Add((EPVPArenaPhase)key10, array10);
			int key11 = ExprUtility.Xor((-2121671537), (-2121671549));
			EPVPArenaPhase[] array11 = new EPVPArenaPhase[2];
			array11[0] = (EPVPArenaPhase)6;
			dictionary.Add((EPVPArenaPhase)key11, array11);
			TransitionMap = dictionary;
		}
	}
}
