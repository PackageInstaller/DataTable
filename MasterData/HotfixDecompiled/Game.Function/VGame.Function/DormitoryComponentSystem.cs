namespace VGame.Function
{
	[FriendOf(typeof(DormitoryComponent))]
	public static class DormitoryComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_DormitoryComponent_ResetSystem : ResetSystem<DormitoryComponent>
		{
			protected override void Reset(DormitoryComponent self)
			{
				DormitoryComponentSystem.Reset((DormitoryComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CMainActivityPerformance> <>9__33_0;

			internal int <PickActivityPerformance>b__33_0(CMainActivityPerformance a, CMainActivityPerformance b)
			{
				return ((CMainActivityPerformance)(b)).Priority.CompareTo(((CMainActivityPerformance)(a)).Priority);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public int storyId;

			internal void <RequestDormCharacterPersonalStoryComplete>b__0(NET_ERROR_TYPE errorType)
			{
				Log.LogError((string)("[Dorm][Network] 个人剧情 {0} 上报发送失败 error:{1}"), (storyId), (string)(errorType.ToString()));
			}

			internal void <RequestDormCharacterPersonalStoryComplete>b__1(string retMsg, int retCode)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						Log.LogError((string)("[Dorm][Network] 个人剧情 {0} 上报返回错误 code:{1} msg:{2}"), (storyId), (retCode), (string)(retMsg));
						return;
					}
					if (retCode != -300614)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureDormStoryCacheAsync>d__55 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum ip;

			public DormitoryComponent self;

			private int <key>5__2;

			private ETTask <task>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 5);
					ETTask value = default;
					ETTask eTTask = default;
					ETTask value2 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							<key>5__2 = (int)ip;
							if (self.StoryCachePrefetchTasks.TryGetValue(<key>5__2, out value) && value != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0138;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (num != (1))
							{
								num2 = 3;
								continue;
							}
							break;
						case 1:
							<task>5__3 = DormitoryComponentSystem.LoadDormStoryCacheAsync((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)ip));
							self.StoryCachePrefetchTasks[<key>5__2] = <task>5__3;
							break;
						case 6:
							if (!((ETTask)(value)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0138;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01d0;
						case 3:
							if (ip == cfg.ip_character.IPCharacterEnum.None)
							{
								goto end_IL_0030;
							}
							num2 = 8;
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 2:
							{
								eTTask = ((ETTask)(value)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01d0;
							}
							IL_0138:
							num2 = 1;
							continue;
							IL_01d0:
							num2 = 4;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num == (1)) ? 4 : 1);
									continue;
								case 4:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0266;
								case 1:
									eTTask = ((ETTask)(<task>5__3)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_0266;
								case 2:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0266:
									num2 = 3;
									continue;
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
								case 2:
									if (self.StoryCachePrefetchTasks.TryGetValue(<key>5__2, out value2))
									{
										num2 = 3;
										continue;
									}
									break;
								case 3:
									if (value2 == <task>5__3)
									{
										num2 = 1;
										continue;
									}
									break;
								default:
									if (num < 0)
									{
										num2 = 2;
										continue;
									}
									break;
								case 1:
									self.StoryCachePrefetchTasks.Remove(<key>5__2);
									break;
								}
								break;
							}
						}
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
					<>1__state = -2;
					<task>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<task>5__3 = null;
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
		private struct <EnsureDormStoryTabAsync>d__58 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum ip;

			public DormNavigation nav;

			public DormitoryComponent self;

			private int <ipId>5__2;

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
						2 => 8, 
						1 => 6, 
						0 => 4, 
						_ => 5, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							eTTask = ((ETTask)(DormitoryComponentSystem.WaitProgressAsync((DormitoryComponent)(self), (<ipId>5__2), ((int)nav)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_012d;
						case 0:
							eTTask = ((ETTask)(DormitoryComponentSystem.WaitUnlockAsync((DormitoryComponent)(self), (<ipId>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_01dd;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01dd;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							<ipId>5__2 = (int)ip;
							if (nav == (DormNavigation)2)
							{
								num2 = 0;
								break;
							}
							goto IL_029c;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						default:
							if (ip == cfg.ip_character.IPCharacterEnum.None)
							{
								goto end_IL_002c;
							}
							num2 = 13;
							break;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002c;
						case 11:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto IL_029c;
						case 13:
							if (nav != DormNavigation.None)
							{
								num2 = 2;
								break;
							}
							goto end_IL_002c;
						case 3:
							((ETTask)(eTTask)).GetResult();
							if (nav == (DormNavigation)3)
							{
								num2 = 9;
								break;
							}
							goto end_IL_002c;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012d;
						case 9:
							{
								eTTask = ((ETTask)(((DormitoryComponent)(self)).EnsureMemoryReadNodesAsync((cfg.ip_character.IPCharacterEnum)((int)ip)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									break;
								}
								goto IL_00e5;
							}
							IL_012d:
							num2 = 3;
							break;
							IL_01dd:
							num2 = 1;
							break;
							IL_00e5:
							num2 = 12;
							break;
							IL_029c:
							num2 = 14;
							break;
						}
						continue;
						end_IL_002c:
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
		private struct <EnsureMemoryReadNodesAsync>d__63 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum ip;

			public DormitoryComponent self;

			private int <pieceKey>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0029;
						default:
							if (num != (1))
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							<pieceKey>5__2 = DormitoryComponentSystem.ReadNodePieceKey(((int)ip));
							num2 = (self.StoryPieceWaiters.ContainsKey(<pieceKey>5__2) ? 7 : 2);
							continue;
						case 6:
							if (DormitoryComponentSystem.AreMemoryBranchReadNodesCached((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)ip)))
							{
								goto end_IL_0029;
							}
							num2 = 3;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eTTask = ((ETTask)(DormitoryComponentSystem.JoinPieceAsync((DormitoryComponent)(self), (<pieceKey>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_013a;
						case 1:
							if (ip == cfg.ip_character.IPCharacterEnum.None)
							{
								goto end_IL_0029;
							}
							num2 = 6;
							continue;
						case 2:
							DormitoryComponentSystem.BeginPiece((DormitoryComponent)(self), (<pieceKey>5__2));
							break;
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_013a;
							}
							IL_013a:
							num2 = 0;
							continue;
						}
						try
						{
							num2 = 4;
							while (true)
							{
								switch (num2)
								{
								default:
									num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 3);
									continue;
								case 1:
									eTTask = ((ETTask)(DormitoryComponentSystem.LoadMemoryBranchReadNodesAsync((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)ip)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_021f;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_021f;
								case 0:
									num = (<>1__state = 1);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 2:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_021f:
									num2 = 2;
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
										goto IL_02ff;
									}
									break;
								case 0:
									DormitoryComponentSystem.EndPiece((DormitoryComponent)(self), (<pieceKey>5__2));
									break;
								}
								break;
								IL_02ff:
								num2 = 0;
							}
						}
						break;
						continue;
						end_IL_0029:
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
		private struct <FinishUnlockPieceAsync>d__60 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryComponent self;

			public int ipId;

			public int pieceKey;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 3 : 1);
							ETTask<ZoneStoryArchiveScriptUnlockInfoResp> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneStoryArchiveScriptUnlockInfoResp>*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									eTTask = ((ETTask<ZoneStoryArchiveScriptUnlockInfoResp>)(((DormitoryComponent)(self)).RequestStoryArchiveScriptUnlockInfo((ipId)))).GetAwaiter();
									if (!((ETTask<ZoneStoryArchiveScriptUnlockInfoResp>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0061;
								case 3:
									eTTask = (ETTask<ZoneStoryArchiveScriptUnlockInfoResp>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0061;
								case 2:
									{
										((ETTask<ZoneStoryArchiveScriptUnlockInfoResp>)(eTTask)).GetResult();
										break;
									}
									IL_0061:
									num2 = 2;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										goto IL_0153;
									}
									break;
								case 0:
									DormitoryComponentSystem.EndPiece((DormitoryComponent)(self), (pieceKey));
									break;
								}
								break;
								IL_0153:
								num2 = 0;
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
		private struct <JoinPieceAsync>d__74 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryComponent self;

			public int key;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 3);
					ETTask eTTask = default;
					List<ETTask> value = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c1;
						case 0:
						{
							ETTask eTTask2 = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							value.Add(eTTask2);
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c1;
						}
						default:
							if (!self.StoryPieceWaiters.TryGetValue(key, out value))
							{
								break;
							}
							num2 = 0;
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c1:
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
		private struct <LoadDormStoryCacheAsync>d__57 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public cfg.ip_character.IPCharacterEnum ip;

			public DormitoryComponent self;

			private int <ipId>5__2;

			private List<int> <pendingNavs>5__3;

			private int <memoriesNav>5__4;

			private bool <memoriesWasPending>5__5;

			private int <i>5__6;

			private int <nav>5__7;

			private int <pieceKey>5__8;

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
					if (num != 0)
					{
						num2 = 2;
						goto IL_002d;
					}
					goto IL_01c5;
					IL_015e:
					num2 = 1;
					goto IL_002d;
					IL_002d:
					int num4 = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							break;
						case 3:
							goto end_IL_002d;
						case 0:
						{
							int num5 = (int)StoryCacheNavigations[num4];
							DormitoryComponentSystem.BeginPiece((DormitoryComponent)(self), (DormitoryComponentSystem.StoryArchiveProgressKey((num5), (<ipId>5__2))));
							<pendingNavs>5__3.Add(num5);
							num4 += 1;
							goto IL_011d;
						}
						case 1:
							goto IL_0129;
						default:
							{
								<ipId>5__2 = (int)ip;
								num3 = DormitoryComponentSystem.UnlockPieceKey((<ipId>5__2));
								DormitoryComponentSystem.BeginPiece((DormitoryComponent)(self), (num3));
								<pendingNavs>5__3 = new List<int>(StoryCacheNavigations.Length);
								num4 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_011d;
							}
							IL_011d:
							num2 = 4;
							continue;
						}
						num2 = ((num4 >= StoryCacheNavigations.Length) ? 3 : 0);
						continue;
						end_IL_002d:
						break;
					}
					((ETTask)(DormitoryComponentSystem.FinishUnlockPieceAsync((DormitoryComponent)(self), (<ipId>5__2), (num3)))).Coroutine();
					<memoriesNav>5__4 = 3;
					<memoriesWasPending>5__5 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					<i>5__6 = 0;
					goto IL_03fb;
					IL_0396:
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (self.PageProgressData.ContainsKey(DormitoryComponentSystem.StoryArchiveProgressKey((<memoriesNav>5__4), (<ipId>5__2))))
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0024;
						case 4:
							((ETTask)(((DormitoryComponent)(self)).EnsureMemoryReadNodesAsync((cfg.ip_character.IPCharacterEnum)((int)ip)))).Coroutine();
							goto end_IL_0024;
						case 0:
							goto IL_0444;
						case 2:
							if (!<memoriesWasPending>5__5)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0024;
						}
						break;
						IL_0444:
						if (<i>5__6 >= <pendingNavs>5__3.Count)
						{
							num2 = 2;
							continue;
						}
						goto IL_015e;
					}
					int num6 = <i>5__6;
					<i>5__6 = num6 + (1);
					goto IL_03fb;
					IL_0129:
					<nav>5__7 = <pendingNavs>5__3[<i>5__6];
					<pieceKey>5__8 = DormitoryComponentSystem.StoryArchiveProgressKey((<nav>5__7), (<ipId>5__2));
					goto IL_01c5;
					IL_01c5:
					try
					{
						num2 = ((num == 0) ? 3 : 0);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01ed;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask<bool>)(((DormitoryComponent)(self)).RefreshStoryArchiveProgress((1), (<nav>5__7), (<ipId>5__2)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01ed;
							case 2:
								{
									((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_01ed:
								num2 = 2;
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
									continue;
								}
								goto end_IL_02da;
							case 3:
								DormitoryComponentSystem.EndPiece((DormitoryComponent)(self), (<pieceKey>5__8));
								goto end_IL_02da;
							case 2:
								<memoriesWasPending>5__5 = (byte)(1) != 0;
								((ETTask)(((DormitoryComponent)(self)).EnsureMemoryReadNodesAsync((cfg.ip_character.IPCharacterEnum)((int)ip)))).Coroutine();
								break;
							case 0:
								if (<nav>5__7 == <memoriesNav>5__4)
								{
									num2 = 2;
									continue;
								}
								break;
							}
							num2 = 3;
							continue;
							end_IL_02da:
							break;
						}
					}
					num2 = 1;
					goto IL_0396;
					IL_03fb:
					num2 = 0;
					goto IL_0396;
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<pendingNavs>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<pendingNavs>5__3 = null;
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
		private struct <LoadMemoryBranchReadNodesAsync>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryComponent self;

			public cfg.ip_character.IPCharacterEnum ip;

			private PlotRecapComponent <plotRecap>5__2;

			private List<int> <storyIds>5__3;

			private int <i>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					ETTask<List<int>> eTTask = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
						{
							int num4 = <i>5__4;
							<i>5__4 = ExprUtility.Add((num4), (1));
							goto IL_01b4;
						}
						case 5:
							if (<i>5__4 >= <storyIds>5__3.Count)
							{
								goto end_IL_002d;
							}
							num2 = 2;
							break;
						case 1:
							eTTask = (ETTask<List<int>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0212;
						case 4:
							eTTask = ((ETTask<List<int>>)(((PlotRecapComponent)(<plotRecap>5__2)).RequestStoryReadNodesAsync((num3), (num3)))).GetAwaiter();
							if (!((ETTask<List<int>>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_0212;
						case 0:
							<storyIds>5__3 = DormitoryComponentSystem.CollectUnlockedBranchStoryIds((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)ip));
							<i>5__4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01b4;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<int>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							<plotRecap>5__2 = ((DormitoryComponent)(self)).PlotRecapComp();
							if (<plotRecap>5__2 != null)
							{
								num2 = 0;
								break;
							}
							goto end_IL_002d;
						case 2:
							num3 = <storyIds>5__3[<i>5__4];
							if (!((PlotRecapComponent)(<plotRecap>5__2)).HasCachedReadNodes((num3)))
							{
								num2 = 4;
								break;
							}
							goto IL_00ca;
						case 8:
							{
								((ETTask<List<int>>)(eTTask)).GetResult();
								goto IL_00ca;
							}
							IL_00ca:
							num2 = 7;
							break;
							IL_01b4:
							num2 = 5;
							break;
							IL_0212:
							num2 = 8;
							break;
						}
						continue;
						end_IL_002d:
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
					<plotRecap>5__2 = null;
					<storyIds>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<plotRecap>5__2 = null;
				<storyIds>5__3 = null;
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
		private struct <RefreshDormitoryCharacterState>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public cfg.ip_character.IPCharacterEnum excludeIP;

			public DormitoryComponent self;

			private cfg.ip_character.IPCharacterEnum <lockHost>5__2;

			private cfg.ip_character.IPCharacterEnum <lockGuest>5__3;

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
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							self.LobbyDisplayList.Clear();
							goto IL_017f;
						case 5:
							((ETTask<bool>)(eTTask)).GetResult();
							if (excludeIP == cfg.ip_character.IPCharacterEnum.None)
							{
								num2 = 2;
								continue;
							}
							goto IL_017f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							Log.LogInfo((string)("[Dorm] 刷新角色状态 excludeIP:{0}"), (string)(excludeIP.ToString()));
							DormitoryComponentSystem.SyncCharactersFromUnlocked((DormitoryComponent)(self));
							(cfg.ip_character.IPCharacterEnum, cfg.ip_character.IPCharacterEnum) tuple = DormitoryComponentSystem.GetLockedVisitPair((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)excludeIP));
							<lockHost>5__2 = tuple.Item1;
							<lockGuest>5__3 = tuple.Item2;
							eTTask = ((ETTask<bool>)(((DormitoryComponent)(self)).RequestDormCharacterLiveState())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0197;
						}
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0197;
						case 1:
							{
								((DormitoryComponent)(self)).DormitoryCharacterHandleLivePosition();
								DormitoryComponentSystem.ComputeInteractionStates((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)excludeIP), (cfg.ip_character.IPCharacterEnum)((int)<lockHost>5__2), (cfg.ip_character.IPCharacterEnum)((int)<lockGuest>5__3));
								DormitoryComponentSystem.UpdatePrevLiveCharacterIPs((DormitoryComponent)(self));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0197:
							num2 = 5;
							continue;
							IL_017f:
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
		private struct <RefreshStoryArchiveProgress>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormitoryComponent self;

			public int module;

			public int para1;

			public int para2;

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
					int num2 = ((num == 0) ? 7 : 1);
					ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp = default;
					ZoneStoryArchiveModuleInfo zoneStoryArchiveModuleInfo = default;
					StoryArchiveProgressData storyArchiveProgressData = default;
					ETTask<ZoneStoryArchivePlotProgressResp> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (((ZoneStoryArchivePlotProgressResp)(zoneStoryArchivePlotProgressResp)).Info == null)
							{
								goto IL_005c;
							}
							num2 = 0;
							continue;
						case 0:
							zoneStoryArchiveModuleInfo = ((ZoneStoryArchivePlotProgressResp)(zoneStoryArchivePlotProgressResp)).Info;
							storyArchiveProgressData = new StoryArchiveProgressData
							{
								Module = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).Module,
								Para1 = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).Para1,
								Para2 = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).Para2,
								CurProgress = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).CurProgress,
								MaxProgress = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).MaxProgress
							};
							if (((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).TaskStatusList != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<ZoneStoryArchivePlotProgressResp>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							zoneStoryArchivePlotProgressResp = ((ETTask<ZoneStoryArchivePlotProgressResp>)(eTTask)).GetResult();
							if (zoneStoryArchivePlotProgressResp != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_005c;
						case 5:
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						default:
							eTTask = ((ETTask<ZoneStoryArchivePlotProgressResp>)(((DormitoryComponent)(self)).RequestStoryArchivePlotProgress((module), (para1), (para2)))).GetAwaiter();
							if (!((ETTask<ZoneStoryArchivePlotProgressResp>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0201;
						case 7:
							eTTask = (ETTask<ZoneStoryArchivePlotProgressResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0201;
						case 3:
							{
								IEnumerator<StoryArchivePlotTaskStatus> enumerator = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).TaskStatusList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_027e:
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
												goto end_IL_0228;
											}
											StoryArchivePlotTaskStatus current = enumerator.Current;
											storyArchiveProgressData.TaskStatusMap[((StoryArchivePlotTaskStatus)(current)).TaskId] = ((StoryArchivePlotTaskStatus)(current)).Status;
											goto IL_027e;
											continue;
											end_IL_0228:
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
										if (num < 0)
										{
											enumerator?.Dispose();
										}
										break;
									}
								}
								break;
							}
							IL_005c:
							num2 = 5;
							continue;
							IL_0201:
							num2 = 2;
							continue;
						}
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).StoryIdStatusList != null)
								{
									goto IL_02f9;
								}
								break;
							case 1:
							{
								IEnumerator<ZoneStoryArchiveStoryIDStatus> enumerator2 = ((ZoneStoryArchiveModuleInfo)(zoneStoryArchiveModuleInfo)).StoryIdStatusList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0330:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_031d;
												}
												num2 = 0;
												continue;
											}
											ZoneStoryArchiveStoryIDStatus current2 = enumerator2.Current;
											storyArchiveProgressData.StoryStatusMap[((ZoneStoryArchiveStoryIDStatus)(current2)).StoryId] = ((ZoneStoryArchiveStoryIDStatus)(current2)).Status;
											goto IL_0330;
											continue;
											end_IL_031d:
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
										if (num < 0)
										{
											enumerator2?.Dispose();
										}
										break;
									}
								}
								break;
							}
							}
							break;
							IL_02f9:
							num2 = 1;
						}
						switch (0)
						{
						default:
							self.PageProgressData[DormitoryComponentSystem.StoryArchiveProgressKey((para1), (para2))] = storyArchiveProgressData;
							((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_StoryArchiveProgressUpdated
							{
								Module = para1
							}));
							Log.LogInfo((string)("[Dorm] 剧情收集进度刷新 module:{0} progress:{1}/{2}"), (module), (storyArchiveProgressData.CurProgress), (storyArchiveProgressData.MaxProgress));
							flag = (byte)(1) != 0;
							break;
						}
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
		private struct <ReportPersonalStoryWatched>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int storyId;

			public DormitoryComponent self;

			private cfg.ip_character.IPCharacterEnum <ip>5__2;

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
					if (num == 0)
					{
						goto IL_02c3;
					}
					switch (0)
					{
					}
					<ip>5__2 = (cfg.ip_character.IPCharacterEnum)(0);
					List<cfg.ip_character.CCharacterPersonalStory>.Enumerator enumerator = ((cfg.ip_character.TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).DataList.GetEnumerator();
					int num2;
					try
					{
						cfg.ip_character.CCharacterPersonalStory current = default;
						while (true)
						{
							IL_00b9:
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 2:
									if (((cfg.ip_character.CCharacterPersonalStory)(current)).StoryID == storyId)
									{
										num2 = 1;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num2 = 2;
										continue;
									}
									break;
								case 1:
									<ip>5__2 = ((cfg.ip_character.CCharacterPersonalStory)(current)).IPID;
									goto end_IL_008a;
								case 0:
									if (enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									goto end_IL_008a;
								}
								goto IL_00b9;
								continue;
								end_IL_008a:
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
								if (num < 0)
								{
									goto IL_0152;
								}
								break;
							case 0:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0152:
							num2 = 0;
						}
					}
					num2 = 2;
					PersonalStoryItemData personalStoryItemData = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							Log.LogInfo((string)("[Dorm] 个人剧情 {0}（角色 {1}）本地已是完成状态，跳过上报"), (storyId), (string)(<ip>5__2.ToString()));
							flag = (byte)(1) != 0;
							goto end_IL_0163;
						case 0:
							Log.LogInfo((string)("[Dorm] 个人剧情 {0} 正在上报中，忽略重复请求"), (storyId));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							goto end_IL_0163;
						case 1:
							Log.LogError((string)("[Dorm] 个人剧情 {0} 在 TbCharacterPersonalStory 中找不到所属角色，跳过上报"), (storyId));
							flag = (byte)(0) != 0;
							goto end_IL_0163;
						case 3:
							if (personalStoryItemData.Status == (EnumVtuberPersonalStoryType)2)
							{
								num2 = 5;
								continue;
							}
							goto IL_0242;
						default:
							num2 = ((<ip>5__2 != cfg.ip_character.IPCharacterEnum.None) ? 6 : 1);
							continue;
						case 4:
							if (!((HashSet<int>)(self.ReportingPersonalStoryIDs)).Add((storyId)))
							{
								num2 = 0;
								continue;
							}
							break;
						case 6:
							{
								personalStoryItemData = DormitoryComponentSystem.FindLocalPersonalStory((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)<ip>5__2), (storyId));
								if (personalStoryItemData != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0242;
							}
							IL_0242:
							num2 = 4;
							continue;
						}
						goto IL_02c3;
						continue;
						end_IL_0163:
						break;
					}
					goto end_IL_0024;
					IL_02c3:
					bool flag2;
					try
					{
						num2 = ((num != 0) ? 3 : 2);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								eTTask = ((ETTask<bool>)(((DormitoryComponent)(self)).RequestDormCharacterPersonalStoryComplete((storyId), ((int)<ip>5__2)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_032f;
							case 2:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_032f;
							case 0:
								{
									flag2 = ((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_032f:
								num2 = 0;
								continue;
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
									goto IL_03df;
								}
								break;
							case 1:
								((HashSet<int>)(self.ReportingPersonalStoryIDs)).Remove((storyId));
								break;
							}
							break;
							IL_03df:
							num2 = 1;
						}
					}
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							flag = flag2;
							break;
						case 4:
							personalStoryItemData = DormitoryComponentSystem.FindLocalPersonalStory((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)<ip>5__2), (storyId));
							num2 = ((personalStoryItemData == null) ? 1 : 3);
							continue;
						default:
							if (((Entity)(self)).IsDisposed)
							{
								num2 = 0;
							}
							else
							{
								num2 = ((!flag2) ? 5 : 4);
							}
							continue;
						case 1:
							Log.LogError((string)("[Dorm] 个人剧情 {0}（角色 {1}）本地 PersonalStoryList 中无对应条目，未能刷新本地状态"), (storyId), (string)(<ip>5__2.ToString()));
							goto IL_04f2;
						case 5:
							Log.LogError((string)("[Dorm] 个人剧情 {0}（角色 {1}）观看完成上报失败"), (storyId), (string)(<ip>5__2.ToString()));
							flag = (byte)(0) != 0;
							break;
						case 3:
							personalStoryItemData.Status = (EnumVtuberPersonalStoryType)2;
							goto IL_04f2;
						case 6:
							{
								Log.LogInfo((string)("[Dorm] 个人剧情 {0}（角色 {1}）观看完成上报成功"), (storyId), (string)(<ip>5__2.ToString()));
								flag = (byte)(1) != 0;
								break;
							}
							IL_04f2:
							num2 = 6;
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
		private struct <RequestActivityPerformanceFlags>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryComponent self;

			private LobbyComponent <lobbyComp>5__2;

			private PooledObject<List<int>> <__actIds>5__3;

			private List<int>.Enumerator <>7__wrap3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00da;
					}
					int num2 = 2;
					TbMainActivityPerformance tbMainActivityPerformance = default;
					List<int> list = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (<lobbyComp>5__2 == null)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						default:
							tbMainActivityPerformance = ((Tables)(CfgManager.tables)).TbMainActivityPerformance;
							<lobbyComp>5__2 = ((Entity)(self)).LobbyComp();
							if (tbMainActivityPerformance != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002d;
						case 1:
							if (((TbMainActivityPerformance)(tbMainActivityPerformance)).DataList.Count != 0)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002d;
						case 0:
							<__actIds>5__3 = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
							break;
						}
						goto IL_00da;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_00da:
					try
					{
						if (num != 0)
						{
							switch (0)
							{
							}
							List<CMainActivityPerformance>.Enumerator enumerator = ((TbMainActivityPerformance)(tbMainActivityPerformance)).DataList.GetEnumerator();
							try
							{
								CMainActivityPerformance current = default;
								while (true)
								{
									IL_0183:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											current = enumerator.Current;
											if (current != null)
											{
												num2 = 3;
												continue;
											}
											break;
										case 1:
											if (enumerator.MoveNext())
											{
												num2 = 0;
												continue;
											}
											goto end_IL_011b;
										case 4:
											list.Add(((CMainActivityPerformance)(current)).ActID);
											break;
										case 2:
											if (DormitoryComponentSystem.IsActivityInPeriod((DormitoryComponent)(self), (((CMainActivityPerformance)(current)).ActID)))
											{
												num2 = 4;
												continue;
											}
											break;
										case 3:
											if (!list.Contains(((CMainActivityPerformance)(current)).ActID))
											{
												num2 = 2;
												continue;
											}
											break;
										}
										goto IL_0183;
										continue;
										end_IL_011b:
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
										if (num < 0)
										{
											goto IL_0213;
										}
										break;
									case 0:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
									break;
									IL_0213:
									num2 = 0;
								}
							}
							switch (0)
							{
							}
							<>7__wrap3 = list.GetEnumerator();
						}
						try
						{
							if (num != 0)
							{
								goto IL_0292;
							}
							num2 = 4;
							goto IL_0252;
							IL_0252:
							ETTask<bool> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 4:
									eTTask = (ETTask<bool>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0311;
								default:
								{
									int current2 = <>7__wrap3.Current;
									eTTask = ((ETTask<bool>)(((LobbyComponent)(<lobbyComp>5__2)).RequestPlayedIps((current2)))).GetAwaiter();
									if (!((ETTask<bool>)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0311;
								}
								case 2:
									if (<>7__wrap3.MoveNext())
									{
										num2 = 1;
										continue;
									}
									goto end_IL_0252;
								case 0:
									((ETTask<bool>)(eTTask)).GetResult();
									break;
								case 3:
									{
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
										return;
									}
									IL_0311:
									num2 = 0;
									continue;
								}
								goto IL_0292;
								continue;
								end_IL_0252:
								break;
							}
							goto end_IL_0249;
							IL_0292:
							num2 = 2;
							goto IL_0252;
							end_IL_0249:;
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<>7__wrap3/*cast due to constrained. prefix*/).Dispose();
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
						switch (0)
						{
						default:
							<>7__wrap3 = default;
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
								((IDisposable)<__actIds>5__3/*cast due to constrained. prefix*/).Dispose();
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
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<lobbyComp>5__2 = null;
					<__actIds>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<lobbyComp>5__2 = null;
				<__actIds>5__3 = default;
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
		private struct <RequestDormCharacterFavorReward>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp> <>t__builder;

			public int vtuberIpId;

			public DormitoryComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneVtuberFavorRewardResp zoneVtuberFavorRewardResp;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<NetworkResult<ZoneVtuberFavorRewardResp>> eTTask = default;
					NetworkResult<ZoneVtuberFavorRewardResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneVtuberFavorRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0121;
						case 1:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberFavorRewardResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneVtuberFavorRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 2);
							continue;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							zoneVtuberFavorRewardResp = ((NetworkResult<ZoneVtuberFavorRewardResp>*)((nint)(&networkResult)))->Data;
							break;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberFavorRewardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Dormitory"), (ZoneClientCmd)(51404815));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("VtuberIpId={0}"), (vtuberIpId));
							ZoneVtuberFavorRewardReq zoneVtuberFavorRewardReq = new ZoneVtuberFavorRewardReq();
							((ZoneVtuberFavorRewardReq)(zoneVtuberFavorRewardReq)).VtuberIpId = (vtuberIpId);
							ZoneVtuberFavorRewardReq zoneVtuberFavorRewardReq2 = zoneVtuberFavorRewardReq;
							eTTask = ((ETTask<NetworkResult<ZoneVtuberFavorRewardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneVtuberFavorRewardResp>(((uint)51404815), (IMsg)(zoneVtuberFavorRewardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberFavorRewardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0121;
						}
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								zoneVtuberFavorRewardResp = null;
								break;
							}
							IL_0121:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneVtuberFavorRewardResp)(zoneVtuberFavorRewardResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestDormCharacterLiveState>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormitoryComponent self;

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
					int num2 = ((num != 0) ? 4 : 0);
					ETTask<NetworkResult<ZoneMyidolStreamerStatusResp>> eTTask = default;
					NetworkResult<ZoneMyidolStreamerStatusResp> networkResult = default;
					ZoneMyidolStreamerStatusResp zoneMyidolStreamerStatusResp2 = default;
					object obj = default;
					Vcm.Protocol.StreamerStatus current = default;
					DormitoryCharBehaviorState dormitoryCharBehaviorState3 = default;
					DormitoryCharBehaviorState dormitoryCharBehaviorState = default;
					int behaviorType = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Dormitory"), (ZoneClientCmd)(51445767));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart();
							ZoneMyidolStreamerStatusReq zoneMyidolStreamerStatusReq = new ZoneMyidolStreamerStatusReq();
							eTTask = ((ETTask<NetworkResult<ZoneMyidolStreamerStatusResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneMyidolStreamerStatusResp>(((uint)51445767), (IMsg)(zoneMyidolStreamerStatusReq), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneMyidolStreamerStatusResp>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0189;
						}
						case 6:
						{
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							ZoneMyidolStreamerStatusResp zoneMyidolStreamerStatusResp = ((NetworkResult<ZoneMyidolStreamerStatusResp>*)((nint)(&networkResult)))->Data;
							if (zoneMyidolStreamerStatusResp == null)
							{
								zoneMyidolStreamerStatusResp2 = zoneMyidolStreamerStatusResp;
								num2 = 7;
							}
							else
							{
								zoneMyidolStreamerStatusResp2 = zoneMyidolStreamerStatusResp;
								num2 = 1;
							}
							continue;
						}
						case 7:
							obj2 = null;
							goto IL_020c;
						case 1:
							obj2 = ((ZoneMyidolStreamerStatusResp)(zoneMyidolStreamerStatusResp2)).StreamerList;
							goto IL_020c;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneMyidolStreamerStatusResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneMyidolStreamerStatusResp>>)(eTTask)).GetResult();
							if (((NetworkResult<ZoneMyidolStreamerStatusResp>*)((nint)(&networkResult)))->IsCompleteSuccess)
							{
								num2 = 6;
								continue;
							}
							num2 = 1;
							break;
						case 0:
							eTTask = (ETTask<NetworkResult<ZoneMyidolStreamerStatusResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0189;
						case 2:
							{
								IEnumerator<Vcm.Protocol.StreamerStatus> enumerator = ((RepeatedField<Vcm.Protocol.StreamerStatus>)obj).GetEnumerator();
								try
								{
									while (true)
									{
										IL_029e:
										num2 = 2;
										while (true)
										{
											DormitoryCharBehaviorState dormitoryCharBehaviorState2;
											int num3;
											switch (num2)
											{
											case 3:
												if (self.Characters[((Vcm.Protocol.StreamerStatus)(current)).IpId].BehaviorState == null)
												{
													num2 = 7;
													continue;
												}
												goto IL_02a7;
											case 2:
												if (!enumerator.MoveNext())
												{
													goto end_IL_022f;
												}
												num2 = 0;
												continue;
											case 5:
											{
												DormitoryCharBehaviorState behaviorState = self.Characters[((Vcm.Protocol.StreamerStatus)(current)).IpId].BehaviorState;
												if (!((Vcm.Protocol.StreamerStatus)(current)).LiveStatus)
												{
													dormitoryCharBehaviorState3 = behaviorState;
													num2 = 6;
												}
												else
												{
													dormitoryCharBehaviorState3 = behaviorState;
													num2 = 1;
												}
												continue;
											}
											case 8:
												if (self.Characters[((Vcm.Protocol.StreamerStatus)(current)).IpId] != null)
												{
													num2 = 3;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												if (self.Characters.ContainsKey(((Vcm.Protocol.StreamerStatus)(current)).IpId))
												{
													num2 = 8;
													continue;
												}
												break;
											case 1:
												dormitoryCharBehaviorState2 = dormitoryCharBehaviorState3;
												num3 = 1;
												goto IL_03d2;
											case 7:
												self.Characters[((Vcm.Protocol.StreamerStatus)(current)).IpId].BehaviorState = new DormitoryCharBehaviorState();
												goto IL_02a7;
											case 6:
												dormitoryCharBehaviorState2 = dormitoryCharBehaviorState3;
												num3 = 3;
												goto IL_03d2;
											case 4:
												{
													dormitoryCharBehaviorState.behaviorType = (BehaviorType)behaviorType;
													break;
												}
												IL_03d2:
												behaviorType = num3;
												dormitoryCharBehaviorState = dormitoryCharBehaviorState2;
												num2 = 4;
												continue;
												IL_02a7:
												num2 = 5;
												continue;
											}
											goto IL_029e;
											continue;
											end_IL_022f:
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
								num2 = 0;
								break;
							}
							IL_0189:
							num2 = 5;
							continue;
							IL_020c:
							obj = obj2;
							num2 = 2;
							continue;
						}
						break;
					}
					switch (num2)
					{
					default:
						flag = (byte)(1) != 0;
						break;
					case 1:
						((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
						flag = (byte)(0) != 0;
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
		private struct <RequestDormCharacterPersonalStoryComplete>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int storyId;

			public int vtuberIpId;

			public DormitoryComponent self;

			private <>c__DisplayClass14_0 <>8__1;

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
					int num2 = ((num == 0) ? 2 : 10);
					RetInfo retInfo2 = default;
					NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp> networkResult = default;
					ETTask<NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>> eTTask = default;
					ZoneVtuberPersonalStoryCompleteStoryReq zoneVtuberPersonalStoryCompleteStoryReq = default;
					NetworkComponent networkComponent = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 5:
							Log.LogError((string)("[Dorm][Network] NetworkComponent 不存在，个人剧情 {0} 上报取消"), (<>8__1.storyId));
							flag = (byte)(0) != 0;
							break;
						case 12:
							num4 = ((((RetInfo)(retInfo2)).RetCode == -300614) ? 1 : 0);
							goto IL_03a0;
						case 9:
						{
							RetInfo retInfo = ((ZoneVtuberPersonalStoryCompleteStoryResp)(((NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>*)((nint)(&networkResult)))->Data)).RetInfo;
							if (retInfo == null)
							{
								retInfo2 = retInfo;
								num2 = 11;
							}
							else
							{
								retInfo2 = retInfo;
								num2 = 12;
							}
							continue;
						}
						case 11:
							num4 = 0;
							goto IL_03a0;
						case 0:
							Log.LogInfo((string)("[Dorm][Network] 个人剧情 {0} 服务器已是完成状态，按成功处理"), (<>8__1.storyId));
							flag = (byte)(1) != 0;
							break;
						case 6:
							if (((NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>*)((nint)(&networkResult)))->IsSuccess)
							{
								num2 = 9;
								continue;
							}
							goto IL_0282;
						case 8:
							networkResult = ((ETTask<NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>>)(eTTask)).GetResult();
							num2 = ((!((NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>*)((nint)(&networkResult)))->IsCompleteSuccess) ? 6 : 7);
							continue;
						default:
						{
							<>8__1 = new <>c__DisplayClass14_0();
							<>8__1.storyId = storyId;
							<log>5__2 = NetLogContext.For((string)("Dormitory"), (ZoneClientCmd)(2136477267 ^ 0x7C486E43));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("StoryId={0}, VtuberIpId={1}"), (<>8__1.storyId), (vtuberIpId));
							ZoneVtuberPersonalStoryCompleteStoryReq zoneVtuberPersonalStoryCompleteStoryReq2 = new ZoneVtuberPersonalStoryCompleteStoryReq();
							((ZoneVtuberPersonalStoryCompleteStoryReq)(zoneVtuberPersonalStoryCompleteStoryReq2)).VtuberIpId = (vtuberIpId);
							((ZoneVtuberPersonalStoryCompleteStoryReq)(zoneVtuberPersonalStoryCompleteStoryReq2)).StoryId = (<>8__1.storyId);
							zoneVtuberPersonalStoryCompleteStoryReq = zoneVtuberPersonalStoryCompleteStoryReq2;
							networkComponent = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>();
							num2 = ((networkComponent == null) ? 5 : 1);
							continue;
						}
						case 7:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							flag = (byte)(1) != 0;
							break;
						case 1:
							eTTask = ((ETTask<NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>>)(((NetworkComponent)(networkComponent)).SendAsync<ZoneVtuberPersonalStoryCompleteStoryResp>(((uint)(2136477267 ^ 0x7C486E43)), (IMsg)(zoneVtuberPersonalStoryCompleteStoryReq), (((byte)(0))) != 0, (-652000555), (-1), (NetworkErrorHandle)((NetworkErrorHandle)((NET_ERROR_TYPE errorType) =>
							{
								Log.LogError((string)("[Dorm][Network] 个人剧情 {0} 上报发送失败 error:{1}"), (<>8__1.storyId), (string)(errorType.ToString()));
							})), (NetworkReceiveErrorHandle)((NetworkReceiveErrorHandle)((string retMsg, int retCode) =>
							{
																goto __obf_state_90_default;
								__obf_state_90_1:
									Log.LogError((string)("[Dorm][Network] 个人剧情 {0} 上报返回错误 code:{1} msg:{2}"), (<>8__1.storyId), (retCode), (string)(retMsg));
									return;
								__obf_state_90_default:
									if (retCode == -300614)
									{
										return;
									}
									goto __obf_state_90_1;


							}))))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0231;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							if (num3 != 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0282;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneVtuberPersonalStoryCompleteStoryResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0231;
						case 13:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								flag = (byte)(0) != 0;
								break;
							}
							IL_0282:
							num2 = 13;
							continue;
							IL_0231:
							num2 = 8;
							continue;
							IL_03a0:
							num3 = num4;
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
					<>8__1 = null;
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <RequestStoryArchivePlotProgress>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp> <>t__builder;

			public int module;

			public int para1;

			public int para2;

			public DormitoryComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneStoryArchivePlotProgressResp zoneStoryArchivePlotProgressResp;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
					ETTask<NetworkResult<ZoneStoryArchivePlotProgressResp>> eTTask = default;
					NetworkResult<ZoneStoryArchivePlotProgressResp> networkResult = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchivePlotProgressResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((VideoManager)(VideoManager.Instance)).RecordVideoSecretKey((VideoSecretKeyInfoMsg)(((ZoneStoryArchivePlotProgressResp)(((NetworkResult<ZoneStoryArchivePlotProgressResp>*)((nint)(&networkResult)))->Data)).VideoKeyInfo), (string)("ZoneCsStoryArchivePlotProgress"));
							zoneStoryArchivePlotProgressResp = ((NetworkResult<ZoneStoryArchivePlotProgressResp>*)((nint)(&networkResult)))->Data;
							break;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneStoryArchivePlotProgressResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneStoryArchivePlotProgressResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 1);
							continue;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchivePlotProgressResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Dormitory"), (ZoneClientCmd)(ExprUtility.Add((-182137067), (233595117))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("Module={0}, Para1={1}, Para2={2}"), (module), (para1), (para2));
							ZoneStoryArchivePlotProgressReq zoneStoryArchivePlotProgressReq = new ZoneStoryArchivePlotProgressReq();
							((ZoneStoryArchivePlotProgressReq)(zoneStoryArchivePlotProgressReq)).Module = (module);
							((ZoneStoryArchivePlotProgressReq)(zoneStoryArchivePlotProgressReq)).Para1 = (para1);
							((ZoneStoryArchivePlotProgressReq)(zoneStoryArchivePlotProgressReq)).Para2 = (para2);
							ZoneStoryArchivePlotProgressReq zoneStoryArchivePlotProgressReq2 = zoneStoryArchivePlotProgressReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchivePlotProgressResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneStoryArchivePlotProgressResp>(((uint)(51458050)), (IMsg)(zoneStoryArchivePlotProgressReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchivePlotProgressResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0054;
						}
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								zoneStoryArchivePlotProgressResp = null;
								break;
							}
							IL_0054:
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
					((ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneStoryArchivePlotProgressResp)(zoneStoryArchivePlotProgressResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestStoryArchiveScriptUnlockInfo>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp> <>t__builder;

			public int ipId;

			public DormitoryComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneStoryArchiveScriptUnlockInfoResp zoneStoryArchiveScriptUnlockInfoResp;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp> networkResult = default;
					ETTask<NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							((DormitoryComponent)(self)).SyncStoryArchiveScriptUnlockInfo((ipId), (ZoneStoryArchiveScriptUnlockInfoResp)(((NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)(&networkResult)))->Data));
							zoneStoryArchiveScriptUnlockInfoResp = ((NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)(&networkResult)))->Data;
							break;
						case 2:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0143;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							networkResult = ((ETTask<NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 1);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Dormitory"), (ZoneClientCmd)(ExprUtility.Add((-832804790), (884262839))));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("IpId={0}"), (ipId));
							ZoneStoryArchiveScriptUnlockInfoReq zoneStoryArchiveScriptUnlockInfoReq = new ZoneStoryArchiveScriptUnlockInfoReq();
							((ZoneStoryArchiveScriptUnlockInfoReq)(zoneStoryArchiveScriptUnlockInfoReq)).IpId = (ipId);
							ZoneStoryArchiveScriptUnlockInfoReq zoneStoryArchiveScriptUnlockInfoReq2 = zoneStoryArchiveScriptUnlockInfoReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneStoryArchiveScriptUnlockInfoResp>(((uint)(51458049)), (IMsg)(zoneStoryArchiveScriptUnlockInfoReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveScriptUnlockInfoResp>>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0143;
						}
						case 1:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								zoneStoryArchiveScriptUnlockInfoResp = null;
								break;
							}
							IL_0143:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneStoryArchiveScriptUnlockInfoResp)(zoneStoryArchiveScriptUnlockInfoResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestStoryArchiveTaskReward>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp> <>t__builder;

			public int taskId;

			public DormitoryComponent self;

			private NetLogContext <log>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ZoneStoryArchiveTaskRewardResp zoneStoryArchiveTaskRewardResp;
				try
				{
					int num2 = ((num == 0) ? 5 : 0);
					NetworkResult<ZoneStoryArchiveTaskRewardResp> networkResult = default;
					ETTask<NetworkResult<ZoneStoryArchiveTaskRewardResp>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							networkResult = ((ETTask<NetworkResult<ZoneStoryArchiveTaskRewardResp>>)(eTTask)).GetResult();
							num2 = (((NetworkResult<ZoneStoryArchiveTaskRewardResp>*)((nint)(&networkResult)))->IsCompleteSuccess ? 4 : 2);
							continue;
						default:
						{
							<log>5__2 = NetLogContext.For((string)("Dormitory"), (ZoneClientCmd)(51458051));
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->RequestStart((string)("TaskId={0}"), (taskId));
							ZoneStoryArchiveTaskRewardReq zoneStoryArchiveTaskRewardReq = new ZoneStoryArchiveTaskRewardReq();
							((ZoneStoryArchiveTaskRewardReq)(zoneStoryArchiveTaskRewardReq)).TaskId = (taskId);
							ZoneStoryArchiveTaskRewardReq zoneStoryArchiveTaskRewardReq2 = zoneStoryArchiveTaskRewardReq;
							eTTask = ((ETTask<NetworkResult<ZoneStoryArchiveTaskRewardResp>>)(((NetworkComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<NetworkComponent>())).SendAsync<ZoneStoryArchiveTaskRewardResp>(((uint)ExprUtility.Multiply((-1662209347), (1878456767))), (IMsg)(zoneStoryArchiveTaskRewardReq2), (((byte)(1))) != 0, (-652000555), (-1), (NetworkErrorHandle)(null), (NetworkReceiveErrorHandle)(null)))).GetAwaiter();
							if (!((ETTask<NetworkResult<ZoneStoryArchiveTaskRewardResp>>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0144;
						}
						case 5:
							eTTask = (ETTask<NetworkResult<ZoneStoryArchiveTaskRewardResp>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0144;
						case 4:
							((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveSuccess();
							zoneStoryArchiveTaskRewardResp = ((NetworkResult<ZoneStoryArchiveTaskRewardResp>*)((nint)(&networkResult)))->Data;
							break;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<NetworkResult<ZoneStoryArchiveTaskRewardResp>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((NetLogContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <log>5__2)))->ReceiveFailed((networkResult));
								zoneStoryArchiveTaskRewardResp = null;
								break;
							}
							IL_0144:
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
					<log>5__2 = default;
					((ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<log>5__2 = default;
				((ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((ZoneStoryArchiveTaskRewardResp)(zoneStoryArchiveTaskRewardResp));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitProgressAsync>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int nav;

			public int ipId;

			public DormitoryComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num3 = DormitoryComponentSystem.StoryArchiveProgressKey((nav), (ipId));
							if (self.StoryPieceWaiters.ContainsKey(num3))
							{
								num2 = 1;
								continue;
							}
							break;
						case 1:
							eTTask = ((ETTask)(DormitoryComponentSystem.JoinPieceAsync((DormitoryComponent)(self), (num3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0097;
						case 4:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0097;
							}
							IL_0097:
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
		private struct <WaitUnlockAsync>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int ipId;

			public DormitoryComponent self;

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
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num3 = DormitoryComponentSystem.UnlockPieceKey((ipId));
							if (self.StoryPieceWaiters.ContainsKey(num3))
							{
								num2 = 1;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = ((ETTask)(DormitoryComponentSystem.JoinPieceAsync((DormitoryComponent)(self), (num3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0061;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0061;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0061:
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

		private static readonly DormNavigation[] StoryCacheNavigations;

		[EntitySystem]
		private static void Reset(this DormitoryComponent self)
		{
			self.PendingLobbyDisplayRequest = null;
			self.StoryCachePrefetchTasks.Clear();
			self.StoryPieceWaiters.Clear();
		}

		[AsyncStateMachine(typeof(<RequestDormCharacterLiveState>d__1))]
		public unsafe static ETTask<bool> RequestDormCharacterLiveState(this DormitoryComponent self)
		{
			<RequestDormCharacterLiveState>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestDormCharacterLiveState>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestDormCharacterFavorReward>d__2))]
		public unsafe static ETTask<ZoneVtuberFavorRewardResp> RequestDormCharacterFavorReward(this DormitoryComponent self, int vtuberIpId)
		{
			<RequestDormCharacterFavorReward>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>.Create();
			obj.self = self;
			obj.vtuberIpId = vtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestDormCharacterFavorReward>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneVtuberFavorRewardResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestStoryArchivePlotProgress>d__3))]
		public unsafe static ETTask<ZoneStoryArchivePlotProgressResp> RequestStoryArchivePlotProgress(this DormitoryComponent self, int module, int para1 = 0, int para2 = 0)
		{
			<RequestStoryArchivePlotProgress>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>.Create();
			obj.self = self;
			obj.module = module;
			obj.para1 = para1;
			obj.para2 = para2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestStoryArchivePlotProgress>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneStoryArchivePlotProgressResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestStoryArchiveScriptUnlockInfo>d__4))]
		public unsafe static ETTask<ZoneStoryArchiveScriptUnlockInfoResp> RequestStoryArchiveScriptUnlockInfo(this DormitoryComponent self, int ipId)
		{
			<RequestStoryArchiveScriptUnlockInfo>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestStoryArchiveScriptUnlockInfo>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneStoryArchiveScriptUnlockInfoResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static cfg.ip_character.IPCharacterEnum GetCurrentDormCharacter(this DormitoryComponent self)
		{
			return self.CurrentDormCharacter;
		}

		public static void SetCurrentDormCharacter(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum character)
		{
			self.CurrentDormCharacter = character;
		}

		public static void SyncStoryArchiveScriptUnlockInfo(this DormitoryComponent self, int ipId, ZoneStoryArchiveScriptUnlockInfoResp resp)
		{
			int num = 3;
			int num2 = default;
			StoryArchiveScriptUnlockItem storyArchiveScriptUnlockItem = default;
			object obj2 = default;
			ScriptUnlockData scriptUnlockData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					num2 += 1;
					goto IL_0059;
				case 2:
					if (num2 >= ((RepeatedField<StoryArchiveScriptUnlockItem>)(((ZoneStoryArchiveScriptUnlockInfoResp)(resp)).List)).Count)
					{
						goto IL_0118;
					}
					num = 5;
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0059;
				case 6:
					obj = ((ZoneStoryArchiveScriptUnlockInfoResp)(resp)).List;
					goto IL_0157;
				case 8:
					if (((StoryArchiveScriptUnlockItem)(storyArchiveScriptUnlockItem)).ScriptId > 0)
					{
						num = 4;
						break;
					}
					goto IL_00a8;
				case 9:
					if (obj2 != null)
					{
						num = 1;
						break;
					}
					goto IL_0118;
				default:
					scriptUnlockData = new ScriptUnlockData();
					if (resp != null)
					{
						num = 6;
						break;
					}
					obj = null;
					goto IL_0157;
				case 5:
					storyArchiveScriptUnlockItem = ((RepeatedField<StoryArchiveScriptUnlockItem>)(((ZoneStoryArchiveScriptUnlockInfoResp)(resp)).List))[(num2)];
					if (storyArchiveScriptUnlockItem != null)
					{
						num = 8;
						break;
					}
					goto IL_00a8;
				case 4:
					scriptUnlockData.Scripts[((StoryArchiveScriptUnlockItem)(storyArchiveScriptUnlockItem)).ScriptId] = ((StoryArchiveScriptUnlockItem)(storyArchiveScriptUnlockItem)).Unlocked;
					goto IL_00a8;
				case 0:
					{
						self.ScriptUnlockDict[ipId] = scriptUnlockData;
						return;
					}
					IL_0118:
					num = 0;
					break;
					IL_0059:
					num = 2;
					break;
					IL_00a8:
					num = 7;
					break;
					IL_0157:
					obj2 = obj;
					num = 9;
					break;
				}
			}
		}

		public static bool HasScoreLineScript(this DormitoryComponent self, int ipId, int scriptId)
		{
			object obj = default;
			ScriptUnlockData value = default;
						goto __obf_state_91_default;
			__obf_state_91_default:
				if (scriptId > 0)
				{
					goto __obf_state_91_3;
				}
				goto IL_0057;
			__obf_state_91_2:
				if (obj == null)
				{
					goto IL_0057;
				}
				goto __obf_state_91_1;
			__obf_state_91_3:
				if (self.ScriptUnlockDict.TryGetValue(ipId, out value))
				{
					obj = value?.Scripts;
					goto __obf_state_91_2;
				}
				goto IL_0057;
			__obf_state_91_0:
				return (byte)(0) != 0;
			__obf_state_91_1:
				{
					return value.Scripts.ContainsKey(scriptId);
				}
			IL_0057:
				goto __obf_state_91_0;


		}

		public static bool HasAnyScoreLineScript(this DormitoryComponent self, int ipId)
		{
			object obj = default;
			ScriptUnlockData value = default;
						goto __obf_state_92_default;
			__obf_state_92_2:
				if (obj != null)
				{
					goto __obf_state_92_3;
				}
				goto IL_001e;
			__obf_state_92_3:
				return value.Scripts.Count > 0;
			__obf_state_92_default:
				if (self.ScriptUnlockDict.TryGetValue(ipId, out value))
				{
					obj = value?.Scripts;
					goto __obf_state_92_2;
				}
				goto IL_001e;
			__obf_state_92_1:
				{
					return (byte)(0) != 0;
				}
			IL_001e:
				goto __obf_state_92_1;


		}

		public static bool IsScoreLineScriptUnlocked(this DormitoryComponent self, int ipId, int scriptId)
		{
			object obj = default;
			ScriptUnlockData value = default;
						goto __obf_state_93_default;
			__obf_state_93_2:
				if (obj == null)
				{
					goto IL_006e;
				}
				goto __obf_state_93_0;
			__obf_state_93_4:
				return (byte)(0) != 0;
			__obf_state_93_default:
				if (scriptId > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_93_1;
				}
				goto IL_006e;
			__obf_state_93_1:
				if (self.ScriptUnlockDict.TryGetValue(ipId, out value))
				{
					obj = value?.Scripts;
					goto __obf_state_93_2;
				}
				goto IL_006e;
			__obf_state_93_0:
				{
					bool value2;
					return (byte)ExprUtility.And((value.Scripts.TryGetValue(scriptId, out value2) ? 1 : 0), (value2 ? 1 : 0)) != 0;
				}
			IL_006e:
				goto __obf_state_93_4;


		}

		[AsyncStateMachine(typeof(<RequestStoryArchiveTaskReward>d__11))]
		public unsafe static ETTask<ZoneStoryArchiveTaskRewardResp> RequestStoryArchiveTaskReward(this DormitoryComponent self, int taskId)
		{
			<RequestStoryArchiveTaskReward>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>.Create();
			obj.self = self;
			obj.taskId = taskId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestStoryArchiveTaskReward>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<ZoneStoryArchiveTaskRewardResp>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static int StoryArchiveProgressKey(int para1, int para2)
		{
			if (para2 == 0)
			{
				return para1;
			}
			return 0 switch
			{
				_ => (para1 << 20) | (para2 & (1048575)), 
			};
		}

		[AsyncStateMachine(typeof(<RefreshStoryArchiveProgress>d__13))]
		public unsafe static ETTask<bool> RefreshStoryArchiveProgress(this DormitoryComponent self, int module, int para1, int para2 = 0)
		{
			<RefreshStoryArchiveProgress>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.module = module;
			obj.para1 = para1;
			obj.para2 = para2;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RefreshStoryArchiveProgress>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestDormCharacterPersonalStoryComplete>d__14))]
		public unsafe static ETTask<bool> RequestDormCharacterPersonalStoryComplete(this DormitoryComponent self, int storyId, int vtuberIpId)
		{
			<RequestDormCharacterPersonalStoryComplete>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.vtuberIpId = vtuberIpId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestDormCharacterPersonalStoryComplete>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReportPersonalStoryWatched>d__15))]
		public unsafe static ETTask<bool> ReportPersonalStoryWatched(this DormitoryComponent self, int storyId)
		{
			<ReportPersonalStoryWatched>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<ReportPersonalStoryWatched>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static PersonalStoryItemData FindLocalPersonalStory(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip, int storyId)
		{
			int num = 0;
			IPCharacterData iPCharacterData = default;
			CharacterComponent characterComponent2 = default;
			List<PersonalStoryItemData> list = default;
			object obj2 = default;
			PersonalStoryItemData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					obj = iPCharacterData.PersonalStoryList;
					goto IL_00ba;
				case 4:
					obj = null;
					goto IL_00ba;
				default:
				{
					CharacterComponent characterComponent = ((Entity)(self)).CharacterComp();
					if (characterComponent == null)
					{
						characterComponent2 = characterComponent;
						num = 5;
					}
					else
					{
						characterComponent2 = characterComponent;
						num = 3;
					}
					break;
				}
				case 5:
					obj = null;
					goto IL_00ba;
				case 3:
				{
					IPCharacterData iPCharacterData2 = ((CharacterComponent)(characterComponent2)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (iPCharacterData2 == null)
					{
						iPCharacterData = iPCharacterData2;
						num = 4;
					}
					else
					{
						iPCharacterData = iPCharacterData2;
						num = 2;
					}
					break;
				}
				case 1:
					list = (List<PersonalStoryItemData>)obj2;
					if (list == null)
					{
						return null;
					}
					num = 6;
					break;
				case 6:
					{
						List<PersonalStoryItemData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_010b:
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d8;
										}
										num = 1;
										continue;
									case 3:
										return current;
									case 0:
										if (current.StoryId == storyId)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_010b;
									continue;
									end_IL_00d8:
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
					IL_00ba:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static void SyncCharactersFromUnlocked(this DormitoryComponent self)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(((Entity)(self)).CharacterComp())).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator();
				int iP = default;
				IPCharacterData current = default;
				DormitoryCharacterData dormitoryCharacterData = default;
				DormitoryCharacterData value = default;
				while (true)
				{
					int num = 3;
					while (true)
					{
						switch (num)
						{
						case 3:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 0;
							continue;
						case 2:
							self.Characters[iP] = new DormitoryCharacterData
							{
								CharacterIP = current.IP
							};
							break;
						case 1:
							dormitoryCharacterData.BehaviorState = new DormitoryCharBehaviorState();
							break;
						case 4:
							value.CharacterIP = current.IP;
							dormitoryCharacterData = value;
							if (dormitoryCharacterData.BehaviorState == null)
							{
								num = 1;
								continue;
							}
							break;
						default:
							current = enumerator.Current;
							iP = (int)current.IP;
							num = ((!self.Characters.TryGetValue(iP, out value) || value == null) ? 2 : 4);
							continue;
						}
						break;
					}
				}
			}
			}
		}

		[AsyncStateMachine(typeof(<RefreshDormitoryCharacterState>d__18))]
		public unsafe static ETTask<bool> RefreshDormitoryCharacterState(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum excludeIP = cfg.ip_character.IPCharacterEnum.None)
		{
			<RefreshDormitoryCharacterState>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.excludeIP = excludeIP;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RefreshDormitoryCharacterState>d__18*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void MarkEnterDormPresentation(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum enterDormIP)
		{
			if (enterDormIP != cfg.ip_character.IPCharacterEnum.None)
			{
				switch (0)
				{
				}
				bool flag = ((DormitoryComponent)(self)).IsInLobbyDisplay((cfg.ip_character.IPCharacterEnum)((int)enterDormIP));
				DormitoryComponentSystem.ApplyEnterDorm((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)enterDormIP), ((flag ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public unsafe static void DormitoryCharacterHandleLivePosition(this DormitoryComponent self)
		{
			switch (0)
			{
			default:
			{
				List<DormitoryCharacterData> list = default;
				PooledObject<List<DormitoryCharacterData>> pooledObject = ListPool<DormitoryCharacterData>.Get(out *(List<DormitoryCharacterData>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						bool flag = (byte)(1) != 0;
						Dictionary<int, DormitoryCharacterData>.ValueCollection.Enumerator enumerator = self.Characters.Values.GetEnumerator();
						int num;
						try
						{
							object obj = default;
							DormitoryCharacterData current = default;
							while (true)
							{
								IL_00e6:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 4:
										if (obj != null)
										{
											num = 5;
											continue;
										}
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_006e;
									case 2:
										flag = (byte)(0) != 0;
										break;
									default:
										current = enumerator.Current;
										obj = current?.BehaviorState;
										num = 4;
										continue;
									case 1:
										current.BehaviorState.livePosition = (LivePosition)(0);
										list.Add(current);
										break;
									case 5:
										num = ((current.BehaviorState.behaviorType == (BehaviorType)(1)) ? 1 : 2);
										continue;
									}
									goto IL_00e6;
									continue;
									end_IL_006e:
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
						num = 1;
						DormitoryCharacterData dormitoryCharacterData = default;
						DormitoryCharacterData current2 = default;
						List<DormitoryCharacterData> list2 = default;
						DormitoryCharacterData current3 = default;
						List<DormitoryCharacterData> list4 = default;
						while (true)
						{
							switch (num)
							{
							default:
								if (self.LobbyLiveCharacterIP != cfg.ip_character.IPCharacterEnum.None)
								{
									break;
								}
								goto IL_0281;
							case 0:
								{
									dormitoryCharacterData = null;
									List<DormitoryCharacterData>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_01fd:
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 1:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_01c3;
													}
													num = 2;
													continue;
												case 0:
													dormitoryCharacterData = current2;
													goto end_IL_01c3;
												}
												current2 = enumerator2.Current;
												if (current2.CharacterIP == self.LobbyLiveCharacterIP)
												{
													num = 0;
													continue;
												}
												goto IL_01fd;
												continue;
												end_IL_01c3:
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
									num = ((dormitoryCharacterData != null) ? 2 : 0);
									goto IL_0256;
								}
								IL_0281:
								if (flag)
								{
									num = 1;
									goto IL_0256;
								}
								return;
								IL_0256:
								while (true)
								{
									switch (num)
									{
									case 0:
										break;
									case 1:
										if (list.Count != 0)
										{
											goto IL_029f;
										}
										return;
									default:
										dormitoryCharacterData.BehaviorState.livePosition = (LivePosition)ExprUtility.Xor((-2097817526), (-2097817525));
										return;
									case 3:
									{
										PooledObject<List<DormitoryCharacterData>> pooledObject2 = ListPool<DormitoryCharacterData>.Get(out *(List<DormitoryCharacterData>*)((UIntPtr)(&list2)));
										try
										{
											switch (0)
											{
											default:
											{
												List<DormitoryCharacterData>.Enumerator enumerator2 = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_0354:
														num = 2;
														while (true)
														{
															switch (num)
															{
															case 2:
																if (!enumerator2.MoveNext())
																{
																	goto end_IL_0320;
																}
																num = 0;
																continue;
															default:
																current3 = enumerator2.Current;
																if (!((HashSet<cfg.ip_character.IPCharacterEnum>)(self.PrevLiveCharacterIPs)).Contains((cfg.ip_character.IPCharacterEnum)((int)current3.CharacterIP)))
																{
																	num = 1;
																	continue;
																}
																break;
															case 1:
																list2.Add(current3);
																break;
															}
															goto IL_0354;
															continue;
															end_IL_0320:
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
												num = 1;
												while (true)
												{
													List<DormitoryCharacterData> list5;
													switch (num)
													{
													default:
														list5 = ((list2.Count > ExprUtility.Multiply((-1691519837), (0))) ? list2 : list);
														break;
													case 0:
													{
														List<DormitoryCharacterData> list3 = list4;
														DormitoryCharacterData dormitoryCharacterData2 = list3[UnityEngine.Random.Range((ExprUtility.Multiply((-1691519837), (0))), (list3.Count))];
														dormitoryCharacterData2.BehaviorState.livePosition = (LivePosition)ExprUtility.Xor((-2097817526), (-2097817525));
														self.LobbyLiveCharacterIP = dormitoryCharacterData2.CharacterIP;
														return;
													}
													}
													list4 = list5;
													num = 0;
												}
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
									}
									break;
									IL_029f:
									num = 3;
								}
								self.LobbyLiveCharacterIP = (cfg.ip_character.IPCharacterEnum)(0);
								goto IL_0281;
							}
							num = 0;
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
		}

		private static void UpdatePrevLiveCharacterIPs(this DormitoryComponent self)
		{
			switch (0)
			{
			default:
			{
				((HashSet<cfg.ip_character.IPCharacterEnum>)(self.PrevLiveCharacterIPs)).Clear();
				Dictionary<int, DormitoryCharacterData>.ValueCollection.Enumerator enumerator = self.Characters.Values.GetEnumerator();
				try
				{
					object obj = default;
					DormitoryCharacterData current = default;
					while (true)
					{
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								if (obj != null)
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								obj = current?.BehaviorState;
								num = 2;
								continue;
							case 4:
								((HashSet<cfg.ip_character.IPCharacterEnum>)(self.PrevLiveCharacterIPs)).Add((cfg.ip_character.IPCharacterEnum)((int)current.CharacterIP));
								break;
							case 0:
								if (current.BehaviorState.behaviorType == (BehaviorType)(1))
								{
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private unsafe static (cfg.ip_character.IPCharacterEnum host, cfg.ip_character.IPCharacterEnum guest) GetLockedVisitPair(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = ((ip != cfg.ip_character.IPCharacterEnum.None) ? 5 : 13);
			DormitoryCharBehaviorState behaviorState = default;
			DormitoryCharBehaviorState behaviorState2 = default;
			DormitoryCharacterData dormitoryCharacterData2 = default;
			object obj = default;
			cfg.ip_character.IPCharacterEnum interactionPartnerIP = default;
			DormitoryCharacterData dormitoryCharacterData = default;
			object obj2 = default;
						goto __obf_state_94_1;
			__obf_state_94_7:
				if (behaviorState.interactionPartnerIP != ip)
				{
					goto IL_0209;
				}
				goto __obf_state_94_3;
			__obf_state_94_9:
				if (behaviorState.interactionRole == (InteractionRole)(1))
				{
					goto __obf_state_94_7;
				}
				goto IL_0209;
			__obf_state_94_1:
				behaviorState2 = dormitoryCharacterData2.BehaviorState;
				if (behaviorState2.behaviorType == (BehaviorType)2)
				{
					goto __obf_state_94_4;
				}
				goto IL_0199;
			__obf_state_94_4:
				if (behaviorState2.interactionRole == (InteractionRole)2)
				{
					goto __obf_state_94_12;
				}
				goto IL_0199;
			__obf_state_94_6:
				return (host: (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0)), guest: (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0)));
			__obf_state_94_5:
				if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)ip), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData2))))
				{
					obj = dormitoryCharacterData2?.BehaviorState;
					goto __obf_state_94_10;
				}
				goto IL_023c;
			__obf_state_94_12:
				interactionPartnerIP = behaviorState2.interactionPartnerIP;
				if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)interactionPartnerIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData))))
				{
					obj2 = dormitoryCharacterData?.BehaviorState;
					goto __obf_state_94_11;
				}
				goto IL_013b;
			__obf_state_94_2:
				behaviorState = dormitoryCharacterData.BehaviorState;
				if (behaviorState.behaviorType == (BehaviorType)2)
				{
					goto __obf_state_94_9;
				}
				goto IL_0209;
			__obf_state_94_14:
				return (host: (cfg.ip_character.IPCharacterEnum)(0), guest: (cfg.ip_character.IPCharacterEnum)(0));
			__obf_state_94_8:
				return (host: (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0)), guest: (cfg.ip_character.IPCharacterEnum)(0));
			__obf_state_94_default:
				return (host: (cfg.ip_character.IPCharacterEnum)(0), guest: (cfg.ip_character.IPCharacterEnum)(0));
			__obf_state_94_11:
				if (obj2 != null)
				{
					goto __obf_state_94_2;
				}
				goto IL_013b;
			__obf_state_94_10:
				if (obj != null)
				{
					goto __obf_state_94_1;
				}
				goto IL_023c;
			__obf_state_94_0:
				return (host: (cfg.ip_character.IPCharacterEnum)(0), guest: (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0)));
			__obf_state_94_3:
				{
					return (host: interactionPartnerIP, guest: ip);
				}
			IL_0199:
				goto __obf_state_94_0;
			IL_023c:
				goto __obf_state_94_6;
			IL_0209:
				goto __obf_state_94_8;
			IL_013b:
				goto __obf_state_94_14;


		}

		private static int GetInteractionHostWeight(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ipId)
		{
			int num = 0;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((cfg.ip_character.CIPCharacter)(cIPCharacter)).InteractionHostWeight;
				}
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ipId));
				num = ((cIPCharacter != null) ? 1 : 2);
			}
		}

		private static int GetInteractionGuestWeight(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ipId)
		{
			int num = 0;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((cfg.ip_character.CIPCharacter)(cIPCharacter)).InteractionGuestWeight;
				}
				cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ipId));
				num = ((cIPCharacter == null) ? 1 : 2);
			}
		}

		private unsafe static void ComputeInteractionStates(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum excludeIP = cfg.ip_character.IPCharacterEnum.None, cfg.ip_character.IPCharacterEnum lockHost = cfg.ip_character.IPCharacterEnum.None, cfg.ip_character.IPCharacterEnum lockGuest = cfg.ip_character.IPCharacterEnum.None)
		{
			int num = 1;
			DormitoryCharacterData dormitoryCharacterData3 = default;
			bool flag = default;
			DormitoryCharacterData dormitoryCharacterData4 = default;
			object obj2 = default;
			object obj3 = default;
			DormitoryCharacterData current = default;
			object obj = default;
			float num18 = default;
			int num12 = default;
			float num20 = default;
			DormitoryCharacterData dormitoryCharacterData = default;
			int num6 = default;
			DormitoryCharacterData dormitoryCharacterData2 = default;
			int num10 = default;
			int num14 = default;
			float num19 = default;
			float num9 = default;
			int num13 = default;
			int num17 = default;
			int num7 = default;
			int num22 = default;
			int num15 = default;
			int num21 = default;
			float num11 = default;
			int num5 = default;
			int num3 = default;
			int num16 = default;
			int num23 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (dormitoryCharacterData3.BehaviorState.behaviorType != (BehaviorType)(1))
					{
						num = 7;
						break;
					}
					goto IL_0042;
				case 7:
				{
					flag = (byte)(1) != 0;
					DormitoryCharBehaviorState behaviorState = dormitoryCharacterData4.BehaviorState;
					behaviorState.behaviorType = (BehaviorType)2;
					behaviorState.interactionRole = (InteractionRole)(1);
					behaviorState.interactionPartnerIP = lockGuest;
					behaviorState.visitorIds.Clear();
					behaviorState.visitorIds.Add((int)lockGuest);
					DormitoryCharBehaviorState behaviorState2 = dormitoryCharacterData3.BehaviorState;
					behaviorState2.behaviorType = (BehaviorType)2;
					behaviorState2.interactionRole = (InteractionRole)2;
					behaviorState2.interactionPartnerIP = lockHost;
					behaviorState2.visitorIds.Clear();
					goto IL_0042;
				}
				case 3:
					if (obj2 != null)
					{
						num = 8;
						break;
					}
					goto IL_0042;
				case 5:
					if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)lockHost), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData4))))
					{
						obj3 = dormitoryCharacterData4?.BehaviorState;
						num = 6;
						break;
					}
					goto IL_0042;
				case 2:
					if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)lockGuest), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData3))))
					{
						obj2 = dormitoryCharacterData3?.BehaviorState;
						num = 3;
						break;
					}
					goto IL_0042;
				case 0:
					if (dormitoryCharacterData4.BehaviorState.behaviorType != (BehaviorType)(1))
					{
						num = 2;
						break;
					}
					goto IL_0042;
				case 6:
					if (obj3 != null)
					{
						num = 0;
						break;
					}
					goto IL_0042;
				default:
					flag = (byte)(0) != 0;
					if (lockHost != cfg.ip_character.IPCharacterEnum.None && lockGuest != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 5;
						break;
					}
					goto IL_0042;
				case 4:
					{
						List<DormitoryCharacterData> list = new List<DormitoryCharacterData>();
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						Dictionary<int, DormitoryCharacterData>.ValueCollection.Enumerator enumerator = self.Characters.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02f4:
								num = 5;
								while (true)
								{
									switch (num)
									{
									case 4:
										current.BehaviorState.behaviorType = (BehaviorType)3;
										num2 += 1;
										break;
									case 2:
										if (obj == null)
										{
											break;
										}
										if (flag)
										{
											num = 0;
											continue;
										}
										goto IL_0300;
									case 3:
										list.Add(current);
										break;
									case 1:
										if (current.CharacterIP == excludeIP)
										{
											num = 4;
											continue;
										}
										goto IL_029f;
									case 5:
										if (!enumerator.MoveNext())
										{
											goto end_IL_021c;
										}
										num = 7;
										continue;
									case 8:
										if (current.CharacterIP == lockGuest)
										{
											break;
										}
										goto IL_0300;
									default:
										current = enumerator.Current;
										obj = current?.BehaviorState;
										num = 2;
										continue;
									case 6:
										((DormitoryCharBehaviorState)(current.BehaviorState)).ClearInteraction();
										if (current.BehaviorState.behaviorType == (BehaviorType)(1))
										{
											break;
										}
										if (excludeIP != cfg.ip_character.IPCharacterEnum.None)
										{
											num = 1;
											continue;
										}
										goto IL_029f;
									case 0:
										{
											if (current.CharacterIP != lockHost)
											{
												num = 8;
												continue;
											}
											break;
										}
										IL_0300:
										num = 6;
										continue;
										IL_029f:
										num = 3;
										continue;
									}
									goto IL_02f4;
									continue;
									end_IL_021c:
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
						num = 8;
						while (true)
						{
							int num8;
							int num4;
							switch (num)
							{
							case 26:
								num18 += (float)DormitoryComponentSystem.GetInteractionGuestWeight((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)list[num12].CharacterIP));
								if (num20 < num18)
								{
									num = 25;
									continue;
								}
								goto IL_06b4;
							case 39:
								dormitoryCharacterData = list[num6];
								dormitoryCharacterData2 = list[num10];
								num = ((num6 > num10) ? 16 : 14);
								continue;
							case 5:
								num12 = ExprUtility.Add((num12), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0a58;
							case 31:
								num8 = ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0c22;
							case 28:
								dormitoryCharacterData.BehaviorState.behaviorType = (BehaviorType)2;
								dormitoryCharacterData.BehaviorState.interactionRole = (InteractionRole)(1);
								dormitoryCharacterData.BehaviorState.interactionPartnerIP = dormitoryCharacterData2.CharacterIP;
								dormitoryCharacterData.BehaviorState.visitorIds.Clear();
								dormitoryCharacterData.BehaviorState.visitorIds.Add((int)dormitoryCharacterData2.CharacterIP);
								dormitoryCharacterData2.BehaviorState.behaviorType = (BehaviorType)2;
								dormitoryCharacterData2.BehaviorState.interactionRole = (InteractionRole)2;
								dormitoryCharacterData2.BehaviorState.interactionPartnerIP = dormitoryCharacterData.CharacterIP;
								num14 = ExprUtility.Add((num14), (1));
								goto IL_0ab4;
							case 40:
								num19 = UnityEngine.Random.value * num9;
								num6 = -1;
								num18 = 1913848805;
								num13 = 0;
								goto IL_0a10;
							case 20:
								num17 = num7;
								num22 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).DormitoryInteractionWeight;
								num14 = 0;
								num15 = 2;
								goto IL_0ab4;
							case 13:
								num21 = ExprUtility.Add((num21), (1));
								goto IL_0b44;
							case 17:
								if (!((float)UnityEngine.Random.Range((1), (101)) >= (float)num22))
								{
									num = 9;
									continue;
								}
								goto IL_051e;
							case 11:
								num18 += (float)DormitoryComponentSystem.GetInteractionHostWeight((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)list[num13].CharacterIP));
								num = ((num19 < num18) ? 22 : 44);
								continue;
							case 35:
								num = ((num11 <= 1913848805) ? 34 : 38);
								continue;
							case 18:
								if (num5 >= list.Count)
								{
									return;
								}
								num = 4;
								continue;
							case 12:
								num4 = ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							case 36:
								num11 = 1913848805;
								num21 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0b44;
							case 32:
								if (num12 < list.Count)
								{
									num = 43;
									continue;
								}
								goto IL_05fa;
							case 3:
								num8 = 0;
								goto IL_0c22;
							case 41:
								num = ((num2 >= (1)) ? 3 : 31);
								continue;
							case 9:
								num9 = 1913848805;
								num3 = 0;
								goto IL_04b1;
							case 4:
								list[num5].BehaviorState.behaviorType = (BehaviorType)3;
								num5 = ExprUtility.Add((num5), (1));
								goto IL_096d;
							case 25:
								num10 = num12;
								goto IL_05fa;
							case 23:
								if (num21 != num6)
								{
									num = 21;
									continue;
								}
								goto IL_07f7;
							case 38:
								num20 = UnityEngine.Random.value * num11;
								num10 = -1;
								num18 = 1913848805;
								num12 = 0;
								goto IL_0a58;
							case 15:
								if (!(num9 <= 1913848805))
								{
									num = 40;
									continue;
								}
								goto IL_051e;
							case 33:
								num16 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_08ba;
							case 29:
								num5 = 0;
								goto IL_096d;
							case 2:
								if (num13 >= list.Count)
								{
									goto IL_0949;
								}
								num = 11;
								continue;
							case 19:
								if (num10 < 0)
								{
									num = ((num6 != 0) ? 27 : 12);
									continue;
								}
								goto IL_0aa8;
							case 30:
								num10 = num23;
								goto IL_0aa8;
							case 21:
								num11 = ExprUtility.Add((num11), (DormitoryComponentSystem.GetInteractionGuestWeight((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)list[num21].CharacterIP))));
								goto IL_07f7;
							case 7:
								num = ((num21 >= list.Count) ? 35 : 23);
								continue;
							case 14:
								list.RemoveAt(num10);
								list.RemoveAt(num6);
								goto IL_06e4;
							case 43:
								if (num12 != num6)
								{
									num = 26;
									continue;
								}
								goto IL_06b4;
							case 1:
								if (num16 < list.Count)
								{
									num = 24;
									continue;
								}
								return;
							case 45:
								if (ExprUtility.Subtract((list.Count), (2)) >= num17)
								{
									num = 17;
									continue;
								}
								goto IL_051e;
							case 22:
								num6 = num13;
								goto IL_0949;
							case 24:
								list[num16].BehaviorState.behaviorType = (BehaviorType)3;
								num16 += 1;
								goto IL_08ba;
							case 37:
								if (num14 < num15)
								{
									num = 45;
									continue;
								}
								goto IL_051e;
							case 34:
								list[num6].BehaviorState.behaviorType = (BehaviorType)3;
								list.RemoveAt(num6);
								goto IL_051e;
							case 6:
								num6 = list.Count - (1);
								goto IL_08ef;
							case 27:
								num4 = 0;
								break;
							case 44:
								num13 += 1;
								goto IL_0a10;
							default:
								num = ((list.Count >= 2) ? 41 : 33);
								continue;
							case 16:
								list.RemoveAt(num6);
								list.RemoveAt(num10);
								goto IL_06e4;
							case 42:
								num9 = ExprUtility.Add((num9), (DormitoryComponentSystem.GetInteractionHostWeight((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)list[num3].CharacterIP))));
								num3 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_04b1;
							case 0:
								if (num6 < ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 6;
									continue;
								}
								goto IL_08ef;
							case 10:
								{
									num = ((num3 >= list.Count) ? 15 : 42);
									continue;
								}
								IL_0c22:
								num7 = num8;
								num = 20;
								continue;
								IL_08ef:
								num = 36;
								continue;
								IL_0a58:
								num = 32;
								continue;
								IL_06e4:
								num = 28;
								continue;
								IL_06b4:
								num = 5;
								continue;
								IL_051e:
								num = 29;
								continue;
								IL_0b44:
								num = 7;
								continue;
								IL_0aa8:
								num = 39;
								continue;
								IL_0949:
								num = 0;
								continue;
								IL_08ba:
								num = 1;
								continue;
								IL_0a10:
								num = 2;
								continue;
								IL_07f7:
								num = 13;
								continue;
								IL_096d:
								num = 18;
								continue;
								IL_04b1:
								num = 10;
								continue;
								IL_0ab4:
								num = 37;
								continue;
								IL_05fa:
								num = 19;
								continue;
							}
							num23 = num4;
							num = 30;
						}
					}
					IL_0042:
					num = 4;
					break;
				}
			}
		}

		private unsafe static void ApplyEnterDorm(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum enterDormIP, bool fromLobby)
		{
			int num = 2;
			DormitoryCharacterData dormitoryCharacterData = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (dormitoryCharacterData.BehaviorState.behaviorType != (BehaviorType)(1))
					{
						num = 3;
						continue;
					}
					goto IL_0075;
				case 3:
					dormitoryCharacterData.BehaviorState.isFromLobby = fromLobby;
					goto IL_0075;
				case 4:
					if (obj == null)
					{
						return;
					}
					num = 0;
					continue;
				case 1:
					{
						self.LobbyDisplayList.Clear();
						return;
					}
					IL_0075:
					num = 1;
					continue;
				}
				if (!((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)enterDormIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData))))
				{
					return;
				}
				obj = dormitoryCharacterData?.BehaviorState;
				num = 4;
			}
		}

		public static bool IsInLobbyDisplay(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<LobbyDisplaySlot>.Enumerator enumerator = self.LobbyDisplayList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0087:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							}
							if (enumerator.Current.IP == ip)
							{
								num = 2;
								continue;
							}
							goto IL_0087;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public static cfg.ip_character.CCharacterPersonalStory GetActiveStoryAvatar(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			if (self != null)
			{
				int num = 3;
				object obj = default;
				IPCharacterData iPCharacterData = default;
				object obj3 = default;
				CharacterComponent characterComponent = default;
				cfg.ip_character.CCharacterPersonalStory current2 = default;
				PersonalStoryItemData current = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 2:
						if (obj == null)
						{
							return null;
						}
						num = 1;
						break;
					case 5:
						iPCharacterData = (IPCharacterData)obj3;
						obj = iPCharacterData?.PersonalStoryList;
						num = 2;
						break;
					default:
					{
						CharacterComponent characterComponent2 = ((Entity)(self)).CharacterComp();
						if (characterComponent2 == null)
						{
							characterComponent = characterComponent2;
							num = 0;
						}
						else
						{
							characterComponent = characterComponent2;
							num = 4;
						}
						break;
					}
					case 0:
						obj2 = null;
						goto IL_009f;
					case 4:
						obj2 = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)ip));
						goto IL_009f;
					case 1:
						{
							List<cfg.ip_character.CCharacterPersonalStory>.Enumerator enumerator = ((cfg.ip_character.TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).DataList.GetEnumerator();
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
											switch (num)
											{
											case 3:
												if (((cfg.ip_character.CCharacterPersonalStory)(current2)).IPID == ip)
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												if (((cfg.ip_character.CCharacterPersonalStory)(current2)).AvatarPerformID > 0)
												{
													num = 1;
													continue;
												}
												break;
											default:
												current2 = enumerator.Current;
												if (current2 != null)
												{
													num = 3;
													continue;
												}
												break;
											case 1:
											{
												List<PersonalStoryItemData>.Enumerator enumerator2 = iPCharacterData.PersonalStoryList.GetEnumerator();
												try
												{
													while (true)
													{
														IL_01c6:
														num = 4;
														while (true)
														{
															switch (num)
															{
															case 4:
																if (enumerator2.MoveNext())
																{
																	num = 0;
																	continue;
																}
																goto end_IL_017f;
															case 3:
																if (current.StoryId == ((cfg.ip_character.CCharacterPersonalStory)(current2)).StoryID)
																{
																	num = 2;
																	continue;
																}
																break;
															case 1:
																return current2;
															case 2:
																if (current.Status == (EnumVtuberPersonalStoryType)(1))
																{
																	num = 1;
																	continue;
																}
																goto end_IL_017f;
															default:
																current = enumerator2.Current;
																if (current != null)
																{
																	num = 3;
																	continue;
																}
																break;
															}
															goto IL_01c6;
															continue;
															end_IL_017f:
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
						IL_009f:
						obj3 = obj2;
						num = 5;
						break;
					}
				}
			}
			return null;
		}

		public static cfg.ip_character.CCharacterPersonalStory GetUnwatchedStoryAvatar(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip, int storyID)
		{
			if (self != null)
			{
				int num = 9;
				CharacterComponent characterComponent = default;
				cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
				IPCharacterData iPCharacterData = default;
				object obj2 = default;
				object obj3 = default;
				object result = default;
				PersonalStoryItemData current = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 2:
					{
						CharacterComponent characterComponent2 = ((Entity)(self)).CharacterComp();
						if (characterComponent2 == null)
						{
							characterComponent = characterComponent2;
							num = 0;
						}
						else
						{
							characterComponent = characterComponent2;
							num = 3;
						}
						continue;
					}
					case 7:
						cCharacterPersonalStory = DormitoryComponentSystem.FindPersonalStoryByStoryID((storyID));
						if (cCharacterPersonalStory != null)
						{
							num = 4;
							continue;
						}
						goto IL_0113;
					case 5:
						iPCharacterData = (IPCharacterData)obj2;
						obj3 = iPCharacterData?.PersonalStoryList;
						num = 1;
						continue;
					case 6:
						if (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).AvatarPerformID > 0)
						{
							num = 2;
							continue;
						}
						goto IL_0113;
					case 1:
						if (obj3 != null)
						{
							num = 8;
							continue;
						}
						return null;
					case 0:
						obj = null;
						goto IL_0150;
					case 4:
						if (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).IPID == ip)
						{
							num = 6;
							continue;
						}
						goto IL_0113;
					case 3:
						obj = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)ip));
						goto IL_0150;
					case 8:
						{
							List<PersonalStoryItemData>.Enumerator enumerator = iPCharacterData.PersonalStoryList.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0205:
									num = 3;
									while (true)
									{
										switch (num)
										{
										case 3:
											if (!enumerator.MoveNext())
											{
												goto end_IL_0181;
											}
											num = 2;
											continue;
										case 1:
											return (cfg.ip_character.CCharacterPersonalStory)result;
										case 4:
											result = ((current.Status != (EnumVtuberPersonalStoryType)(1)) ? null : cCharacterPersonalStory);
											num = 1;
											continue;
										case 0:
											if (current.StoryId == storyID)
											{
												num = 4;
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
										goto IL_0205;
										continue;
										end_IL_0181:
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
						IL_0150:
						obj2 = obj;
						num = 5;
						continue;
						IL_0113:
						return null;
					}
					if (storyID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					num = 7;
				}
			}
			return null;
		}

		public static cfg.ip_character.CCharacterPersonalStory FindPersonalStoryByStoryID(int storyID)
		{
			switch (0)
			{
			default:
			{
				List<cfg.ip_character.CCharacterPersonalStory>.Enumerator enumerator = ((cfg.ip_character.TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).DataList.GetEnumerator();
				try
				{
					cfg.ip_character.CCharacterPersonalStory current = default;
					while (true)
					{
						IL_0066:
						int num = 0;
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
							case 1:
								if (((cfg.ip_character.CCharacterPersonalStory)(current)).StoryID == storyID)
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
								goto end_IL_0046;
							case 2:
								return current;
							}
							goto IL_0066;
							continue;
							end_IL_0046:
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

		public static void SetPendingLobbyDisplayRequest(this DormitoryComponent self, LobbyDisplayRequest request)
		{
			self.PendingLobbyDisplayRequest = request;
		}

		public static LobbyDisplayRequest ConsumePendingLobbyDisplayRequest(this DormitoryComponent self)
		{
			LobbyDisplayRequest pendingLobbyDisplayRequest = self.PendingLobbyDisplayRequest;
			self.PendingLobbyDisplayRequest = null;
			return pendingLobbyDisplayRequest;
		}

		public unsafe static CMainActivityPerformance PickActivityPerformance(this DormitoryComponent self, HashSet<cfg.ip_character.IPCharacterEnum> excludeIPs = null)
		{
			int num = 1;
			TbMainActivityPerformance tbMainActivityPerformance = default;
			List<CMainActivityPerformance> list = default;
			CMainActivityPerformance current = default;
			List<CMainActivityPerformance> list2 = default;
			Comparison<CMainActivityPerformance> comparison = default;
			Dictionary<int, bool> dictionary = default;
			List<CMainActivityPerformance> list3 = default;
			int num2 = default;
			int num3 = default;
			CMainActivityPerformance current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					tbMainActivityPerformance = ((Tables)(CfgManager.tables)).TbMainActivityPerformance;
					if (tbMainActivityPerformance != null)
					{
						num = 2;
						break;
					}
					goto IL_0025;
				case 2:
					if (((TbMainActivityPerformance)(tbMainActivityPerformance)).DataList.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_0025;
				case 0:
					{
						PooledObject<List<CMainActivityPerformance>> pooledObject = ListPool<CMainActivityPerformance>.Get(out *(List<CMainActivityPerformance>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								List<CMainActivityPerformance>.Enumerator enumerator = ((TbMainActivityPerformance)(tbMainActivityPerformance)).DataList.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00db:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator.MoveNext())
												{
													goto end_IL_00ac;
												}
												num = 2;
												continue;
											default:
												current = enumerator.Current;
												if (current != null)
												{
													num = 0;
													continue;
												}
												break;
											case 0:
												list.Add(current);
												break;
											}
											goto IL_00db;
											continue;
											end_IL_00ac:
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
								num = 4;
								while (true)
								{
									List<CMainActivityPerformance> list4;
									Comparison<CMainActivityPerformance> comparison2;
									switch (num)
									{
									case 1:
										list4 = list2;
										comparison2 = (<>c.<>9__33_0 = (CMainActivityPerformance a, CMainActivityPerformance b) => ((CMainActivityPerformance)(b)).Priority.CompareTo(((CMainActivityPerformance)(a)).Priority));
										goto IL_01b8;
									default:
										num = ((list.Count != 0) ? 0 : 3);
										break;
									case 3:
										return null;
									case 0:
										list4 = list;
										comparison2 = <>c.<>9__33_0;
										if (comparison2 == null)
										{
											comparison = comparison2;
											list2 = list4;
											num = 1;
											break;
										}
										goto IL_01b8;
									case 2:
										{
											list2.Sort(comparison);
											PooledObject<Dictionary<int, bool>> pooledObject2 = DictionaryPool<int, bool>.Get(out *(Dictionary<int, bool>*)((UIntPtr)(&dictionary)));
											try
											{
												switch (0)
												{
												default:
												{
													PooledObject<List<CMainActivityPerformance>> pooledObject3 = ListPool<CMainActivityPerformance>.Get(out *(List<CMainActivityPerformance>*)((UIntPtr)(&list3)));
													try
													{
														num = 2;
														while (true)
														{
															switch (num)
															{
															case 5:
																list3.Add(list[num2]);
																num2 += 1;
																goto IL_0267;
															case 1:
																if (num2 < list.Count)
																{
																	num = 4;
																	continue;
																}
																goto IL_0270;
															case 3:
																num3 = ((CMainActivityPerformance)(list[num2])).Priority;
																list3.Clear();
																goto IL_0267;
															default:
																num2 = 0;
																break;
															case 4:
																if (((CMainActivityPerformance)(list[num2])).Priority == num3)
																{
																	num = 5;
																	continue;
																}
																goto IL_0270;
															case 0:
																{
																	DormitoryComponentSystem.Shuffle<CMainActivityPerformance>((List<CMainActivityPerformance>)(list3));
																	enumerator = list3.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_039c:
																			num = 3;
																			while (true)
																			{
																				bool value;
																				switch (num)
																				{
																				case 4:
																					if (((HashSet<cfg.ip_character.IPCharacterEnum>)(excludeIPs)).Contains((cfg.ip_character.IPCharacterEnum)((int)((CMainActivityPerformance)(current2)).IPID)))
																					{
																						break;
																					}
																					goto IL_0379;
																				default:
																					current2 = enumerator.Current;
																					if (!dictionary.TryGetValue(((CMainActivityPerformance)(current2)).ActID, out value))
																					{
																						num = 1;
																						continue;
																					}
																					goto IL_03b9;
																				case 3:
																					if (enumerator.MoveNext())
																					{
																						num = 6;
																						continue;
																					}
																					goto end_IL_0305;
																				case 5:
																					if (DormitoryComponentSystem.CheckActivityPerformanceJudges((DormitoryComponent)(self), (CMainActivityPerformance)(current2)))
																					{
																						num = 0;
																						continue;
																					}
																					break;
																				case 2:
																					if (!DormitoryComponentSystem.IsActivityPerformanceCompleted((DormitoryComponent)(self), (CMainActivityPerformance)(current2)))
																					{
																						num = 5;
																						continue;
																					}
																					break;
																				case 0:
																					Log.Info((string)(ZString.Format((string)("[Dorm] 命中活动表演 ID:{0} ActID:{1} IP:{2} Priority:{3} Spot:{4}"), (((CMainActivityPerformance)(current2)).ID), (((CMainActivityPerformance)(current2)).ActID), (cfg.ip_character.IPCharacterEnum)((int)((CMainActivityPerformance)(current2)).IPID), (((CMainActivityPerformance)(current2)).Priority), (DormitoryComponentSystem.GetActivityPerformanceSpotId((CMainActivityPerformance)(current2))))));
																					return current2;
																				case 1:
																					{
																						value = DormitoryComponentSystem.IsActivityInPeriod((DormitoryComponent)(self), (((CMainActivityPerformance)(current2)).ActID));
																						dictionary[((CMainActivityPerformance)(current2)).ActID] = value;
																						goto IL_03b9;
																					}
																					IL_0379:
																					num = 2;
																					continue;
																					IL_03b9:
																					if (!value)
																					{
																						break;
																					}
																					if (excludeIPs != null)
																					{
																						num = 4;
																						continue;
																					}
																					goto IL_0379;
																				}
																				goto IL_039c;
																				continue;
																				end_IL_0305:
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
																IL_0267:
																num = 1;
																continue;
																IL_0270:
																num = 0;
																continue;
															}
															num = 0;
															while (true)
															{
																switch (num)
																{
																case 1:
																	return null;
																}
																if (num2 < list.Count)
																{
																	break;
																}
																num = 1;
															}
															num = 3;
														}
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
										IL_01b8:
										comparison = comparison2;
										list2 = list4;
										num = 2;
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
					IL_0025:
					return null;
				}
			}
		}

		private static int GetActivityPerformanceSpotId(CMainActivityPerformance perform)
		{
			int num = 7;
			CStoryAvatarPerformance cStoryAvatarPerformance2 = default;
			CPerformance cPerformance = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CStoryAvatarPerformance)(cStoryAvatarPerformance2)).SpotId;
				default:
					num = ((((CMainActivityPerformance)(perform)).PerformanceID > 0) ? 4 : 3);
					break;
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((CPerformance)(cPerformance)).SpotId;
				case 8:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
				{
					CPerformance cPerformance2 = ((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((((CMainActivityPerformance)(perform)).PerformanceID));
					if (cPerformance2 == null)
					{
						cPerformance = cPerformance2;
						num = 5;
					}
					else
					{
						cPerformance = cPerformance2;
						num = 2;
					}
					break;
				}
				case 3:
					num = ((((CMainActivityPerformance)(perform)).AvatarPerformLogicID > 0) ? 0 : 6);
					break;
				case 0:
				{
					CStoryAvatarPerformance cStoryAvatarPerformance = ((TbStoryAvatarPerformance)(((Tables)(CfgManager.tables)).TbStoryAvatarPerformance)).GetOrDefault((((CMainActivityPerformance)(perform)).AvatarPerformLogicID));
					if (cStoryAvatarPerformance == null)
					{
						cStoryAvatarPerformance2 = cStoryAvatarPerformance;
						num = 8;
					}
					else
					{
						cStoryAvatarPerformance2 = cStoryAvatarPerformance;
						num = 1;
					}
					break;
				}
				case 6:
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		private static bool IsActivityInPeriod(this DormitoryComponent self, int actId)
		{
			int num = 9;
			object obj2 = default;
			ActivityData activityData = default;
			object obj3 = default;
			ActivityCenterComponent activityCenterComponent2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 12:
					num = ((((Entity)(self)).ActivityCenterComp() != null) ? 2 : 1);
					break;
				case 7:
					if (obj2 != null)
					{
						num = 15;
						break;
					}
					goto IL_0116;
				case 3:
					if (!DormitoryComponentSystem.IsActivityCenterUnlocked((DormitoryComponent)(self)))
					{
						num = 8;
						break;
					}
					goto IL_0141;
				default:
					num = ((actId > 0) ? 12 : 13);
					break;
				case 6:
					activityData = (ActivityData)obj3;
					obj2 = activityData?.Cfg;
					num = 7;
					break;
				case 4:
					if (!activityData.IsOperable)
					{
						goto IL_0116;
					}
					num = 11;
					break;
				case 0:
					obj = null;
					goto IL_01da;
				case 15:
					if (activityData.IsServerVisible)
					{
						num = 4;
						break;
					}
					goto IL_0116;
				case 11:
					if (((CActConfig)(activityData.Cfg)).Type == (EActType)6)
					{
						num = 3;
						break;
					}
					goto IL_0141;
				case 13:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					obj = ((ActivityCenterComponent)(activityCenterComponent2)).GetActivity((actId));
					goto IL_01da;
				case 2:
				{
					ActivityCenterComponent activityCenterComponent = ((Entity)(self)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 0;
					}
					else
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 5;
					}
					break;
				}
				case 8:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					{
						return ActivityStatusChecker.IsInShowTime((CActConfig)(activityData.Cfg));
					}
					IL_0141:
					num = 10;
					break;
					IL_01da:
					obj3 = obj;
					num = 6;
					break;
					IL_0116:
					num = 14;
					break;
				}
			}
		}

		private static bool IsActivityCenterUnlocked(this DormitoryComponent self)
		{
			int num = 4;
			Scene scene = default;
			FunctionUnlockComponent functionUnlockComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_0096;
				case 1:
					obj2 = ((Entity)(scene)).FunctionUnlockComp();
					goto IL_0096;
				case 0:
					functionUnlockComponent = (FunctionUnlockComponent)obj;
					num = ((functionUnlockComponent != null) ? 5 : 3);
					continue;
				case 5:
					return ((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(0x7FE0CA88 ^ 2145438343));
				case 3:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0096:
					obj = obj2;
					num = 0;
					continue;
				}
				Scene scene2 = ((Entity)(self)).ClientScene();
				if (scene2 == null)
				{
					scene = scene2;
					num = 2;
				}
				else
				{
					scene = scene2;
					num = 1;
				}
			}
		}

		private static bool CheckActivityPerformanceJudges(this DormitoryComponent self, CMainActivityPerformance perform)
		{
			int num = 1;
			PlayerComponent playerComponent2 = default;
			Scene scene = default;
			object obj4 = default;
			cfg.ip_character.IPCharacterEnum valueOrDefault = default;
			ActivityData activityData2 = default;
			ActivityCenterComponent activityCenterComponent2 = default;
			cfg.ip_character.IPCharacterEnum? iPCharacterEnum2 = default;
			object obj3 = default;
			int num2 = default;
			while (true)
			{
				cfg.ip_character.IPCharacterEnum? iPCharacterEnum3;
				int num3;
				object obj;
				switch (num)
				{
				case 5:
					num = ((((CMainActivityPerformance)(perform)).JudgeList != null) ? 10 : 2);
					break;
				case 11:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 3:
					iPCharacterEnum3 = ((PlayerComponent)(playerComponent2)).GetStreamerOwnerIP();
					goto IL_0238;
				case 15:
				{
					PlayerComponent playerComponent = ((Entity)(scene)).PlayerComp();
					if (playerComponent == null)
					{
						playerComponent2 = playerComponent;
						num = 19;
					}
					else
					{
						playerComponent2 = playerComponent;
						num = 3;
					}
					break;
				}
				case 13:
					num3 = ((((CActConfig)(obj4)).Type == (EActType)6) ? 1 : 0);
					goto IL_02a8;
				case 14:
					num3 = 0;
					goto IL_02a8;
				case 16:
					if (((CMainActivityPerformance)(perform)).IPID != valueOrDefault)
					{
						num = 11;
						break;
					}
					goto IL_00de;
				case 17:
					obj = activityData2.Cfg;
					goto IL_027e;
				case 8:
				{
					ActivityData activityData = ((ActivityCenterComponent)(activityCenterComponent2)).GetActivity((((CMainActivityPerformance)(perform)).ActID));
					if (activityData == null)
					{
						activityData2 = activityData;
						num = 6;
					}
					else
					{
						activityData2 = activityData;
						num = 17;
					}
					break;
				}
				case 19:
					iPCharacterEnum3 = null;
					goto IL_0238;
				default:
				{
					Scene scene2 = ((Entity)(self)).ClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 7;
					}
					else
					{
						scene = scene2;
						num = 15;
					}
					break;
				}
				case 7:
					iPCharacterEnum3 = null;
					goto IL_0238;
				case 4:
				{
					ActivityCenterComponent activityCenterComponent = ((Entity)(self)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 12;
					}
					else
					{
						activityCenterComponent2 = activityCenterComponent;
						num = 8;
					}
					break;
				}
				case 6:
					obj = null;
					goto IL_027e;
				case 18:
				{
					cfg.ip_character.IPCharacterEnum? iPCharacterEnum = iPCharacterEnum2;
					valueOrDefault = iPCharacterEnum.GetValueOrDefault();
					if (valueOrDefault != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 4;
						break;
					}
					goto IL_00de;
				}
				case 9:
				{
					object obj2 = obj3;
					if (obj2 == null)
					{
						obj4 = obj2;
						num = 14;
					}
					else
					{
						obj4 = obj2;
						num = 13;
					}
					break;
				}
				case 0:
					if (num2 != 0)
					{
						num = 16;
						break;
					}
					goto IL_00de;
				case 12:
					obj = null;
					goto IL_027e;
				case 10:
					{
						List<CMainPerformJudgeBaseItem>.Enumerator enumerator = ((CMainActivityPerformance)(perform)).JudgeList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0335:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_02d0;
									}
									CMainPerformJudgeBaseItem current = enumerator.Current;
									if (!DormitoryComponentSystem.CheckActivityPerformanceJudge((DormitoryComponent)(self), (CMainActivityPerformance)(perform), (CMainPerformJudgeBaseItem)(current)))
									{
										num = 0;
										continue;
									}
									goto IL_0335;
									continue;
									end_IL_02d0:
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
							_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
						};
					}
					IL_00de:
					num = 5;
					break;
					IL_02a8:
					num2 = num3;
					num = 0;
					break;
					IL_0238:
					iPCharacterEnum2 = iPCharacterEnum3;
					num = 18;
					break;
					IL_027e:
					obj3 = obj;
					num = 9;
					break;
				}
			}
		}

		private static bool CheckActivityPerformanceJudge(this DormitoryComponent self, CMainActivityPerformance perform, CMainPerformJudgeBaseItem judge)
		{
			int num = ((judge != null) ? 4 : 3);
			cfg.ip_character.IPCharacterEnum? iPCharacterEnum3 = default;
			CFunsCardJudge cFunsCardJudge = default;
			CIpUnlockJudge cIpUnlockJudge = default;
			Scene scene2 = default;
			PlayerComponent playerComponent = default;
			CharacterComponent characterComponent2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				cfg.ip_character.IPCharacterEnum? iPCharacterEnum;
				switch (num)
				{
				case 8:
					return (DormitoryComponentSystem.IsAnyActivityPerformanceCompleted((DormitoryComponent)(self), (((CMainActivityPerformance)(perform)).ActID)) ? 1 : 0) == 0;
				case 9:
					num = ((!(judge is CCurActNoneComplete)) ? 10 : 8);
					break;
				case 16:
					obj2 = null;
					goto IL_021b;
				case 17:
				{
					cfg.ip_character.IPCharacterEnum? iPCharacterEnum2 = iPCharacterEnum3;
					num = ((iPCharacterEnum2.GetValueOrDefault() != cfg.ip_character.IPCharacterEnum.None) ? 11 : 15);
					break;
				}
				case 5:
					cFunsCardJudge = judge as CFunsCardJudge;
					num = ((cFunsCardJudge == null) ? 9 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 15:
					return DormitoryComponentSystem.GetWearingMedalIP((DormitoryComponent)(self)) == ((CFunsCardJudge)(cFunsCardJudge)).IPID;
				default:
					cIpUnlockJudge = judge as CIpUnlockJudge;
					num = ((cIpUnlockJudge == null) ? 5 : 14);
					break;
				case 2:
					iPCharacterEnum = null;
					goto IL_025c;
				case 6:
				{
					PlayerComponent playerComponent2 = ((Entity)(scene2)).PlayerComp();
					if (playerComponent2 == null)
					{
						playerComponent = playerComponent2;
						num = 2;
					}
					else
					{
						playerComponent = playerComponent2;
						num = 13;
					}
					break;
				}
				case 7:
					iPCharacterEnum = null;
					goto IL_025c;
				case 13:
					iPCharacterEnum = ((PlayerComponent)(playerComponent)).GetStreamerOwnerIP();
					goto IL_025c;
				case 12:
					obj2 = ((CharacterComponent)(characterComponent2)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)((CIpUnlockJudge)(cIpUnlockJudge)).IPID));
					goto IL_021b;
				case 11:
					return (byte)(1) != 0;
				case 14:
				{
					CharacterComponent characterComponent = ((Entity)(self)).CharacterComp();
					if (characterComponent == null)
					{
						characterComponent2 = characterComponent;
						num = 16;
					}
					else
					{
						characterComponent2 = characterComponent;
						num = 12;
					}
					break;
				}
				case 1:
					return obj != null;
				case 0:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 7;
					}
					else
					{
						scene2 = scene;
						num = 6;
					}
					break;
				}
				case 10:
					{
						Log.LogError((string)(ZString.Format((string)("[Dorm] 未支持的活动表演判断条件 {0}，活动表演 ID:{1}"), (string)(judge.GetType().Name), (((CMainActivityPerformance)(perform)).ID))));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_021b:
					obj = obj2;
					num = 1;
					break;
					IL_025c:
					iPCharacterEnum3 = iPCharacterEnum;
					num = 17;
					break;
				}
			}
		}

		private static cfg.ip_character.IPCharacterEnum GetWearingMedalIP(this DormitoryComponent self)
		{
			int num = 3;
			PlayerComponent playerComponent = default;
			MyIdolComponent myIdolComponent = default;
			Scene scene2 = default;
			cfg.ip_character.IPCharacterEnum? iPCharacterEnum2 = default;
			List<FollowIdolData> list = default;
			object obj = default;
			FollowIdolData current = default;
			while (true)
			{
				cfg.ip_character.IPCharacterEnum? iPCharacterEnum;
				object obj2;
				switch (num)
				{
				case 1:
					iPCharacterEnum = ((PlayerComponent)(playerComponent)).GetStreamerOwnerIP();
					goto IL_0151;
				case 4:
				{
					MyIdolComponent myIdolComponent2 = ((Entity)(self)).MyIdolComp();
					if (myIdolComponent2 == null)
					{
						myIdolComponent = myIdolComponent2;
						num = 2;
					}
					else
					{
						myIdolComponent = myIdolComponent2;
						num = 9;
					}
					break;
				}
				case 9:
					obj2 = ((MyIdolComponent)(myIdolComponent)).GetFollowIdols();
					goto IL_017b;
				case 5:
					iPCharacterEnum = null;
					goto IL_0151;
				default:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 10;
					}
					else
					{
						scene2 = scene;
						num = 0;
					}
					break;
				}
				case 2:
					obj2 = null;
					goto IL_017b;
				case 7:
					return (cfg.ip_character.IPCharacterEnum)(0);
				case 0:
				{
					PlayerComponent playerComponent2 = ((Entity)(scene2)).PlayerComp();
					if (playerComponent2 == null)
					{
						playerComponent = playerComponent2;
						num = 5;
					}
					else
					{
						playerComponent = playerComponent2;
						num = 1;
					}
					break;
				}
				case 6:
				{
					cfg.ip_character.IPCharacterEnum? iPCharacterEnum3 = iPCharacterEnum2;
					cfg.ip_character.IPCharacterEnum valueOrDefault = iPCharacterEnum3.GetValueOrDefault();
					if (valueOrDefault == cfg.ip_character.IPCharacterEnum.None)
					{
						num = 4;
						break;
					}
					return valueOrDefault;
				}
				case 11:
					list = (List<FollowIdolData>)obj;
					num = ((list == null) ? 7 : 8);
					break;
				case 10:
					iPCharacterEnum = null;
					goto IL_0151;
				case 8:
					{
						List<FollowIdolData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0202:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 0:
										return current.CharacterIP;
									case 2:
										if (current.IsWearingMedal)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 2;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_0199;
									}
									goto IL_0202;
									continue;
									end_IL_0199:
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
							_ => (cfg.ip_character.IPCharacterEnum)(0), 
						};
					}
					IL_0151:
					iPCharacterEnum2 = iPCharacterEnum;
					num = 6;
					break;
					IL_017b:
					obj = obj2;
					num = 11;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<RequestActivityPerformanceFlags>d__40))]
		public unsafe static ETTask RequestActivityPerformanceFlags(this DormitoryComponent self)
		{
			<RequestActivityPerformanceFlags>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<RequestActivityPerformanceFlags>d__40*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsActivityPerformanceCompleted(this DormitoryComponent self, CMainActivityPerformance perform)
		{
			int num = 2;
			LobbyComponent lobbyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((LobbyComponent)(lobbyComponent)).IsActivityPerformancePlayed((CMainActivityPerformance)(perform));
				case 0:
					return (byte)(0) != 0;
				}
				lobbyComponent = ((Entity)(self)).LobbyComp();
				num = ((lobbyComponent == null) ? 0 : 1);
			}
		}

		private static bool IsAnyActivityPerformanceCompleted(this DormitoryComponent self, int actId)
		{
			switch (0)
			{
			default:
			{
				List<CMainActivityPerformance>.Enumerator enumerator = ((TbMainActivityPerformance)(((Tables)(CfgManager.tables)).TbMainActivityPerformance)).DataList.GetEnumerator();
				try
				{
					CMainActivityPerformance current = default;
					while (true)
					{
						IL_0062:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 3:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 4:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0046;
								}
								num = 1;
								continue;
							case 0:
								if (DormitoryComponentSystem.IsActivityPerformanceCompleted((DormitoryComponent)(self), (CMainActivityPerformance)(current)))
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (((CMainActivityPerformance)(current)).ActID == actId)
								{
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0062;
							continue;
							end_IL_0046:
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

		public unsafe static IReadOnlyList<LobbyDisplaySlot> ComputeLobbyDisplayList(this DormitoryComponent self, IReadOnlyList<int> lastUsedIpIds, Func<cfg.ip_character.IPCharacterEnum, bool> hasLobbyPerformance, LobbyDisplayRequest request = null)
		{
			switch (0)
			{
			default:
			{
				<>c__DisplayClass43_0 obj = default;
				obj.hasLobbyPerformance = hasLobbyPerformance;
				obj.self = self;
				obj.self.LobbyDisplayList.Clear();
				PooledObject<HashSet<cfg.ip_character.IPCharacterEnum>> pooledObject = HashSetPool<cfg.ip_character.IPCharacterEnum>.Get(out *(HashSet<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&obj.occupied)));
				try
				{
					switch (0)
					{
					default:
					{
						obj.hasStoryAvatar = (byte)(0) != 0;
						PooledObject<HashSet<cfg.ip_character.IPCharacterEnum>> pooledObject2 = HashSetPool<cfg.ip_character.IPCharacterEnum>.Get(out *(HashSet<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&obj.repelIdleIPs)));
						try
						{
							switch (0)
							{
							default:
							{
								HashSet<cfg.ip_character.IPCharacterEnum> hashSet = default;
								PooledObject<HashSet<cfg.ip_character.IPCharacterEnum>> pooledObject3 = HashSetPool<cfg.ip_character.IPCharacterEnum>.Get(out *(HashSet<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&hashSet)));
								try
								{
									switch (0)
									{
									default:
									{
										HashSet<int> hashSet2 = default;
										PooledObject<HashSet<int>> pooledObject4 = HashSetPool<int>.Get(out *(HashSet<int>*)((UIntPtr)(&hashSet2)));
										try
										{
											object obj2 = request?.Entries;
											int num = 1;
											LobbyDisplayEntry current = default;
											int num3 = default;
											LobbyDisplayKind kind = default;
											object obj4 = default;
											CharacterComponent characterComponent2 = default;
											while (true)
											{
												switch (num)
												{
												default:
													if (obj2 != null)
													{
														goto IL_010c;
													}
													break;
												case 0:
												{
													List<LobbyDisplayEntry>.Enumerator enumerator = request.Entries.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0319:
															num = 11;
															while (true)
															{
																object obj3;
																int num2;
																switch (num)
																{
																case 4:
																	{
																		static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																				{
																					int num = 1;
																					while (true)
																					{
																						switch (num)
																						{
																						default:
																							reference.self.LobbyDisplayList.Add(slot);
																							((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																							if (slot.Kind != (LobbyDisplayKind)(1))
																							{
																								return;
																							}
																							break;
																						case 0:
																							reference.hasStoryAvatar = (byte)(1) != 0;
																							return;
																						}
																						num = 0;
																					}
																				}
																		Add((new LobbyDisplaySlot(current.IP, (LobbyDisplayPriority)ExprUtility.Multiply((-1691519837), (0)), (LobbyDisplayKind)(1), ExprUtility.Multiply((-1691519837), (0)), current.StoryID, 0)), ref obj);
																	}
																	break;
																case 3:
																	num = ((current.PerformID <= 0) ? 12 : 8);
																	continue;
																case 10:
																	num = ((num3 == 0) ? 0 : 1);
																	continue;
																case 21:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 不支持指定的大厅表演类型，忽略 IP:{0} Kind:{1}"), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (LobbyDisplayKind)((int)current.Kind))));
																	break;
																case 19:
																	kind = current.Kind;
																	num = ((kind != LobbyDisplayKind.Normal) ? 23 : 15);
																	continue;
																case 20:
																	num = ((obj4 != null) ? 19 : 18);
																	continue;
																case 24:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 指定大厅表演超过 {0} 项，忽略 IP:{1} Kind:{2}"), (3), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (LobbyDisplayKind)((int)current.Kind))));
																	break;
																default:
																	current = enumerator.Current;
																	num = ((obj.self.LobbyDisplayList.Count < 3) ? 22 : 24);
																	continue;
																case 17:
																	obj3 = null;
																	goto IL_0657;
																case 9:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 指定大厅表演重复指定常规表演，忽略 IP:{0}"), (cfg.ip_character.IPCharacterEnum)((int)current.IP))));
																	break;
																case 18:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 指定大厅表演的角色未解锁，忽略 IP:{0} Kind:{1}"), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (LobbyDisplayKind)((int)current.Kind))));
																	break;
																case 12:
																	num = ((obj.hasLobbyPerformance != null) ? 14 : 7);
																	continue;
																case 14:
																	num2 = (((obj.hasLobbyPerformance(current.IP) ? 1 : 0) == 0) ? 1 : 0);
																	goto IL_0665;
																case 1:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 指定大厅常规表演无可用配置，忽略 IP:{0} PerformID:{1}"), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (current.PerformID))));
																	break;
																case 13:
																	obj3 = ((CharacterComponent)(characterComponent2)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)current.IP));
																	goto IL_0657;
																case 25:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 指定的剧情替代物不可用（非该角色/无替代物配置/非已解锁未观看），忽略 IP:{0} StoryID:{1}"), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (current.StoryID))));
																	break;
																case 2:
																	Log.LogError((string)(ZString.Format((string)("[Dorm] 剧情替代物最多一个，忽略 IP:{0} StoryID:{1}"), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (current.StoryID))));
																	break;
																case 0:
																	{
																		static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																				{
																					int num = 1;
																					while (true)
																					{
																						switch (num)
																						{
																						default:
																							reference.self.LobbyDisplayList.Add(slot);
																							((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																							if (slot.Kind != (LobbyDisplayKind)(1))
																							{
																								return;
																							}
																							break;
																						case 0:
																							reference.hasStoryAvatar = (byte)(1) != 0;
																							return;
																						}
																						num = 0;
																					}
																				}
																		Add((new LobbyDisplaySlot(current.IP, (LobbyDisplayPriority)ExprUtility.Multiply((-1691519837), (0)), (LobbyDisplayKind)(0), current.PerformID, ExprUtility.Multiply((-1691519837), (0)), 0)), ref obj);
																	}
																	break;
																case 6:
																	num = ((!obj.hasStoryAvatar) ? 16 : 2);
																	continue;
																case 7:
																	num2 = 0;
																	goto IL_0665;
																case 16:
																	num = ((((DormitoryComponent)(obj.self)).GetUnwatchedStoryAvatar((cfg.ip_character.IPCharacterEnum)((int)current.IP), (current.StoryID)) == null) ? 25 : 4);
																	continue;
																case 22:
																{
																	CharacterComponent characterComponent = ((Entity)(obj.self)).CharacterComp();
																	if (characterComponent == null)
																	{
																		characterComponent2 = characterComponent;
																		num = 17;
																	}
																	else
																	{
																		characterComponent2 = characterComponent;
																		num = 13;
																	}
																	continue;
																}
																case 23:
																	num = ((kind == (LobbyDisplayKind)(1)) ? 6 : 21);
																	continue;
																case 8:
																	num2 = ((((TbPerformance)(((Tables)(CfgManager.tables)).TbPerformance)).GetOrDefault((current.PerformID)) == null) ? 1 : 0);
																	goto IL_0665;
																case 11:
																	if (enumerator.MoveNext())
																	{
																		num = 5;
																		continue;
																	}
																	goto end_IL_0145;
																case 15:
																	{
																		num = ((!HasNormalSlot((cfg.ip_character.IPCharacterEnum)((int)current.IP), ref *(DormitoryComponentSystem.<>c__DisplayClass43_0*)((UIntPtr)(&obj)))) ? 3 : 9);
																		continue;
																	}
																	IL_0657:
																	obj4 = obj3;
																	num = 20;
																	continue;
																	IL_0665:
																	num3 = num2;
																	num = 10;
																	continue;
																}
																goto IL_0319;
																continue;
																end_IL_0145:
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
												IL_010c:
												num = 0;
											}
											num = 17;
											CMainActivityPerformance cMainActivityPerformance = default;
											object obj5 = default;
											DormitoryCharacterData dormitoryCharacterData = default;
											int num7 = default;
											bool flag = default;
											List<(cfg.ip_character.IPCharacterEnum, int)> list = default;
											List<(cfg.ip_character.IPCharacterEnum, int)> list2 = default;
											cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
											IPCharacterData current2 = default;
											int num4 = default;
											int num5 = default;
											CStoryAvatarPerformance cStoryAvatarPerformance2 = default;
											List<(cfg.ip_character.IPCharacterEnum, int)> list3 = default;
											List<(cfg.ip_character.IPCharacterEnum, int)> list4 = default;
											while (true)
											{
												switch (num)
												{
												case 13:
													cMainActivityPerformance = ((DormitoryComponent)(obj.self)).PickActivityPerformance((HashSet<cfg.ip_character.IPCharacterEnum>)(obj.occupied));
													if (cMainActivityPerformance != null)
													{
														num = 8;
														continue;
													}
													goto IL_0764;
												case 12:
													if (obj5 != null)
													{
														num = 5;
														continue;
													}
													goto IL_09e1;
												case 7:
													Log.Info((string)(ZString.Format((string)("[Dorm] 大厅名单已满，大厅直播角色 {0} 不上大厅"), (cfg.ip_character.IPCharacterEnum)((int)obj.self.LobbyLiveCharacterIP))));
													goto IL_09e1;
												case 20:
													if (((CMainActivityPerformance)(cMainActivityPerformance)).RepelPersonalPerform)
													{
														num = 22;
														continue;
													}
													goto IL_07ed;
												case 15:
													if (((CMainActivityPerformance)(cMainActivityPerformance)).RepelIdlePerform)
													{
														num = 21;
														continue;
													}
													goto IL_09c9;
												case 5:
													if (dormitoryCharacterData.BehaviorState.behaviorType == (BehaviorType)ExprUtility.Xor((-2097817526), (-2097817525)))
													{
														num = 1;
														continue;
													}
													goto IL_09e1;
												case 18:
													if (!obj.hasStoryAvatar)
													{
														num = 4;
														continue;
													}
													break;
												case 21:
													((HashSet<cfg.ip_character.IPCharacterEnum>)(obj.repelIdleIPs)).Add((cfg.ip_character.IPCharacterEnum)((int)((CMainActivityPerformance)(cMainActivityPerformance)).IPID));
													goto IL_09c9;
												case 0:
													if (obj.self.LobbyDisplayList.Count < 3)
													{
														num = 13;
														continue;
													}
													goto IL_0764;
												case 10:
													if (((CMainActivityPerformance)(cMainActivityPerformance)).RepelPersonalPerform)
													{
														goto IL_0737;
													}
													goto IL_0764;
												case 9:
													Log.Info((string)(ZString.Format((string)("[Dorm] 活动表演 {0} 互斥 IP:{1} 待机:{2} 个人剧情:{3}"), (((CMainActivityPerformance)(cMainActivityPerformance)).ID), (cfg.ip_character.IPCharacterEnum)((int)((CMainActivityPerformance)(cMainActivityPerformance)).IPID), ((((CMainActivityPerformance)(cMainActivityPerformance)).RepelIdlePerform ? ((byte)1) : ((byte)0))) != 0, ((((CMainActivityPerformance)(cMainActivityPerformance)).RepelPersonalPerform ? ((byte)1) : ((byte)0))) != 0)));
													goto IL_0764;
												case 1:
													if (dormitoryCharacterData.BehaviorState.livePosition == (LivePosition)(1))
													{
														num = 19;
														continue;
													}
													goto IL_09e1;
												case 8:
													{
														static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																{
																	int num = 1;
																	while (true)
																	{
																		switch (num)
																		{
																		default:
																			reference.self.LobbyDisplayList.Add(slot);
																			((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																			if (slot.Kind != (LobbyDisplayKind)(1))
																			{
																				return;
																			}
																			break;
																		case 0:
																			reference.hasStoryAvatar = (byte)(1) != 0;
																			return;
																		}
																		num = 0;
																	}
																}
														Add((new LobbyDisplaySlot(((CMainActivityPerformance)(cMainActivityPerformance)).IPID, (LobbyDisplayPriority)2, (LobbyDisplayKind)3, 0, 0, ((CMainActivityPerformance)(cMainActivityPerformance)).ID)), ref obj);
													}
													num7 = DormitoryComponentSystem.GetActivityPerformanceSpotId((CMainActivityPerformance)(cMainActivityPerformance));
													if (num7 > ExprUtility.Multiply((-1691519837), (0)))
													{
														num = 11;
														continue;
													}
													goto IL_0bb3;
												case 14:
													num = ((obj.self.LobbyDisplayList.Count >= 3) ? 7 : 3);
													continue;
												case 19:
													num = ((!HasNormalSlot((cfg.ip_character.IPCharacterEnum)((int)obj.self.LobbyLiveCharacterIP), ref *(DormitoryComponentSystem.<>c__DisplayClass43_0*)((UIntPtr)(&obj)))) ? 14 : 2);
													continue;
												case 3:
													{
														static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																{
																	int num = 1;
																	while (true)
																	{
																		switch (num)
																		{
																		default:
																			reference.self.LobbyDisplayList.Add(slot);
																			((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																			if (slot.Kind != (LobbyDisplayKind)(1))
																			{
																				return;
																			}
																			break;
																		case 0:
																			reference.hasStoryAvatar = (byte)(1) != 0;
																			return;
																		}
																		num = 0;
																	}
																}
														Add((new LobbyDisplaySlot(obj.self.LobbyLiveCharacterIP, (LobbyDisplayPriority)ExprUtility.Xor((-2097817526), (-2097817525)), (LobbyDisplayKind)2, ExprUtility.Multiply((-1691519837), (0)), 0, ExprUtility.Multiply((-1691519837), (0)))), ref obj);
													}
													flag = (byte)(1) != 0;
													goto IL_09e1;
												case 22:
													((HashSet<cfg.ip_character.IPCharacterEnum>)(hashSet)).Add((cfg.ip_character.IPCharacterEnum)((int)((CMainActivityPerformance)(cMainActivityPerformance)).IPID));
													goto IL_07ed;
												case 6:
													if (!((CMainActivityPerformance)(cMainActivityPerformance)).RepelIdlePerform)
													{
														num = 10;
														continue;
													}
													goto IL_0737;
												default:
													flag = (byte)(0) != 0;
													if (obj.self.LobbyLiveCharacterIP != cfg.ip_character.IPCharacterEnum.None)
													{
														num = 16;
														continue;
													}
													goto IL_09e1;
												case 4:
													if (obj.self.LobbyDisplayList.Count < 3)
													{
														num = 23;
														continue;
													}
													break;
												case 2:
													Log.Info((string)(ZString.Format((string)("[Dorm] 大厅直播角色 {0} 已被指定为常规表演，不再上直播"), (cfg.ip_character.IPCharacterEnum)((int)obj.self.LobbyLiveCharacterIP))));
													goto IL_09e1;
												case 16:
													if (((DormitoryComponent)(obj.self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)obj.self.LobbyLiveCharacterIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData))))
													{
														obj5 = dormitoryCharacterData?.BehaviorState;
														num = 12;
														continue;
													}
													goto IL_09e1;
												case 11:
													((HashSet<int>)(hashSet2)).Add((num7));
													goto IL_0bb3;
												case 23:
													{
														PooledObject<List<(cfg.ip_character.IPCharacterEnum, int)>> pooledObject5 = ListPool<(cfg.ip_character.IPCharacterEnum, int)>.Get(out *(List<(cfg.ip_character.IPCharacterEnum, int)>*)((UIntPtr)(&list)));
														try
														{
															switch (0)
															{
															default:
															{
																PooledObject<List<(cfg.ip_character.IPCharacterEnum, int)>> pooledObject6 = ListPool<(cfg.ip_character.IPCharacterEnum, int)>.Get(out *(List<(cfg.ip_character.IPCharacterEnum, int)>*)((UIntPtr)(&list2)));
																try
																{
																	switch (0)
																	{
																	default:
																	{
																		using (IEnumerator<IPCharacterData> enumerator2 = ((CharacterComponent)(((Entity)(obj.self)).CharacterComp())).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
																		{
																			while (true)
																			{
																				IL_0ce5:
																				num = 2;
																				while (true)
																				{
																					int num6;
																					switch (num)
																					{
																					case 4:
																						cCharacterPersonalStory = ((DormitoryComponent)(obj.self)).GetActiveStoryAvatar((cfg.ip_character.IPCharacterEnum)((int)current2.IP));
																						if (cCharacterPersonalStory != null)
																						{
																							num = 8;
																							continue;
																						}
																						break;
																					case 9:
																						num6 = 0;
																						goto IL_0e57;
																					case 6:
																						num4 = num5;
																						if (num4 > 0)
																						{
																							num = 5;
																							continue;
																						}
																						goto IL_0e0e;
																					case 0:
																						list.Add((current2.IP, ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID));
																						break;
																					default:
																						current2 = enumerator2.Current;
																						if (!((HashSet<cfg.ip_character.IPCharacterEnum>)(hashSet)).Contains((cfg.ip_character.IPCharacterEnum)((int)current2.IP)))
																						{
																							num = 4;
																							continue;
																						}
																						break;
																					case 1:
																						Log.Info((string)(ZString.Format((string)("[Dorm] 角色 {0} 的剧情替代物 {1} 点位 {2} 已被活动表演使用，本次不参与随机"), (cfg.ip_character.IPCharacterEnum)((int)current2.IP), (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID), (num4))));
																						break;
																					case 7:
																						num6 = ((CStoryAvatarPerformance)(cStoryAvatarPerformance2)).SpotId;
																						goto IL_0e57;
																					case 3:
																						list2.Add((current2.IP, ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID));
																						if (!((HashSet<int>)(obj.self.ShownStoryAvatarIDs)).Contains((((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID)))
																						{
																							num = 0;
																							continue;
																						}
																						break;
																					case 8:
																					{
																						CStoryAvatarPerformance cStoryAvatarPerformance = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).AvatarPerformID_Ref;
																						if (cStoryAvatarPerformance == null)
																						{
																							cStoryAvatarPerformance2 = cStoryAvatarPerformance;
																							num = 9;
																						}
																						else
																						{
																							cStoryAvatarPerformance2 = cStoryAvatarPerformance;
																							num = 7;
																						}
																						continue;
																					}
																					case 2:
																						if (enumerator2.MoveNext())
																						{
																							num = 10;
																							continue;
																						}
																						goto end_IL_0c54;
																					case 5:
																						{
																							if (((HashSet<int>)(hashSet2)).Contains((num4)))
																							{
																								num = 1;
																								continue;
																							}
																							goto IL_0e0e;
																						}
																						IL_0e0e:
																						num = 3;
																						continue;
																						IL_0e57:
																						num5 = num6;
																						num = 6;
																						continue;
																					}
																					goto IL_0ce5;
																					continue;
																					end_IL_0c54:
																					break;
																				}
																				break;
																			}
																		}
																		num = 1;
																		while (true)
																		{
																			switch (num)
																			{
																			case 0:
																				list3 = list4;
																				if (list3.Count > 0)
																				{
																					num = 2;
																					continue;
																				}
																				break;
																			default:
																				list4 = ((list.Count <= 0) ? list2 : list);
																				num = 0;
																				continue;
																			case 2:
																			{
																				(cfg.ip_character.IPCharacterEnum, int) tuple = list3[UnityEngine.Random.Range((0), (list3.Count))];
																				{
																					static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																							{
																								int num = 1;
																								while (true)
																								{
																									switch (num)
																									{
																									default:
																										reference.self.LobbyDisplayList.Add(slot);
																										((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																										if (slot.Kind != (LobbyDisplayKind)(1))
																										{
																											return;
																										}
																										break;
																									case 0:
																										reference.hasStoryAvatar = (byte)(1) != 0;
																										return;
																									}
																									num = 0;
																								}
																							}
																					Add((new LobbyDisplaySlot(tuple.Item1, (LobbyDisplayPriority)3, (LobbyDisplayKind)(1), 0, tuple.Item2, ExprUtility.Multiply((-1691519837), (0)))), ref obj);
																				}
																				break;
																			}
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
																		((IDisposable)pooledObject6/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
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
																((IDisposable)pooledObject5/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													IL_0764:
													num = 18;
													continue;
													IL_09e1:
													num = 0;
													continue;
													IL_09c9:
													num = 20;
													continue;
													IL_0bb3:
													num = 15;
													continue;
													IL_07ed:
													num = 6;
													continue;
													IL_0737:
													num = 9;
													continue;
												}
												break;
											}
											num = 0;
											bool flag2 = default;
											List<cfg.ip_character.IPCharacterEnum> list5 = default;
											cfg.ip_character.IPCharacterEnum current3 = default;
											cfg.ip_character.IPCharacterEnum current4 = default;
											while (true)
											{
												switch (num)
												{
												default:
													flag2 = (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
													if (flag2 && lastUsedIpIds != null)
													{
														num = 1;
														continue;
													}
													break;
												case 1:
													if (obj.self.LobbyDisplayList.Count < 3)
													{
														num = 2;
														continue;
													}
													break;
												case 2:
												{
													PooledObject<List<cfg.ip_character.IPCharacterEnum>> pooledObject7 = ListPool<cfg.ip_character.IPCharacterEnum>.Get(out *(List<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&list5)));
													try
													{
														switch (0)
														{
														default:
														{
															using (IEnumerator<int> enumerator3 = lastUsedIpIds.GetEnumerator())
															{
																while (true)
																{
																	IL_10f9:
																	num = 3;
																	while (true)
																	{
																		switch (num)
																		{
																		case 2:
																			if (!list5.Contains(current3))
																			{
																				num = 0;
																				continue;
																			}
																			break;
																		default:
																			current3 = (cfg.ip_character.IPCharacterEnum)enumerator3.Current;
																			if (CanFill((cfg.ip_character.IPCharacterEnum)((int)current3), ref *(DormitoryComponentSystem.<>c__DisplayClass43_0*)((UIntPtr)(&obj))))
																			{
																				num = 2;
																				continue;
																			}
																			break;
																		case 3:
																			if (enumerator3.MoveNext())
																			{
																				num = 1;
																				continue;
																			}
																			goto end_IL_1087;
																		case 0:
																			list5.Add(current3);
																			break;
																		}
																		goto IL_10f9;
																		continue;
																		end_IL_1087:
																		break;
																	}
																	break;
																}
															}
															switch (0)
															{
															default:
															{
																DormitoryComponentSystem.Shuffle<cfg.ip_character.IPCharacterEnum>((List<cfg.ip_character.IPCharacterEnum>)(list5));
																List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator4 = list5.GetEnumerator();
																try
																{
																	while (true)
																	{
																		IL_11ca:
																		num = 0;
																		while (true)
																		{
																			switch (num)
																			{
																			case 2:
																				break;
																			case 0:
																				if (!enumerator4.MoveNext())
																				{
																					goto end_IL_1154;
																				}
																				num = 1;
																				continue;
																			default:
																				current4 = enumerator4.Current;
																				if (obj.self.LobbyDisplayList.Count >= 3)
																				{
																					goto end_IL_1154;
																				}
																				num = 2;
																				continue;
																			}
																			{
																				static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																						{
																							int num = 1;
																							while (true)
																							{
																								switch (num)
																								{
																								default:
																									reference.self.LobbyDisplayList.Add(slot);
																									((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																									if (slot.Kind != (LobbyDisplayKind)(1))
																									{
																										return;
																									}
																									break;
																								case 0:
																									reference.hasStoryAvatar = (byte)(1) != 0;
																									return;
																								}
																								num = 0;
																							}
																						}
																				Add((new LobbyDisplaySlot(current4, (LobbyDisplayPriority)ExprUtility.Add((2018297415), (-2018297411)), (LobbyDisplayKind)(0), ExprUtility.Multiply((-1691519837), (0)), 0, 0)), ref obj);
																			}
																			goto IL_11ca;
																			continue;
																			end_IL_1154:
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
																		((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																		break;
																	}
																}
																break;
															}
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
															((IDisposable)pooledObject7/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													break;
												}
												}
												break;
											}
											if (flag2)
											{
												num = 1;
												List<cfg.ip_character.IPCharacterEnum> list6 = default;
												IPCharacterData current5 = default;
												cfg.ip_character.IPCharacterEnum current6 = default;
												while (true)
												{
													switch (num)
													{
													default:
														if (obj.self.LobbyDisplayList.Count < 3)
														{
															goto IL_129d;
														}
														break;
													case 0:
													{
														PooledObject<List<cfg.ip_character.IPCharacterEnum>> pooledObject8 = ListPool<cfg.ip_character.IPCharacterEnum>.Get(out *(List<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&list6)));
														try
														{
															switch (0)
															{
															default:
															{
																using (IEnumerator<IPCharacterData> enumerator2 = ((CharacterComponent)(((Entity)(obj.self)).CharacterComp())).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
																{
																	while (true)
																	{
																		IL_136c:
																		num = 2;
																		while (true)
																		{
																			switch (num)
																			{
																			case 2:
																				if (!enumerator2.MoveNext())
																				{
																					goto end_IL_1321;
																				}
																				num = 1;
																				continue;
																			default:
																				current5 = enumerator2.Current;
																				if (CanFill((cfg.ip_character.IPCharacterEnum)((int)current5.IP), ref *(DormitoryComponentSystem.<>c__DisplayClass43_0*)((UIntPtr)(&obj))))
																				{
																					num = 0;
																					continue;
																				}
																				break;
																			case 0:
																				list6.Add(current5.IP);
																				break;
																			}
																			goto IL_136c;
																			continue;
																			end_IL_1321:
																			break;
																		}
																		break;
																	}
																}
																switch (0)
																{
																default:
																{
																	DormitoryComponentSystem.Shuffle<cfg.ip_character.IPCharacterEnum>((List<cfg.ip_character.IPCharacterEnum>)(list6));
																	List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator4 = list6.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_1437:
																			num = 0;
																			while (true)
																			{
																				switch (num)
																				{
																				default:
																					current6 = enumerator4.Current;
																					if (obj.self.LobbyDisplayList.Count < 3)
																					{
																						num = 2;
																						continue;
																					}
																					goto end_IL_13de;
																				case 0:
																					if (enumerator4.MoveNext())
																					{
																						num = 1;
																						continue;
																					}
																					goto end_IL_13de;
																				case 2:
																					break;
																				}
																				{
																					static void Add(LobbyDisplaySlot slot, ref DormitoryComponentSystem.<>c__DisplayClass43_0 reference)
																							{
																								int num = 1;
																								while (true)
																								{
																									switch (num)
																									{
																									default:
																										reference.self.LobbyDisplayList.Add(slot);
																										((HashSet<cfg.ip_character.IPCharacterEnum>)(reference.occupied)).Add((cfg.ip_character.IPCharacterEnum)((int)slot.IP));
																										if (slot.Kind != (LobbyDisplayKind)(1))
																										{
																											return;
																										}
																										break;
																									case 0:
																										reference.hasStoryAvatar = (byte)(1) != 0;
																										return;
																									}
																									num = 0;
																								}
																							}
																					Add((new LobbyDisplaySlot(current6, (LobbyDisplayPriority)5, (LobbyDisplayKind)(0), 0, 0, 0)), ref obj);
																				}
																				goto IL_1437;
																				continue;
																				end_IL_13de:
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
																			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
																			break;
																		}
																	}
																	break;
																}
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
																((IDisposable)pooledObject8/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														break;
													}
													}
													break;
													IL_129d:
													num = 0;
												}
											}
											switch (0)
											{
											default:
											{
												Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
												try
												{
													switch (0)
													{
													default:
													{
														((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("[Dorm] LobbyDisplayList:"));
														List<LobbyDisplaySlot>.Enumerator enumerator5 = obj.self.LobbyDisplayList.GetEnumerator();
														try
														{
															while (true)
															{
																IL_159f:
																num = 0;
																while (true)
																{
																	switch (num)
																	{
																	case 0:
																		if (enumerator5.MoveNext())
																		{
																			num = 1;
																			continue;
																		}
																		goto end_IL_1552;
																	}
																	LobbyDisplaySlot current7 = enumerator5.Current;
																	((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->AppendFormat((string)(" [{0} {1} {2}]"), (cfg.ip_character.IPCharacterEnum)((int)current7.IP), (LobbyDisplayPriority)((int)current7.Priority), (LobbyDisplayKind)((int)current7.Kind));
																	goto IL_159f;
																	continue;
																	end_IL_1552:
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
																((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
																break;
															}
														}
														switch (0)
														{
														default:
															Log.Info((string)(utf16ValueStringBuilder.ToString()));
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
														((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
														break;
													}
												}
												return 0 switch
												{
													_ => (IReadOnlyList<LobbyDisplaySlot>)obj.self.LobbyDisplayList, 
												};
											}
											}
										}
										finally
										{
											switch (0)
											{
											default:
												((IDisposable)pooledObject4/*cast due to constrained. prefix*/).Dispose();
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
										((IDisposable)pooledObject3/*cast due to constrained. prefix*/).Dispose();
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
								((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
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
		}

		private static void Shuffle<T>(List<T> list)
		{
			for (int num = list.Count - (1); num > 0; num -= ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				int num2 = UnityEngine.Random.Range((0), (num + (1)));
				int index = num;
				int index2 = num2;
				T val = list[num2];
				T val2 = list[num];
				T val3 = (list[index] = val);
				val3 = (list[index2] = val2);
			}
		}

		public static void SyncFromZoneVtuberLivingQuartersNotify(this DormitoryComponent self, IEnumerable<PlayerVtuberIpCharacterInfoMsg> characters)
		{
			if (characters == null)
			{
				return;
			}
			int num = 2;
			List<IPCharacterData> list = default;
			CharacterComponent characterComponent = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_SetRedDotCount reference3 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_SetRedDotCount reference = default;
			int count = default;
			Evt_SetRedDotCount evt_SetRedDotCount2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list = ServerDataConverter.ToList((IEnumerable<PlayerVtuberIpCharacterInfoMsg>)(characters), (Func<PlayerVtuberIpCharacterInfoMsg, IPCharacterData>)(new Func<PlayerVtuberIpCharacterInfoMsg, IPCharacterData>(ServerDataConverter.GetIPCharacterData)));
					if (list.Count == 0)
					{
						return;
					}
					num = 1;
					break;
				default:
					characterComponent = ((Entity)(self)).CharacterComp();
					if (!((CharacterComponent)(characterComponent)).HasIPCharacterList())
					{
						return;
					}
					num = 0;
					break;
				case 1:
				{
					List<IPCharacterData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0103:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008e;
									}
									num = 1;
									continue;
								}
								IPCharacterData current = enumerator.Current;
								((CharacterComponent)(characterComponent)).SetIPCharacter((IPCharacterData)(current));
								cfg.ip_character.IPCharacterEnum iP = current.IP;
								((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_DormitoryCharacterDataChanged
								{
									CharacterIP = iP,
									Mode = 0
								}));
								goto IL_0103;
								continue;
								end_IL_008e:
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
						EventSystem eventSystem3;
						Scene scene3;
						ref Evt_SetRedDotCount reference2;
						int num2;
						switch (num)
						{
						case 1:
							eventSystem3 = eventSystem4;
							scene3 = scene4;
							reference2 = ref reference3;
							num2 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0206;
						case 3:
							eventSystem3 = eventSystem4;
							scene3 = scene4;
							reference2 = ref reference3;
							num2 = 0;
							goto IL_0206;
						case 0:
							{
								EventSystem eventSystem = eventSystem2;
								Scene scene = scene2;
								reference.Count = count;
								Evt_SetRedDotCount evt_SetRedDotCount = evt_SetRedDotCount2;
								TraceRt.ViewEnter((65516276));
								((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_SetRedDotCount));
								TraceRt.ViewExit();
								return;
							}
							IL_0206:
							count = num2;
							reference = ref reference2;
							scene2 = scene3;
							eventSystem2 = eventSystem3;
							num = 0;
							continue;
						}
						EventSystem eventSystem5 = Singleton<EventSystem>.Instance;
						Scene scene5 = ((Entity)(self)).ClientScene();
						evt_SetRedDotCount2 = new Evt_SetRedDotCount
						{
							Key = 13
						};
						if (!((CharacterComponent)(characterComponent)).HasAnyUnlockedFavorRewardCanClaim())
						{
							reference3 = ref evt_SetRedDotCount2;
							scene4 = scene5;
							eventSystem4 = eventSystem5;
							num = 3;
						}
						else
						{
							reference3 = ref evt_SetRedDotCount2;
							scene4 = scene5;
							eventSystem4 = eventSystem5;
							num = 1;
						}
					}
				}
				}
			}
		}

		public static bool TryGetCharacterData(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum characterIP, out DormitoryCharacterData character)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.Characters.TryGetValue((int)characterIP, out character);
				case 1:
					return (byte)(0) != 0;
				}
				character = null;
				num = ((self.Characters == null) ? 1 : 0);
			}
		}

		public unsafe static cfg.ip_character.IPCharacterEnum GetDormVisitorIP(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum hostIP)
		{
			DormitoryCharBehaviorState behaviorState = default;
			DormitoryCharacterData dormitoryCharacterData = default;
						goto __obf_state_95_default;
			__obf_state_95_6:
				if (behaviorState.interactionRole != (InteractionRole)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto IL_0032;
				}
				goto __obf_state_95_1;
			__obf_state_95_default:
				if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)hostIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData))))
				{
					goto __obf_state_95_3;
				}
				goto IL_002a;
			__obf_state_95_4:
				return (cfg.ip_character.IPCharacterEnum)(0);
			__obf_state_95_5:
				behaviorState = dormitoryCharacterData.BehaviorState;
				if (behaviorState.behaviorType == (BehaviorType)2)
				{
					goto __obf_state_95_6;
				}
				goto IL_0032;
			__obf_state_95_3:
				if (dormitoryCharacterData.BehaviorState != null)
				{
					goto __obf_state_95_5;
				}
				goto IL_002a;
			__obf_state_95_0:
				return (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
			__obf_state_95_1:
				{
					return behaviorState.interactionPartnerIP;
				}
			IL_002a:
				goto __obf_state_95_4;
			IL_0032:
				goto __obf_state_95_0;


		}

		public unsafe static DormUIState GetCharacterBehaviorUIState(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 4;
			DormitoryCharacterData dormitoryCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (DormUIState)ExprUtility.Multiply((-1691519837), (0));
				default:
					num = ((!((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData)))) ? 1 : 3);
					break;
				case 3:
					num = ((dormitoryCharacterData.BehaviorState != null) ? 0 : 2);
					break;
				case 1:
					return (DormUIState)(0);
				case 0:
					return ((DormitoryCharBehaviorState)(dormitoryCharacterData.BehaviorState)).DormUIState;
				}
			}
		}

		public static void SubmitEnterLivingQuartersOss(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum characterIP, EDormOssEnterChannel enterChannel)
		{
			if (characterIP == cfg.ip_character.IPCharacterEnum.None)
			{
				return;
			}
			int num = 9;
			IPCharacterData iPCharacterData = default;
			CharacterComponent characterComponent = default;
			DataAnalysisComponent dataAnalysisComponent = default;
			int num3 = default;
			EDormOssEnterChannel eDormOssEnterChannel = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 6:
					Log.LogWarning((string)("[Dorm][OssReport] 进入宿舍上报跳过：角色数据为空 ip={0}"), ((int)characterIP));
					return;
				case 1:
					num4 = 1;
					goto IL_0164;
				case 0:
					Log.LogError((string)("[Dorm][OssReport] 进入宿舍上报失败：DataAnalysisComponent 为空"));
					return;
				case 4:
					iPCharacterData = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacter((cfg.ip_character.IPCharacterEnum)((int)characterIP));
					num = ((iPCharacterData != null) ? 3 : 7);
					continue;
				case 5:
					characterComponent = ((Entity)(((Entity)(self)).ClientScene())).CharacterComp();
					num = ((characterComponent == null) ? 6 : 4);
					continue;
				case 3:
					dataAnalysisComponent = ((Entity)(self)).DataAnalysisComp();
					num = ((dataAnalysisComponent == null) ? 0 : 8);
					continue;
				case 8:
					num = (iPCharacterData.RedPoint ? 1 : 10);
					continue;
				case 10:
					num4 = 0;
					goto IL_0164;
				case 7:
					Log.LogWarning((string)("[Dorm][OssReport] 进入宿舍上报跳过：角色数据为空 ip={0}"), ((int)characterIP));
					return;
				case 2:
					{
						int num2 = num3;
						string text = ZString.Format((string)("{0}|{1}|{2}|{3}|{4}|{5}"), ((int)eDormOssEnterChannel), ((int)characterIP), ((int)DormitoryComponentSystem.GetOssCharacterStatus((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP))), (DormitoryComponentSystem.GetOssVisitorIpId((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP))), (iPCharacterData.FavorLevel), (num2));
						((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((4), (string)(text));
						return;
					}
					IL_0164:
					num3 = num4;
					num = 2;
					continue;
				}
				eDormOssEnterChannel = enterChannel;
				if (eDormOssEnterChannel == EDormOssEnterChannel.None)
				{
					return;
				}
				num = 5;
			}
		}

		private static EDormOssCharacterStatus GetOssCharacterStatus(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (EDormOssCharacterStatus)ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					if (DormitoryComponentSystem.IsCharacterInLobbyIdle((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP)))
					{
						num = 2;
						continue;
					}
					return (EDormOssCharacterStatus)2;
				case 1:
					return (EDormOssCharacterStatus)ExprUtility.Add((2018297415), (-2018297411));
				}
				DormUIState dormUIState = ((DormitoryComponent)(self)).GetCharacterBehaviorUIState((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				switch (dormUIState - (1))
				{
				case DormUIState.DormLive:
					return (EDormOssCharacterStatus)5;
				case DormUIState.HasVisitor:
					return (EDormOssCharacterStatus)6;
				default:
					num = 0;
					break;
				case DormUIState.Default:
					return (EDormOssCharacterStatus)3;
				case DormUIState.LobbyLive:
					num = 1;
					break;
				}
			}
		}

		private unsafe static bool IsCharacterInLobbyIdle(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 10;
			int num2 = default;
			DormitoryCharacterData dormitoryCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0051;
				case 7:
					num = ((self.LobbyDisplayList != null) ? 8 : 6);
					break;
				case 8:
					num2 = 0;
					goto IL_0051;
				case 9:
					return (byte)(1) != 0;
				case 12:
					return (byte)(1) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					if (dormitoryCharacterData.BehaviorState != null)
					{
						num = 5;
						break;
					}
					goto IL_0049;
				case 13:
					num = ((self.LobbyLiveCharacterIP == characterIP) ? 12 : 7);
					break;
				case 5:
					if (dormitoryCharacterData.BehaviorState.isFromLobby)
					{
						num = 9;
						break;
					}
					goto IL_0049;
				case 1:
					num = ((self.LobbyDisplayList[num2].IP != characterIP) ? 3 : 2);
					break;
				default:
					if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData))))
					{
						num = 4;
						break;
					}
					goto IL_0049;
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((num2 >= self.LobbyDisplayList.Count) ? 0 : 1);
					break;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0051:
					num = 11;
					break;
					IL_0049:
					num = 13;
					break;
				}
			}
		}

		private unsafe static int GetOssVisitorIpId(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			DormitoryCharBehaviorState behaviorState = default;
			DormitoryCharacterData dormitoryCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((behaviorState.interactionPartnerIP != cfg.ip_character.IPCharacterEnum.None) ? 0 : 10);
					break;
				case 1:
					if (behaviorState.interactionRole != (InteractionRole)(1))
					{
						goto IL_0109;
					}
					num = 5;
					break;
				case 7:
					behaviorState = dormitoryCharacterData.BehaviorState;
					if (behaviorState.behaviorType == (BehaviorType)2)
					{
						num = 1;
						break;
					}
					goto IL_0109;
				case 2:
					return behaviorState.visitorIds[ExprUtility.Multiply((-1691519837), (0))];
				case 4:
					return 0;
				case 11:
					if (dormitoryCharacterData.BehaviorState != null)
					{
						num = 7;
						break;
					}
					goto IL_00d6;
				case 0:
					return (int)behaviorState.interactionPartnerIP;
				default:
					if (((DormitoryComponent)(self)).TryGetCharacterData((cfg.ip_character.IPCharacterEnum)((int)characterIP), out *(DormitoryCharacterData*)((UIntPtr)(&dormitoryCharacterData))))
					{
						num = 11;
						break;
					}
					goto IL_00d6;
				case 10:
					if (behaviorState.visitorIds != null)
					{
						num = 9;
						break;
					}
					goto IL_00ab;
				case 3:
					return 0;
				case 9:
					if (behaviorState.visitorIds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_00ab;
				case 8:
					{
						return ExprUtility.Multiply((-1691519837), (0));
					}
					IL_00ab:
					num = 8;
					break;
					IL_00d6:
					num = 4;
					break;
					IL_0109:
					num = 3;
					break;
				}
			}
		}

		public static void PrefetchDormStoryCache(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			((ETTask)(((DormitoryComponent)(self)).EnsureDormStoryCacheAsync((cfg.ip_character.IPCharacterEnum)((int)ip)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<EnsureDormStoryCacheAsync>d__55))]
		public unsafe static ETTask EnsureDormStoryCacheAsync(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			<EnsureDormStoryCacheAsync>d__55 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<EnsureDormStoryCacheAsync>d__55*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsDormStoryCacheReady(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = ((ip != cfg.ip_character.IPCharacterEnum.None) ? 5 : 4);
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0037;
				case 5:
					num3 = (int)ip;
					num = (self.ScriptUnlockDict.ContainsKey(num3) ? 0 : 8);
					break;
				case 7:
				{
					int key = DormitoryComponentSystem.StoryArchiveProgressKey(((int)StoryCacheNavigations[num2]), (num3));
					num = (self.PageProgressData.ContainsKey(key) ? 2 : 6);
					break;
				}
				case 0:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0037;
				case 1:
					num = ((num2 >= StoryCacheNavigations.Length) ? 3 : 7);
					break;
				case 8:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_0037:
					num = 1;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadDormStoryCacheAsync>d__57))]
		private unsafe static ETTask LoadDormStoryCacheAsync(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			<LoadDormStoryCacheAsync>d__57 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<LoadDormStoryCacheAsync>d__57*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureDormStoryTabAsync>d__58))]
		public unsafe static ETTask EnsureDormStoryTabAsync(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip, DormNavigation nav)
		{
			<EnsureDormStoryTabAsync>d__58 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ip = ip;
			obj.nav = nav;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<EnsureDormStoryTabAsync>d__58*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsDormStoryTabReady(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip, DormNavigation nav)
		{
			int num = ((ip != cfg.ip_character.IPCharacterEnum.None && nav != DormNavigation.None) ? 3 : 4);
			int num2 = default;
						goto __obf_state_96_default;
			__obf_state_96_default:
				return (byte)(1) != 0;
			__obf_state_96_3:
				num2 = (int)ip;
				if (nav == (DormNavigation)2)
				{
					goto __obf_state_96_0;
				}
				goto IL_005f;
			__obf_state_96_0:
				if (!self.ScriptUnlockDict.ContainsKey(num2))
				{
					goto __obf_state_96_2;
				}
				goto IL_005f;
			__obf_state_96_2:
				return (byte)(0) != 0;
			__obf_state_96_1:
				{
					return self.PageProgressData.ContainsKey(DormitoryComponentSystem.StoryArchiveProgressKey(((int)nav), (num2)));
				}
			IL_005f:
				goto __obf_state_96_1;


		}

		[AsyncStateMachine(typeof(<FinishUnlockPieceAsync>d__60))]
		private unsafe static ETTask FinishUnlockPieceAsync(this DormitoryComponent self, int ipId, int pieceKey)
		{
			<FinishUnlockPieceAsync>d__60 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.pieceKey = pieceKey;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<FinishUnlockPieceAsync>d__60*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitUnlockAsync>d__61))]
		private unsafe static ETTask WaitUnlockAsync(this DormitoryComponent self, int ipId)
		{
			<WaitUnlockAsync>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<WaitUnlockAsync>d__61*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitProgressAsync>d__62))]
		private unsafe static ETTask WaitProgressAsync(this DormitoryComponent self, int ipId, int nav)
		{
			<WaitProgressAsync>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ipId = ipId;
			obj.nav = nav;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<WaitProgressAsync>d__62*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnsureMemoryReadNodesAsync>d__63))]
		public unsafe static ETTask EnsureMemoryReadNodesAsync(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			<EnsureMemoryReadNodesAsync>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<EnsureMemoryReadNodesAsync>d__63*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<LoadMemoryBranchReadNodesAsync>d__64))]
		private unsafe static ETTask LoadMemoryBranchReadNodesAsync(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			<LoadMemoryBranchReadNodesAsync>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<LoadMemoryBranchReadNodesAsync>d__64*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool AreMemoryBranchReadNodesCached(this DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 3;
			int num2 = default;
			List<int> list = default;
			PlotRecapComponent plotRecapComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= list.Count) ? 5 : 6);
					break;
				case 1:
					list = DormitoryComponentSystem.CollectUnlockedBranchStoryIds((DormitoryComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)ip));
					num2 = 0;
					goto IL_00be;
				case 4:
					num2 += 1;
					goto IL_00be;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 6:
					num = (((PlotRecapComponent)(plotRecapComponent)).HasCachedReadNodes((list[num2])) ? 4 : 2);
					break;
				default:
					plotRecapComponent = ((DormitoryComponent)(self)).PlotRecapComp();
					num = ((plotRecapComponent != null) ? 1 : 7);
					break;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00be:
					num = 0;
					break;
				}
			}
		}

		private static List<int> CollectUnlockedBranchStoryIds(DormitoryComponent self, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 3;
			HashSet<int> hashSet = default;
			List<CBasic> list2 = default;
			int num2 = default;
			List<int> list = default;
			CPlotProgress cPlotProgress = default;
			CBasic cBasic = default;
			object obj3 = default;
			StoryArchiveProgressData value = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 9:
					hashSet = new HashSet<int>();
					list2 = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).DataList;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012c;
				default:
					list = new List<int>();
					cPlotProgress = DormitoryComponentSystem.FindDormPlot((cfg.ip_character.IPCharacterEnum)((int)ip), (DormNavigation)(3));
					if (cPlotProgress != null)
					{
						num = 13;
						break;
					}
					obj2 = null;
					goto IL_0280;
				case 4:
					if (((HashSet<int>)(hashSet)).Add((((CBasic)(cBasic)).StoryID)))
					{
						num = 2;
						break;
					}
					goto IL_0181;
				case 1:
					if (obj3 != null)
					{
						num = 9;
						break;
					}
					goto IL_026c;
				case 2:
					list.Add(((CBasic)(cBasic)).StoryID);
					goto IL_0181;
				case 10:
					cBasic = list2[num2];
					if (DormitoryComponentSystem.ContainsIp((List<cfg.ip_character.IPCharacterEnum>)(((CBasic)(cBasic)).IpIds), (cfg.ip_character.IPCharacterEnum)((int)ip)))
					{
						num = 8;
						break;
					}
					goto IL_0181;
				case 6:
				{
					if (value.StoryStatusMap.TryGetValue(((CBasic)(cBasic)).StoryID, out var value2) && value2)
					{
						num = 0;
						break;
					}
					goto IL_0181;
				}
				case 11:
					if (self.PageProgressData.TryGetValue(DormitoryComponentSystem.StoryArchiveProgressKey((3), ((int)ip)), out value))
					{
						obj3 = value?.StoryStatusMap;
						num = 1;
						break;
					}
					goto IL_026c;
				case 13:
					obj2 = ((CPlotProgress)(cPlotProgress)).TagList;
					goto IL_0280;
				case 12:
					num2 += 1;
					goto IL_012c;
				case 8:
					if (DormitoryComponentSystem.ContainsAnyTag((List<TagType>)(((CBasic)(cBasic)).TagList), (List<TagType>)(((CPlotProgress)(cPlotProgress)).TagList)))
					{
						num = 6;
						break;
					}
					goto IL_0181;
				case 7:
					if (num2 < list2.Count)
					{
						num = 10;
						break;
					}
					return list;
				case 0:
					if (DormitoryComponentSystem.HasBranchNodes((((CBasic)(cBasic)).StoryID)))
					{
						num = 4;
						break;
					}
					goto IL_0181;
				case 5:
					{
						if (obj == null)
						{
							return list;
						}
						num = 11;
						break;
					}
					IL_0181:
					num = 12;
					break;
					IL_026c:
					return list;
					IL_012c:
					num = 7;
					break;
					IL_0280:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		private static bool HasBranchNodes(int storyId)
		{
			int num = 13;
			int num2 = default;
			TBBranch tBBranch2 = default;
			List<BranchItem> list = default;
			object obj3 = default;
			CBranch cBranch = default;
			object obj4 = default;
			BranchItem branchItem = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 15:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_008f;
				default:
				{
					TBBranch tBBranch = ((Tables)(CfgManager.tables)).TBBranch;
					if (tBBranch == null)
					{
						tBBranch2 = tBBranch;
						num = 12;
					}
					else
					{
						tBBranch2 = tBBranch;
						num = 5;
					}
					break;
				}
				case 4:
					obj2 = null;
					goto IL_01f3;
				case 6:
					list = (List<BranchItem>)obj3;
					num = ((list != null) ? 2 : 0);
					break;
				case 11:
					obj2 = ((CBranch)(cBranch)).BranchItemList;
					goto IL_01f3;
				case 10:
					num = ((num2 < list.Count) ? 7 : 14);
					break;
				case 12:
					obj2 = null;
					goto IL_01f3;
				case 8:
					if (obj4 != null)
					{
						num = 3;
						break;
					}
					goto IL_011d;
				case 1:
					return (byte)(1) != 0;
				case 3:
					if (((BranchItem)(branchItem)).NodeID.Count > 0)
					{
						num = 1;
						break;
					}
					goto IL_011d;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008f;
				case 9:
					obj = ((BranchItem)(branchItem)).NodeID;
					goto IL_0200;
				case 5:
				{
					CBranch cBranch2 = ((TBBranch)(tBBranch2)).GetOrDefault((storyId));
					if (cBranch2 == null)
					{
						cBranch = cBranch2;
						num = 4;
					}
					else
					{
						cBranch = cBranch2;
						num = 11;
					}
					break;
				}
				case 7:
					branchItem = list[num2];
					if (branchItem != null)
					{
						num = 9;
						break;
					}
					obj = null;
					goto IL_0200;
				case 14:
					{
						return (byte)(0) != 0;
					}
					IL_0200:
					obj4 = obj;
					num = 8;
					break;
					IL_008f:
					num = 10;
					break;
					IL_011d:
					num = 15;
					break;
					IL_01f3:
					obj3 = obj2;
					num = 6;
					break;
				}
			}
		}

		private static CPlotProgress FindDormPlot(cfg.ip_character.IPCharacterEnum ip, DormNavigation nav)
		{
			ModuleDorm moduleDorm = default;
			List<CPlotProgress> list = default;
			int num2 = default;
						goto __obf_state_97_default;
			__obf_state_97_2:
				moduleDorm = ((CPlotProgress)(list[num2])).ModuleSystem as ModuleDorm;
				if (moduleDorm != null)
				{
					goto __obf_state_97_0;
				}
				goto IL_00fb;
			__obf_state_97_4:
				num2 += 1;
				goto IL_006f;
			__obf_state_97_3:
				return list[num2];
			__obf_state_97_1:
				if (num2 < list.Count)
				{
					goto __obf_state_97_2;
				}
				return null;
			__obf_state_97_5:
				if (((ModuleDorm)(moduleDorm)).IpId == ip)
				{
					goto __obf_state_97_3;
				}
				goto IL_00fb;
			__obf_state_97_default:
				list = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList;
				num2 = 0;
				goto IL_006f;
			__obf_state_97_0:
				{
					if (((ModuleDorm)(moduleDorm)).DormNavigation == nav)
					{
						goto __obf_state_97_5;
					}
					goto IL_00fb;
				}
			IL_006f:
				goto __obf_state_97_1;
			IL_00fb:
				goto __obf_state_97_4;


		}

		private static bool ContainsIp(List<cfg.ip_character.IPCharacterEnum> ipIds, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = ((ipIds == null) ? 6 : 5);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)(0) != 0;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b1;
				case 4:
					num = ((num2 >= ipIds.Count) ? 2 : 1);
					break;
				case 1:
					num = ((ipIds[num2] == ip) ? 3 : 0);
					break;
				case 5:
					num2 = 0;
					goto IL_00b1;
				case 3:
					return (byte)(1) != 0;
				case 2:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00b1:
					num = 4;
					break;
				}
			}
		}

		private static bool ContainsAnyTag(List<TagType> basicTags, List<TagType> plotTags)
		{
			int num = ((basicTags != null && plotTags != null) ? 1 : 3);
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += 1;
					goto IL_0134;
				case 6:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0046;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((num3 >= plotTags.Count) ? 0 : 4);
					break;
				case 8:
					num3 = 0;
					goto IL_0046;
				case 1:
					num2 = 0;
					goto IL_0134;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((num2 < basicTags.Count) ? 8 : 9);
					break;
				case 4:
					num = ((basicTags[num2] != plotTags[num3]) ? 6 : 5);
					break;
				case 9:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0134:
					num = 2;
					break;
					IL_0046:
					num = 7;
					break;
				}
			}
		}

		private static int UnlockPieceKey(int ipId)
		{
			return (8388608) | ipId;
		}

		private static int ReadNodePieceKey(int ipId)
		{
			return (9437184) | ipId;
		}

		private static void BeginPiece(DormitoryComponent self, int key)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.StoryPieceWaiters[key] = new List<ETTask>();
					return;
				}
				if (!self.StoryPieceWaiters.ContainsKey(key))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<JoinPieceAsync>d__74))]
		private unsafe static ETTask JoinPieceAsync(DormitoryComponent self, int key)
		{
			<JoinPieceAsync>d__74 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.key = key;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DormitoryComponentSystem.<JoinPieceAsync>d__74*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void EndPiece(DormitoryComponent self, int key)
		{
			int num2 = default;
			List<ETTask> value = default;
						goto __obf_state_98_default;
			__obf_state_98_2:
				if (num2 < value.Count)
				{
					goto __obf_state_98_0;
				}
				return;
			__obf_state_98_1:
				self.StoryPieceWaiters.Remove(key);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0055;
			__obf_state_98_0:
				((ETTask)(value[num2])).SetResult();
				num2 += 1;
				goto IL_0055;
			__obf_state_98_default:
				{
					if (!self.StoryPieceWaiters.TryGetValue(key, out value))
					{
						return;
					}
					goto __obf_state_98_1;
				}
			IL_0055:
				goto __obf_state_98_2;


		}

		public static DormitoryComponent DormitoryComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).SystemDomainComp())).GetComponent<DormitoryComponent>();
		}

		public static void AssembleDomainComponents(this DormitoryComponent self)
		{
			CrossDomainStagingComponent crossDomainStagingComponent = ((Entity)(self)).CrossDomainStagingComp();
			((CrossDomainStagingComponent)(crossDomainStagingComponent)).BeginStaging((ESystemDomainType)(4));
			((Entity)(crossDomainStagingComponent)).AddComponent<PlotRecapComponent>((((byte)(0))) != 0);
		}

		public static void DisassembleDomainComponents(this DormitoryComponent self)
		{
			((Entity)(((Entity)(self)).CrossDomainComp())).RemoveComponent<PlotRecapComponent>();
		}

		static DormitoryComponentSystem()
		{
			DormNavigation[] array = new DormNavigation[4];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.CF97ADEEDB59E05BFD73A2B4C2A8885708C4F4F70C84C64B27120E72AB733B72), 16, 198, 1481704444);
			StoryCacheNavigations = array;
		}
	}
}
