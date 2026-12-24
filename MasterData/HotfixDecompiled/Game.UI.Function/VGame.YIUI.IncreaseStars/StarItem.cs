namespace VGame.YIUI.IncreaseStars
{
	public sealed class StarItem : StarItemBase
	{
		public enum EStarStatus
		{
			Normal,
			Active,
			Default
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayUpgradeAnim>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StarItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StarItem starItem = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							starItem.Status = (EStarStatus)ExprUtility.Multiply((-1691519837), (0));
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019b;
						case 0:
							eTTask = ((ETTask)(((Animator)(((VGame.YIUI.IncreaseStars.StarItemBase)(starItem)).u_ComStarItemAnimator)).PlayAndWaitAnimation((ActiveAnimHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_019b;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							{
								if (starItem.Status == (EStarStatus)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num2 = 0;
									continue;
								}
								break;
							}
							IL_019b:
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
		private struct <SetStarStatus>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public int index;

			public int level;

			public StarItem <>4__this;

			public bool isSuccess;

			private object <>u__1;

			private void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StarItem starItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 7 : 4);
					ETTask awaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(awaiter)).GetResult();
							if (starItem.Status == (EStarStatus)(1))
							{
								num2 = 5;
								break;
							}
							goto end_IL_0034;
						case 5:
							if (!isSuccess)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0034;
						case 6:
							starItem.Status = (EStarStatus)(0);
							goto IL_00d0;
						case 8:
							((ETTask)(((Animator)(((VGame.YIUI.IncreaseStars.StarItemBase)(starItem)).u_ComStarItemAnimator)).PlayAndWaitAnimation((LoopAnimHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
							goto end_IL_0034;
						case 4:
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b7;
						case 1:
							starItem.Status = (EStarStatus)2;
							goto IL_00d0;
						case 2:
							((GameObject)(((UnityEngine.Component)(((VGame.YIUI.IncreaseStars.StarItemBase)(starItem)).u_ComNormalRectTransform)).gameObject)).SetActive((((starItem.Status == (EStarStatus)(0)) ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((VGame.YIUI.IncreaseStars.StarItemBase)(starItem)).u_ComActiveRectTransform)).gameObject)).SetActive((((starItem.Status == (EStarStatus)(1)) ? ((byte)1) : ((byte)0))) != 0);
							((Behaviour)(((VGame.YIUI.IncreaseStars.StarItemBase)(starItem)).u_ComDefault_starImage)).enabled = (((starItem.Status == (EStarStatus)2) ? ((byte)1) : ((byte)0))) != 0;
							awaiter = ((ETTask)(((Animator)(((VGame.YIUI.IncreaseStars.StarItemBase)(starItem)).u_ComStarItemAnimator)).PlayAndWaitAnimation((ShowAnimHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_02b7;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						default:
							{
								num2 = ((index > level) ? 1 : 6);
								break;
							}
							IL_00d0:
							num2 = 2;
							break;
							IL_02b7:
							num2 = 3;
							break;
						}
						continue;
						end_IL_0034:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly int _maxLevel = 5;

		private static readonly int ShowAnimHash = Animator.StringToHash((string)("UI_StartItem_Show"));

		private static readonly int LoopAnimHash = Animator.StringToHash((string)("UI_StartItem_Loop"));

		private static readonly int ActiveAnimHash = Animator.StringToHash((string)("UI_StartItem_Active"));

		public EStarStatus Status;

		[AsyncStateMachine(typeof(<PlayUpgradeAnim>d__6))]
		public unsafe ETTask PlayUpgradeAnim()
		{
			<PlayUpgradeAnim>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetStarStatus>d__7))]
		public void SetStarStatus(int index, int level, bool isSuccess = false)
		{
			<SetStarStatus>d__7 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.index = index;
			stateMachine.level = level;
			stateMachine.isSuccess = isSuccess;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}
	}
}
