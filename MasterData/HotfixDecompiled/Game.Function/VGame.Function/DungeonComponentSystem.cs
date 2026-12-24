namespace VGame.Function
{
	[FriendOf(typeof(DungeonComponent))]
	public static class DungeonComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_DungeonComponent_AwakeSystem : AwakeSystem<DungeonComponent>
		{
			protected override void Awake(DungeonComponent self)
			{
				DungeonComponentSystem.Awake((DungeonComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_DungeonComponent_DestroySystem : DestroySystem<DungeonComponent>
		{
			protected override void Destroy(DungeonComponent self)
			{
				DungeonComponentSystem.Destroy((DungeonComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureResumePveFightEnd>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
						1 => 12, 
						0 => 7, 
						2 => 2, 
						_ => 4, 
					};
					ETTask<bool> eTTask = default;
					EDungeonType dungeonType = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = (((DungeonComponent)(self)).NeedsResumeBattleButEnd() ? 11 : 9);
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0167;
						case 11:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(self)).RequestFightPveResumeInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_02c4;
						case 6:
							Log.LogInfo((string)("[Battle] 战斗流程：请求重连结束结算，战斗 ID：{0}，战斗类型：{1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							eTTask = ((ETTask<bool>)(((DungeonComponent)(self)).RequestFightPveEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_0167;
						case 14:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 10:
							Log.LogInfo((string)("[Battle] 战斗流程：请求重连结束结算，战斗 ID：{0}，战斗类型：{1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							eTTask = ((ETTask<bool>)(((DungeonComponent)(self)).RequestFightPveEnd())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00ef;
						case 9:
							flag = (byte)(1) != 0;
							break;
						case 0:
							flag = (byte)(0) != 0;
							break;
						case 17:
							dungeonType = self.DungeonType;
							num2 = ((dungeonType == (EDungeonType)6) ? 6 : 3);
							continue;
						case 3:
							num2 = ((dungeonType != (EDungeonType)8) ? 15 : 10);
							continue;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c4;
						case 1:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 17 : 0);
							continue;
						case 13:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ef;
						case 16:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 15:
							{
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_02c4:
							num2 = 1;
							continue;
							IL_0167:
							num2 = 14;
							continue;
							IL_00ef:
							num2 = 16;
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
		private struct <EnterCoachBattleAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonComponent self;

			public bool isReconnect;

			public bool waitEntryConfirm;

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
						{
							EDungeonType battleType = (EDungeonType)6;
							Scene scene = ((Entity)(self)).ClientScene();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Evt_EnterShowcasePVE evt_EnterShowcasePVE = new Evt_EnterShowcasePVE
							{
								sceneId = self.DungeonLevelID,
								battleType = battleType,
								IsReconnect = isReconnect,
								waitEntryConfirm = waitEntryConfirm
							};
							TraceRt.ViewEnter((ExprUtility.Xor((1118157299), (1307809347))));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_EnterShowcasePVE));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0049;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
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
							IL_0049:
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
		private struct <EnterCultivationBattleAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonComponent self;

			public EPreBattleType preBattleType;

			public EDungeonType dungeonType;

			public bool isReconnect;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							Scene scene = ((Entity)(self)).ClientScene();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Evt_EnterPVE evt_EnterPVE = new Evt_EnterPVE
							{
								sceneId = self.DungeonLevelID,
								preBattleType = preBattleType,
								battleType = dungeonType,
								IsReconnect = isReconnect
							};
							TraceRt.ViewEnter((266675099));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_EnterPVE));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b4;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b4:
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
		private struct <EnterVtuberChallengeBattleAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DungeonComponent self;

			public bool isReconnect;

			public bool waitEntryConfirm;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							EDungeonType battleType = (EDungeonType)8;
							Scene scene = ((Entity)(self)).ClientScene();
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Evt_EnterShowcasePVE evt_EnterShowcasePVE = new Evt_EnterShowcasePVE
							{
								sceneId = self.DungeonLevelID,
								battleType = battleType,
								IsReconnect = isReconnect,
								waitEntryConfirm = waitEntryConfirm
							};
							TraceRt.ViewEnter((497059972));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_EnterShowcasePVE));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00bd;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00bd:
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

		[CompilerGenerated]
		private sealed class <GetStandbyRestrictions>d__73 : IEnumerable<(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays)>, IEnumerable, IEnumerator<(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays)>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private (cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays) <>2__current;

			private int <>l__initialThreadId;

			private DungeonComponent self;

			public DungeonComponent <>3__self;

			private Dictionary<int, CultivationCharacterDungeonData>.ValueCollection.Enumerator <>7__wrap1;

			(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays) IEnumerator<(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays)>.Current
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
			public <GetStandbyRestrictions>d__73(int <>1__state)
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
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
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
								((DungeonComponentSystem.<GetStandbyRestrictions>d__73)(this)).<>m__Finally1();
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
					int num = 12;
					ICultivationDungeonData cultivationDungeonData = default;
					Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
					object obj2 = default;
					CultivationCharacterDungeonData current = default;
					int num2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 5:
							return (byte)(0) != 0;
						case 1:
						{
							<>1__state = -1;
							ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
							if (cultivationDungeonData2 == null)
							{
								cultivationDungeonData = cultivationDungeonData2;
								num = 10;
							}
							else
							{
								cultivationDungeonData = cultivationDungeonData2;
								num = 2;
							}
							break;
						}
						case 14:
							dictionary = (Dictionary<int, CultivationCharacterDungeonData>)obj2;
							num = ((dictionary != null) ? 7 : 5);
							break;
						case 2:
							obj = ((ICultivationDungeonData)(cultivationDungeonData)).Characters;
							goto IL_0240;
						case 10:
							obj = null;
							goto IL_0240;
						case 0:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 11:
							<>2__current = (IP: current.CharacterIP, LeftTeam: current.LeftTeam, UncooperativeDays: current.UncooperativeDays);
							<>1__state = 1;
							return (byte)(1) != 0;
						case 6:
							num = (<>7__wrap1.MoveNext() ? 9 : 13);
							break;
						case 3:
							<>1__state = -3;
							goto IL_008f;
						case 4:
							num = ((num2 != (1)) ? 0 : 3);
							break;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 1 : 4);
							break;
						case 7:
							<>7__wrap1 = dictionary.Values.GetEnumerator();
							<>1__state = -3;
							goto IL_008f;
						case 9:
							current = <>7__wrap1.Current;
							if (!current.LeftTeam)
							{
								num = 8;
								break;
							}
							goto IL_00d8;
						case 8:
							if (!current.UncooperativeDays.HasValue)
							{
								goto IL_008f;
							}
							goto IL_00d8;
						case 13:
							{
								((DungeonComponentSystem.<GetStandbyRestrictions>d__73)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_00d8:
							num = 11;
							break;
							IL_0240:
							obj2 = obj;
							num = 14;
							break;
							IL_008f:
							num = 6;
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
			IEnumerator<(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays)> IEnumerable<(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays)>.GetEnumerator()
			{
				<GetStandbyRestrictions>d__73 obj = default;
								goto __obf_state_14_default;
				__obf_state_14_0:
					obj = new <GetStandbyRestrictions>d__73(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_007a;
				__obf_state_14_3:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_14_1;
					}
					goto IL_003e;
				__obf_state_14_1:
					<>1__state = 0;
					obj = this;
					goto IL_007a;
				__obf_state_14_default:
					if (<>1__state == -2)
					{
						goto __obf_state_14_3;
					}
					goto IL_003e;
				__obf_state_14_2:
					{
						obj.self = <>3__self;
						return obj;
					}
				IL_007a:
					goto __obf_state_14_2;
				IL_003e:
					goto __obf_state_14_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<(cfg.ip_character.IPCharacterEnum, bool, int?)>)(this)).GetEnumerator();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestFightPveBacktrack>d__66 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
					int num2 = ((num == 0) ? 5 : 2);
					NetworkResult<ZoneFightPveBacktrackResp> networkResult = default;
					ETTask<NetworkResult<ZoneFightPveBacktrackResp>> eTTask = default;
					ZoneFightPveBacktrackResp zoneFightPveBacktrackResp = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveBacktrackResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneFightPveBacktrackResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 4 : 6);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveBacktrackResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneFightPveBacktrackResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51396898));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}, DungeonType={1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							ZoneFightPveBacktrackReq zoneFightPveBacktrackReq = new ZoneFightPveBacktrackReq();
							((ZoneFightPveBacktrackReq)(zoneFightPveBacktrackReq)).DungeonId = (self.DungeonID);
							((ZoneFightPveBacktrackReq)(zoneFightPveBacktrackReq)).DungeonBattleId = ((int)self.DungeonBattleID);
							ZoneFightPveBacktrackReq zoneFightPveBacktrackReq2 = zoneFightPveBacktrackReq;
							eTTask = ((ETTask<NetworkResult<ZoneFightPveBacktrackResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveBacktrackResp>(((uint)(51396898)), (IMsg)(zoneFightPveBacktrackReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveBacktrackResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00be;
						}
						case 0:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 6:
							zoneFightPveBacktrackResp = ((NetworkResult<ZoneFightPveBacktrackResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneFightPveBacktrackResp == null) ? 0 : 3);
							continue;
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((DungeonComponent)(self)).ClearBattleResumeData();
								((DungeonComponent)(self)).ClearDungeonRecord();
								((DungeonComponent)(self)).UpdateCultivationRetryData((((ZoneFightPveBacktrackResp)(zoneFightPveBacktrackResp)).RemainTimes));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00be:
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
		private struct <RequestFightPveEnd>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
					int num2 = ((num != 0) ? 3 : 0);
					ETTask<NetworkResult<ZoneFightPveEndResp>> eTTask = default;
					NetworkResult<ZoneFightPveEndResp> networkResult = default;
					DungeonComponent dungeonComponent6 = default;
					object obj5 = default;
					DungeonComponent dungeonComponent7 = default;
					object obj7 = default;
					ZoneFightPveEndResp zoneFightPveEndResp3 = default;
					DungeonComponent dungeonComponent3 = default;
					ZoneFightPveEndResp zoneFightPveEndResp = default;
					DungeonComponent dungeonComponent = default;
					object obj = default;
					object obj2 = default;
					while (true)
					{
						DungeonComponent dungeonComponent5;
						object obj4;
						object obj6;
						DungeonComponent dungeonComponent2;
						object obj3;
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneFightPveEndResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028c;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveEndResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 7:
							dungeonComponent5 = dungeonComponent6;
							obj4 = obj5;
							obj6 = null;
							goto IL_034f;
						case 10:
						{
							DungeonComponent dungeonComponent8 = dungeonComponent7;
							object obj8 = obj7;
							ZoneFightPveEndResp zoneFightPveEndResp4 = ((NetworkResult<ZoneFightPveEndResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPveEndResp4 == null)
							{
								zoneFightPveEndResp3 = zoneFightPveEndResp4;
								obj5 = obj8;
								dungeonComponent6 = dungeonComponent8;
								num2 = 7;
							}
							else
							{
								zoneFightPveEndResp3 = zoneFightPveEndResp4;
								obj5 = obj8;
								dungeonComponent6 = dungeonComponent8;
								num2 = 1;
							}
							continue;
						}
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveEndResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPveEndResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 9 : 5);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(0x2220CB85 ^ 556829335));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}, DungeonType={1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							ZoneFightPveEndReq zoneFightPveEndReq = new ZoneFightPveEndReq();
							((ZoneFightPveEndReq)(zoneFightPveEndReq)).DungeonId = (self.DungeonID);
							((ZoneFightPveEndReq)(zoneFightPveEndReq)).DungeonBattleId = ((int)self.DungeonBattleID);
							((ZoneFightPveEndReq)(zoneFightPveEndReq)).RandSeed = (self.DungeonBattleSeed);
							ZoneFightPveEndReq zoneFightPveEndReq2 = zoneFightPveEndReq;
							eTTask = ((ETTask<NetworkResult<ZoneFightPveEndResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveEndResp>(((uint)(0x2220CB85 ^ 556829335)), (IMsg)(zoneFightPveEndReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveEndResp>>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_028c;
						}
						case 1:
							dungeonComponent5 = dungeonComponent6;
							obj4 = obj5;
							obj6 = ((ZoneFightPveEndResp)(zoneFightPveEndResp3)).GroupBonus;
							goto IL_034f;
						case 11:
							dungeonComponent2 = dungeonComponent3;
							obj3 = null;
							goto IL_031b;
						case 9:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((DungeonComponent)(self)).ClearBattleResumeData();
							((DungeonComponent)(self)).ClearDungeonRecord();
							DungeonComponent dungeonComponent4 = self;
							ZoneFightPveEndResp zoneFightPveEndResp2 = ((NetworkResult<ZoneFightPveEndResp>*)((nint)(&networkResult)))->Data;
							if (zoneFightPveEndResp2 == null)
							{
								zoneFightPveEndResp = zoneFightPveEndResp2;
								dungeonComponent3 = dungeonComponent4;
								num2 = 11;
							}
							else
							{
								zoneFightPveEndResp = zoneFightPveEndResp2;
								dungeonComponent3 = dungeonComponent4;
								num2 = 2;
							}
							continue;
						}
						case 2:
							dungeonComponent2 = dungeonComponent3;
							obj3 = ((ZoneFightPveEndResp)(zoneFightPveEndResp)).Bonus;
							goto IL_031b;
						case 6:
							{
								DungeonComponentSystem.ShowCultivationReflectionCardRewards((DungeonComponent)(dungeonComponent), (IReadOnlyList<ItemMsg>)(obj), (IReadOnlyList<ItemMsg>)(obj2));
								flag = (byte)(1) != 0;
								break;
							}
							IL_028c:
							num2 = 4;
							continue;
							IL_031b:
							obj7 = obj3;
							dungeonComponent7 = dungeonComponent2;
							num2 = 10;
							continue;
							IL_034f:
							obj2 = obj6;
							obj = obj4;
							dungeonComponent = dungeonComponent5;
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
		private struct <RequestFightPvePreSettle>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

			public BattleSettleInfo settleInfo;

			public FightDetail fightDetail;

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
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<NetworkResult<ZoneFightPvePreSettleResp>> eTTask = default;
					NetworkResult<ZoneFightPvePreSettleResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51396887));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}, DungeonType={1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							ZoneFightPvePreSettleReq zoneFightPvePreSettleReq = new ZoneFightPvePreSettleReq();
							((ZoneFightPvePreSettleReq)(zoneFightPvePreSettleReq)).DungeonId = (self.DungeonID);
							((ZoneFightPvePreSettleReq)(zoneFightPvePreSettleReq)).DungeonBattleId = ((int)self.DungeonBattleID);
							((ZoneFightPvePreSettleReq)(zoneFightPvePreSettleReq)).NightBattleInstanceId = (((DungeonComponent)(self)).GetCultivationNightBattleInstanceID());
							((ZoneFightPvePreSettleReq)(zoneFightPvePreSettleReq)).MatchResult = (((BattleSettleInfo)(settleInfo)).MatchResult);
							((ZoneFightPvePreSettleReq)(zoneFightPvePreSettleReq)).BattleSettleInfo = (BattleSettleInfo)(settleInfo);
							((ZoneFightPvePreSettleReq)(zoneFightPvePreSettleReq)).FightDetail = (FightDetail)(fightDetail);
							ZoneFightPvePreSettleReq zoneFightPvePreSettleReq2 = zoneFightPvePreSettleReq;
							eTTask = ((ETTask<NetworkResult<ZoneFightPvePreSettleResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPvePreSettleResp>(((uint)51396887), (IMsg)(zoneFightPvePreSettleReq2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPvePreSettleResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0189;
						}
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneFightPvePreSettleResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPvePreSettleResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 5 : 4);
							continue;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneFightPvePreSettleResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0189;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPvePreSettleResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						case 5:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((DungeonComponent)(self)).UpdateBattleResumeState((EnumDungeonStateType)(2));
								((DungeonComponent)(self)).ClearDungeonRecord();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0189:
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
		private struct <RequestFightPveResumeInfo>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
					int num2 = ((num != 0) ? 8 : 7);
					NetworkResult<ZoneFightPveFightInfoResp> networkResult = default;
					int num4 = default;
					ETTask<NetworkResult<ZoneFightPveFightInfoResp>> eTTask = default;
					ZoneFightPveFightInfoResp zoneFightPveFightInfoResp = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 3:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 2:
						{
							bool flag2 = (byte)num4 != 0;
							ZoneFightPveFightInfoReq zoneFightPveFightInfoReq = new ZoneFightPveFightInfoReq();
							((ZoneFightPveFightInfoReq)(zoneFightPveFightInfoReq)).IsRestart = ((flag2 ? ((byte)1) : ((byte)0))) != 0;
							ZoneFightPveFightInfoReq zoneFightPveFightInfoReq2 = zoneFightPveFightInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveFightInfoResp>(((uint)51396897), (IMsg)(zoneFightPveFightInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_01ee;
						}
						case 5:
							num3 = 0;
							goto IL_034a;
						case 9:
							num3 = ((((((PlayerComponent)(((Entity)(self)).PlayerComp())).GetLoginType() == (EnumZoneLoginType)2) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_034a;
						case 0:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPveFightInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 10 : 3);
							continue;
						case 12:
							if (!((DungeonComponent)(self)).NeedsResumeBattle())
							{
								num2 = 6;
								continue;
							}
							goto IL_033e;
						case 7:
							eTTask = (ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ee;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 11:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveFightInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 10:
							zoneFightPveFightInfoResp = ((NetworkResult<ZoneFightPveFightInfoResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneFightPveFightInfoResp != null) ? 1 : 4);
							continue;
						default:
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51396897));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}, DungeonType={1}"), (self.ResumeData.DungeonID), (EDungeonType)((int)self.ResumeData.DungeonType));
							if (!((DungeonComponent)(self)).GetResumeReconnectedFlag())
							{
								num2 = 12;
								continue;
							}
							goto IL_00ba;
						case 6:
							if (!((DungeonComponent)(self)).NeedsResumeBattleButEnd())
							{
								goto IL_00ba;
							}
							goto IL_033e;
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								FightPatchNetWorkSystem.HotReloadData((Scene)(((Entity)(self)).CurrentScene()), (FightPatchConfigInfoMsg)(((ZoneFightPveStartResp)(((ZoneFightPveFightInfoResp)(zoneFightPveFightInfoResp)).PveStartResp)).PatchConfigInfo));
								DungeonComponentSystem.ApplyPveStartResponse((DungeonComponent)(self), (ZoneFightPveStartResp)(((ZoneFightPveFightInfoResp)(zoneFightPveFightInfoResp)).PveStartResp));
								DungeonComponentSystem.SetAdditionalDungeonData((DungeonComponent)(self), (PveStartReqExtraParam)(((ZoneFightPveFightInfoResp)(zoneFightPveFightInfoResp)).PveStartReqParam));
								((DungeonComponent)(self)).SetResumeReconnectedFlag((((byte)(1))) != 0);
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00ba:
							num2 = 5;
							continue;
							IL_034a:
							num4 = num3;
							num2 = 2;
							continue;
							IL_033e:
							num2 = 9;
							continue;
							IL_01ee:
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
		private struct <RequestFightPveSettleInfo>d__68 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<BattleSettleInfo> <>t__builder;

			public DungeonComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleSettleInfo battleSettleInfo;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask<NetworkResult<ZoneFightPveFightInfoResp>> eTTask = default;
					NetworkResult<ZoneFightPveFightInfoResp> networkResult = default;
					int num4 = default;
					ZoneFightPveFightInfoResp zoneFightPveFightInfoResp = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<BattleSettleInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveFightInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 11:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							battleSettleInfo = null;
							break;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							battleSettleInfo = null;
							break;
						case 7:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPveFightInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 0 : 4);
							continue;
						case 10:
						{
							bool flag = (byte)num4 != 0;
							ZoneFightPveFightInfoReq zoneFightPveFightInfoReq = new ZoneFightPveFightInfoReq();
							((ZoneFightPveFightInfoReq)(zoneFightPveFightInfoReq)).IsRestart = ((flag ? ((byte)1) : ((byte)0))) != 0;
							ZoneFightPveFightInfoReq zoneFightPveFightInfoReq2 = zoneFightPveFightInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveFightInfoResp>(((uint)51396897), (IMsg)(zoneFightPveFightInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0070;
						}
						case 9:
							num3 = 0;
							goto IL_0314;
						case 1:
							num3 = ((((((PlayerComponent)(((Entity)(self)).PlayerComp())).GetLoginType() == (EnumZoneLoginType)2) ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0314;
						case 5:
							if (!((DungeonComponent)(self)).NeedsResumeBattle())
							{
								num2 = 3;
								continue;
							}
							goto IL_00cf;
						case 3:
							if (((DungeonComponent)(self)).NeedsResumeBattleButEnd())
							{
								goto IL_00cf;
							}
							goto IL_02d6;
						default:
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51396897));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}, DungeonType={1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							if (!((DungeonComponent)(self)).GetResumeReconnectedFlag())
							{
								num2 = 5;
								continue;
							}
							goto IL_02d6;
						case 0:
							zoneFightPveFightInfoResp = ((NetworkResult<ZoneFightPveFightInfoResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneFightPveFightInfoResp == null) ? 11 : 8);
							continue;
						case 6:
							eTTask = (ETTask<NetworkResult<ZoneFightPveFightInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 8:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								DungeonComponentSystem.ApplyPveStartResponse((DungeonComponent)(self), (ZoneFightPveStartResp)(((ZoneFightPveFightInfoResp)(zoneFightPveFightInfoResp)).PveStartResp));
								DungeonComponentSystem.SetAdditionalDungeonData((DungeonComponent)(self), (PveStartReqExtraParam)(((ZoneFightPveFightInfoResp)(zoneFightPveFightInfoResp)).PveStartReqParam));
								((DungeonComponent)(self)).SetResumeReconnectedFlag((((byte)(1))) != 0);
								battleSettleInfo = ((ZoneFightPveFightInfoResp)(zoneFightPveFightInfoResp)).BattleSettleInfo;
								break;
							}
							IL_0070:
							num2 = 7;
							continue;
							IL_02d6:
							num2 = 9;
							continue;
							IL_00cf:
							num2 = 1;
							continue;
							IL_0314:
							num4 = num3;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<BattleSettleInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<BattleSettleInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((BattleSettleInfo)(battleSettleInfo));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<BattleSettleInfo>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestFightPveStart>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
					int num2 = ((num != 0) ? 5 : 1);
					ETTask<NetworkResult<ZoneFightPveStartResp>> eTTask = default;
					ZoneFightPveStartResp zoneFightPveStartResp = default;
					NetworkResult<ZoneFightPveStartResp> networkResult = default;
					ZoneFightPveStartReq zoneFightPveStartReq2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveStartResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							zoneFightPveStartResp = ((NetworkResult<ZoneFightPveStartResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneFightPveStartResp != null) ? 9 : 6);
							continue;
						case 11:
						{
							ZoneFightPveStartReq zoneFightPveStartReq5 = zoneFightPveStartReq2;
							PveStartReqExtraParam pveStartReqExtraParam3 = new PveStartReqExtraParam();
							((PveStartReqExtraParam)(pveStartReqExtraParam3)).TeamId = (((DungeonComponent)(self)).GetVtuberGloryTeamID());
							((PveStartReqExtraParam)(pveStartReqExtraParam3)).SlotId = (((DungeonComponent)(self)).GetVtuberGlorySlotID());
							((PveStartReqExtraParam)(pveStartReqExtraParam3)).VtuberIpId = (((DungeonComponent)(self)).GetVtuberIpId());
							((ZoneFightPveStartReq)(zoneFightPveStartReq5)).ExtraParam = (PveStartReqExtraParam)(pveStartReqExtraParam3);
							goto IL_01e0;
						}
						case 8:
							eTTask = ((ETTask<NetworkResult<ZoneFightPveStartResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveStartResp>(((uint)ExprUtility.Multiply((995648763), (-1726653341))), (IMsg)(zoneFightPveStartReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveStartResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011f;
						case 1:
							eTTask = (ETTask<NetworkResult<ZoneFightPveStartResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011f;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							flag = (byte)(0) != 0;
							break;
						case 10:
						{
							ZoneFightPveStartReq zoneFightPveStartReq4 = zoneFightPveStartReq2;
							PveStartReqExtraParam pveStartReqExtraParam2 = new PveStartReqExtraParam();
							((PveStartReqExtraParam)(pveStartReqExtraParam2)).NightBattleInstanceId = (((DungeonComponent)(self)).GetCultivationNightBattleInstanceID());
							((ZoneFightPveStartReq)(zoneFightPveStartReq4)).ExtraParam = (PveStartReqExtraParam)(pveStartReqExtraParam2);
							goto IL_01e0;
						}
						case 2:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveStartResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneFightPveStartResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 7 : 3);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(ExprUtility.Multiply((995648763), (-1726653341))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}, DungeonType={1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							ZoneFightPveStartReq zoneFightPveStartReq3 = new ZoneFightPveStartReq();
							((ZoneFightPveStartReq)(zoneFightPveStartReq3)).DungeonId = (self.DungeonID);
							zoneFightPveStartReq2 = zoneFightPveStartReq3;
							EDungeonType dungeonType = self.DungeonType;
							switch (dungeonType - 6)
							{
							case EDungeonType.Cultivation:
								num2 = 10;
								continue;
							case EDungeonType.CharacterRoom:
								num2 = 11;
								continue;
							case EDungeonType.Unknown:
								num2 = 4;
								continue;
							}
							goto IL_01e0;
						}
						case 7:
						{
							NetLogContext netLogContext = ((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->DowngradeToWarning();
							((NetLogContext*)((nint)(&netLogContext)))->ReceiveFailed((networkResult));
							flag = (byte)(0) != 0;
							break;
						}
						case 4:
						{
							ZoneFightPveStartReq zoneFightPveStartReq = zoneFightPveStartReq2;
							PveStartReqExtraParam pveStartReqExtraParam = new PveStartReqExtraParam();
							((PveStartReqExtraParam)(pveStartReqExtraParam)).TeamId = (((DungeonComponent)(self)).GetCoachGloryTeamID());
							((PveStartReqExtraParam)(pveStartReqExtraParam)).SlotId = (((DungeonComponent)(self)).GetCoachGlorySlotID());
							((ZoneFightPveStartReq)(zoneFightPveStartReq)).ExtraParam = (PveStartReqExtraParam)(pveStartReqExtraParam);
							goto IL_01e0;
						}
						case 9:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								((DungeonComponent)(self)).ClearBattleResumeData();
								((DungeonComponent)(self)).ClearDungeonRecord();
								DungeonComponentSystem.ApplyPveStartResponse((DungeonComponent)(self), (ZoneFightPveStartResp)(zoneFightPveStartResp));
								flag = (byte)(1) != 0;
								break;
							}
							IL_01e0:
							num2 = 8;
							continue;
							IL_011f:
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
		private struct <RequestOpponentInfo>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp> <>t__builder;

			public int dungeonID;

			public DungeonComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					NetworkResult<ZoneFightPveGetOpponentResp> networkResult = default;
					ETTask<NetworkResult<ZoneFightPveGetOpponentResp>> eTTask = default;
					ZoneFightPveGetOpponentResp zoneFightPveGetOpponentResp2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							networkResult = ((ETTask<NetworkResult<ZoneFightPveGetOpponentResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneFightPveGetOpponentResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 1 : 6);
							continue;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneFightPveGetOpponentResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010e;
						case 5:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveEmpty();
							zoneFightPveGetOpponentResp = null;
							break;
						case 1:
							zoneFightPveGetOpponentResp2 = ((NetworkResult<ZoneFightPveGetOpponentResp>*)((nint)(&networkResult)))->Data;
							num2 = ((zoneFightPveGetOpponentResp2 == null) ? 5 : 3);
							continue;
						case 7:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneFightPveGetOpponentResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
							zoneFightPveGetOpponentResp = null;
							break;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Battle"), (ZoneClientCmd)(51396888));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("DungeonId={0}"), (dungeonID));
							ZoneFightPveGetOpponentReq zoneFightPveGetOpponentReq = new ZoneFightPveGetOpponentReq();
							((ZoneFightPveGetOpponentReq)(zoneFightPveGetOpponentReq)).DungeonId = (dungeonID);
							ZoneFightPveGetOpponentReq zoneFightPveGetOpponentReq2 = zoneFightPveGetOpponentReq;
							eTTask = ((ETTask<NetworkResult<ZoneFightPveGetOpponentResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneFightPveGetOpponentResp>(((uint)51396888), (IMsg)(zoneFightPveGetOpponentReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneFightPveGetOpponentResp>>)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_010e;
						}
						case 3:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
								zoneFightPveGetOpponentResp = zoneFightPveGetOpponentResp2;
								break;
							}
							IL_010e:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneFightPveGetOpponentResp)(zoneFightPveGetOpponentResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartPveFightAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
					int num2 = ((num != 0) ? 8 : 13);
					int num3 = default;
					EDungeonType eDungeonType = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							Log.LogInfo((string)("[Battle] 战斗流程：请求 PVE 战斗，战斗 ID：{0}，战斗类型：{1}"), (num3), (EDungeonType)((int)eDungeonType));
							eTTask = ((ETTask<bool>)(((DungeonComponent)(self)).RequestFightPveStart())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_010a;
						case 14:
							num2 = (((DungeonComponent)(self)).IsBattleBacktracking() ? 0 : 6);
							continue;
						case 9:
							if (BattleTestRuntimeContext.Active)
							{
								num2 = 4;
								continue;
							}
							goto IL_0078;
						default:
							if (((PlayerComponent)(((Entity)(self)).PlayerComp())).bFromLogin)
							{
								num2 = 9;
								continue;
							}
							goto IL_0155;
						case 3:
							flag = ((ETTask<bool>)(eTTask)).GetResult();
							break;
						case 7:
							Log.LogInfo((string)("[Battle] 战斗流程：重连开始，不需要重复请求 PVE 战斗，战斗 ID：{0}，战斗类型：{1}"), (num3), (EDungeonType)((int)eDungeonType));
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 1:
							num3 = ((DungeonComponent)(self)).GetDungeonID();
							eDungeonType = ((DungeonComponent)(self)).GetDungeonType();
							if (eDungeonType != (EDungeonType)(1))
							{
								num2 = 10;
								continue;
							}
							goto IL_02e7;
						case 0:
							Log.LogInfo((string)("[Battle] 战斗流程：回溯开始，不需要重复请求 PVE 战斗，战斗 ID：{0}，战斗类型：{1}"), (num3), (EDungeonType)((int)eDungeonType));
							((DungeonComponent)(self)).SetBattleBacktracking((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							flag = (byte)(1) != 0;
							break;
						case 5:
							num2 = ((!((DungeonComponent)(self)).NeedsResumeBattle()) ? 14 : 7);
							continue;
						case 10:
							if ((uint)(eDungeonType - 6) > (uint)2)
							{
								num2 = 12;
								continue;
							}
							goto IL_02e7;
						case 4:
							if (!BattleTestRuntimeContext.SuppressNetwork)
							{
								goto IL_0078;
							}
							goto IL_0155;
						case 13:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						case 11:
							flag = (byte)(1) != 0;
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 12:
							{
								Log.LogInfo((string)("[Battle] 战斗流程：请求 PVE 战斗失败，未知战斗类型：{0}"), (EDungeonType)((int)eDungeonType));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_010a:
							num2 = 3;
							continue;
							IL_0078:
							num2 = 1;
							continue;
							IL_02e7:
							num2 = 5;
							continue;
							IL_0155:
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
		private struct <TryResumePveFight>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DungeonComponent self;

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
						2 => 12, 
						3 => 5, 
						1 => 10, 
						0 => 20, 
						_ => 4, 
					};
					ETTask eTTask2 = default;
					ETTask<bool> eTTask = default;
					EDungeonType dungeonType = default;
					while (true)
					{
						switch (num2)
						{
						case 19:
							Log.LogInfo((string)("[Battle] 战斗流程：请求重连，战斗 ID：{0}，战斗类型：{1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							eTTask2 = ((ETTask)(((DungeonComponent)(self)).EnterVtuberChallengeBattleAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 21;
								continue;
							}
							goto IL_04bc;
						case 10:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0235;
						case 8:
							eTTask = ((ETTask<bool>)(((DungeonComponent)(self)).RequestFightPveResumeInfo())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_051e;
						case 12:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0404;
						case 14:
							flag = (byte)(0) != 0;
							break;
						case 18:
							((ETTask)(eTTask2)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 11:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 9 : 7);
							continue;
						case 21:
							num = (<>1__state = 3);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 3:
							((ETTask)(eTTask2)).GetResult();
							flag = (byte)(1) != 0;
							break;
						case 15:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							flag = (byte)(1) != 0;
							break;
						default:
							num2 = (((DungeonComponent)(self)).NeedsResumeBattle() ? 8 : 14);
							continue;
						case 17:
							switch (dungeonType - 6)
							{
							case EDungeonType.CharacterRoom:
								num2 = 19;
								continue;
							default:
								num2 = 1;
								continue;
							case EDungeonType.Cultivation:
								break;
							case EDungeonType.Unknown:
								num2 = 13;
								continue;
							}
							goto IL_04d4;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 16:
							Log.LogInfo((string)("[Battle] 战斗流程：请求重连，战斗 ID：{0}，战斗类型：{1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							eTTask2 = ((ETTask)(((DungeonComponent)(self)).EnterCultivationBattleAsync((EDungeonType)((int)self.DungeonType), (EPreBattleType)(1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0235;
						case 13:
							Log.LogInfo((string)("[Battle] 战斗流程：请求重连，战斗 ID：{0}，战斗类型：{1}"), (self.DungeonID), (EDungeonType)((int)self.DungeonType));
							eTTask2 = ((ETTask)(((DungeonComponent)(self)).EnterCoachBattleAsync((((byte)(1))) != 0, (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0404;
						case 9:
							dungeonType = self.DungeonType;
							if (dungeonType != (EDungeonType)(1))
							{
								num2 = 17;
								continue;
							}
							goto IL_04d4;
						case 5:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04bc;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 20:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_051e;
						case 7:
							flag = (byte)(0) != 0;
							break;
						case 1:
							{
								Log.LogInfo((string)("[Battle] 战斗流程：请求重连失败，未知战斗类型：{0}"), (EDungeonType)((int)self.DungeonType));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0404:
							num2 = 3;
							continue;
							IL_04bc:
							num2 = 6;
							continue;
							IL_04d4:
							num2 = 16;
							continue;
							IL_051e:
							num2 = 11;
							continue;
							IL_0235:
							num2 = 18;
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

		[AsyncStateMachine(typeof(<StartPveFightAsync>d__0))]
		public unsafe static ETTask<bool> StartPveFightAsync(this DungeonComponent self)
		{
			<StartPveFightAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<StartPveFightAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterCultivationBattleAsync>d__1))]
		public unsafe static ETTask EnterCultivationBattleAsync(this DungeonComponent self, EDungeonType dungeonType, EPreBattleType preBattleType, bool isReconnect)
		{
			<EnterCultivationBattleAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.dungeonType = dungeonType;
			obj.preBattleType = preBattleType;
			obj.isReconnect = isReconnect;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<EnterCultivationBattleAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterCoachBattleAsync>d__2))]
		public unsafe static ETTask EnterCoachBattleAsync(this DungeonComponent self, bool isReconnect, bool waitEntryConfirm = false)
		{
			<EnterCoachBattleAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.isReconnect = isReconnect;
			obj.waitEntryConfirm = waitEntryConfirm;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<EnterCoachBattleAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterVtuberChallengeBattleAsync>d__3))]
		public unsafe static ETTask EnterVtuberChallengeBattleAsync(this DungeonComponent self, bool isReconnect, bool waitEntryConfirm = false)
		{
			<EnterVtuberChallengeBattleAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.isReconnect = isReconnect;
			obj.waitEntryConfirm = waitEntryConfirm;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<EnterVtuberChallengeBattleAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		internal static void SyncFromLogin(this DungeonComponent self, RoleLoginResumeInfoMsg info)
		{
			if (info == null)
			{
				return;
			}
						goto __obf_state_15_default;
			__obf_state_15_default:
				if (((RoleLoginResumeInfoMsg)(info)).DungeonId != 0)
				{
					goto __obf_state_15_1;
				}
				return;
			__obf_state_15_1:
				if (((RoleLoginResumeInfoMsg)(info)).DungeonType == 0)
				{
					return;
				}
				goto __obf_state_15_2;
			__obf_state_15_2:
				self.DungeonID = ((RoleLoginResumeInfoMsg)(info)).DungeonId;
				self.DungeonType = (EDungeonType)((RoleLoginResumeInfoMsg)(info)).DungeonType;
				self.DungeonBattleID = (uint)((RoleLoginResumeInfoMsg)(info)).DungeonBattleId;
				self.ResumeData = new BattleResumeData
				{
					DungeonID = ((RoleLoginResumeInfoMsg)(info)).DungeonId,
					DungeonBattleID = ((RoleLoginResumeInfoMsg)(info)).DungeonBattleId,
					DungeonType = (EDungeonType)((RoleLoginResumeInfoMsg)(info)).DungeonType,
					DungeonState = ((RoleLoginResumeInfoMsg)(info)).DungeonState,
					Reconnected = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
				};
				return;


		}

		public static void UpdateBattleResumeState(this DungeonComponent self, EnumDungeonStateType dungeonState)
		{
			int num = 0;
			BattleResumeData resumeData = default;
			while (true)
			{
				switch (num)
				{
				default:
					resumeData = self.ResumeData;
					if (resumeData == null)
					{
						return;
					}
					break;
				case 1:
					resumeData.DungeonState = (int)dungeonState;
					return;
				}
				num = 1;
			}
		}

		public static bool NeedsResumeBattle(this DungeonComponent self)
		{
			int num = 0;
			BattleResumeData resumeData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return resumeData.DungeonState == (1);
				}
				resumeData = self.ResumeData;
				num = ((resumeData == null) ? 1 : 2);
			}
		}

		public static bool NeedsResumeBattleButEnd(this DungeonComponent self)
		{
			int num = 0;
			BattleResumeData resumeData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return resumeData.DungeonState == 2;
				}
				resumeData = self.ResumeData;
				num = ((resumeData == null) ? 2 : 1);
			}
		}

		public static void SetResumeReconnectedFlag(this DungeonComponent self, bool reconnected)
		{
			int num = 1;
			BattleResumeData resumeData = default;
			while (true)
			{
				switch (num)
				{
				default:
					resumeData = self.ResumeData;
					if (resumeData == null)
					{
						return;
					}
					break;
				case 0:
					resumeData.Reconnected = reconnected;
					return;
				}
				num = 0;
			}
		}

		public static bool GetResumeReconnectedFlag(this DungeonComponent self)
		{
			int num = 2;
			BattleResumeData resumeData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return resumeData.Reconnected;
				}
				resumeData = self.ResumeData;
				num = ((resumeData == null) ? 0 : 1);
			}
		}

		[AsyncStateMachine(typeof(<TryResumePveFight>d__10))]
		public unsafe static ETTask<bool> TryResumePveFight(this DungeonComponent self)
		{
			<TryResumePveFight>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<TryResumePveFight>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureResumePveFightEnd>d__11))]
		public unsafe static ETTask<bool> EnsureResumePveFightEnd(this DungeonComponent self)
		{
			<EnsureResumePveFightEnd>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<EnsureResumePveFightEnd>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[EntitySystem]
		private static void Awake(this DungeonComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).RegisterEvent((Action<Evt_SubmitBattleReport>)(new Action<Evt_SubmitBattleReport>(self.OnSubmitBattleReport)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		[EntitySystem]
		private static void Destroy(this DungeonComponent self)
		{
			((EventDispatcherComponent)(((Entity)(self)).RootDispatcher())).UnRegisterEvent((Action<Evt_SubmitBattleReport>)(new Action<Evt_SubmitBattleReport>(self.OnSubmitBattleReport)));
		}

		private static void OnSubmitBattleReport(this DungeonComponent self, Evt_SubmitBattleReport evt)
		{
			((DungeonComponent)(self)).SubmitBattleReport((BattleReport)(evt.report));
		}

		public static void Clear(this DungeonComponent self, bool clearRecord)
		{
			int num;
			if (clearRecord)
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
				self.DungeonID = 0;
				self.DungeonType = (EDungeonType)(0);
				self.DungeonLevelID = 0;
				self.DungeonBattleID = (uint)(0);
				self.DungeonBattleSeed = 0;
				self.PlayerTeamData = null;
				self.EnemyTeamData = null;
				self.ExplosionDict.Clear();
				self.AdditionalData = null;
				self.ResumeData = null;
				self.IsBacktracking = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				self.BattleReports.Clear();
				PVEDebugInfo debugInfo = self.debugInfo;
				int debugPVEMode = 0;
				TraceRt.ViewDirect((99557940));
				debugInfo.debugPVEMode = (ePVEMode)debugPVEMode;
				return;
			}
			}
			((DungeonComponent)(self)).ClearDungeonRecord();
			goto IL_0020;
		}

		public static void ClearBattleResumeData(this DungeonComponent self)
		{
			self.ResumeData = null;
		}

		public static void SetDungeonBasicData(this DungeonComponent self, int dungeonID, EDungeonType dungeonType, int levelID)
		{
			self.DungeonID = dungeonID;
			self.DungeonType = dungeonType;
			self.DungeonLevelID = levelID;
		}

		internal static void SetDungeonBattleToken(this DungeonComponent self, uint battleID, int randomSeed)
		{
			self.DungeonBattleID = battleID;
			self.DungeonBattleSeed = randomSeed;
		}

		public static void SetDungeonTeamData(this DungeonComponent self, DungeonTeamData teamData, bool isPlayer)
		{
			switch (isPlayer ? 1 : 0)
			{
			default:
				self.PlayerTeamData = teamData;
				break;
			case 0:
				self.EnemyTeamData = teamData;
				break;
			}
		}

		public static void SetDungeonTeamData(this DungeonComponent self, TeamSaveData saveData, VGame.Battle.Model.TeamExtraBuildData extraBuildData, bool isPlayer)
		{
			int num = 2;
			DungeonTeamData dungeonTeamData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					dungeonTeamData.SaveData = saveData;
					dungeonTeamData.ExtraBuildData = extraBuildData;
					return;
				default:
					dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					num = ((dungeonTeamData != null) ? 1 : 0);
					break;
				case 0:
					dungeonTeamData = new DungeonTeamData
					{
						SaveData = saveData,
						ExtraBuildData = extraBuildData
					};
					((DungeonComponent)(self)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public static void SetDungeonTeamSaveData(this DungeonComponent self, TeamSaveData saveData, bool isPlayer)
		{
			int num = 1;
			DungeonTeamData dungeonTeamData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					dungeonTeamData.SaveData = saveData;
					return;
				default:
					dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					num = ((dungeonTeamData != null) ? 2 : 0);
					break;
				case 0:
					dungeonTeamData = new DungeonTeamData
					{
						SaveData = saveData
					};
					((DungeonComponent)(self)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public static void SetDungeonTeamExtraBuildData(this DungeonComponent self, VGame.Battle.Model.TeamExtraBuildData extraBuildData, bool isPlayer)
		{
			int num = 1;
			DungeonTeamData dungeonTeamData = default;
			while (true)
			{
				switch (num)
				{
				default:
					dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					num = ((dungeonTeamData == null) ? 2 : 0);
					break;
				case 0:
					dungeonTeamData.ExtraBuildData = extraBuildData;
					return;
				case 2:
					dungeonTeamData = new DungeonTeamData
					{
						ExtraBuildData = extraBuildData
					};
					((DungeonComponent)(self)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		public static void SetExplosionData(this DungeonComponent self, List<DungeonExplosionData> dataList)
		{
			int num = 0;
			DungeonExplosionData current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (dataList.Count == 0)
					{
						return;
					}
					num = 2;
					break;
				default:
					self.ExplosionDict.Clear();
					if (dataList != null)
					{
						num = 1;
						break;
					}
					return;
				case 2:
				{
					List<DungeonExplosionData>.Enumerator enumerator = dataList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current != null)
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
									num = 0;
									continue;
								case 1:
									self.ExplosionDict[current.Round] = current;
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
			}
		}

		public static bool IsFightPve(this DungeonComponent self)
		{
						goto __obf_state_16_default;
			__obf_state_16_default:
				if (self.DungeonType != (EDungeonType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_16_2;
				}
				goto IL_0067;
			__obf_state_16_4:
				if (self.DungeonType != (EDungeonType)6)
				{
					goto __obf_state_16_0;
				}
				goto IL_0067;
			__obf_state_16_2:
				if (self.DungeonType != (EDungeonType)7)
				{
					goto __obf_state_16_4;
				}
				goto IL_0067;
			__obf_state_16_0:
				return self.DungeonType == (EDungeonType)8;
			__obf_state_16_1:
				{
					return (byte)(1) != 0;
				}
			IL_0067:
				goto __obf_state_16_1;


		}

		public static int GetDungeonID(this DungeonComponent self)
		{
			return self.DungeonID;
		}

		public static EDungeonType GetDungeonType(this DungeonComponent self)
		{
			return self.DungeonType;
		}

		public static int GetDungeonLevelID(this DungeonComponent self)
		{
			return self.DungeonLevelID;
		}

		public static uint GetDungeonBattleID(this DungeonComponent self)
		{
			return self.DungeonBattleID;
		}

		public static int GetRandomSeed(this DungeonComponent self)
		{
			return self.DungeonBattleSeed;
		}

		private static DungeonTeamData GetDungeonTeamData(this DungeonComponent self, bool isPlayer)
		{
			DungeonTeamData dungeonTeamData;
			if (isPlayer)
			{
				dungeonTeamData = self.PlayerTeamData;
				goto IL_0080;
			}
			int num = 1;
			goto IL_0008;
			IL_0080:
			DungeonTeamData dungeonTeamData2 = dungeonTeamData;
			num = 4;
			goto IL_0008;
			IL_0008:
			DungeonTeamData dungeonTeamData5 = default;
			object obj2 = default;
			DungeonTeamData dungeonTeamData8 = default;
			object obj4 = default;
			object obj3 = default;
			DungeonTeamData dungeonTeamData3 = default;
			while (true)
			{
				DungeonTeamData dungeonTeamData4;
				object obj;
				string text;
				DungeonTeamData dungeonTeamData6;
				switch (num)
				{
				case 3:
					dungeonTeamData4 = dungeonTeamData5;
					obj = obj2;
					text = "己方";
					goto IL_00b4;
				case 2:
					dungeonTeamData6 = dungeonTeamData8;
					Log.LogWarning((string)(obj4), (string)(obj3));
					goto IL_00c5;
				case 5:
				{
					DungeonTeamData dungeonTeamData7 = dungeonTeamData3;
					if (!isPlayer)
					{
						obj2 = "[Dungeon] {0}副本队伍数据为空";
						dungeonTeamData5 = dungeonTeamData7;
						num = 6;
					}
					else
					{
						obj2 = "[Dungeon] {0}副本队伍数据为空";
						dungeonTeamData5 = dungeonTeamData7;
						num = 3;
					}
					continue;
				}
				case 4:
					dungeonTeamData6 = dungeonTeamData2;
					if (dungeonTeamData6 == null)
					{
						dungeonTeamData3 = dungeonTeamData6;
						num = 5;
						continue;
					}
					goto IL_00c5;
				case 6:
					dungeonTeamData4 = dungeonTeamData5;
					obj = obj2;
					text = "敌方";
					goto IL_00b4;
				case 0:
					{
						return dungeonTeamData3;
					}
					IL_00c5:
					dungeonTeamData3 = dungeonTeamData6;
					num = 0;
					continue;
					IL_00b4:
					obj3 = text;
					obj4 = obj;
					dungeonTeamData8 = dungeonTeamData4;
					num = 2;
					continue;
				}
				break;
			}
			dungeonTeamData = self.EnemyTeamData;
			goto IL_0080;
		}

		public static int GetDungeonTeamID(this DungeonComponent self, bool isPlayer)
		{
			DungeonTeamData dungeonTeamData = default;
						goto __obf_state_17_default;
			__obf_state_17_2:
				if (dungeonTeamData.TeamID == 0)
				{
					goto IL_002e;
				}
				goto __obf_state_17_3;
			__obf_state_17_default:
				dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
				if (dungeonTeamData != null)
				{
					goto __obf_state_17_2;
				}
				goto IL_002e;
			__obf_state_17_0:
				return 1;
			__obf_state_17_3:
				{
					return dungeonTeamData.TeamID;
				}
			IL_002e:
				if (!isPlayer)
				{
					return 2;
				}
				goto __obf_state_17_0;


		}

		public static TeamSaveData GetTeamSaveData(this DungeonComponent self, bool isPlayer)
		{
			int num = 0;
			DungeonTeamData dungeonTeamData = default;
			while (true)
			{
				switch (num)
				{
				default:
					dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					if (dungeonTeamData == null)
					{
						return null;
					}
					break;
				case 1:
					return dungeonTeamData.SaveData;
				}
				num = 1;
			}
		}

		public static bool HasTeamSaveData(this DungeonComponent self, bool isPlayer)
		{
			int num;
			if (!isPlayer)
			{
				num = 3;
				goto IL_0008;
			}
			DungeonTeamData dungeonTeamData = self.PlayerTeamData;
			goto IL_005e;
			IL_005e:
			DungeonTeamData dungeonTeamData2 = dungeonTeamData;
			num = 2;
			goto IL_0008;
			IL_0008:
			DungeonTeamData dungeonTeamData3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					dungeonTeamData3 = dungeonTeamData2;
					num = ((dungeonTeamData3 == null) ? 1 : 0);
					continue;
				case 0:
					return dungeonTeamData3.SaveData != null;
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			dungeonTeamData = self.EnemyTeamData;
			goto IL_005e;
		}

		public static VGame.Battle.Model.TeamExtraBuildData GetTeamExtraBuildData(this DungeonComponent self, bool isPlayer)
		{
			DungeonTeamData dungeonTeamData;
			if (isPlayer)
			{
				dungeonTeamData = self.PlayerTeamData;
				goto IL_0047;
			}
			int num = 3;
			goto IL_0008;
			IL_0047:
			DungeonTeamData dungeonTeamData2 = dungeonTeamData;
			num = 0;
			goto IL_0008;
			IL_0008:
			DungeonTeamData dungeonTeamData3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
				{
					DungeonTeamData dungeonTeamData4 = dungeonTeamData2;
					if (dungeonTeamData4 == null)
					{
						dungeonTeamData3 = dungeonTeamData4;
						num = 1;
					}
					else
					{
						dungeonTeamData3 = dungeonTeamData4;
						num = 2;
					}
					continue;
				}
				case 2:
					return dungeonTeamData3.ExtraBuildData;
				}
				break;
			}
			dungeonTeamData = self.EnemyTeamData;
			goto IL_0047;
		}

		public static Dictionary<int, DungeonExplosionData> GetRoundFeatures(this DungeonComponent self)
		{
			return self.ExplosionDict;
		}

		public static int GetRoundFeature(this DungeonComponent self, int round)
		{
			int num = 2;
			DungeonExplosionData value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.ExplosionDict != null)
					{
						num = 4;
						break;
					}
					goto IL_0074;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
					return 0;
				case 4:
					if (self.ExplosionDict.TryGetValue(round, out value))
					{
						num = ((value != null) ? 3 : 1);
						break;
					}
					goto IL_0074;
				case 3:
					{
						return value.FeatureID;
					}
					IL_0074:
					num = 0;
					break;
				}
			}
		}

		public static bool IsRoundFeatureUnlock(this DungeonComponent self, int round)
		{
			int num = 0;
			DungeonExplosionData value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 4:
					if (self.ExplosionDict.TryGetValue(round, out value))
					{
						num = ((value == null) ? 3 : 2);
						break;
					}
					goto IL_0076;
				default:
					if (self.ExplosionDict != null)
					{
						num = 4;
						break;
					}
					goto IL_0076;
				case 2:
					return value.Unlocked;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0076:
					num = 1;
					break;
				}
			}
		}

		public static EBattleIntelType GetExplosionIntelType(int round)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EBattleIntelType)ExprUtility.Add((2018297415), (-2018297411));
				case 1:
					return (EBattleIntelType)(1);
				case 0:
					return (EBattleIntelType)ExprUtility.Multiply((-1691519837), (0));
				}
				switch (round - (1))
				{
				default:
					num = 0;
					break;
				case 2:
					num = 2;
					break;
				case 0:
					num = 1;
					break;
				case 1:
					return (EBattleIntelType)2;
				}
			}
		}

		public static bool IsExplosionPointVisibleByIntel(this DungeonComponent self, int round)
		{
			int num;
			if (self != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 5;
			goto IL_0008;
			IL_0008:
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					eBattleIntelType = DungeonComponentSystem.GetExplosionIntelType((round));
					num = ((eBattleIntelType != EBattleIntelType.None) ? 7 : 6);
					continue;
				case 4:
					num = ((((DungeonComponent)(self)).GetRoundFeature((round)) == 0) ? 3 : 1);
					continue;
				case 6:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (round >= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					if (round <= 3)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					return ((DungeonComponent)(self)).IsEnemyInfoUnlocked((EBattleIntelType)((int)eBattleIntelType));
				}
				break;
			}
			goto IL_0047;
		}

		public static EBattleIntelType GetStrategyIntelType(int round)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (EBattleIntelType)ExprUtility.Multiply((-1546547293), (589040384));
				case 1:
					return (EBattleIntelType)ExprUtility.Multiply((1057169443), (1866974592));
				case 0:
					return (EBattleIntelType)ExprUtility.Multiply((-1691519837), (0));
				}
				switch (round - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
				case 1:
					num = 1;
					break;
				case 0:
					return (EBattleIntelType)64;
				default:
					num = 0;
					break;
				case 2:
					num = 3;
					break;
				}
			}
		}

		public static bool IsEnemyStrategyVisibleByIntel(EBattleIntelType unlockStatus, int round)
		{
			int num = 0;
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(1) != 0;
				default:
					if (round >= (1))
					{
						num = 2;
						break;
					}
					goto IL_00be;
				case 2:
					if (round <= 3)
					{
						num = 7;
						break;
					}
					goto IL_00be;
				case 5:
					eBattleIntelType = DungeonComponentSystem.GetStrategyIntelType((round));
					num = ((eBattleIntelType != EBattleIntelType.None) ? 1 : 3);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 7:
					num = ((unlockStatus == (EBattleIntelType)-1) ? 6 : 5);
					break;
				case 1:
					{
						return ExprUtility.And(((int)unlockStatus), ((int)eBattleIntelType)) == (int)eBattleIntelType;
					}
					IL_00be:
					num = 4;
					break;
				}
			}
		}

		public static bool IsEnemyStrategySlotVisibleByIntel(EBattleIntelType unlockStatus, int slotIndex)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return unlockStatus == (EBattleIntelType)-1;
				case 2:
					return DungeonComponentSystem.IsEnemyStrategyVisibleByIntel((EBattleIntelType)((int)unlockStatus), (slotIndex + (1)));
				}
				num = ((slotIndex == 3) ? 1 : 2);
			}
		}

		public static bool HasAnyEnemyStrategyIntel(EBattleIntelType unlockStatus)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!DungeonComponentSystem.IsEnemyStrategyVisibleByIntel((EBattleIntelType)((int)unlockStatus), (1)))
					{
						num = 4;
						break;
					}
					goto IL_008e;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					if (!DungeonComponentSystem.IsEnemyStrategyVisibleByIntel((EBattleIntelType)((int)unlockStatus), (2)))
					{
						num = 2;
						break;
					}
					goto IL_008e;
				default:
					num = ((unlockStatus != (EBattleIntelType)-1) ? 1 : 3);
					break;
				case 2:
					return DungeonComponentSystem.IsEnemyStrategyVisibleByIntel((EBattleIntelType)((int)unlockStatus), (3));
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_008e:
					num = 5;
					break;
				}
			}
		}

		public static int GetFans(this DungeonComponent self, bool isPlayer)
		{
			int num = 2;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return teamExtraBuildData.fans;
				}
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = ((DungeonComponent)(self)).GetTeamExtraBuildData(((isPlayer ? ((byte)1) : ((byte)0))) != 0);
				if (teamExtraBuildData2 == null)
				{
					teamExtraBuildData = teamExtraBuildData2;
					num = 1;
				}
				else
				{
					teamExtraBuildData = teamExtraBuildData2;
					num = 0;
				}
			}
		}

		public static string GetTeamName(this DungeonComponent self, bool isPlayer)
		{
			int num = 0;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			DungeonTeamData dungeonTeamData = default;
			object obj2 = default;
			object result = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 2:
					obj = string.Empty;
					goto IL_00e8;
				case 6:
					obj3 = teamExtraBuildData.teamName;
					goto IL_00cf;
				case 3:
					return dungeonTeamData.CustomTeamName;
				case 4:
					obj = obj2;
					if (obj == null)
					{
						result = obj;
						num = 2;
						break;
					}
					goto IL_00e8;
				case 5:
					num = (string.IsNullOrEmpty(dungeonTeamData.CustomTeamName) ? 8 : 3);
					break;
				default:
					dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					if (dungeonTeamData != null)
					{
						num = 5;
						break;
					}
					return string.Empty;
				case 1:
					obj3 = null;
					goto IL_00cf;
				case 8:
				{
					VGame.Battle.Model.TeamExtraBuildData extraBuildData = dungeonTeamData.ExtraBuildData;
					if (extraBuildData == null)
					{
						teamExtraBuildData = extraBuildData;
						num = 1;
					}
					else
					{
						teamExtraBuildData = extraBuildData;
						num = 6;
					}
					break;
				}
				case 7:
					{
						return (string)result;
					}
					IL_00e8:
					result = obj;
					num = 7;
					break;
					IL_00cf:
					obj2 = obj3;
					num = 4;
					break;
				}
			}
		}

		public static string GetTeamIcon(this DungeonComponent self, bool isPlayer)
		{
			int num = 6;
			object obj2 = default;
			object result = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			DungeonTeamData dungeonTeamData = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 3:
					obj = obj2;
					if (obj == null)
					{
						result = obj;
						num = 2;
						break;
					}
					goto IL_00e5;
				case 5:
					obj3 = teamExtraBuildData.teamIcon;
					goto IL_00cc;
				default:
					dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					if (dungeonTeamData != null)
					{
						num = 8;
						break;
					}
					return string.Empty;
				case 4:
				{
					VGame.Battle.Model.TeamExtraBuildData extraBuildData = dungeonTeamData.ExtraBuildData;
					if (extraBuildData == null)
					{
						teamExtraBuildData = extraBuildData;
						num = 0;
					}
					else
					{
						teamExtraBuildData = extraBuildData;
						num = 5;
					}
					break;
				}
				case 0:
					obj3 = null;
					goto IL_00cc;
				case 8:
					num = ((!string.IsNullOrEmpty(dungeonTeamData.CustomTeamIcon)) ? 1 : 4);
					break;
				case 2:
					obj = string.Empty;
					goto IL_00e5;
				case 1:
					return dungeonTeamData.CustomTeamIcon;
				case 7:
					{
						return (string)result;
					}
					IL_00e5:
					result = obj;
					num = 7;
					break;
					IL_00cc:
					obj2 = obj3;
					num = 3;
					break;
				}
			}
		}

		public static IReadOnlyList<int> GetTeamBadgeDisplayList(this DungeonComponent self, bool isPlayer)
		{
			int num = 1;
			DungeonTeamData dungeonTeamData2 = default;
			GloryMemoryDungeonData gloryMemoryDungeonData = default;
			object obj3 = default;
			IReadOnlyList<int> result = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 6:
					obj2 = null;
					goto IL_00a4;
				case 0:
				{
					GloryMemoryDungeonData gloryData = dungeonTeamData2.GloryData;
					if (gloryData == null)
					{
						gloryMemoryDungeonData = gloryData;
						num = 6;
					}
					else
					{
						gloryMemoryDungeonData = gloryData;
						num = 7;
					}
					break;
				}
				case 4:
					obj2 = null;
					goto IL_00a4;
				case 7:
					obj2 = gloryMemoryDungeonData.BadgeDisplayList;
					goto IL_00a4;
				case 3:
				{
					IReadOnlyList<int> readOnlyList = (IReadOnlyList<int>)obj3;
					obj = readOnlyList;
					if (obj == null)
					{
						result = (IReadOnlyList<int>)obj;
						num = 2;
						break;
					}
					goto IL_00be;
				}
				default:
				{
					DungeonTeamData dungeonTeamData = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), ((isPlayer ? ((byte)1) : ((byte)0))) != 0);
					if (dungeonTeamData == null)
					{
						dungeonTeamData2 = dungeonTeamData;
						num = 4;
					}
					else
					{
						dungeonTeamData2 = dungeonTeamData;
						num = 0;
					}
					break;
				}
				case 2:
					obj = Array.Empty<int>();
					goto IL_00be;
				case 5:
					{
						return result;
					}
					IL_00a4:
					obj3 = obj2;
					num = 3;
					break;
					IL_00be:
					result = (IReadOnlyList<int>)obj;
					num = 5;
					break;
				}
			}
		}

		public static bool CanCharacterOnStage(this DungeonComponent self, cfg.ip_character.IPCharacterEnum characterIP, bool isPlayer)
		{
			int num = 1;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			VGame.Battle.Model.CharacterExtraBuildData value = default;
			Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData> dictionary = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
					obj = teamExtraBuildData.data;
					goto IL_00fd;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((value.OnStageState != VGame.Battle.Model.EOnStageState.Noraml) ? 3 : 9);
					continue;
				case 6:
					dictionary = (Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>)obj2;
					if (dictionary != null)
					{
						num = 7;
						continue;
					}
					goto IL_00c1;
				case 5:
					return (byte)(0) != 0;
				case 7:
					if (dictionary.TryGetValue((int)characterIP, out value))
					{
						num = ((value == null) ? 5 : 0);
						continue;
					}
					goto IL_00c1;
				case 2:
					obj = null;
					goto IL_00fd;
				case 3:
					return value.OnStageState == (VGame.Battle.Model.EOnStageState)(1);
				case 9:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00c1:
					num = 4;
					continue;
					IL_00fd:
					obj2 = obj;
					num = 6;
					continue;
				}
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = ((DungeonComponent)(self)).GetTeamExtraBuildData(((isPlayer ? ((byte)1) : ((byte)0))) != 0);
				if (teamExtraBuildData2 == null)
				{
					teamExtraBuildData = teamExtraBuildData2;
					num = 2;
				}
				else
				{
					teamExtraBuildData = teamExtraBuildData2;
					num = 8;
				}
			}
		}

		public static int GetCharacterAttribute(this DungeonComponent self, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.EAttributeType attributeType, bool isPlayer)
		{
			int num = 3;
			Dictionary<int, int> dictionary2 = default;
			Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData> dictionary = default;
			object obj2 = default;
			object obj3 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
				{
					if (!dictionary2.TryGetValue((int)attributeType, out var value2))
					{
						goto IL_00bb;
					}
					return value2;
				}
				case 2:
					dictionary = (Dictionary<int, VGame.Battle.Model.CharacterExtraBuildData>)obj2;
					if (dictionary != null)
					{
						num = 5;
						continue;
					}
					goto IL_005a;
				case 1:
					dictionary2 = (Dictionary<int, int>)obj3;
					if (dictionary2 != null)
					{
						num = 7;
						continue;
					}
					goto IL_00bb;
				case 5:
				{
					if (dictionary.TryGetValue((int)characterIP, out var value))
					{
						obj3 = value?.Attributes;
						num = 1;
						continue;
					}
					goto IL_005a;
				}
				case 6:
					return 0;
				case 8:
					obj = null;
					goto IL_010d;
				case 0:
					obj = teamExtraBuildData.data;
					goto IL_010d;
				case 4:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_010d:
					obj2 = obj;
					num = 2;
					continue;
					IL_005a:
					num = 6;
					continue;
					IL_00bb:
					num = 4;
					continue;
				}
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = ((DungeonComponent)(self)).GetTeamExtraBuildData(((isPlayer ? ((byte)1) : ((byte)0))) != 0);
				if (teamExtraBuildData2 == null)
				{
					teamExtraBuildData = teamExtraBuildData2;
					num = 8;
				}
				else
				{
					teamExtraBuildData = teamExtraBuildData2;
					num = 0;
				}
			}
		}

		public static void SetBattleBacktracking(this DungeonComponent self, bool isBacktracking)
		{
			self.IsBacktracking = isBacktracking;
		}

		public static bool IsBattleBacktracking(this DungeonComponent self)
		{
			return self.IsBacktracking;
		}

		public static ePVEMode GetDebugPVEMode(this DungeonComponent self)
		{
			return self.debugInfo.debugPVEMode;
		}

		public static PVEDebugInfo GetPVEDebugInfo(this DungeonComponent self)
		{
			return self.debugInfo;
		}

		public static void SetDebugePVE(this DungeonComponent self, PVEDebugInfo info)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.debugInfo == info)
					{
						return;
					}
					break;
				case 0:
				{
					PVEDebugInfo debugInfo = self.debugInfo;
					TraceRt.ViewEnter((37574810));
					((PVEDebugInfo)(debugInfo)).GetData((PVEDebugInfo)(info));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 0;
			}
		}

		public static void SetDebugePVE(this DungeonComponent self, ePVEMode mode, string playerTeam = "", string EnemyTeam = "", int debugCharacterID = 0, int debugCharacterStyle = 0, List<int> debugCharacterSkills = null)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					PVEDebugInfo debugInfo = self.debugInfo;
					TraceRt.ViewDirect((ExprUtility.Multiply((-164892967), (-1811102377))));
					debugInfo.debugPVEMode = mode;
					PVEDebugInfo debugInfo2 = self.debugInfo;
					TraceRt.ViewDirect((373901263));
					debugInfo2.debugPlayerTeamName = playerTeam;
					PVEDebugInfo debugInfo3 = self.debugInfo;
					TraceRt.ViewDirect((405899737));
					debugInfo3.debugEnemyTeamName = EnemyTeam;
					PVEDebugInfo debugInfo4 = self.debugInfo;
					TraceRt.ViewDirect((0x7E493E99 ^ 1977767039));
					debugInfo4.debugCharacterID = debugCharacterID;
					PVEDebugInfo debugInfo5 = self.debugInfo;
					TraceRt.ViewDirect((139640826));
					debugInfo5.debugCharacterStyle = debugCharacterStyle;
					self.debugInfo.debugCharacterSkills.Clear();
					if (debugCharacterSkills != null)
					{
						break;
					}
					return;
				}
				case 1:
					self.debugInfo.debugCharacterSkills.AddRange(debugCharacterSkills);
					return;
				}
				num = 1;
			}
		}

		public static void SubmitBattleReport(this DungeonComponent self, BattleReport newReport)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					self.BattleReports[num2] = newReport;
					return;
				case 3:
					num = ((self.BattleReports[num2].day != newReport.day) ? 1 : 4);
					break;
				case 0:
					num = ((num2 < 0) ? 5 : 3);
					break;
				default:
				{
					int day = ((DungeonComponent)(self)).GetMatchScheduleID();
					TraceRt.ViewDirect((185298335));
					newReport.day = day;
					int dungeonID = ((DungeonComponent)(self)).GetDungeonID();
					TraceRt.ViewDirect((ExprUtility.Xor((-496081528), (-304456569))));
					newReport.dungeonID = dungeonID;
					uint dungeonBattleID = ((DungeonComponent)(self)).GetDungeonBattleID();
					TraceRt.ViewDirect((ExprUtility.Add((-1084856143), (1146567309))));
					newReport.DungeonBattleID = dungeonBattleID;
					num2 = ExprUtility.Subtract((self.BattleReports.Count), (1));
					goto IL_0116;
				}
				case 1:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0116;
				case 5:
					{
						self.BattleReports.Add(newReport);
						return;
					}
					IL_0116:
					num = 0;
					break;
				}
			}
		}

		public static VGame.Battle.Model.DungeonRecord GetDungeonRecord(this DungeonComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.DungeonID != 0)
					{
						num = 1;
						break;
					}
					goto IL_0041;
				case 1:
					if (self.DungeonType != (EDungeonType)(4))
					{
						num = 0;
						break;
					}
					goto IL_0041;
				case 0:
					{
						string path = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).FormatDungeonRecordPath(((int)self.DungeonType), (self.DungeonID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						VGame.Battle.Model.DungeonRecord result = null;
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									if (File.Exists(path))
									{
										goto IL_00a9;
									}
									break;
								case 1:
									result = MemoryPackSerializeHelper.DeserializeFromBytes<VGame.Battle.Model.DungeonRecord>((File.ReadAllBytes(path)), (((byte)(1))) != 0);
									break;
								}
								break;
								IL_00a9:
								num = 1;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
								Log.Error((Exception)(ex));
								return new VGame.Battle.Model.DungeonRecord
								{
									currentFrame = -1
								};
							}
						}
						return result;
					}
					IL_0041:
					return null;
				}
			}
		}

		public static void ClearDungeonRecord(this DungeonComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.DungeonID == 0)
					{
						return;
					}
					break;
				case 0:
				{
					string text = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).FormatDungeonRecordPath(((int)self.DungeonType), (self.DungeonID), (((byte)(0))) != 0);
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								if (File.Exists(text))
								{
									File.Delete(text);
								}
								break;
							case 1:
								Log.Info((string)(ZString.Format((string)("清理存档: {0}"), (string)(text))));
								return;
							}
							num = 1;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Log.Error((Exception)(ex));
						return;
					}
				}
				}
				num = 0;
			}
		}

		public static int GetVtypeByIPCharacterEnum(this DungeonComponent self, cfg.ip_character.IPCharacterEnum ipid)
		{
			int num = 1;
			List<int> value = default;
			int num2 = default;
			TeamSaveData teamSaveData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (value.Count > 0)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = value[0];
					break;
				case 4:
					num2 = ((TeamSaveData)(teamSaveData)).GetCharacterCurVtype((cfg.ip_character.IPCharacterEnum)((int)ipid), (teamSaveData.selectBoardIdx), (ExprUtility.Multiply((-1691519837), (0))));
					if (num2 == -1)
					{
						num = 3;
						continue;
					}
					return num2;
				case 3:
					if (!teamSaveData.characterVTypeList.TryGetValue((int)ipid, out value))
					{
						return num2;
					}
					num = 2;
					continue;
				default:
					num2 = -1;
					teamSaveData = ((DungeonComponent)(((Entity)(self)).DungeonComp())).GetTeamSaveData((((byte)(1))) != 0);
					if (teamSaveData == null)
					{
						return num2;
					}
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[AsyncStateMachine(typeof(<RequestOpponentInfo>d__60))]
		public unsafe static ETTask<ZoneFightPveGetOpponentResp> RequestOpponentInfo(this DungeonComponent self, int dungeonID)
		{
			<RequestOpponentInfo>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>.Create();
			obj.self = self;
			obj.dungeonID = dungeonID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestOpponentInfo>d__60*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneFightPveGetOpponentResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestFightPveStart>d__61))]
		internal unsafe static ETTask<bool> RequestFightPveStart(this DungeonComponent self)
		{
			<RequestFightPveStart>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestFightPveStart>d__61*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ApplyPveStartResponse(this DungeonComponent self, ZoneFightPveStartResp info)
		{
			int num = 7;
			DungeonTeamData dungeonTeamData28 = default;
			DungeonComponent dungeonComponent16 = default;
			DungeonTeamData dungeonTeamData26 = default;
			DungeonTeamData dungeonTeamData25 = default;
			CellBoxTeamInfo cellBoxTeamInfo6 = default;
			DungeonComponent dungeonComponent10 = default;
			DungeonTeamData dungeonTeamData14 = default;
			DungeonTeamData dungeonTeamData13 = default;
			CellBoxTeamInfo cellBoxTeamInfo4 = default;
			DungeonComponent dungeonComponent13 = default;
			DungeonTeamData dungeonTeamData18 = default;
			DungeonTeamData dungeonTeamData20 = default;
			CellBoxTeamInfo cellBoxTeamInfo7 = default;
			DungeonComponent dungeonComponent3 = default;
			DungeonTeamData dungeonTeamData2 = default;
			DungeonTeamData dungeonTeamData4 = default;
			DungeonComponent dungeonComponent11 = default;
			DungeonTeamData dungeonTeamData16 = default;
			DungeonTeamData dungeonTeamData15 = default;
			object obj10 = default;
			DungeonComponent dungeonComponent6 = default;
			GloryMemoryDungeonData gloryMemoryDungeonData2 = default;
			object obj4 = default;
			DungeonTeamData dungeonTeamData9 = default;
			DungeonComponent dungeonComponent15 = default;
			DungeonTeamData dungeonTeamData22 = default;
			DungeonTeamData dungeonTeamData23 = default;
			object obj12 = default;
			DungeonComponent dungeonComponent9 = default;
			DungeonTeamData dungeonTeamData11 = default;
			DungeonTeamData dungeonTeamData12 = default;
			object obj9 = default;
			ZoneFightExplosionPointInfo zoneFightExplosionPointInfo2 = default;
			GloryMemoryDungeonData gloryMemoryDungeonData = default;
			object obj7 = default;
			CellBoxTeamInfo cellBoxTeamInfo = default;
			DungeonComponent dungeonComponent5 = default;
			DungeonTeamData dungeonTeamData6 = default;
			DungeonTeamData dungeonTeamData7 = default;
			object obj3 = default;
			DungeonComponent dungeonComponent = default;
			object obj = default;
			while (true)
			{
				object obj5;
				DungeonComponent dungeonComponent18;
				DungeonTeamData dungeonTeamData32;
				DungeonTeamData dungeonTeamData33;
				object obj14;
				DungeonComponent dungeonComponent17;
				DungeonTeamData dungeonTeamData29;
				DungeonTeamData dungeonTeamData30;
				object obj13;
				DungeonComponent dungeonComponent12;
				DungeonTeamData dungeonTeamData17;
				DungeonTeamData dungeonTeamData19;
				object obj11;
				DungeonComponent dungeonComponent2;
				DungeonTeamData dungeonTeamData;
				DungeonTeamData dungeonTeamData3;
				object obj2;
				object obj6;
				DungeonComponent dungeonComponent7;
				object obj8;
				switch (num)
				{
				case 15:
					obj5 = dungeonTeamData28.GloryData;
					goto IL_041b;
				case 2:
					dungeonComponent18 = dungeonComponent16;
					dungeonTeamData32 = dungeonTeamData26;
					dungeonTeamData33 = dungeonTeamData25;
					obj14 = ((CellBoxTeamInfo)(cellBoxTeamInfo6)).Info;
					goto IL_04e7;
				case 4:
					dungeonComponent17 = dungeonComponent10;
					dungeonTeamData29 = dungeonTeamData14;
					dungeonTeamData30 = dungeonTeamData13;
					obj13 = ((CellBoxTeamInfo)(cellBoxTeamInfo4)).TeamExtraBuildData;
					goto IL_0520;
				case 0:
					dungeonComponent12 = dungeonComponent13;
					dungeonTeamData17 = dungeonTeamData18;
					dungeonTeamData19 = dungeonTeamData20;
					obj11 = ((CellBoxTeamInfo)(cellBoxTeamInfo7)).TeamExtraBuildData;
					goto IL_04ae;
				case 1:
					dungeonComponent12 = dungeonComponent13;
					dungeonTeamData17 = dungeonTeamData18;
					dungeonTeamData19 = dungeonTeamData20;
					obj11 = null;
					goto IL_04ae;
				case 6:
					dungeonComponent2 = dungeonComponent3;
					dungeonTeamData = dungeonTeamData2;
					dungeonTeamData3 = dungeonTeamData4;
					obj2 = null;
					goto IL_0475;
				case 13:
					obj6 = null;
					goto IL_0442;
				case 16:
				{
					DungeonComponent dungeonComponent19 = dungeonComponent11;
					DungeonTeamData dungeonTeamData34 = dungeonTeamData16;
					dungeonTeamData15.SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(obj10), (((byte)(1))) != 0, (ESaveDataSource)(2));
					CellBoxTeamInfo cellBoxTeamInfo8 = ((FightPlayer)(((ZoneFightPveStartResp)(info)).Player)).CellBoxTeam;
					if (cellBoxTeamInfo8 == null)
					{
						cellBoxTeamInfo7 = cellBoxTeamInfo8;
						dungeonTeamData20 = dungeonTeamData34;
						dungeonTeamData18 = dungeonTeamData34;
						dungeonComponent13 = dungeonComponent19;
						num = 1;
					}
					else
					{
						cellBoxTeamInfo7 = cellBoxTeamInfo8;
						dungeonTeamData20 = dungeonTeamData34;
						dungeonTeamData18 = dungeonTeamData34;
						dungeonComponent13 = dungeonComponent19;
						num = 0;
					}
					break;
				}
				case 12:
					dungeonComponent7 = dungeonComponent6;
					obj8 = null;
					goto IL_0551;
				case 9:
					dungeonComponent18 = dungeonComponent16;
					dungeonTeamData32 = dungeonTeamData26;
					dungeonTeamData33 = dungeonTeamData25;
					obj14 = null;
					goto IL_04e7;
				case 18:
				{
					gloryMemoryDungeonData2 = (GloryMemoryDungeonData)obj4;
					DungeonTeamData dungeonTeamData31 = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), (((byte)(0))) != 0);
					if (dungeonTeamData31 == null)
					{
						dungeonTeamData9 = dungeonTeamData31;
						num = 13;
					}
					else
					{
						dungeonTeamData9 = dungeonTeamData31;
						num = 3;
					}
					break;
				}
				case 21:
					dungeonComponent17 = dungeonComponent10;
					dungeonTeamData29 = dungeonTeamData14;
					dungeonTeamData30 = dungeonTeamData13;
					obj13 = null;
					goto IL_0520;
				default:
				{
					((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneFightPveStartResp)(info)).VideoKeyInfo), (string)("ZoneFightPveStartResp"));
					((DungeonComponent)(self)).SetDungeonBasicData((((PvpGameDungeonSetting)(((PvpGameSetting)(((ZoneFightPveStartResp)(info)).Setting)).DungeonSetting)).DungeonId), (EDungeonType)(((PvpGameDungeonSetting)(((PvpGameSetting)(((ZoneFightPveStartResp)(info)).Setting)).DungeonSetting)).DungeonType), (((PvpGameDungeonSetting)(((PvpGameSetting)(((ZoneFightPveStartResp)(info)).Setting)).DungeonSetting)).LevelId));
					((DungeonComponent)(self)).SetDungeonBattleToken((((PvpGameSetting)(((ZoneFightPveStartResp)(info)).Setting)).GameId), (((PvpGameSetting)(((ZoneFightPveStartResp)(info)).Setting)).RandomSeed));
					DungeonTeamData dungeonTeamData27 = DungeonComponentSystem.GetDungeonTeamData((DungeonComponent)(self), (((byte)(1))) != 0);
					if (dungeonTeamData27 == null)
					{
						dungeonTeamData28 = dungeonTeamData27;
						num = 8;
					}
					else
					{
						dungeonTeamData28 = dungeonTeamData27;
						num = 15;
					}
					break;
				}
				case 14:
				{
					DungeonComponent dungeonComponent14 = dungeonComponent15;
					DungeonTeamData dungeonTeamData21 = dungeonTeamData22;
					dungeonTeamData23.ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj12));
					GloryMemoryDungeonData gloryData2 = gloryMemoryDungeonData2;
					TraceRt.ViewDirect((199132143));
					dungeonTeamData21.GloryData = gloryData2;
					((DungeonComponent)(dungeonComponent14)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData21), (((byte)(1))) != 0);
					DungeonTeamData dungeonTeamData24 = new DungeonTeamData();
					CellBoxTeamInfo cellBoxTeamInfo5 = ((ClientMonsterPack)(((ZoneFightPveStartResp)(info)).MonsterPack)).CellBoxTeam;
					if (cellBoxTeamInfo5 == null)
					{
						cellBoxTeamInfo6 = cellBoxTeamInfo5;
						dungeonTeamData25 = dungeonTeamData24;
						dungeonTeamData26 = dungeonTeamData24;
						dungeonComponent16 = self;
						num = 9;
					}
					else
					{
						cellBoxTeamInfo6 = cellBoxTeamInfo5;
						dungeonTeamData25 = dungeonTeamData24;
						dungeonTeamData26 = dungeonTeamData24;
						dungeonComponent16 = self;
						num = 2;
					}
					break;
				}
				case 8:
					obj5 = null;
					goto IL_041b;
				case 19:
				{
					DungeonComponent dungeonComponent8 = dungeonComponent9;
					DungeonTeamData dungeonTeamData10 = dungeonTeamData11;
					dungeonTeamData12.SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(obj9), (((byte)(0))) != 0, (ESaveDataSource)(2));
					CellBoxTeamInfo cellBoxTeamInfo3 = ((ClientMonsterPack)(((ZoneFightPveStartResp)(info)).MonsterPack)).CellBoxTeam;
					if (cellBoxTeamInfo3 == null)
					{
						cellBoxTeamInfo4 = cellBoxTeamInfo3;
						dungeonTeamData13 = dungeonTeamData10;
						dungeonTeamData14 = dungeonTeamData10;
						dungeonComponent10 = dungeonComponent8;
						num = 21;
					}
					else
					{
						cellBoxTeamInfo4 = cellBoxTeamInfo3;
						dungeonTeamData13 = dungeonTeamData10;
						dungeonTeamData14 = dungeonTeamData10;
						dungeonComponent10 = dungeonComponent8;
						num = 4;
					}
					break;
				}
				case 3:
					obj6 = dungeonTeamData9.GloryData;
					goto IL_0442;
				case 10:
					dungeonComponent7 = dungeonComponent6;
					obj8 = ((ZoneFightExplosionPointInfo)(zoneFightExplosionPointInfo2)).ExplosionPointList;
					goto IL_0551;
				case 20:
				{
					gloryMemoryDungeonData = (GloryMemoryDungeonData)obj7;
					DungeonTeamData dungeonTeamData8 = new DungeonTeamData();
					CellBoxTeamInfo cellBoxTeamInfo2 = ((FightPlayer)(((ZoneFightPveStartResp)(info)).Player)).CellBoxTeam;
					if (cellBoxTeamInfo2 == null)
					{
						cellBoxTeamInfo = cellBoxTeamInfo2;
						dungeonTeamData4 = dungeonTeamData8;
						dungeonTeamData2 = dungeonTeamData8;
						dungeonComponent3 = self;
						num = 6;
					}
					else
					{
						cellBoxTeamInfo = cellBoxTeamInfo2;
						dungeonTeamData4 = dungeonTeamData8;
						dungeonTeamData2 = dungeonTeamData8;
						dungeonComponent3 = self;
						num = 5;
					}
					break;
				}
				case 17:
				{
					DungeonComponent dungeonComponent4 = dungeonComponent5;
					DungeonTeamData dungeonTeamData5 = dungeonTeamData6;
					dungeonTeamData7.ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj3));
					GloryMemoryDungeonData gloryData = gloryMemoryDungeonData;
					TraceRt.ViewDirect((ExprUtility.Add((54308201), (468328941))));
					dungeonTeamData5.GloryData = gloryData;
					((DungeonComponent)(dungeonComponent4)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData5), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					ZoneFightExplosionPointInfo zoneFightExplosionPointInfo = ((PvpGameDungeonSetting)(((PvpGameSetting)(((ZoneFightPveStartResp)(info)).Setting)).DungeonSetting)).ExplosionPointInfo;
					if (zoneFightExplosionPointInfo == null)
					{
						zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
						dungeonComponent6 = self;
						num = 12;
					}
					else
					{
						zoneFightExplosionPointInfo2 = zoneFightExplosionPointInfo;
						dungeonComponent6 = self;
						num = 10;
					}
					break;
				}
				case 5:
					dungeonComponent2 = dungeonComponent3;
					dungeonTeamData = dungeonTeamData2;
					dungeonTeamData3 = dungeonTeamData4;
					obj2 = ((CellBoxTeamInfo)(cellBoxTeamInfo)).Info;
					goto IL_0475;
				case 11:
					{
						((DungeonComponent)(dungeonComponent)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneFightExplosionPointDetailInfo>)(obj), (Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
						DungeonComponentSystem.SetAdditionalDungeonData((DungeonComponent)(self), (PveStartRespExtraParam)(((ZoneFightPveStartResp)(info)).ExtraParam));
						return;
					}
					IL_041b:
					obj4 = obj5;
					num = 18;
					break;
					IL_0442:
					obj7 = obj6;
					num = 20;
					break;
					IL_0475:
					obj10 = obj2;
					dungeonTeamData15 = dungeonTeamData3;
					dungeonTeamData16 = dungeonTeamData;
					dungeonComponent11 = dungeonComponent2;
					num = 16;
					break;
					IL_04ae:
					obj12 = obj11;
					dungeonTeamData23 = dungeonTeamData19;
					dungeonTeamData22 = dungeonTeamData17;
					dungeonComponent15 = dungeonComponent12;
					num = 14;
					break;
					IL_0520:
					obj3 = obj13;
					dungeonTeamData7 = dungeonTeamData30;
					dungeonTeamData6 = dungeonTeamData29;
					dungeonComponent5 = dungeonComponent17;
					num = 17;
					break;
					IL_04e7:
					obj9 = obj14;
					dungeonTeamData12 = dungeonTeamData33;
					dungeonTeamData11 = dungeonTeamData32;
					dungeonComponent9 = dungeonComponent18;
					num = 19;
					break;
					IL_0551:
					obj = obj8;
					dungeonComponent = dungeonComponent7;
					num = 11;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestFightPveEnd>d__63))]
		public unsafe static ETTask<bool> RequestFightPveEnd(this DungeonComponent self)
		{
			<RequestFightPveEnd>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestFightPveEnd>d__63*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static void ShowCultivationReflectionCardRewards(this DungeonComponent self, IReadOnlyList<ItemMsg> bonus, IReadOnlyList<ItemMsg> groupBonus)
		{
			<>c__DisplayClass64_0 obj = default;
						goto __obf_state_18_default;
			__obf_state_18_default:
				if (self.DungeonType != (EDungeonType)(1))
				{
					goto __obf_state_18_2;
				}
				goto IL_001a;
			__obf_state_18_2:
				if (self.DungeonType != (EDungeonType)7)
				{
					return;
				}
				goto IL_001a;
			__obf_state_18_0:
				{
					obj.cardNames = new List<string>();
					CollectCards((IReadOnlyList<ItemMsg>)(bonus), ref *(DungeonComponentSystem.<>c__DisplayClass64_0*)((UIntPtr)(&obj)));
					CollectCards((IReadOnlyList<ItemMsg>)(groupBonus), ref *(DungeonComponentSystem.<>c__DisplayClass64_0*)((UIntPtr)(&obj)));
					EventSystem eventSystem = Singleton<EventSystem>.Instance;
					Scene scene = ((Entity)(self)).ClientScene();
					Evt_UI_CultivationShowBattleRewardCards evt_UI_CultivationShowBattleRewardCards = new Evt_UI_CultivationShowBattleRewardCards
					{
						CardNames = obj.cardNames
					};
					TraceRt.ViewEnter((14244777));
					((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_UI_CultivationShowBattleRewardCards));
					TraceRt.ViewExit();
					return;
				}
			IL_001a:
				goto __obf_state_18_0;


		}

		[AsyncStateMachine(typeof(<RequestFightPvePreSettle>d__65))]
		public unsafe static ETTask<bool> RequestFightPvePreSettle(this DungeonComponent self, BattleSettleInfo settleInfo, FightDetail fightDetail)
		{
			<RequestFightPvePreSettle>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.settleInfo = settleInfo;
			obj.fightDetail = fightDetail;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestFightPvePreSettle>d__65*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestFightPveBacktrack>d__66))]
		public unsafe static ETTask<bool> RequestFightPveBacktrack(this DungeonComponent self)
		{
			<RequestFightPveBacktrack>d__66 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestFightPveBacktrack>d__66*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestFightPveResumeInfo>d__67))]
		public unsafe static ETTask<bool> RequestFightPveResumeInfo(this DungeonComponent self)
		{
			<RequestFightPveResumeInfo>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestFightPveResumeInfo>d__67*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestFightPveSettleInfo>d__68))]
		public unsafe static ETTask<BattleSettleInfo> RequestFightPveSettleInfo(this DungeonComponent self)
		{
			<RequestFightPveSettleInfo>d__68 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<BattleSettleInfo>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<BattleSettleInfo>*)((nint)(&obj.<>t__builder)))->Start(ref *(DungeonComponentSystem.<RequestFightPveSettleInfo>d__68*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<BattleSettleInfo>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetAdditionalDungeonData(this DungeonComponent self, PveStartReqExtraParam extraParam)
		{
			int num = 4;
			CoachDungeonData coachDungeonData = default;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			EDungeonType dungeonType = default;
			CultivationNightDungeonData cultivationNightDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					coachDungeonData = self.AdditionalData as CoachDungeonData;
					if (coachDungeonData == null)
					{
						num = 6;
						break;
					}
					goto IL_01ad;
				case 9:
				{
					CultivationDayDungeonData cultivationDayDungeonData = self.AdditionalData as CultivationDayDungeonData;
					if (cultivationDayDungeonData == null)
					{
						num = 12;
						break;
					}
					return;
				}
				case 11:
					vtuberChallengeDungeonData.GloryTeamId = ((PveStartReqExtraParam)(extraParam)).TeamId;
					vtuberChallengeDungeonData.GlorySlotId = ((PveStartReqExtraParam)(extraParam)).SlotId;
					vtuberChallengeDungeonData.VtuberIpId = ((PveStartReqExtraParam)(extraParam)).VtuberIpId;
					return;
				case 12:
				{
					CultivationDayDungeonData cultivationDayDungeonData = (CultivationDayDungeonData)(self.AdditionalData = new CultivationDayDungeonData());
					return;
				}
				case 8:
					coachDungeonData.GloryTeamId = ((PveStartReqExtraParam)(extraParam)).TeamId;
					coachDungeonData.GlorySlotId = ((PveStartReqExtraParam)(extraParam)).SlotId;
					return;
				case 6:
					coachDungeonData = (CoachDungeonData)(self.AdditionalData = new CoachDungeonData());
					goto IL_01ad;
				default:
					dungeonType = self.DungeonType;
					num = ((dungeonType != (EDungeonType)(1)) ? 2 : 9);
					break;
				case 5:
					self.AdditionalData = null;
					return;
				case 10:
					cultivationNightDungeonData = (CultivationNightDungeonData)(self.AdditionalData = new CultivationNightDungeonData());
					goto IL_0192;
				case 2:
					num = (dungeonType - 6) switch
					{
						EDungeonType.CharacterRoom => 0, 
						EDungeonType.Cultivation => 7, 
						EDungeonType.Unknown => 13, 
						_ => 5, 
					};
					break;
				case 7:
					cultivationNightDungeonData = self.AdditionalData as CultivationNightDungeonData;
					if (cultivationNightDungeonData == null)
					{
						num = 10;
						break;
					}
					goto IL_0192;
				case 0:
					vtuberChallengeDungeonData = self.AdditionalData as VtuberChallengeDungeonData;
					if (vtuberChallengeDungeonData == null)
					{
						num = 1;
						break;
					}
					goto IL_0186;
				case 3:
					cultivationNightDungeonData.BattleInstanceID = ((PveStartReqExtraParam)(extraParam)).NightBattleInstanceId;
					return;
				case 1:
					{
						vtuberChallengeDungeonData = (VtuberChallengeDungeonData)(self.AdditionalData = new VtuberChallengeDungeonData());
						goto IL_0186;
					}
					IL_0186:
					num = 11;
					break;
					IL_0192:
					num = 3;
					break;
					IL_01ad:
					num = 8;
					break;
				}
			}
		}

		private static void SetAdditionalDungeonData(this DungeonComponent self, PveStartRespExtraParam extraParam)
		{
			int num = 11;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			CultivationNightDungeonData cultivationNightDungeonData2 = default;
			EDungeonType dungeonType = default;
			while (true)
			{
				switch (num)
				{
				case 10:
				{
					cultivationDayDungeonData.EnemyInfoUnlockStatus = (EBattleIntelType)((PveStartRespExtraParam)(extraParam)).PreviewOpponentMask;
					cultivationDayDungeonData.RetryTimesLimit = ((PveStartRespExtraParam)(extraParam)).MaxRemainTimes;
					cultivationDayDungeonData.RetryTimesUsed = ((PveStartRespExtraParam)(extraParam)).MaxRemainTimes - ((PveStartRespExtraParam)(extraParam)).RemainTimes;
					CultivationDayDungeonData cultivationDayDungeonData2 = cultivationDayDungeonData;
					int matchScheduleID = ((PveStartRespExtraParam)(extraParam)).MatchScheduleId;
					TraceRt.ViewDirect((124207899));
					cultivationDayDungeonData2.MatchScheduleID = matchScheduleID;
					cultivationDayDungeonData.MatchScheduleType = (cfg.Cultivation.EScheduleType)((PveStartRespExtraParam)(extraParam)).MatchScheduleType;
					CultivationDayDungeonData cultivationDayDungeonData3 = cultivationDayDungeonData;
					bool flag2 = ((PveStartRespExtraParam)(extraParam)).MatchConditionsAllArchived;
					TraceRt.ViewEnter((97849272));
					((CultivationDayDungeonData)(cultivationDayDungeonData3)).IsAllMatchConditionAchieved = ((flag2 ? ((byte)1) : ((byte)0))) != 0;
					TraceRt.ViewExit();
					cultivationDayDungeonData.ScoreMatches = ServerDataConverter.ToList((IEnumerable<CultivateScoreMatchRecord>)(((PveStartRespExtraParam)(extraParam)).MatchRecords), (Func<CultivateScoreMatchRecord, CultivationScoreMatchDungeonData>)(new Func<CultivateScoreMatchRecord, CultivationScoreMatchDungeonData>(GetCultivationScoreMatchDungeonData)));
					return;
				}
				case 8:
				{
					CoachDungeonData coachDungeonData = (CoachDungeonData)(self.AdditionalData = new CoachDungeonData());
					return;
				}
				case 1:
					self.AdditionalData = null;
					return;
				case 9:
				{
					VtuberChallengeDungeonData vtuberChallengeDungeonData = (VtuberChallengeDungeonData)(self.AdditionalData = new VtuberChallengeDungeonData());
					return;
				}
				case 12:
				{
					CultivationNightDungeonData cultivationNightDungeonData = cultivationNightDungeonData2;
					bool flag = ((PveStartRespExtraParam)(extraParam)).MatchConditionsAllArchived;
					TraceRt.ViewEnter((26004895));
					((CultivationNightDungeonData)(cultivationNightDungeonData)).IsAllMatchConditionAchieved = ((flag ? ((byte)1) : ((byte)0))) != 0;
					TraceRt.ViewExit();
					return;
				}
				case 5:
					cultivationDayDungeonData = self.AdditionalData as CultivationDayDungeonData;
					if (cultivationDayDungeonData == null)
					{
						num = 7;
						break;
					}
					goto IL_01d5;
				case 0:
				{
					CoachDungeonData coachDungeonData = self.AdditionalData as CoachDungeonData;
					if (coachDungeonData == null)
					{
						num = 8;
						break;
					}
					return;
				}
				case 2:
					num = (dungeonType - 6) switch
					{
						EDungeonType.Unknown => 0, 
						EDungeonType.CharacterRoom => 6, 
						EDungeonType.Cultivation => 3, 
						_ => 1, 
					};
					break;
				case 3:
					cultivationNightDungeonData2 = self.AdditionalData as CultivationNightDungeonData;
					if (cultivationNightDungeonData2 == null)
					{
						num = 4;
						break;
					}
					goto IL_01fe;
				case 6:
				{
					VtuberChallengeDungeonData vtuberChallengeDungeonData = self.AdditionalData as VtuberChallengeDungeonData;
					if (vtuberChallengeDungeonData == null)
					{
						num = 9;
						break;
					}
					return;
				}
				case 4:
					cultivationNightDungeonData2 = (CultivationNightDungeonData)(self.AdditionalData = new CultivationNightDungeonData());
					goto IL_01fe;
				case 7:
					cultivationDayDungeonData = (CultivationDayDungeonData)(self.AdditionalData = new CultivationDayDungeonData());
					goto IL_01d5;
				default:
					{
						dungeonType = self.DungeonType;
						num = ((dungeonType == (EDungeonType)(1)) ? 5 : 2);
						break;
					}
					IL_01d5:
					num = 10;
					break;
					IL_01fe:
					num = 12;
					break;
				}
			}
		}

		private static ICultivationDungeonData GetCultivationDungeonData(this DungeonComponent self)
		{
			return self.AdditionalData as ICultivationDungeonData;
		}

		internal static void SyncStandbyState(this DungeonComponent self, CultivationCharacterData character)
		{
			int num = 3;
			CultivationCharacterDungeonData value = default;
			ICultivationDungeonData cultivationDungeonData = default;
			Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					CultivationBattleComponentSystem.UpdateStandbyState((CultivationCharacterDungeonData)(value), (CultivationCharacterData)(character));
					return;
				case 2:
					obj = ((ICultivationDungeonData)(cultivationDungeonData)).Characters;
					goto IL_00a0;
				case 5:
					dictionary = (Dictionary<int, CultivationCharacterDungeonData>)obj2;
					if (dictionary != null)
					{
						num = 4;
						continue;
					}
					return;
				case 0:
					obj = null;
					goto IL_00a0;
				case 4:
					{
						if (dictionary.TryGetValue((int)character.IP, out value))
						{
							num = 1;
							continue;
						}
						return;
					}
					IL_00a0:
					obj2 = obj;
					num = 5;
					continue;
				}
				ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData2 == null)
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 0;
				}
				else
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 2;
				}
			}
		}

		[IteratorStateMachine(typeof(<GetStandbyRestrictions>d__73))]
		public static IEnumerable<(cfg.ip_character.IPCharacterEnum IP, bool LeftTeam, int? UncooperativeDays)> GetStandbyRestrictions(this DungeonComponent self)
		{
			return new <GetStandbyRestrictions>d__73(-2)
			{
				<>3__self = self
			};
		}

		public static int GetMatchRegionTextID(this DungeonComponent self)
		{
			int num = 0;
			ICultivationDungeonData cultivationDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((ICultivationDungeonData)(cultivationDungeonData)).MatchRegionTextID;
				}
				ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData2 == null)
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 1;
				}
				else
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 2;
				}
			}
		}

		public static int GetMatchNameTextID(this DungeonComponent self)
		{
			int num = 1;
			ICultivationDungeonData cultivationDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((ICultivationDungeonData)(cultivationDungeonData)).MatchNameTextID;
				}
				ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData2 == null)
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 0;
				}
				else
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 2;
				}
			}
		}

		public static bool IsAllMatchConditionAchieved(this DungeonComponent self)
		{
			int num = 1;
			ICultivationDungeonData cultivationDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((ICultivationDungeonData)(cultivationDungeonData)).IsAllMatchConditionAchieved;
				}
				ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData2 == null)
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 0;
				}
				else
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 2;
				}
			}
		}

		public static void UpdateCharacterRelations(this DungeonComponent self, cfg.ip_character.IPCharacterEnum characterIP, Dictionary<int, cfg.Cultivation.ERelationGradeType> relations)
		{
			Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
			ICultivationDungeonData cultivationDungeonData = default;
			int num2 = default;
			ICultivationDungeonData cultivationDungeonData2 = default;
						goto __obf_state_19_default;
			__obf_state_19_3:
				dictionary = ((ICultivationDungeonData)(cultivationDungeonData)).Characters;
				num2 = (int)characterIP;
				if (dictionary[num2] == null)
				{
					goto __obf_state_19_1;
				}
				goto IL_0053;
			__obf_state_19_1:
				{
					Dictionary<int, CultivationCharacterDungeonData> dictionary3 = dictionary;
					int key = num2;
					CultivationCharacterDungeonData cultivationCharacterDungeonData = new CultivationCharacterDungeonData
					{
						CharacterIP = characterIP
					};
					CultivationCharacterDungeonData cultivationCharacterDungeonData2 = cultivationCharacterDungeonData;
					dictionary3[key] = cultivationCharacterDungeonData;
					goto IL_0053;
				}
			__obf_state_19_default:
				cultivationDungeonData = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData != null)
				{
					goto __obf_state_19_4;
				}
				return;
			__obf_state_19_5:
				{
					ICultivationDungeonData cultivationDungeonData3 = cultivationDungeonData2;
					Dictionary<int, CultivationCharacterDungeonData> dictionary2 = (dictionary = new Dictionary<int, CultivationCharacterDungeonData>());
					TraceRt.ViewEnter((415704958));
					((ICultivationDungeonData)(cultivationDungeonData3)).Characters = (Dictionary<int, CultivationCharacterDungeonData>)(dictionary2);
					TraceRt.ViewExit();
					goto IL_0074;
				}
			__obf_state_19_4:
				cultivationDungeonData2 = cultivationDungeonData;
				if (((ICultivationDungeonData)(cultivationDungeonData2)).Characters == null)
				{
					goto __obf_state_19_5;
				}
				goto IL_0074;
			__obf_state_19_0:
				{
					((ICultivationDungeonData)(cultivationDungeonData)).Characters[(int)characterIP].RelationToCharacters = relations;
					return;
				}
			IL_0074:
				goto __obf_state_19_3;
			IL_0053:
				goto __obf_state_19_0;


		}

		public static cfg.Cultivation.ERelationGradeType GetRelationToTargetCharacter(this DungeonComponent self, cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP)
		{
			int num = 1;
			Dictionary<int, CultivationCharacterDungeonData> dictionary2 = default;
			object obj2 = default;
			object obj = default;
			ICultivationDungeonData cultivationDungeonData = default;
			Dictionary<int, cfg.Cultivation.ERelationGradeType> dictionary = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 5:
					dictionary2 = (Dictionary<int, CultivationCharacterDungeonData>)obj2;
					if (dictionary2 != null)
					{
						num = 4;
						continue;
					}
					goto IL_00ab;
				case 4:
				{
					if (!dictionary2.TryGetValue((int)srcCharacterIP, out var value2))
					{
						goto IL_00ab;
					}
					obj = value2?.RelationToCharacters;
					num = 7;
					continue;
				}
				case 2:
					obj3 = ((ICultivationDungeonData)(cultivationDungeonData)).Characters;
					goto IL_0129;
				case 8:
					return (cfg.Cultivation.ERelationGradeType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 6:
				{
					if (!dictionary.TryGetValue((int)dstCharacterIP, out var value))
					{
						goto IL_007c;
					}
					return value;
				}
				case 3:
					obj3 = null;
					goto IL_0129;
				case 7:
					dictionary = (Dictionary<int, cfg.Cultivation.ERelationGradeType>)obj;
					if (dictionary != null)
					{
						num = 6;
						continue;
					}
					goto IL_007c;
				case 0:
					{
						return (cfg.Cultivation.ERelationGradeType)ExprUtility.Xor((-2097817526), (-2097817525));
					}
					IL_007c:
					num = 8;
					continue;
					IL_00ab:
					num = 0;
					continue;
					IL_0129:
					obj2 = obj3;
					num = 5;
					continue;
				}
				ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData2 == null)
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 3;
				}
				else
				{
					cultivationDungeonData = cultivationDungeonData2;
					num = 2;
				}
			}
		}

		public static void UpdateCharacterStatusSkills(this DungeonComponent self, cfg.ip_character.IPCharacterEnum characterIP, List<CultivationStatusDungeonData> statuses)
		{
			ICultivationDungeonData cultivationDungeonData = default;
			Dictionary<int, CultivationCharacterDungeonData> dictionary2 = default;
			int num2 = default;
			ICultivationDungeonData cultivationDungeonData2 = default;
						goto __obf_state_20_default;
			__obf_state_20_default:
				cultivationDungeonData = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
				if (cultivationDungeonData == null)
				{
					return;
				}
				goto __obf_state_20_0;
			__obf_state_20_5:
				dictionary2 = ((ICultivationDungeonData)(cultivationDungeonData)).Characters;
				num2 = (int)characterIP;
				if (dictionary2[num2] == null)
				{
					goto __obf_state_20_3;
				}
				goto IL_0028;
			__obf_state_20_3:
				{
					Dictionary<int, CultivationCharacterDungeonData> dictionary3 = dictionary2;
					int key = num2;
					CultivationCharacterDungeonData cultivationCharacterDungeonData = new CultivationCharacterDungeonData
					{
						CharacterIP = characterIP
					};
					CultivationCharacterDungeonData cultivationCharacterDungeonData2 = cultivationCharacterDungeonData;
					dictionary3[key] = cultivationCharacterDungeonData;
					goto IL_0028;
				}
			__obf_state_20_2:
				{
					ICultivationDungeonData cultivationDungeonData3 = cultivationDungeonData2;
					Dictionary<int, CultivationCharacterDungeonData> dictionary = (dictionary2 = new Dictionary<int, CultivationCharacterDungeonData>());
					TraceRt.ViewEnter((203512137));
					((ICultivationDungeonData)(cultivationDungeonData3)).Characters = (Dictionary<int, CultivationCharacterDungeonData>)(dictionary);
					TraceRt.ViewExit();
					goto IL_00bc;
				}
			__obf_state_20_0:
				cultivationDungeonData2 = cultivationDungeonData;
				if (((ICultivationDungeonData)(cultivationDungeonData2)).Characters == null)
				{
					goto __obf_state_20_2;
				}
				goto IL_00bc;
			__obf_state_20_1:
				{
					((ICultivationDungeonData)(cultivationDungeonData)).Characters[(int)characterIP].Statuses = statuses;
					return;
				}
			IL_0028:
				goto __obf_state_20_1;
			IL_00bc:
				goto __obf_state_20_5;


		}

		public static List<CultivationStatusDungeonData> GetCharacterStatusSkills(this DungeonComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 3;
			ICultivationDungeonData cultivationDungeonData = default;
			Dictionary<int, CultivationCharacterDungeonData> dictionary = default;
			CultivationCharacterDungeonData value = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = null;
					goto IL_0096;
				default:
				{
					ICultivationDungeonData cultivationDungeonData2 = DungeonComponentSystem.GetCultivationDungeonData((DungeonComponent)(self));
					if (cultivationDungeonData2 == null)
					{
						cultivationDungeonData = cultivationDungeonData2;
						num = 0;
					}
					else
					{
						cultivationDungeonData = cultivationDungeonData2;
						num = 1;
					}
					break;
				}
				case 5:
					if (dictionary.TryGetValue((int)characterIP, out value))
					{
						if (value == null)
						{
							return null;
						}
						num = 4;
						break;
					}
					goto IL_002b;
				case 1:
					obj2 = ((ICultivationDungeonData)(cultivationDungeonData)).Characters;
					goto IL_0096;
				case 2:
					dictionary = (Dictionary<int, CultivationCharacterDungeonData>)obj;
					if (dictionary != null)
					{
						num = 5;
						break;
					}
					goto IL_002b;
				case 4:
					{
						return value.Statuses;
					}
					IL_0096:
					obj = obj2;
					num = 2;
					break;
					IL_002b:
					return null;
				}
			}
		}

		private static CultivationDayDungeonData GetCultivationDayDungeonData(this DungeonComponent self)
		{
			return self.AdditionalData as CultivationDayDungeonData;
		}

		private static CultivationScoreMatchDungeonData GetCultivationScoreMatchDungeonData(CultivateScoreMatchRecord info)
		{
			return new CultivationScoreMatchDungeonData
			{
				ScheduleID = ((CultivateScoreMatchRecord)(info)).ScheduleId,
				MatchResult = (EBattleResultType)((CultivateScoreMatchRecord)(info)).MatchResult,
				ScoreDelta = ((CultivateScoreMatchRecord)(info)).ScoreDelta
			};
		}

		public static void SetCultivationDayDungeonData(this DungeonComponent self, CultivationDayDungeonData dungeonData)
		{
			self.AdditionalData = dungeonData;
		}

		public static void SetEnemyInfoUnlockStatus(this DungeonComponent self, EBattleIntelType unlockStatus, bool recordPre = true)
		{
			int num = 0;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			CultivationComponent cultivationComponent2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationDayDungeonData = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
					if (cultivationDayDungeonData == null)
					{
						return;
					}
					if (recordPre)
					{
						num = 1;
						break;
					}
					goto case 4;
				case 1:
					if (cultivationDayDungeonData.EnemyInfoUnlockStatus != unlockStatus)
					{
						num = 7;
						break;
					}
					goto case 4;
				case 4:
				case 6:
					num = 5;
					break;
				case 2:
				{
					CultivationScriptComponent cultivationScriptComponent2 = ((CultivationComponent)(cultivationComponent2)).ScriptComp();
					if (cultivationScriptComponent2 == null)
					{
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 6;
					}
					else
					{
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 3;
					}
					break;
				}
				case 7:
				{
					CultivationComponent cultivationComponent = ((Entity)(self)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 4;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 2;
					}
					break;
				}
				case 3:
					((CultivationScriptComponent)(cultivationScriptComponent)).SetPreviousEnemyInfoUnlockStatus((EBattleIntelType)((int)cultivationDayDungeonData.EnemyInfoUnlockStatus));
					goto case 4;
				case 5:
					cultivationDayDungeonData.EnemyInfoUnlockStatus = unlockStatus;
					return;
				}
			}
		}

		public static int GetMatchScheduleID(this DungeonComponent self)
		{
			int num = 0;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return cultivationDayDungeonData.MatchScheduleID;
				}
				CultivationDayDungeonData cultivationDayDungeonData2 = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				if (cultivationDayDungeonData2 == null)
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 2;
				}
				else
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 1;
				}
			}
		}

		public static cfg.Cultivation.EScheduleType GetMatchScheduleType(this DungeonComponent self)
		{
			int num = 0;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (cfg.Cultivation.EScheduleType)ExprUtility.Xor((-2097817526), (-2097817525));
				case 2:
					return cultivationDayDungeonData.MatchScheduleType;
				}
				CultivationDayDungeonData cultivationDayDungeonData2 = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				if (cultivationDayDungeonData2 == null)
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 1;
				}
				else
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 2;
				}
			}
		}

		public static int GetMatchLeftDay(this DungeonComponent self)
		{
			int num = 0;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return cultivationDayDungeonData.MatchLeftDay;
				}
				cultivationDayDungeonData = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				num = ((cultivationDayDungeonData == null) ? 1 : 2);
			}
		}

		public static (EBattleIntelType, int) GetEnemyInfoUnlockStatus(this DungeonComponent self)
		{
			int num = 1;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((EBattleIntelType)-1, ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).IntelligenceMaxCount);
				default:
					cultivationDayDungeonData = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
					num = ((cultivationDayDungeonData != null) ? 2 : 4);
					break;
				case 2:
					num = ((cultivationDayDungeonData.EnemyInfoUnlockStatus != (EBattleIntelType)-1) ? 0 : 3);
					break;
				case 3:
					return ((EBattleIntelType)-1, ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).IntelligenceMaxCount);
				case 0:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					IEnumerator enumerator = Enum.GetValues(typeof(EBattleIntelType)).GetEnumerator();
					try
					{
						while (true)
						{
							IL_0164:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00ff;
									}
									num = 2;
									continue;
								default:
									eBattleIntelType = (EBattleIntelType)enumerator.Current;
									if (eBattleIntelType != EBattleIntelType.None)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									num2 += 1;
									break;
								case 3:
									if ((cultivationDayDungeonData.EnemyInfoUnlockStatus & eBattleIntelType) == eBattleIntelType)
									{
										num = 1;
										continue;
									}
									break;
								}
								goto IL_0164;
								continue;
								end_IL_00ff:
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
					return 0 switch
					{
						_ => (cultivationDayDungeonData.EnemyInfoUnlockStatus, num2), 
					};
				}
				}
			}
		}

		public static bool IsEnemyInfoUnlocked(this DungeonComponent self, EBattleIntelType targetInfo)
		{
			int num = 2;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return cultivationDayDungeonData.EnemyInfoUnlockStatus.HasFlag(targetInfo);
				}
				cultivationDayDungeonData = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				num = ((cultivationDayDungeonData != null) ? 1 : 0);
			}
		}

		public static void UpdateCultivationRetryData(this DungeonComponent self, int remainTimes)
		{
			int num = 2;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((remainTimes > cultivationDayDungeonData.RetryTimesLimit) ? 3 : 5);
					continue;
				case 3:
					cultivationDayDungeonData.RetryTimesUsed = 0;
					cultivationDayDungeonData.RetryTimesLimit = remainTimes;
					return;
				case 0:
					num = ((remainTimes < 0) ? 4 : 1);
					continue;
				case 4:
					cultivationDayDungeonData.RetryTimesUsed = cultivationDayDungeonData.RetryTimesLimit;
					return;
				case 5:
					cultivationDayDungeonData.RetryTimesUsed = cultivationDayDungeonData.RetryTimesLimit - remainTimes;
					return;
				}
				cultivationDayDungeonData = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				if (cultivationDayDungeonData == null)
				{
					return;
				}
				num = 0;
			}
		}

		public static int GetCultivationMaxRetryCount(this DungeonComponent self)
		{
			int num = 0;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return cultivationDayDungeonData.RetryTimesLimit;
				}
				CultivationDayDungeonData cultivationDayDungeonData2 = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				if (cultivationDayDungeonData2 == null)
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 1;
				}
				else
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 2;
				}
			}
		}

		public static int GetCultivationUsedRetryCount(this DungeonComponent self)
		{
			int num = 2;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return cultivationDayDungeonData.RetryTimesUsed;
				}
				CultivationDayDungeonData cultivationDayDungeonData2 = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				if (cultivationDayDungeonData2 == null)
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 0;
				}
				else
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 1;
				}
			}
		}

		public static IReadOnlyList<CultivationScoreMatchDungeonData> GetCultivationScoreMatches(this DungeonComponent self)
		{
			int num = 2;
			CultivationDayDungeonData cultivationDayDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 0:
					return cultivationDayDungeonData.ScoreMatches;
				}
				CultivationDayDungeonData cultivationDayDungeonData2 = DungeonComponentSystem.GetCultivationDayDungeonData((DungeonComponent)(self));
				if (cultivationDayDungeonData2 == null)
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 1;
				}
				else
				{
					cultivationDayDungeonData = cultivationDayDungeonData2;
					num = 0;
				}
			}
		}

		private static CultivationNightDungeonData GetCultivationNightDungeonData(this DungeonComponent self)
		{
			return self.AdditionalData as CultivationNightDungeonData;
		}

		public static void SetCultivationNightDungeonData(this DungeonComponent self, CultivationNightDungeonData dungeonData)
		{
			self.AdditionalData = dungeonData;
		}

		public static int GetCultivationNightBattleInstanceID(this DungeonComponent self)
		{
			int num = 1;
			CultivationNightDungeonData cultivationNightDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return cultivationNightDungeonData.BattleInstanceID;
				}
				CultivationNightDungeonData cultivationNightDungeonData2 = DungeonComponentSystem.GetCultivationNightDungeonData((DungeonComponent)(self));
				if (cultivationNightDungeonData2 == null)
				{
					cultivationNightDungeonData = cultivationNightDungeonData2;
					num = 0;
				}
				else
				{
					cultivationNightDungeonData = cultivationNightDungeonData2;
					num = 2;
				}
			}
		}

		private static PrologueDungeonData GetPrologueDungeonData(this DungeonComponent self)
		{
			return self.AdditionalData as PrologueDungeonData;
		}

		public static void SetPrologueDungeonData(this DungeonComponent self, PrologueDungeonData dungeonData)
		{
			self.AdditionalData = dungeonData;
		}

		private static CoachDungeonData GetCoachDungeonData(this DungeonComponent self)
		{
			return self.AdditionalData as CoachDungeonData;
		}

		public static void SetCoachDungeonData(this DungeonComponent self, CoachDungeonData dungeonData)
		{
			self.AdditionalData = dungeonData;
		}

		public static int GetCoachGloryTeamID(this DungeonComponent self)
		{
			int num = 0;
			CoachDungeonData coachDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return coachDungeonData.GloryTeamId;
				}
				CoachDungeonData coachDungeonData2 = DungeonComponentSystem.GetCoachDungeonData((DungeonComponent)(self));
				if (coachDungeonData2 == null)
				{
					coachDungeonData = coachDungeonData2;
					num = 2;
				}
				else
				{
					coachDungeonData = coachDungeonData2;
					num = 1;
				}
			}
		}

		public static int GetCoachGlorySlotID(this DungeonComponent self)
		{
			int num = 1;
			CoachDungeonData coachDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return coachDungeonData.GlorySlotId;
				}
				CoachDungeonData coachDungeonData2 = DungeonComponentSystem.GetCoachDungeonData((DungeonComponent)(self));
				if (coachDungeonData2 == null)
				{
					coachDungeonData = coachDungeonData2;
					num = 2;
				}
				else
				{
					coachDungeonData = coachDungeonData2;
					num = 0;
				}
			}
		}

		private static VtuberChallengeDungeonData GetVtuberChallengeDungeonData(this DungeonComponent self)
		{
			return self.AdditionalData as VtuberChallengeDungeonData;
		}

		public static void SetVtuberChallengeDungeonData(this DungeonComponent self, VtuberChallengeDungeonData dungeonData)
		{
			self.AdditionalData = dungeonData;
		}

		public static int GetVtuberGloryTeamID(this DungeonComponent self)
		{
			int num = 0;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return vtuberChallengeDungeonData.GloryTeamId;
				}
				VtuberChallengeDungeonData vtuberChallengeDungeonData2 = DungeonComponentSystem.GetVtuberChallengeDungeonData((DungeonComponent)(self));
				if (vtuberChallengeDungeonData2 == null)
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 2;
				}
				else
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 1;
				}
			}
		}

		public static int GetVtuberGlorySlotID(this DungeonComponent self)
		{
			int num = 1;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 2:
					return vtuberChallengeDungeonData.GlorySlotId;
				}
				VtuberChallengeDungeonData vtuberChallengeDungeonData2 = DungeonComponentSystem.GetVtuberChallengeDungeonData((DungeonComponent)(self));
				if (vtuberChallengeDungeonData2 == null)
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 0;
				}
				else
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 2;
				}
			}
		}

		public static int GetVtuberIpId(this DungeonComponent self)
		{
			int num = 1;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 0:
					return vtuberChallengeDungeonData.VtuberIpId;
				}
				VtuberChallengeDungeonData vtuberChallengeDungeonData2 = DungeonComponentSystem.GetVtuberChallengeDungeonData((DungeonComponent)(self));
				if (vtuberChallengeDungeonData2 == null)
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 2;
				}
				else
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 0;
				}
			}
		}

		public static void UpdateVtuberGloryTeamSlot(this DungeonComponent self, int teamId, int slotId)
		{
			int num = 0;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			while (true)
			{
				switch (num)
				{
				default:
					vtuberChallengeDungeonData = DungeonComponentSystem.GetVtuberChallengeDungeonData((DungeonComponent)(self));
					if (vtuberChallengeDungeonData == null)
					{
						return;
					}
					break;
				case 1:
					vtuberChallengeDungeonData.GloryTeamId = teamId;
					vtuberChallengeDungeonData.GlorySlotId = slotId;
					return;
				}
				num = 1;
			}
		}

		public static int GetVtuberChallengeActId(this DungeonComponent self)
		{
			int num = 2;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return vtuberChallengeDungeonData.ActId;
				}
				VtuberChallengeDungeonData vtuberChallengeDungeonData2 = DungeonComponentSystem.GetVtuberChallengeDungeonData((DungeonComponent)(self));
				if (vtuberChallengeDungeonData2 == null)
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 0;
				}
				else
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 1;
				}
			}
		}

		public static int GetVtuberChallengeBatchId(this DungeonComponent self)
		{
			int num = 2;
			VtuberChallengeDungeonData vtuberChallengeDungeonData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return vtuberChallengeDungeonData.BatchId;
				}
				VtuberChallengeDungeonData vtuberChallengeDungeonData2 = DungeonComponentSystem.GetVtuberChallengeDungeonData((DungeonComponent)(self));
				if (vtuberChallengeDungeonData2 == null)
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 0;
				}
				else
				{
					vtuberChallengeDungeonData = vtuberChallengeDungeonData2;
					num = 1;
				}
			}
		}
	}
}
