namespace VGame.UniScript.Impl
{
	public class WaitForOneFrameHandler : AsyncNodeHandler<WaitForOneFrame>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WaitForOneFrame flowNode;

			public AsyncNode.Flag cancel;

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
					ETTask<bool> eTTask = default;
					int num3 = default;
					while (true)
					{
						int num4;
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(WaitForOneFrameHandler.<Invoke>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							num4 = 0;
							goto IL_0187;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00da;
						case 6:
							num4 = (((((AsyncNode.Flag)(cancel)).Cancel ? 1 : 0) == 0) ? 1 : 0);
							goto IL_0187;
						default:
							eTTask = ((ETTask<bool>)(((ILogicThreadWait)(((Node)(flowNode)).BattleTimer())).WaitFrameAsync((ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00da;
						case 5:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 3 : 6);
							continue;
						case 4:
							{
								flag = (byte)num3 != 0;
								break;
							}
							IL_0187:
							num3 = num4;
							num2 = 4;
							continue;
							IL_00da:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<Invoke>d__0))]
		protected unsafe override ETTask<bool> Invoke(WaitForOneFrame flowNode, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<Invoke>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.flowNode = flowNode;
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WaitForOneFrameHandler.<Invoke>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Add((2108416326), (-1988894889))));
			goto IL_0038;
		}
	}
}
