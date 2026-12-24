namespace VGame.UniScript.Impl
{
	public class WaitForFramesHandler : AsyncNodeHandler<WaitForFrames>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Invoke>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WaitForFrames flowNode;

			public AsyncNode.Flag cancel;

			private int <frames>5__2;

			private int <i>5__3;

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
					int num2 = ((num == 0) ? 3 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
						{
							int num3 = <i>5__3;
							<i>5__3 = num3 + (1);
							goto IL_0207;
						}
						case 2:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 4;
								continue;
							}
							goto IL_0127;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(WaitForFramesHandler.<Invoke>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 9:
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011b;
						case 4:
							if (!((AsyncNode.Flag)(cancel)).Cancel)
							{
								num2 = 8;
								continue;
							}
							goto IL_0127;
						case 5:
							num2 = ((<i>5__3 >= <frames>5__2) ? 7 : 6);
							continue;
						case 6:
							eTTask = ((ETTask<bool>)(((ILogicThreadWait)(((Node)(flowNode)).BattleTimer())).WaitFrameAsync((ETCancellationToken)(((AsyncNode.Flag)(cancel)).GraphCancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011b;
						default:
							<frames>5__2 = ((ValueInput<int>)(flowNode.frames)).value;
							<i>5__3 = 0;
							goto IL_0207;
						case 7:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0207:
							num2 = 5;
							continue;
							IL_0127:
							num2 = 9;
							continue;
							IL_011b:
							num2 = 2;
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

		public override void RegisterPorts(WaitForFrames flowNode)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			ValueInput<int> valueInput = default;
			WaitForFrames waitForFrames = default;
			while (true)
			{
				WaitForFrames waitForFrames2;
				ValueInput<int> valueInput2;
				switch (num)
				{
				case 1:
					((AsyncNodeHandler<WaitForFrames>)(this)).RegisterPorts((WaitForFrames)(flowNode));
					waitForFrames2 = flowNode;
					valueInput2 = ((FlowNode)(flowNode)).AddValueInput<int>((string)("frames"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						waitForFrames = waitForFrames2;
						num = 2;
						continue;
					}
					goto IL_00a3;
				case 2:
					waitForFrames2 = waitForFrames;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (0x5BAA140A ^ 1321675211));
					goto IL_00a3;
				case 3:
					{
						waitForFrames.frames = valueInput;
						return;
					}
					IL_00a3:
					valueInput = valueInput2;
					waitForFrames = waitForFrames2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((185352388));
			goto IL_0029;
		}

		[AsyncStateMachine(typeof(<Invoke>d__1))]
		protected unsafe override ETTask<bool> Invoke(WaitForFrames flowNode, Flow f, AsyncNode.Flag cancel)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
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
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WaitForFramesHandler.<Invoke>d__1*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((508988317));
			goto IL_003a;
		}
	}
}
