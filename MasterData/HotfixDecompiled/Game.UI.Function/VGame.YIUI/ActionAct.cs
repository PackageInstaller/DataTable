namespace VGame.YIUI
{
	public class ActionAct : IPresentationAct
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Execute>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public ActionAct <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ActionAct actionAct = <>4__this;
				EActResult eActResult;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					System.Action action2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c1;
						case 5:
							action2();
							goto case 2;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c1;
						case 2:
							num2 = 3;
							continue;
						case 6:
						{
							((ETTask)(eTTask)).GetResult();
							System.Action action = actionAct._action;
							if (action == null)
							{
								action2 = action;
								num2 = 2;
							}
							else
							{
								action2 = action;
								num2 = 5;
							}
							continue;
						}
						case 3:
							{
								eActResult = (EActResult)(0);
								break;
							}
							IL_00c1:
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
					((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((EActResult)((int)eActResult));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly System.Action _action;

		public string DebugName { get; }

		public int TimeoutMs => ExprUtility.Multiply((-1691519837), (0));

		public ActionAct(System.Action action, string debugName = null)
		{
			int num = 2;
			object obj = default;
			ActionAct actionAct = default;
			while (true)
			{
				ActionAct actionAct2;
				string text;
				switch (num)
				{
				default:
					base..ctor();
					_action = action;
					actionAct2 = this;
					text = debugName;
					if (text == null)
					{
						obj = text;
						actionAct = actionAct2;
						num = 1;
						break;
					}
					goto IL_004a;
				case 1:
					actionAct2 = actionAct;
					text = "Action";
					goto IL_004a;
				case 0:
					{
						actionAct.DebugName = (string)obj;
						return;
					}
					IL_004a:
					obj = text;
					actionAct = actionAct2;
					num = 0;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<Execute>d__7))]
		public unsafe ETTask<EActResult> Execute(PresentationContext context)
		{
			<Execute>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
