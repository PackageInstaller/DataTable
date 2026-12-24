namespace VGame.YIUI
{
	public class FunctionUnlockPresentAct : IPresentationAct
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Execute>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public FunctionUnlockPresentAct <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FunctionUnlockPresentAct CS$<>8__locals2 = <>4__this;
				EActResult eActResult;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<EActResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eActResult = (EActResult)(1);
							break;
						case 4:
							eTTask = ((ETTask<EActResult>)(PresentationEventActHelper.WaitCallback((Func<System.Action, Evt_UI_FunctionUnlockPresent>)((Func<System.Action, Evt_UI_FunctionUnlockPresent>)((System.Action cb) => new Evt_UI_FunctionUnlockPresent
							{
								SystemType = CS$<>8__locals2._systemType,
								CompleteCallback = cb
							}))))).GetAwaiter();
							if (!((ETTask<EActResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00b0;
						default:
							num2 = ((CS$<>8__locals2._systemType == ESystemType.Unknown) ? 2 : 4);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask<EActResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b0;
						case 5:
							{
								eActResult = ((ETTask<EActResult>)(eTTask)).GetResult();
								break;
							}
							IL_00b0:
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
					((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		private readonly ESystemType _systemType;

		public string DebugName => ZString.Concat((string)("FunctionUnlock_"), (ESystemType)((int)_systemType));

		public int TimeoutMs { get; set; } = 30000;

		public FunctionUnlockPresentAct(ESystemType systemType)
		{
			_systemType = systemType;
		}

		[AsyncStateMachine(typeof(<Execute>d__8))]
		public unsafe ETTask<EActResult> Execute(PresentationContext context)
		{
			<Execute>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
