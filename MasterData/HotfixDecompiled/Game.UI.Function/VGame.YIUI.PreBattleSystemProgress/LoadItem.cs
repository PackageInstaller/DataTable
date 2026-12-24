namespace VGame.YIUI.PreBattleSystemProgress
{
	public sealed class LoadItem : LoadItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAnimation>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadItem <>4__this;

			public PreBattleSystemProgressPanel.LoadItemType itemType;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadItem loadItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 7);
					PreBattleSystemProgressPanel.LoadItemType loadItemType = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((Behaviour)(((LoadItemBase)(loadItem)).u_ComLoadItemAnimator)).enabled = (((byte)(1))) != 0;
							loadItemType = itemType;
							num2 = ((loadItemType == (PreBattleSystemProgressPanel.LoadItemType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 9);
							continue;
						case 2:
							eTTask = ((ETTask)(((Animator)(((LoadItemBase)(loadItem)).u_ComLoadItemAnimator)).PlayAndWaitAnimation((string)("Error"), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00be;
						case 10:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							eTTask = ((ETTask)(((Animator)(((LoadItemBase)(loadItem)).u_ComLoadItemAnimator)).PlayAndWaitAnimation((string)("Success"), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_006f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00be;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
							continue;
						case 9:
							{
								if (loadItemType != (PreBattleSystemProgressPanel.LoadItemType)2)
								{
									break;
								}
								num2 = 2;
								continue;
							}
							IL_00be:
							num2 = 10;
							continue;
							IL_006f:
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
		private struct <PlayAnimationWithPositon>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadItem <>4__this;

			public bool isLoad;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadItem loadItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30075), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							goto end_IL_0037;
						default:
							num2 = ((num != (1)) ? 1 : 0);
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							((ETTask)(eTTask)).GetResult();
							((UIBase)(loadItem)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0037;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 1:
							((UIBase)(loadItem)).SetActive((((byte)(1))) != 0);
							((Behaviour)(((LoadItemBase)(loadItem)).u_ComLoadItemAnimator)).enabled = (((byte)(1))) != 0;
							num2 = (isLoad ? 7 : 3);
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 7:
							eTTask = ((ETTask)(((Animator)(((LoadItemBase)(loadItem)).u_ComLoadItemAnimator)).PlayAndWaitAnimation((string)("Load"), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							break;
						case 3:
							{
								eTTask = ((ETTask)(((Animator)(((LoadItemBase)(loadItem)).u_ComLoadItemAnimator)).PlayAndWaitAnimation((string)("Exit"), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00ea;
							}
							IL_00ea:
							num2 = 8;
							continue;
						}
						num2 = 2;
						continue;
						end_IL_0037:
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

		private const int Play_ui_battlepre_checking_pop = 30075;

		public int Index { get; private set; }

		public void SetIndex(int _pos)
		{
			((LoadItem)(this)).Index = (_pos);
		}

		[AsyncStateMachine(typeof(<PlayAnimation>d__6))]
		public unsafe ETTask PlayAnimation(PreBattleSystemProgressPanel.LoadItemType itemType)
		{
			<PlayAnimation>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.itemType = itemType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ApplyStatus(PreBattleSystemProgressPanel.LoadItemType itemType)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Animator)(((LoadItemBase)(this)).u_ComLoadItemAnimator)).Play((string)("Success"), (0), (1908845755));
					goto IL_0056;
				case 1:
					((Animator)(((LoadItemBase)(this)).u_ComLoadItemAnimator)).Play((string)("Error"), (0), (1908845755));
					goto IL_0056;
				case 2:
					if (itemType == (PreBattleSystemProgressPanel.LoadItemType)2)
					{
						num = 1;
						break;
					}
					goto IL_0056;
				default:
					((Behaviour)(((LoadItemBase)(this)).u_ComLoadItemAnimator)).enabled = (((byte)(1))) != 0;
					num = ((itemType == (PreBattleSystemProgressPanel.LoadItemType)(1)) ? 0 : 2);
					break;
				case 3:
					{
						((Animator)(((LoadItemBase)(this)).u_ComLoadItemAnimator)).Update((1913848805));
						return;
					}
					IL_0056:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayAnimationWithPositon>d__8))]
		public unsafe ETTask PlayAnimationWithPositon(bool isLoad)
		{
			<PlayAnimationWithPositon>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.isLoad = isLoad;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
