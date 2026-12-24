namespace VGame.UniScript.Impl
{
	public class GS_WaitHandler : AFlowNodeHandler<GS_Wait>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public GS_Wait self;

			internal unsafe void <RegisterPorts>b__0(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0050;
				IL_0050:
				num = 3;
				goto IL_0008;
				IL_0008:
				GS_Wait gS_Wait2 = default;
				int num3 = default;
				while (true)
				{
					GS_Wait gS_Wait;
					int num2;
					switch (num)
					{
					case 0:
						gS_Wait = gS_Wait2;
						num2 = TraceRt.WI((num3), (372867000));
						goto IL_00f4;
					case 1:
						gS_Wait2.bFinish = (byte)num3 != 0;
						return;
					case 4:
						((FlowOutput)(self.finishPort)).Call((f));
						gS_Wait = self;
						num2 = 1;
						if (TraceRt.On)
						{
							num3 = num2;
							gS_Wait2 = gS_Wait;
							num = 0;
							continue;
						}
						goto IL_00f4;
					case 3:
						{
							((IBattleTimerService)(((Node)(self)).BattleTimer())).Remove(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref self.timerID)));
							if (!self.bFinish)
							{
								num = 4;
								continue;
							}
							return;
						}
						IL_00f4:
						num3 = num2;
						gS_Wait2 = gS_Wait;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((115483956));
				goto IL_0050;
			}

			internal unsafe void <RegisterPorts>b__1(Flow f)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((IBattleTimerService)(((Node)(self)).BattleTimer())).Remove(ref *(long*)((UIntPtr)Unsafe.AsPointer(ref self.timerID)));
					return;
				}
				TraceRt.E0((63967940));
				goto IL_002f;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecuteAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Flow f;

			public GS_WaitHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GS_WaitHandler gS_WaitHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							GS_Wait gS_Wait = (GS_Wait)((Flow*)((nint)Unsafe.AsPointer(ref f)))->node;
							((FlowOutput)(gS_Wait.startPort)).Call((f));
							eTTask = ((ETTask)(((GS_WaitHandler)(gS_WaitHandler)).Wait((GS_Wait)(gS_Wait), (f)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_011f;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(GS_WaitHandler.<ExecuteAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011f;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011f:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GS_Wait self;

			public Flow f;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 9 : 8);
					int num3 = default;
					GS_Wait gS_Wait = default;
					ETTask<bool> eTTask = default;
					int num5 = default;
					GS_Wait gS_Wait3 = default;
					ETCancellationToken cancellationToken = default;
					while (true)
					{
						GS_Wait gS_Wait4;
						int num6;
						GS_Wait gS_Wait2;
						int num4;
						switch (num2)
						{
						case 3:
							((FlowOutput)(self.finishPort)).Call((f));
							gS_Wait4 = self;
							num6 = 1;
							if (TraceRt.On)
							{
								num3 = num6;
								gS_Wait = gS_Wait4;
								num2 = 2;
								continue;
							}
							break;
						case 5:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 6;
								continue;
							}
							goto end_IL_0030;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_WaitHandler.<Wait>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							gS_Wait.bFinish = (byte)num3 != 0;
							goto end_IL_0030;
						case 2:
							gS_Wait4 = gS_Wait;
							num6 = TraceRt.WI((num3), (198804277));
							break;
						case 1:
							gS_Wait2 = self;
							num4 = 0;
							if (TraceRt.On)
							{
								num5 = num4;
								gS_Wait3 = gS_Wait2;
								num2 = 7;
								continue;
							}
							goto IL_027c;
						case 0:
							gS_Wait3.bFinish = (byte)num5 != 0;
							eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync(((FP)((float)((ValueInput<int>)(self.waitTime)).value / 474423589)), (ETCancellationToken)(cancellationToken)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0238;
						case 7:
							gS_Wait2 = gS_Wait3;
							num4 = TraceRt.WI((num5), (302708161));
							goto IL_027c;
						case 6:
							if (!self.bFinish)
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0030;
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0238;
						default:
							{
								cancellationToken = ((Node)(self)).graph.cancellationToken;
								if (((ETCancellationToken)(cancellationToken)).IsCancel())
								{
									goto end_IL_0030;
								}
								num2 = 1;
								continue;
							}
							IL_0238:
							num2 = 5;
							continue;
							IL_027c:
							num5 = num4;
							gS_Wait3 = gS_Wait2;
							num2 = 0;
							continue;
						}
						num3 = num6;
						gS_Wait = gS_Wait4;
						num2 = 4;
						continue;
						end_IL_0030:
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

		public override void RegisterPorts(GS_Wait self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_014f;
			IL_014f:
			num = 2;
			goto IL_0008;
			IL_0008:
			GS_Wait gS_Wait3 = default;
			FlowOutput flowOutput2 = default;
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput4 = default;
			GS_Wait gS_Wait5 = default;
			ValueInput<int> valueInput = default;
			GS_Wait gS_Wait = default;
			while (true)
			{
				GS_Wait gS_Wait4;
				FlowOutput flowOutput3;
				GS_Wait gS_Wait2;
				FlowOutput flowOutput;
				GS_Wait gS_Wait6;
				ValueInput<int> valueInput2;
				switch (num)
				{
				case 5:
					gS_Wait3.startPort = flowOutput2;
					gS_Wait4 = obj.self;
					flowOutput3 = ((FlowNode)(obj.self)).AddFlowOutput((string)("Finish"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput4 = flowOutput3;
						gS_Wait5 = gS_Wait4;
						num = 4;
						continue;
					}
					goto IL_0183;
				case 7:
					gS_Wait2 = gS_Wait3;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (149824174));
					goto IL_0167;
				case 0:
					gS_Wait5.finishPort = flowOutput4;
					gS_Wait6 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<int>((string)("时间(ms)"), (string)("waitTime"));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_Wait = gS_Wait6;
						num = 3;
						continue;
					}
					goto IL_01a1;
				case 3:
					gS_Wait6 = gS_Wait;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (416708335));
					goto IL_01a1;
				case 4:
					gS_Wait4 = gS_Wait5;
					flowOutput3 = flowOutput4;
					TraceRt.WO((flowOutput3), (237902958));
					goto IL_0183;
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.self = self;
					gS_Wait2 = obj.self;
					flowOutput = ((FlowNode)(obj.self)).AddFlowOutput((string)("Start"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						gS_Wait3 = gS_Wait2;
						num = 7;
						continue;
					}
					goto IL_0167;
				case 6:
					{
						gS_Wait.waitTime = valueInput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(Execute)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Break"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Cancel"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						return;
					}
					IL_0183:
					flowOutput4 = flowOutput3;
					gS_Wait5 = gS_Wait4;
					num = 0;
					continue;
					IL_01a1:
					valueInput = valueInput2;
					gS_Wait = gS_Wait6;
					num = 6;
					continue;
					IL_0167:
					flowOutput2 = flowOutput;
					gS_Wait3 = gS_Wait2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((218726054));
			goto IL_014f;
		}

		public void Execute(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ETTask)(((GS_WaitHandler)(this)).ExecuteAsync((f)))).Coroutine();
				return;
			}
			TraceRt.E0((327073827));
			goto IL_0038;
		}

		[AsyncStateMachine(typeof(<ExecuteAsync>d__2))]
		public unsafe ETTask ExecuteAsync(Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<ExecuteAsync>d__2 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.f = f;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_WaitHandler.<ExecuteAsync>d__2*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Add((141761674), (379096247))));
			goto IL_0021;
		}

		[AsyncStateMachine(typeof(<Wait>d__3))]
		public unsafe ETTask Wait(GS_Wait self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				<Wait>d__3 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.f = f;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_WaitHandler.<Wait>d__3*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((ExprUtility.Xor((185721485), (7281751))));
			goto IL_0029;
		}
	}
}
