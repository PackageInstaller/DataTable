namespace VGame.YIUI
{
	internal static class PresentationEventActHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitCallback>d__0<T> : IAsyncStateMachine where T : struct
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public Func<System.Action, T> eventFactory;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				int num = <>1__state;
				EActResult eActResult;
				try
				{
					ETTask tcs;
					bool signaled;
					ETTask awaiter;
					if (num != 0)
					{
						tcs = ETTask.Create((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						signaled = (byte)(0) != 0;
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Scene clientScene = YIUIComponent.ClientScene;
						T a = eventFactory(OnComplete);
						TraceRt.ViewEnter((84061739));
						eventSystem.Publish(clientScene, a);
						TraceRt.ViewExit();
						awaiter = ((ETTask)(tcs)).GetAwaiter();
						if (!((ETTask)(awaiter)).IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					((ETTask)(awaiter)).GetResult();
					eActResult = (EActResult)ExprUtility.Multiply((-1691519837), (0));
					void OnComplete()
					{
						if (!signaled)
						{
							signaled = (byte)(1) != 0;
							((ETTask)(tcs)).SetResult();
						}
					}
				}
				catch (Exception ex)
				{
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
					return;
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

		[AsyncStateMachine(typeof(<WaitCallback>d__0<>))]
		public unsafe static ETTask<EActResult> WaitCallback<T>(Func<System.Action, T> eventFactory) where T : struct
		{
			<WaitCallback>d__0<T> stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			stateMachine.eventFactory = eventFactory;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&stateMachine.<>t__builder)))->Task;
		}
	}
}
