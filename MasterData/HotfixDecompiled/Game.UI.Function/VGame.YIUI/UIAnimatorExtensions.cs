namespace VGame.YIUI
{
	public static class UIAnimatorExtensions
	{
		public class AnimationState
		{
			public ETCancellationToken cancellationToken;

			public System.Action DestroyCallback;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public AnimationState state;

			public Animator self;

			public int waitFrame;

			public int layerIndex;

			public int stateHash;

			public float endNormalizedTime;

			internal void <PlayAndWaitAnimation>b__0()
			{
				((ETCancellationToken)(state.cancellationToken)).Cancel();
				_animatorStates.Remove(self);
			}

			internal unsafe bool <PlayAndWaitAnimation>b__1()
			{
				int num = 5;
				AnimatorStateInfo animatorStateInfo = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return ((!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime >= endNormalizedTime)) ? 1 : 0) == 0;
					default:
						num = ((!(UnityEngine.Object)(self)) ? 1 : 2);
						break;
					case 6:
					{
						int num2 = waitFrame;
						waitFrame = ExprUtility.Subtract((num2), (1));
						return (byte)(0) != 0;
					}
					case 2:
						num = ((waitFrame > 0) ? 6 : 4);
						break;
					case 4:
						animatorStateInfo = ((Animator)(self)).GetCurrentAnimatorStateInfo((layerIndex));
						num = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != stateHash) ? 0 : 3);
						break;
					case 1:
						return (byte)(1) != 0;
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public Animator self;

			public int layerIndex;

			public int nameHash;

			public float targetTime;

			internal unsafe bool <WaitCurrentAnimationEnd>b__0()
			{
				int num = 2;
				AnimatorStateInfo animatorStateInfo = default;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!(UnityEngine.Object)(self)) ? 3 : 1);
						break;
					case 1:
						animatorStateInfo = ((Animator)(self)).GetCurrentAnimatorStateInfo((layerIndex));
						num = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != nameHash) ? 0 : 4);
						break;
					case 3:
						return (byte)(1) != 0;
					case 4:
						return ((!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime >= targetTime)) ? 1 : 0) == 0;
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public Animator self;

			public int layerIndex;

			public int stateHash;

			public float endNormalizedTime;

			internal unsafe bool <PlayAndWaitAnimationEnd>b__0()
			{
				int num = 0;
				AnimatorStateInfo animatorStateInfo = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime >= endNormalizedTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 1:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					default:
						num = ((UnityEngine.Object)(self) ? 3 : 1);
						break;
					case 3:
						animatorStateInfo = ((Animator)(self)).GetCurrentAnimatorStateInfo((layerIndex));
						num = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != stateHash) ? 4 : 2);
						break;
					case 4:
						return (byte)(1) != 0;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAndWaitAnimation>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Animator self;

			public int layerIndex;

			public int stateHash;

			public float endNormalizedTime;

			public float startNormalizedTime;

			public bool isInitHide;

			public int delayTime;

			public int delayFrame;

			private <>c__DisplayClass4_0 <>8__1;

			private CanvasGroup <canvasGroup>5__2;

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
						3 => 25, 
						2 => 12, 
						0 => 16, 
						1 => 24, 
						_ => 8, 
					};
					ETTask eTTask = default;
					DestroyMonitor destroyMonitor2 = default;
					while (true)
					{
						switch (num2)
						{
						case 28:
							if (<>8__1.layerIndex < 0)
							{
								break;
							}
							num2 = 7;
							continue;
						default:
							<>8__1 = new <>c__DisplayClass4_0();
							<>8__1.self = self;
							<>8__1.layerIndex = layerIndex;
							<>8__1.stateHash = stateHash;
							<>8__1.endNormalizedTime = endNormalizedTime;
							if ((UnityEngine.Object)(<>8__1.self) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 28;
							continue;
						case 32:
							((Animator)(<>8__1.self)).CancelCurrentAnimation();
							if (!_animatorStates.ContainsKey(<>8__1.self))
							{
								num2 = 15;
								continue;
							}
							goto IL_02a8;
						case 23:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0749;
						case 14:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_06d7;
						case 9:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 24:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02cf;
						case 3:
							((DestroyMonitor)(destroyMonitor2)).AddDestroyCallback((System.Action)(<>8__1.state.DestroyCallback));
							goto case 19;
						case 13:
							if (delayFrame > 0)
							{
								num2 = 31;
								continue;
							}
							goto IL_06d7;
						case 30:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014c;
						case 10:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((delayTime), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_014c;
						case 0:
						{
							((ETTask)(eTTask)).GetResult();
							int num3 = <>8__1.waitFrame;
							<>8__1.waitFrame = num3 - (1);
							if ((UnityEngine.Object)(<canvasGroup>5__2))
							{
								num2 = 26;
								continue;
							}
							goto IL_062e;
						}
						case 17:
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() =>
							{
								int num4 = 5;
								AnimatorStateInfo animatorStateInfo = default;
								while (true)
								{
									switch (num4)
									{
									case 3:
										return ((!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime >= <>8__1.endNormalizedTime)) ? 1 : 0) == 0;
									default:
										num4 = ((!(UnityEngine.Object)(<>8__1.self)) ? 1 : 2);
										break;
									case 6:
									{
										int num5 = <>8__1.waitFrame;
										<>8__1.waitFrame = ExprUtility.Subtract((num5), (1));
										return (byte)(0) != 0;
									}
									case 2:
										num4 = ((<>8__1.waitFrame > 0) ? 6 : 4);
										break;
									case 4:
										animatorStateInfo = ((Animator)(<>8__1.self)).GetCurrentAnimatorStateInfo((<>8__1.layerIndex));
										num4 = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != <>8__1.stateHash) ? 0 : 3);
										break;
									case 1:
										return (byte)(1) != 0;
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
								}
							})), (ETCancellationToken)(_animatorStates[<>8__1.self].cancellationToken)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0158;
						case 4:
							<canvasGroup>5__2 = null;
							if (isInitHide)
							{
								num2 = 2;
								continue;
							}
							goto IL_0534;
						case 21:
							if (!(startNormalizedTime >= <>8__1.endNormalizedTime))
							{
								num2 = 32;
								continue;
							}
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0749;
						case 2:
							((Behaviour)(<>8__1.self)).enabled = (((byte)(0))) != 0;
							<canvasGroup>5__2 = ((UnityEngine.Component)(<>8__1.self)).GetOrAddComponent<CanvasGroup>();
							((CanvasGroup)(<canvasGroup>5__2)).alpha = (1913848805);
							goto IL_0534;
						case 20:
							if ((UnityEngine.Object)(<>8__1.self))
							{
								num2 = 29;
								continue;
							}
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_026a;
						case 11:
							if (delayTime > 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_026a;
						case 26:
							((CanvasGroup)(<canvasGroup>5__2)).alpha = (1908845755);
							goto IL_062e;
						case 31:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFramesAsync((delayFrame), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 22;
								continue;
							}
							goto IL_02cf;
						case 15:
							_animatorStates[<>8__1.self] = UIAnimatorExtensions.GetNewAnimationState();
							goto IL_02a8;
						case 29:
							((Behaviour)(<>8__1.self)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							((Animator)(<>8__1.self)).Play((<>8__1.stateHash), (<>8__1.layerIndex), (startNormalizedTime));
							<>8__1.waitFrame = 2;
							if (isInitHide)
							{
								num2 = 23;
								continue;
							}
							goto IL_062e;
						case 27:
							if (!(<>8__1.endNormalizedTime > 1908845755))
							{
								num2 = 21;
								continue;
							}
							break;
						case 19:
							num2 = 4;
							continue;
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0158;
						case 7:
							if (<>8__1.endNormalizedTime < 1913848805)
							{
								break;
							}
							num2 = 27;
							continue;
						case 22:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							<>8__1.state = _animatorStates[<>8__1.self];
							<>8__1.state.DestroyCallback = () =>
							{
								((ETCancellationToken)(<>8__1.state.cancellationToken)).Cancel();
								_animatorStates.Remove(<>8__1.self);
							};
							DestroyMonitor destroyMonitor = DestroyMonitor.GetOrAdd((GameObject)(((UnityEngine.Component)(<>8__1.self)).gameObject));
							if ((object)destroyMonitor == null)
							{
								destroyMonitor2 = destroyMonitor;
								num2 = 19;
							}
							else
							{
								destroyMonitor2 = destroyMonitor;
								num2 = 3;
							}
							continue;
						}
						case 18:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02cf:
							num2 = 5;
							continue;
							IL_06d7:
							num2 = 20;
							continue;
							IL_026a:
							num2 = 13;
							continue;
							IL_0534:
							num2 = 11;
							continue;
							IL_0749:
							num2 = 0;
							continue;
							IL_0158:
							num2 = 18;
							continue;
							IL_062e:
							num2 = 17;
							continue;
							IL_014c:
							num2 = 6;
							continue;
							IL_02a8:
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
					<>8__1 = null;
					<canvasGroup>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<canvasGroup>5__2 = null;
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
		private struct <PlayAndWaitAnimationEnd>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Animator self;

			public int layerIndex;

			public int stateHash;

			public float endNormalizedTime;

			public float startNormalizedTime;

			private <>c__DisplayClass8_0 <>8__1;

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
						2 => 11, 
						0 => 1, 
						1 => 9, 
						_ => 12, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 13:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() =>
							{
								int num3 = 0;
								AnimatorStateInfo animatorStateInfo = default;
								while (true)
								{
									switch (num3)
									{
									case 2:
										return ((!(((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime >= <>8__1.endNormalizedTime)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
									case 1:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									default:
										num3 = ((UnityEngine.Object)(<>8__1.self) ? 3 : 1);
										break;
									case 3:
										animatorStateInfo = ((Animator)(<>8__1.self)).GetCurrentAnimatorStateInfo((<>8__1.layerIndex));
										num3 = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash != <>8__1.stateHash) ? 4 : 2);
										break;
									case 4:
										return (byte)(1) != 0;
									}
								}
							})), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02e0;
						case 14:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0312;
						case 7:
							if (startNormalizedTime >= <>8__1.endNormalizedTime)
							{
								break;
							}
							num2 = 2;
							continue;
						case 2:
							((Animator)(<>8__1.self)).Play((<>8__1.stateHash), (<>8__1.layerIndex), (startNormalizedTime));
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02f0;
						case 0:
							if (<>8__1.layerIndex >= ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 5;
								continue;
							}
							break;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0312;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (<>8__1.endNormalizedTime > 1908845755)
							{
								break;
							}
							num2 = 7;
							continue;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e0;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							if (<>8__1.endNormalizedTime < 1913848805)
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f0;
						default:
							<>8__1 = new <>c__DisplayClass8_0();
							<>8__1.self = self;
							<>8__1.layerIndex = layerIndex;
							<>8__1.stateHash = stateHash;
							<>8__1.endNormalizedTime = endNormalizedTime;
							if ((UnityEngine.Object)(<>8__1.self) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_02e0:
							num2 = 4;
							continue;
							IL_0312:
							num2 = 13;
							continue;
							IL_02f0:
							num2 = 14;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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
		private struct <WaitCurrentAnimationEnd>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Animator self;

			public int layerIndex;

			public float normalizedTime;

			public int delayFrame;

			private <>c__DisplayClass7_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 11 : 12);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f1;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0310;
						case 2:
						{
							AnimatorStateInfo animatorStateInfo = ((Animator)(<>8__1.self)).GetCurrentAnimatorStateInfo((<>8__1.layerIndex));
							float num3 = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->normalizedTime;
							<>8__1.targetTime = Mathf.Floor((num3)) + normalizedTime;
							<>8__1.nameHash = ((AnimatorStateInfo*)((nint)(&animatorStateInfo)))->shortNameHash;
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() =>
							{
								int num5 = 2;
								AnimatorStateInfo animatorStateInfo2 = default;
								while (true)
								{
									switch (num5)
									{
									default:
										num5 = ((!(UnityEngine.Object)(<>8__1.self)) ? 3 : 1);
										break;
									case 1:
										animatorStateInfo2 = ((Animator)(<>8__1.self)).GetCurrentAnimatorStateInfo((<>8__1.layerIndex));
										num5 = ((((AnimatorStateInfo*)((nint)(&animatorStateInfo2)))->shortNameHash != <>8__1.nameHash) ? 0 : 4);
										break;
									case 3:
										return (byte)(1) != 0;
									case 4:
										return ((!(((AnimatorStateInfo*)((nint)(&animatorStateInfo2)))->normalizedTime >= <>8__1.targetTime)) ? 1 : 0) == 0;
									case 0:
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
								}
							})), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00f1;
						}
						case 8:
						{
							((ETTask)(eTTask)).GetResult();
							int num4 = ExprUtility.Subtract((delayFrame), (1));
							delayFrame = num4;
							goto IL_0243;
						}
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 13);
							continue;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0310;
						case 3:
							if (!(normalizedTime < 1913848805))
							{
								num2 = 7;
								continue;
							}
							break;
						case 4:
							if (<>8__1.layerIndex < 0)
							{
								break;
							}
							num2 = 3;
							continue;
						case 7:
							if (normalizedTime > 1908845755)
							{
								break;
							}
							goto IL_0243;
						case 10:
							num2 = ((delayFrame <= ExprUtility.Multiply((-1691519837), (0))) ? 2 : 0);
							continue;
						case 13:
							<>8__1 = new <>c__DisplayClass7_0();
							<>8__1.self = self;
							<>8__1.layerIndex = layerIndex;
							if ((UnityEngine.Object)(<>8__1.self) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 4;
							continue;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0243:
							num2 = 10;
							continue;
							IL_00f1:
							num2 = 1;
							continue;
							IL_0310:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		private static Dictionary<Animator, AnimationState> _animatorStates = new Dictionary<Animator, AnimationState>();

		public static void PlayAnimation(this Animator self, string animationName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(self) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((Behaviour)(self)).enabled = (((byte)(1))) != 0;
					((Animator)(self)).Rebind();
					((Animator)(self)).Update((1913848805));
					((Animator)(self)).Play((Animator.StringToHash((string)(animationName))), (0), (1913848805));
					return;
				}
				num = 0;
			}
		}

		public static ETTask PlayAndWaitAnimation(this Animator self, string animationName, float startNormalizedTime = 0f, float endNormalizedTime = 1f, int layerIndex = 0, int delayFrame = 0, int delayTime = 0, bool isInitHide = false)
		{
			return ((Animator)(self)).PlayAndWaitAnimation((Animator.StringToHash((string)(animationName))), (startNormalizedTime), (endNormalizedTime), (layerIndex), (delayFrame), (delayTime), ((isInitHide ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayAndWaitAnimation>d__4))]
		public unsafe static ETTask PlayAndWaitAnimation(this Animator self, int stateHash, float startNormalizedTime = 0f, float endNormalizedTime = 1f, int layerIndex = 0, int delayFrame = 0, int delayTime = 0, bool isInitHide = false)
		{
			<PlayAndWaitAnimation>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.stateHash = stateHash;
			obj.startNormalizedTime = startNormalizedTime;
			obj.endNormalizedTime = endNormalizedTime;
			obj.layerIndex = layerIndex;
			obj.delayFrame = delayFrame;
			obj.delayTime = delayTime;
			obj.isInitHide = isInitHide;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static AnimationState GetNewAnimationState()
		{
			return new AnimationState
			{
				cancellationToken = new ETCancellationToken()
			};
		}

		public static void CancelCurrentAnimation(this Animator animator)
		{
			int num = 5;
			DestroyMonitor destroyMonitor = default;
			AnimationState value = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 0;
					break;
				case 2:
				{
					DestroyMonitor destroyMonitor2 = DestroyMonitor.GetOrAdd((GameObject)(((UnityEngine.Component)(animator)).gameObject));
					if ((object)destroyMonitor2 == null)
					{
						destroyMonitor = destroyMonitor2;
						num = 6;
					}
					else
					{
						destroyMonitor = destroyMonitor2;
						num = 3;
					}
					break;
				}
				case 4:
					if (!_animatorStates.TryGetValue(animator, out value))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (value.DestroyCallback != null)
					{
						num = 2;
						break;
					}
					goto case 6;
				default:
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					((DestroyMonitor)(destroyMonitor)).RemoveDestroyCallback((System.Action)(value.DestroyCallback));
					goto case 6;
				case 0:
					((ETCancellationToken)(value.cancellationToken)).Cancel();
					_animatorStates.Remove(animator);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitCurrentAnimationEnd>d__7))]
		public unsafe static ETTask WaitCurrentAnimationEnd(this Animator self, float normalizedTime = 1f, int layerIndex = 0, int delayFrame = 2)
		{
			<WaitCurrentAnimationEnd>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.normalizedTime = normalizedTime;
			obj.layerIndex = layerIndex;
			obj.delayFrame = delayFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayAndWaitAnimationEnd>d__8))]
		public unsafe static ETTask PlayAndWaitAnimationEnd(this Animator self, int stateHash, float startNormalizedTime = 0f, float endNormalizedTime = 1f, int layerIndex = 0)
		{
			<PlayAndWaitAnimationEnd>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.stateHash = stateHash;
			obj.startNormalizedTime = startNormalizedTime;
			obj.endNormalizedTime = endNormalizedTime;
			obj.layerIndex = layerIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static ETCancellationToken GetETCancellationToken(this Animator self)
		{
			AnimationState value = default;
						goto __obf_state_33_default;
			__obf_state_33_default:
				if (!(UnityEngine.Object)(self) == (UnityEngine.Object)(null))
				{
					goto __obf_state_33_0;
				}
				goto IL_0037;
			__obf_state_33_0:
				if (_animatorStates.TryGetValue(self, out value))
				{
					if (value != null)
					{
						goto __obf_state_33_2;
					}
					return null;
				}
				goto IL_0037;
			__obf_state_33_2:
				{
					return value.cancellationToken;
				}
			IL_0037:
				return null;


		}
	}
}
