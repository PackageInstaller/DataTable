namespace VGame.UniScript.Impl
{
	public class WaitUntilHandler : AsyncNodeHandler<Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil flowNode;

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
					if (num != 0)
					{
						goto IL_019f;
					}
					int num2 = 7;
					goto IL_0030;
					IL_0030:
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!((AsyncNode.Flag)(cancel)).IsCanceled)
							{
								num2 = 2;
								continue;
							}
							goto IL_0070;
						default:
							eTTask = ((ETTask<bool>)(((ILogicThreadWait)(((Node)(flowNode)).BattleTimer())).WaitFrameAsync((ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0135;
						case 6:
							flag = (byte)(0) != 0;
							goto end_IL_0030;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(WaitUntilHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 6;
								continue;
							}
							break;
						case 2:
							if (!((ValueInput<bool>)(flowNode.condition)).GetValue())
							{
								num2 = 3;
								continue;
							}
							goto IL_0070;
						case 7:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0135;
						case 1:
							{
								flag = (((AsyncNode.Flag)(cancel)).IsCanceled ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
								goto end_IL_0030;
							}
							IL_0135:
							num2 = 0;
							continue;
							IL_0070:
							num2 = 1;
							continue;
						}
						goto IL_019f;
						continue;
						end_IL_0030:
						break;
					}
					goto end_IL_0024;
					IL_019f:
					num2 = 4;
					goto IL_0030;
					end_IL_0024:;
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

		public override void RegisterPorts(Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil waitUntil = default;
			ValueInput<bool> valueInput = default;
			while (true)
			{
				Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil waitUntil2;
				ValueInput<bool> valueInput2;
				switch (num)
				{
				case 2:
					waitUntil2 = waitUntil;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (47845862));
					goto IL_00a6;
				case 3:
					((AsyncNodeHandler<Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil>)(this)).RegisterPorts((Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil)(flowNode));
					waitUntil2 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<bool>((string)("Condition"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						waitUntil = waitUntil2;
						num = 2;
						continue;
					}
					goto IL_00a6;
				case 1:
					{
						waitUntil.condition = valueInput;
						return;
					}
					IL_00a6:
					valueInput = valueInput2;
					waitUntil = waitUntil2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-1997815971), (-1899783081))));
			goto IL_0020;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(Game.Base.UniScript.FlowCanvas.Nodes.WaitUntil flowNode, Flow f, AsyncNode.Flag cancel)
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
			{
				<Invoke>d__1 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.flowNode = flowNode;
				obj.cancel = cancel;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WaitUntilHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((340186273));
			goto IL_0040;
		}
	}
}
