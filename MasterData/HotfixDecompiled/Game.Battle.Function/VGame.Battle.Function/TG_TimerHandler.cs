namespace VGame.Battle.Function
{
	public class TG_TimerHandler : AFlowNodeHandler<TG_Timer>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Repeat>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TG_Timer flowNode;

			private ETCancellationToken <token>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(flowNode)).BattleTimer())).WaitAsync(((flowNode.intervalTime)), (ETCancellationToken)(<token>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						default:
							<token>5__2 = ((Node)(flowNode)).graph.cancellationToken;
							goto IL_00ac;
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 4:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 5;
								continue;
							}
							break;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(TG_TimerHandler.<Repeat>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 5:
							{
								((FlowOutput)(flowNode.exec)).Call((default));
								goto IL_00ac;
							}
							IL_0054:
							num2 = 4;
							continue;
							IL_00ac:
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
					<token>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<token>5__2 = null;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public override void OnPostGraphStarted(TG_Timer flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0043;
			IL_0043:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((flowNode.intervalTime >= 100) ? 2 : 3);
					continue;
				case 3:
					Log.Error((string)(ZString.Format((string)("错误的intervalTime: {0}"), (flowNode.intervalTime))));
					return;
				case 2:
					((ETTask)(TG_TimerHandler.Repeat((TG_Timer)(flowNode)))).Coroutine();
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((1414728917), (-1021615123))));
			goto IL_0043;
		}

		[AsyncStateMachine(typeof(<Repeat>d__1))]
		private unsafe static ETTask Repeat(TG_Timer flowNode)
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
				<Repeat>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.flowNode = flowNode;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TG_TimerHandler.<Repeat>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((305709807));
			goto IL_0020;
		}

		public override void RegisterPorts(TG_Timer flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			TG_Timer tG_Timer = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TG_Timer tG_Timer2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 0:
					tG_Timer2 = tG_Timer;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (456080239));
					goto IL_0088;
				case 3:
					tG_Timer2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_Timer = tG_Timer2;
						num = 0;
						continue;
					}
					goto IL_0088;
				case 1:
					{
						tG_Timer.exec = flowOutput;
						return;
					}
					IL_0088:
					flowOutput = flowOutput2;
					tG_Timer = tG_Timer2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((426379827));
			goto IL_0020;
		}
	}
}
