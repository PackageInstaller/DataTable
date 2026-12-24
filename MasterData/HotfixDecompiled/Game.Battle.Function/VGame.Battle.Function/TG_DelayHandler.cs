namespace VGame.Battle.Function
{
	public class TG_DelayHandler : AFlowNodeHandler<TG_Delay>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Delay>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TG_Delay flowNode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						case 3:
							((FlowOutput)(flowNode.exec)).Call((default));
							goto end_IL_002d;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(TG_DelayHandler.<Delay>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 2:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 3;
								break;
							}
							goto end_IL_002d;
						default:
							{
								eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(flowNode)).BattleTimer())).WaitAsync(((flowNode.delayTime)), (ETCancellationToken)(((Node)(flowNode)).graph.cancellationToken)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									break;
								}
								goto IL_0078;
							}
							IL_0078:
							num2 = 2;
							break;
						}
						continue;
						end_IL_002d:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		public override void OnPostGraphStarted(TG_Delay flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ETTask)(((TG_DelayHandler)(this)).Delay((TG_Delay)(flowNode)))).Coroutine();
				return;
			}
			TraceRt.E0((372525606));
			goto IL_0040;
		}

		public override void RegisterPorts(TG_Delay flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 2;
			goto IL_000b;
			IL_000b:
			TG_Delay tG_Delay = default;
			FlowOutput flowOutput = default;
			while (true)
			{
				TG_Delay tG_Delay2;
				FlowOutput flowOutput2;
				switch (num)
				{
				case 1:
					tG_Delay2 = tG_Delay;
					flowOutput2 = flowOutput;
					TraceRt.WO((flowOutput2), (246136145));
					goto IL_009d;
				case 2:
					tG_Delay2 = flowNode;
					flowOutput2 = ((FlowNode)(flowNode)).AddFlowOutput((string)("Exec"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput = flowOutput2;
						tG_Delay = tG_Delay2;
						num = 1;
						continue;
					}
					goto IL_009d;
				case 3:
					{
						tG_Delay.exec = flowOutput;
						return;
					}
					IL_009d:
					flowOutput = flowOutput2;
					tG_Delay = tG_Delay2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-300757912), (-297155705))));
			goto IL_0037;
		}

		[AsyncStateMachine(typeof(<Delay>d__2))]
		public unsafe ETTask Delay(TG_Delay flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<Delay>d__2 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.flowNode = flowNode;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(TG_DelayHandler.<Delay>d__2*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((355639833));
			goto IL_0018;
		}
	}
}
