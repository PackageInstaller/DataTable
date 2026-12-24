namespace VGame.Function
{
	[FriendOf(typeof(DelayedNotificationComponent))]
	public static class DelayedNotificationComponentSystem
	{
		public class DelayedNotificationComponentAwakeSystem : AwakeSystem<DelayedNotificationComponent>
		{
			protected override void Awake(DelayedNotificationComponent self)
			{
				DelayedNotificationComponentSystem.RefreshScopes((DelayedNotificationComponent)(self));
				DelayedNotificationComponentSystem.RefreshHandlers((DelayedNotificationComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Model_DelayedNotificationComponent_ResetSystem : ResetSystem<DelayedNotificationComponent>
		{
			protected override void Reset(DelayedNotificationComponent self)
			{
				DelayedNotificationComponentSystem.Reset((DelayedNotificationComponent)(self));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<IDelayedNotificationData> <>9__17_0;

			internal int <AddNotification>b__17_0(IDelayedNotificationData lhs, IDelayedNotificationData rhs)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = ((int)((IDelayedNotificationData)(lhs)).CategoryType).CompareTo((int)((IDelayedNotificationData)(rhs)).CategoryType);
						if (num2 != 0)
						{
							return num2;
						}
						break;
					}
					case 1:
						return ((IDelayedNotificationData)(lhs)).PriorityInCategory.CompareTo(((IDelayedNotificationData)(rhs)).PriorityInCategory);
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DispatchPendingWhileLocked>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<IDelayedNotificationData, bool> predicate;

			public DelayedNotificationComponent self;

			private MaxBinaryHeap<IDelayedNotificationData> <heap>5__2;

			private ENotificationScopeType <scopeAtEnter>5__3;

			private long <generationAtEnter>5__4;

			private bool <lockedAtEnter>5__5;

			private IDelayedNotificationData <notification>5__6;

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
						num2 = 1;
						goto IL_0030;
					}
					goto IL_0375;
					IL_0375:
					IDelayedNotificationHandler delayedNotificationHandler = default;
					try
					{
						num2 = ((num != 0) ? 2 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(((IDelayedNotificationHandler)(delayedNotificationHandler)).Handle((DelayedNotificationComponent)(self), (IDelayedNotificationData)(<notification>5__6)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0397;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0397;
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0397:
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
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)("[Notification] 插队派发通知异常: type={0}, msg={1}"), (string)(<notification>5__6.GetType().Name), (string)(ex2.Message));
							break;
						}
						}
					}
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (self.CurrentScope != <scopeAtEnter>5__3)
							{
								goto end_IL_04c6;
							}
							num2 = 2;
							continue;
						default:
							if (self.Generation == <generationAtEnter>5__4)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_04c6;
						case 2:
							self.ScopeLocked = <lockedAtEnter>5__5;
							break;
						}
						goto IL_01a6;
						continue;
						end_IL_04c6:
						break;
					}
					goto end_IL_0024;
					IL_0030:
					ENotificationScopeType eNotificationScopeType = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							break;
						case 5:
							if (((MaxBinaryHeap<IDelayedNotificationData>)(<heap>5__2)).TryGet((Func<IDelayedNotificationData, bool>)(predicate), out <notification>5__6))
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0024;
						case 0:
							if (self.IsNotifying)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0024;
						case 3:
							if (self.CurrentScope != ENotificationScopeType.None)
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0024;
						case 7:
							goto end_IL_0030;
						case 4:
							if (self.Notifications.TryGetValue((int)self.CurrentScope, out <heap>5__2))
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0024;
						default:
							if (predicate != null)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0024;
						case 6:
							goto IL_01c2;
						}
						((MaxBinaryHeap<IDelayedNotificationData>)(<heap>5__2)).Remove((IDelayedNotificationData)(<notification>5__6));
						if (!DelayedNotificationComponentSystem.IsSingleScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)((IDelayedNotificationData)(<notification>5__6)).ScopeType)))
						{
							num2 = 6;
							continue;
						}
						goto IL_0317;
						IL_01c2:
						HashSet<ENotificationScopeType>.Enumerator enumerator = self.Scopes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0201:
								num2 = 3;
								while (true)
								{
									switch (num2)
									{
									case 3:
										if (((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num2 = 0;
											continue;
										}
										goto end_IL_01df;
									case 2:
										if (((IDelayedNotificationData)(<notification>5__6)).ScopeType.HasFlag(eNotificationScopeType))
										{
											num2 = 1;
											continue;
										}
										break;
									default:
										eNotificationScopeType = ((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->Current;
										if (eNotificationScopeType != <scopeAtEnter>5__3)
										{
											num2 = 2;
											continue;
										}
										break;
									case 1:
										DelayedNotificationComponentSystem.RemoveNotification((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)eNotificationScopeType), (IDelayedNotificationData)(<notification>5__6));
										break;
									}
									goto IL_0201;
									continue;
									end_IL_01df:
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
										goto IL_02c3;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_02c3:
								num2 = 0;
							}
						}
						goto IL_0317;
						IL_0317:
						num2 = 0;
						goto IL_02dd;
						continue;
						end_IL_0030:
						break;
					}
					<scopeAtEnter>5__3 = self.CurrentScope;
					<generationAtEnter>5__4 = self.Generation;
					<lockedAtEnter>5__5 = self.ScopeLocked;
					goto IL_01a6;
					IL_034d:
					Log.LogInfo((string)("[Notification] 持锁期间插队派发通知: type={0}, scope={1}"), (string)(<notification>5__6.GetType().Name), (ENotificationScopeType)((int)<scopeAtEnter>5__3));
					goto IL_0375;
					IL_02dd:
					while (true)
					{
						switch (num2)
						{
						case 2:
							goto end_IL_02dd;
						case 1:
							goto IL_034d;
						}
						num2 = (DelayedNotificationComponentSystem.TryGetHandler((DelayedNotificationComponent)(self), (IDelayedNotificationData)(<notification>5__6), out *(IDelayedNotificationHandler*)((UIntPtr)(&delayedNotificationHandler))) ? 1 : 2);
						continue;
						end_IL_02dd:
						break;
					}
					Log.LogWarning((string)("[Notification] 插队派发未找到处理程序，丢弃通知: type={0}"), (string)(<notification>5__6.GetType().Name));
					goto IL_01a6;
					IL_01a6:
					num2 = 5;
					goto IL_0030;
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<heap>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<heap>5__2 = null;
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
		private struct <Notify>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DelayedNotificationComponent self;

			private MaxBinaryHeap<IDelayedNotificationData> <heap>5__2;

			private ENotificationScopeType <scopeAtEnter>5__3;

			private IDelayedNotificationData <notification>5__4;

			private bool <isBlocking>5__5;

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
						goto IL_010f;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if (self.IsNotifying)
							{
								goto end_IL_002d;
							}
							num2 = 2;
							continue;
						case 2:
							if (self.ScopeLocked)
							{
								goto end_IL_002d;
							}
							num2 = 4;
							continue;
						case 1:
							<scopeAtEnter>5__3 = self.CurrentScope;
							self.IsNotifying = (byte)(1) != 0;
							break;
						case 3:
							if (!((MaxBinaryHeap<IDelayedNotificationData>)(<heap>5__2)).IsEmpty)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_002d;
						case 4:
							if (self.Notifications.TryGetValue((int)self.CurrentScope, out <heap>5__2))
							{
								num2 = 3;
								continue;
							}
							goto end_IL_002d;
						}
						goto IL_010f;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_010f:
					try
					{
						if (num == 0)
						{
							goto IL_03d1;
						}
						goto IL_0569;
						IL_0569:
						num2 = 3;
						goto IL_053f;
						IL_053f:
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (!self.ScopeLocked)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_010f;
							case 2:
								if (!self.ScopeLocked)
								{
									goto IL_0599;
								}
								goto end_IL_010f;
							default:
								if (<isBlocking>5__5)
								{
									num2 = 2;
									continue;
								}
								goto IL_0599;
							case 1:
								break;
							case 3:
								if (!((MaxBinaryHeap<IDelayedNotificationData>)(<heap>5__2)).IsEmpty)
								{
									num2 = 0;
									continue;
								}
								goto end_IL_010f;
							case 5:
								goto IL_05de;
								IL_0599:
								num2 = 1;
								continue;
							}
							break;
						}
						<notification>5__4 = null;
						goto IL_0569;
						IL_0345:
						Log.LogWarning((string)("[Notification] 未找到处理程序，丢弃通知: type={0}"), (string)(<notification>5__4.GetType().Name));
						goto IL_0569;
						IL_05de:
						IDelayedNotificationHandler delayedNotificationHandler = default;
						if (self.CurrentScope == <scopeAtEnter>5__3)
						{
							num2 = 0;
							ENotificationScopeType eNotificationScopeType = default;
							while (true)
							{
								switch (num2)
								{
								default:
									<notification>5__4 = ((MaxBinaryHeap<IDelayedNotificationData>)(<heap>5__2)).Pop();
									if (!DelayedNotificationComponentSystem.IsSingleScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)((IDelayedNotificationData)(<notification>5__4)).ScopeType)))
									{
										goto IL_016e;
									}
									break;
								case 1:
								{
									HashSet<ENotificationScopeType>.Enumerator enumerator = self.Scopes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_0224:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 1:
													DelayedNotificationComponentSystem.RemoveNotification((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)eNotificationScopeType), (IDelayedNotificationData)(<notification>5__4));
													break;
												case 0:
													if (((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->MoveNext())
													{
														num2 = 2;
														continue;
													}
													goto end_IL_01a2;
												case 3:
													if (((IDelayedNotificationData)(<notification>5__4)).ScopeType.HasFlag(eNotificationScopeType))
													{
														num2 = 1;
														continue;
													}
													break;
												default:
													eNotificationScopeType = ((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->Current;
													if (self.CurrentScope != eNotificationScopeType)
													{
														num2 = 3;
														continue;
													}
													break;
												}
												goto IL_0224;
												continue;
												end_IL_01a2:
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
									break;
								}
								}
								break;
								IL_016e:
								num2 = 1;
							}
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 2:
									break;
								case 3:
									DelayedNotificationComponentSystem.LockScope((DelayedNotificationComponent)(self));
									goto IL_03c4;
								case 0:
									goto IL_0345;
								case 4:
									<isBlocking>5__5 = ((IDelayedNotificationData)(<notification>5__4)).BlockType == (ENotificationBlockType)(0);
									if (<isBlocking>5__5)
									{
										num2 = 3;
										continue;
									}
									goto IL_03c4;
								default:
									goto IL_03a2;
									IL_03c4:
									num2 = 2;
									continue;
								}
								break;
								IL_03a2:
								num2 = (DelayedNotificationComponentSystem.TryGetHandler((DelayedNotificationComponent)(self), (IDelayedNotificationData)(<notification>5__4), out *(IDelayedNotificationHandler*)((UIntPtr)(&delayedNotificationHandler))) ? 4 : 0);
							}
							Log.LogInfo((string)("[Notification] 派发通知: type={0}, scope={1}, isBlocking={2}"), (string)(<notification>5__4.GetType().Name), (ENotificationScopeType)((int)self.CurrentScope), ((<isBlocking>5__5 ? ((byte)1) : ((byte)0))) != 0);
							self.LastDispatched = <notification>5__4.GetType().Name;
							goto IL_03d1;
						}
						goto end_IL_010f;
						IL_03d1:
						try
						{
							num2 = ((num != 0) ? 2 : 0);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								default:
									eTTask = ((ETTask)(((IDelayedNotificationHandler)(delayedNotificationHandler)).Handle((DelayedNotificationComponent)(self), (IDelayedNotificationData)(<notification>5__4)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 1;
										continue;
									}
									goto IL_0429;
								case 0:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0429;
								case 1:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0429:
									num2 = 3;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
								{
									Exception ex2 = ex;
									Log.LogError((string)("[Notification] 处理通知异常: type={0}, msg={1}"), (string)(<notification>5__4.GetType().Name), (string)(ex2.Message));
									if (<isBlocking>5__5)
									{
										goto IL_04dc;
									}
									break;
								}
								case 0:
									DelayedNotificationComponentSystem.UnlockScope((DelayedNotificationComponent)(self));
									break;
								}
								break;
								IL_04dc:
								num2 = 0;
							}
						}
						num2 = 4;
						goto IL_053f;
						end_IL_010f:;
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
									goto IL_064a;
								}
								break;
							case 0:
								self.IsNotifying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							}
							break;
							IL_064a:
							num2 = 0;
						}
					}
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<heap>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<heap>5__2 = null;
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
		private struct <Watchdog>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DelayedNotificationComponent self;

			public long lockToken;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (self.ScopeLocked)
							{
								num2 = 0;
								continue;
							}
							break;
						default:
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitAsync((30000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0162;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							if (self.LockToken != lockToken)
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							{
								Log.LogWarning((string)("[Notification] 疑似卡死: 作用域 {0} 锁定超过 {1}ms 未解除, 最后派发的通知={2}"), (ENotificationScopeType)((int)self.CurrentScope), (ExprUtility.Add((-1203267469), (1203297469))), (string)(self.LastDispatched));
								break;
							}
							IL_0162:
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

		[EntitySystem]
		private static void Reset(this DelayedNotificationComponent self)
		{
		}

		public static void EnterOrResumeScope(this DelayedNotificationComponent self, ENotificationScopeType scope)
		{
			if (scope == ENotificationScopeType.None)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					DelayedNotificationComponentSystem.EnterScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)scope));
					return;
				default:
					num = (self.CurrentScope.HasFlag(scope) ? 1 : 2);
					break;
				case 1:
					DelayedNotificationComponentSystem.ResumeScope((DelayedNotificationComponent)(self), (((byte)(1))) != 0);
					return;
				}
			}
		}

		private static void EnterScope(this DelayedNotificationComponent self, ENotificationScopeType scope)
		{
			if (scope == ENotificationScopeType.None)
			{
				return;
			}
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					DelayedNotificationComponentSystem.UnlockScope((DelayedNotificationComponent)(self));
					self.Generation += 1;
					goto IL_0065;
				default:
					num = (DelayedNotificationComponentSystem.IsSingleScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)scope)) ? 1 : 4);
					break;
				case 1:
					if (self.CurrentScope != scope)
					{
						num = 0;
						break;
					}
					goto IL_0065;
				case 4:
					Log.LogError((string)("[Notification] 禁止进入复合作用域 {0}"), (ENotificationScopeType)((int)scope));
					return;
				case 2:
					{
						self.CurrentScope = scope;
						((ETTask)(DelayedNotificationComponentSystem.Notify((DelayedNotificationComponent)(self)))).Coroutine();
						return;
					}
					IL_0065:
					num = 2;
					break;
				}
			}
		}

		private static void ResumeScope(this DelayedNotificationComponent self, bool unlockBeforeEnter = true)
		{
			int num;
			if (unlockBeforeEnter)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				DelayedNotificationComponentSystem.EnterScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)self.CurrentScope));
				return;
			}
			DelayedNotificationComponentSystem.UnlockScope((DelayedNotificationComponent)(self));
			goto IL_0032;
		}

		public static void ExitScope(this DelayedNotificationComponent self, bool clearBeforeExit = false)
		{
			int num;
			if (clearBeforeExit)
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
				self.CurrentScope = (ENotificationScopeType)(0);
				self.Generation += 1;
				DelayedNotificationComponentSystem.UnlockScope((DelayedNotificationComponent)(self));
				return;
			}
			((DelayedNotificationComponent)(self)).ClearScope((ENotificationScopeType)((int)self.CurrentScope));
			goto IL_0020;
		}

		public static void ClearScope(this DelayedNotificationComponent self)
		{
			((DelayedNotificationComponent)(self)).ClearScope((ENotificationScopeType)((int)self.CurrentScope));
		}

		public unsafe static void ClearScope(this DelayedNotificationComponent self, ENotificationScopeType scope)
		{
			if (scope == ENotificationScopeType.None)
			{
				return;
			}
			int num = 1;
			ENotificationScopeType eNotificationScopeType = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					DelayedNotificationComponentSystem.ClearNotifications((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)scope));
					return;
				default:
					num = ((!DelayedNotificationComponentSystem.IsSingleScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)scope))) ? 2 : 0);
					break;
				case 2:
				{
					HashSet<ENotificationScopeType>.Enumerator enumerator = self.Scopes.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									eNotificationScopeType = ((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->Current;
									if (scope.HasFlag(eNotificationScopeType))
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									DelayedNotificationComponentSystem.ClearNotifications((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)eNotificationScopeType));
									break;
								case 1:
									if (((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 2;
										continue;
									}
									return;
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

		public static void ClearScopes(this DelayedNotificationComponent self)
		{
			self.Notifications.Clear();
		}

		public unsafe static bool Register(this DelayedNotificationComponent self, IDelayedNotificationData data)
		{
			int num = ((data != null) ? 3 : 0);
			ENotificationScopeType eNotificationScopeType = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (DelayedNotificationComponentSystem.IsSingleScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)((IDelayedNotificationData)(data)).ScopeType)) ? 5 : 1);
					break;
				case 5:
					DelayedNotificationComponentSystem.AddNotification((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)((IDelayedNotificationData)(data)).ScopeType), (IDelayedNotificationData)(data));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((((IDelayedNotificationData)(data)).ScopeType == ENotificationScopeType.None) ? 4 : 2);
					break;
				default:
					Log.LogError((string)("[Notification] 禁止注册非法通知"));
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
				{
					HashSet<ENotificationScopeType>.Enumerator enumerator = self.Scopes.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0107:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										goto end_IL_00f3;
									}
									num = 1;
									continue;
								case 2:
									DelayedNotificationComponentSystem.AddNotification((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)eNotificationScopeType), (IDelayedNotificationData)(data));
									break;
								default:
									eNotificationScopeType = ((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->Current;
									if (((IDelayedNotificationData)(data)).ScopeType.HasFlag(eNotificationScopeType))
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_0107;
								continue;
								end_IL_00f3:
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
			}
		}

		public unsafe static bool Deregister(this DelayedNotificationComponent self, IDelayedNotificationData data)
		{
			int num = ((data == null) ? 2 : 0);
			ENotificationScopeType eNotificationScopeType = default;
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogError((string)("[Notification] 禁止注销非法通知"));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!DelayedNotificationComponentSystem.IsSingleScope((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)((IDelayedNotificationData)(data)).ScopeType))) ? 1 : 3);
					break;
				case 3:
					return DelayedNotificationComponentSystem.RemoveNotification((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)((IDelayedNotificationData)(data)).ScopeType), (IDelayedNotificationData)(data));
				case 1:
				{
					bool flag = (byte)(0) != 0;
					HashSet<ENotificationScopeType>.Enumerator enumerator = self.Scopes.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									flag |= DelayedNotificationComponentSystem.RemoveNotification((DelayedNotificationComponent)(self), (ENotificationScopeType)((int)eNotificationScopeType), (IDelayedNotificationData)(data));
									break;
								case 0:
									if (((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 2;
										continue;
									}
									return flag;
								default:
									eNotificationScopeType = ((HashSet<ENotificationScopeType>.Enumerator*)((nint)(&enumerator)))->Current;
									if (((IDelayedNotificationData)(data)).ScopeType.HasFlag(eNotificationScopeType))
									{
										num = 1;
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
		}

		[AsyncStateMachine(typeof(<Notify>d__10))]
		private unsafe static ETTask Notify(this DelayedNotificationComponent self)
		{
			<Notify>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DelayedNotificationComponentSystem.<Notify>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DispatchPendingWhileLocked>d__11))]
		public unsafe static ETTask DispatchPendingWhileLocked(this DelayedNotificationComponent self, Func<IDelayedNotificationData, bool> predicate)
		{
			<DispatchPendingWhileLocked>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.predicate = predicate;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DelayedNotificationComponentSystem.<DispatchPendingWhileLocked>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void LockScope(this DelayedNotificationComponent self)
		{
			self.ScopeLocked = (byte)(1) != 0;
			self.LockToken += 1;
			self.LockedAtMs = ((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow();
			((ETTask)(DelayedNotificationComponentSystem.Watchdog((DelayedNotificationComponent)(self), (self.LockToken)))).Coroutine();
		}

		private static void UnlockScope(this DelayedNotificationComponent self)
		{
			self.ScopeLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<Watchdog>d__14))]
		private unsafe static ETTask Watchdog(this DelayedNotificationComponent self, long lockToken)
		{
			<Watchdog>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.lockToken = lockToken;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(DelayedNotificationComponentSystem.<Watchdog>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsSingleScope(this DelayedNotificationComponent self, ENotificationScopeType scope)
		{
			return ((HashSet<ENotificationScopeType>)(self.Scopes)).Contains((ENotificationScopeType)((int)scope));
		}

		private static bool TryGetHandler(this DelayedNotificationComponent self, IDelayedNotificationData data, out IDelayedNotificationHandler handler)
		{
			int num = 1;
			System.Type value = default;
			System.Type type5 = default;
			System.Type type3 = default;
			while (true)
			{
				System.Type type4;
				switch (num)
				{
				case 4:
				{
					System.Type type6 = value;
					System.Type[] array = new System.Type[1];
					array[0] = type5;
					type4 = type6.MakeGenericType(array);
					goto IL_00ac;
				}
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					handler = null;
					type5 = data.GetType();
					num = (self.Handlers.TryGetValue(type5, out value) ? 0 : 3);
					break;
				case 0:
					if (value.IsGenericType)
					{
						num = 4;
						break;
					}
					type4 = value;
					goto IL_00ac;
				case 2:
					{
						System.Type type2 = type3;
						handler = Activator.CreateInstance(type2) as IDelayedNotificationHandler;
						return handler != null;
					}
					IL_00ac:
					type3 = type4;
					num = 2;
					break;
				}
			}
		}

		private static void AddNotification(this DelayedNotificationComponent self, ENotificationScopeType scope, IDelayedNotificationData data)
		{
			int num = 0;
			MaxBinaryHeap<IDelayedNotificationData> value = default;
			Comparison<IDelayedNotificationData> comparison2 = default;
			int num3 = default;
			Dictionary<int, MaxBinaryHeap<IDelayedNotificationData>> dictionary2 = default;
			while (true)
			{
				Dictionary<int, MaxBinaryHeap<IDelayedNotificationData>> dictionary;
				int num2;
				Comparison<IDelayedNotificationData> comparison;
				switch (num)
				{
				default:
					if (!self.Notifications.TryGetValue((int)scope, out value))
					{
						num = 3;
						break;
					}
					goto IL_0089;
				case 3:
					dictionary = self.Notifications;
					num2 = (int)scope;
					comparison = <>c.<>9__17_0;
					if (comparison == null)
					{
						comparison2 = comparison;
						num3 = num2;
						dictionary2 = dictionary;
						num = 2;
						break;
					}
					goto IL_00a3;
				case 4:
					value = (dictionary2[num3] = new MaxBinaryHeap<IDelayedNotificationData>(Comparer<IDelayedNotificationData>.Create(comparison2)));
					goto IL_0089;
				case 2:
					dictionary = dictionary2;
					num2 = num3;
					comparison = (<>c.<>9__17_0 = (IDelayedNotificationData lhs, IDelayedNotificationData rhs) =>
					{
						int num4 = 0;
						while (true)
						{
							switch (num4)
							{
							default:
							{
								int num5 = ((int)((IDelayedNotificationData)(lhs)).CategoryType).CompareTo((int)((IDelayedNotificationData)(rhs)).CategoryType);
								if (num5 != 0)
								{
									return num5;
								}
								break;
							}
							case 1:
								return ((IDelayedNotificationData)(lhs)).PriorityInCategory.CompareTo(((IDelayedNotificationData)(rhs)).PriorityInCategory);
							}
							num4 = 1;
						}
					});
					goto IL_00a3;
				case 1:
					{
						((MaxBinaryHeap<IDelayedNotificationData>)(value)).Push((IDelayedNotificationData)(data));
						return;
					}
					IL_0089:
					num = 1;
					break;
					IL_00a3:
					comparison2 = comparison;
					num3 = num2;
					dictionary2 = dictionary;
					num = 4;
					break;
				}
			}
		}

		private static bool RemoveNotification(this DelayedNotificationComponent self, ENotificationScopeType scope, IDelayedNotificationData data)
		{
			int num = 1;
			MaxBinaryHeap<IDelayedNotificationData> value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((MaxBinaryHeap<IDelayedNotificationData>)(value)).Remove((IDelayedNotificationData)(data));
				}
				num = ((!self.Notifications.TryGetValue((int)scope, out value)) ? 2 : 0);
			}
		}

		private static void ClearNotifications(this DelayedNotificationComponent self, ENotificationScopeType scope)
		{
			int num = 0;
			MaxBinaryHeap<IDelayedNotificationData> value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.Notifications.TryGetValue((int)scope, out value))
					{
						return;
					}
					break;
				case 1:
					((MaxBinaryHeap<IDelayedNotificationData>)(value)).Clear();
					return;
				}
				num = 1;
			}
		}

		private static void RefreshScopes(this DelayedNotificationComponent self)
		{
			switch (0)
			{
			default:
			{
				self.Scopes = new HashSet<ENotificationScopeType>();
				IEnumerator enumerator = Enum.GetValues(typeof(ENotificationScopeType)).GetEnumerator();
				try
				{
					ENotificationScopeType eNotificationScopeType = default;
					int num2 = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
								eNotificationScopeType = (ENotificationScopeType)enumerator.Current;
								num2 = (int)eNotificationScopeType;
								if (num2 != 0)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (ExprUtility.And((num2), (num2 - (1))) == 0)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((HashSet<ENotificationScopeType>)(self.Scopes)).Add((ENotificationScopeType)((int)eNotificationScopeType));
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		private unsafe static void RefreshHandlers(this DelayedNotificationComponent self)
		{
			switch (0)
			{
			default:
			{
				self.Handlers = new Dictionary<System.Type, System.Type>();
				HashSet<System.Type>.Enumerator enumerator = ((EventSystem)(Singleton<EventSystem>.Instance)).GetTypes((System.Type)(typeof(DelayedNotificationHandlerAttribute))).GetEnumerator();
				try
				{
					System.Type type2 = default;
					System.Type key = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							case 3:
								if (!type2.IsAbstract)
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (typeof(IDelayedNotificationHandler).IsAssignableFrom(type2))
								{
									num = 5;
									continue;
								}
								break;
							case 5:
								if (DelayedNotificationComponentSystem.TryGetNotificationType((System.Type)(type2), out *(System.Type*)((UIntPtr)(&key))))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								self.Handlers[key] = type2;
								break;
							default:
								type2 = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current;
								if (!type2.IsInterface)
								{
									num = 3;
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

		private static bool TryGetNotificationType(System.Type handlerType, out System.Type notification)
		{
			System.Type[] genericArguments = default;
						goto __obf_state_89_default;
			__obf_state_89_7:
				genericArguments = handlerType.GetGenericArguments();
				if (genericArguments.Length == (1))
				{
					goto __obf_state_89_6;
				}
				goto IL_00b7;
			__obf_state_89_5:
				if (!(handlerType != typeof(object)))
				{
					goto IL_00e2;
				}
				goto __obf_state_89_1;
			__obf_state_89_1:
				if (handlerType.IsGenericType)
				{
					goto __obf_state_89_0;
				}
				goto IL_00b7;
			__obf_state_89_0:
				if (handlerType.GetGenericTypeDefinition() == typeof(DelayedNotificationHandler<>))
				{
					goto __obf_state_89_7;
				}
				goto IL_00b7;
			__obf_state_89_default:
				notification = null;
				goto IL_00dd;
			__obf_state_89_6:
				notification = genericArguments[0];
				return (byte)(1) != 0;
			__obf_state_89_4:
				handlerType = handlerType.BaseType;
				goto IL_00dd;
			__obf_state_89_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00dd:
				if ((object)handlerType != null)
				{
					goto __obf_state_89_5;
				}
				goto IL_00e2;
			IL_00e2:
				goto __obf_state_89_3;
			IL_00b7:
				goto __obf_state_89_4;


		}

		public static DelayedNotificationComponent DelayedNotificationComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<DelayedNotificationComponent>();
		}
	}
}
