namespace VGame.UniScript.Impl
{
	public class WaitHandler : AsyncNodeHandler<Wait>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public Wait flowNode;

			internal FP <RegisterPorts>b__0()
			{
				return ((Wait)(flowNode)).timeLeft;
			}

			internal FP <RegisterPorts>b__1()
			{
				return ((Wait)(flowNode)).normalized;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Wait flowNode;

			public AsyncNode.Flag cancel;

			private FP <time>5__2;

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
					int num2 = ((num != 0) ? 0 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<time>5__2 = ((ValueInput<FP>)(flowNode.time)).value;
							((Wait)(flowNode)).timeLeft = (<time>5__2);
							goto IL_005d;
						case 2:
							if (!((AsyncNode.Flag)(cancel)).Cancel)
							{
								goto IL_005d;
							}
							goto IL_02a8;
						case 3:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 8:
							num2 = ((!(((Wait)(flowNode)).timeLeft) > ((0))) ? 7 : 6);
							continue;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0142;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(WaitHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 6:
							((Wait)(flowNode)).timeLeft = ((<time>5__2) - (((Node)(flowNode)).elapsedTime));
							((Wait)(flowNode)).timeLeft = (TSMath.Max((((Wait)(flowNode)).timeLeft), ((0))));
							((Wait)(flowNode)).normalized = ((((Wait)(flowNode)).timeLeft) / (<time>5__2));
							eTTask = ((ETTask<bool>)(((ILogicThreadWait)(((Node)(flowNode)).BattleTimer())).WaitFrameAsync((ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0142;
						case 5:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 2;
								continue;
							}
							goto IL_02a8;
						case 7:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_02a8:
							num2 = 3;
							continue;
							IL_0142:
							num2 = 5;
							continue;
							IL_005d:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		public override void RegisterPorts(Wait flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0071;
			IL_0071:
			num = 2;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass0_0 obj = default;
			ValueInput<FP> valueInput = default;
			Wait wait = default;
			while (true)
			{
				Wait wait2;
				ValueInput<FP> valueInput2;
				switch (num)
				{
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.flowNode = flowNode;
					((AsyncNodeHandler<Wait>)(this)).RegisterPorts((Wait)(obj.flowNode));
					wait2 = obj.flowNode;
					valueInput2 = ((FlowNode)(obj.flowNode)).AddValueInput<FP>((string)("time"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						wait = wait2;
						num = 3;
						continue;
					}
					goto IL_00d1;
				case 3:
					wait2 = wait;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (ExprUtility.Add((789919586), (-423732233))));
					goto IL_00d1;
				case 0:
					{
						wait.time = valueInput;
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("timeLeft"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.flowNode)).AddValueOutput((string)("normalized"), (ValueHandler<FP>)(new ValueHandler<FP>(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_00d1:
					valueInput = valueInput2;
					wait = wait2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((51599095), (-6797795))));
			goto IL_0071;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(Wait flowNode, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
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
				<Invoke>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.flowNode = flowNode;
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WaitHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((528717377));
			goto IL_0020;
		}
	}
}
