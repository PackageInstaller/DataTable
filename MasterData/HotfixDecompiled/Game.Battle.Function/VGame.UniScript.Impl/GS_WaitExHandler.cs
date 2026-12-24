namespace VGame.UniScript.Impl
{
	public class GS_WaitExHandler : AFlowNodeHandler<GS_WaitEx>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public FlowOutput startPort;

			public GS_WaitExHandler <>4__this;

			public GS_WaitEx self;

			internal void <RegisterPorts>b__0(Flow f)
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
					((FlowOutput)(startPort)).Call((f));
					((ETTask)(((GS_WaitExHandler)(<>4__this)).Wait((GS_WaitEx)(self), (f)))).Coroutine();
					return;
				}
				TraceRt.E0((144969317));
				goto IL_0029;
			}

			internal void <RegisterPorts>b__1(Flow f)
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
				switch (num)
				{
				case 1:
					GS_WaitExHandler.CancelWait((GS_WaitEx)(self));
					GS_WaitExHandler.Finish((GS_WaitEx)(self), (f));
					return;
				}
				TraceRt.E0((357102910));
				goto IL_0029;
			}

			internal void <RegisterPorts>b__2(Flow _)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0031;
				IL_0031:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					GS_WaitExHandler.CancelWait((GS_WaitEx)(self));
					return;
				}
				TraceRt.E0((138217114));
				goto IL_0031;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GS_WaitEx self;

			public Flow f;

			private ETCancellationToken <graphCancellation>5__2;

			private ETCancellationToken <cancellation>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_0178;
					}
					int num2 = 2;
					GS_WaitEx gS_WaitEx2 = default;
					int num4 = default;
					ETCancellationToken eTCancellationToken = default;
					GS_WaitEx gS_WaitEx3 = default;
					while (true)
					{
						GS_WaitEx gS_WaitEx;
						int num3;
						GS_WaitEx gS_WaitEx4;
						ETCancellationToken eTCancellationToken2;
						switch (num2)
						{
						case 1:
							gS_WaitEx = gS_WaitEx2;
							num3 = TraceRt.WI((num4), (167700927));
							goto IL_0147;
						case 4:
							gS_WaitEx2.bFinish = (byte)num4 != 0;
							<cancellation>5__3 = new ETCancellationToken();
							gS_WaitEx4 = self;
							eTCancellationToken2 = <cancellation>5__3;
							if (TraceRt.On)
							{
								eTCancellationToken = eTCancellationToken2;
								gS_WaitEx3 = gS_WaitEx4;
								num2 = 5;
								continue;
							}
							goto IL_0167;
						default:
							<graphCancellation>5__2 = ((Node)(self)).graph.cancellationToken;
							if (!((ETCancellationToken)(<graphCancellation>5__2)).IsCancel())
							{
								num2 = 0;
								continue;
							}
							goto end_IL_002d;
						case 5:
							gS_WaitEx4 = gS_WaitEx3;
							eTCancellationToken2 = eTCancellationToken;
							TraceRt.WO((eTCancellationToken2), (467076552));
							goto IL_0167;
						case 3:
							gS_WaitEx3.WaitCancellation = eTCancellationToken;
							break;
						case 0:
							{
								GS_WaitExHandler.CancelWait((GS_WaitEx)(self));
								gS_WaitEx = self;
								num3 = 0;
								if (TraceRt.On)
								{
									num4 = num3;
									gS_WaitEx2 = gS_WaitEx;
									num2 = 1;
									continue;
								}
								goto IL_0147;
							}
							IL_0167:
							eTCancellationToken = eTCancellationToken2;
							gS_WaitEx3 = gS_WaitEx4;
							num2 = 3;
							continue;
							IL_0147:
							num4 = num3;
							gS_WaitEx2 = gS_WaitEx;
							num2 = 4;
							continue;
						}
						goto IL_0178;
						continue;
						end_IL_002d:
						break;
					}
					goto end_IL_0024;
					IL_0178:
					bool flag;
					bool flag2 = default;
					try
					{
						num2 = ((num == 0) ? 3 : 2);
						ETTask<bool> eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref *(GS_WaitExHandler.<Wait>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
								return;
							default:
								eTTask = ((ETTask<bool>)(((IBattleTimerService)(((Node)(self)).BattleTimer())).WaitAsync((((ValueInput<FP>)(self.waitTime)).value), (ETCancellationToken)(<cancellation>5__3)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_019a;
							case 3:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_019a;
							case 0:
								{
									flag = ((ETTask<bool>)(eTTask)).GetResult();
									break;
								}
								IL_019a:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						GS_WaitEx gS_WaitEx5 = default;
						object obj = default;
						while (true)
						{
							GS_WaitEx gS_WaitEx6;
							object obj2;
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 2;
									continue;
								}
								goto end_IL_0284;
							case 3:
								gS_WaitEx6 = gS_WaitEx5;
								obj2 = obj;
								TraceRt.WO((obj2), (139384423));
								break;
							case 2:
								flag2 = self.WaitCancellation == <cancellation>5__3;
								if (flag2)
								{
									num2 = 4;
									continue;
								}
								goto end_IL_0284;
							case 4:
								gS_WaitEx6 = self;
								obj2 = null;
								if (TraceRt.On)
								{
									obj = obj2;
									gS_WaitEx5 = gS_WaitEx6;
									num2 = 3;
									continue;
								}
								break;
							case 1:
								gS_WaitEx5.WaitCancellation = (ETCancellationToken)obj;
								goto end_IL_0284;
							}
							obj = obj2;
							gS_WaitEx5 = gS_WaitEx6;
							num2 = 1;
							continue;
							end_IL_0284:
							break;
						}
					}
					num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							GS_WaitExHandler.Finish((GS_WaitEx)(self), (f));
							break;
						case 0:
							if (!((ETCancellationToken)(<graphCancellation>5__2)).IsCancel())
							{
								num2 = 1;
								continue;
							}
							break;
						default:
							if (flag & flag2)
							{
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<graphCancellation>5__2 = null;
					<cancellation>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<graphCancellation>5__2 = null;
				<cancellation>5__3 = null;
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

		public override void RegisterPorts(GS_WaitEx self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_009a;
			IL_009a:
			num = 2;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass0_0 obj = default;
			FlowOutput flowOutput2 = default;
			GS_WaitEx gS_WaitEx3 = default;
			ValueInput<FP> valueInput = default;
			GS_WaitEx gS_WaitEx = default;
			while (true)
			{
				GS_WaitEx gS_WaitEx2;
				FlowOutput flowOutput;
				GS_WaitEx gS_WaitEx4;
				ValueInput<FP> valueInput2;
				switch (num)
				{
				case 2:
					obj = new <>c__DisplayClass0_0();
					obj.<>4__this = this;
					obj.self = self;
					obj.startPort = ((FlowNode)(obj.self)).AddFlowOutput((string)("Start"), (string)(""));
					gS_WaitEx2 = obj.self;
					flowOutput = ((FlowNode)(obj.self)).AddFlowOutput((string)("Finish"), (string)(""));
					if (TraceRt.On)
					{
						flowOutput2 = flowOutput;
						gS_WaitEx3 = gS_WaitEx2;
						num = 1;
						continue;
					}
					goto IL_0132;
				case 0:
					gS_WaitEx3.finishPort = flowOutput2;
					gS_WaitEx4 = obj.self;
					valueInput2 = ((FlowNode)(obj.self)).AddValueInput<FP>((string)("Time"), (string)(""));
					if (TraceRt.On)
					{
						valueInput = valueInput2;
						gS_WaitEx = gS_WaitEx4;
						num = 4;
						continue;
					}
					goto IL_014e;
				case 4:
					gS_WaitEx4 = gS_WaitEx;
					valueInput2 = valueInput;
					TraceRt.WO((valueInput2), (11223382));
					goto IL_014e;
				case 1:
					gS_WaitEx2 = gS_WaitEx3;
					flowOutput = flowOutput2;
					TraceRt.WO((flowOutput), (54563171));
					goto IL_0132;
				case 3:
					{
						gS_WaitEx.waitTime = valueInput;
						((FlowNode)(obj.self)).AddFlowInput((string)("In"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__0)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Break"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__1)), (string)(""));
						((FlowNode)(obj.self)).AddFlowInput((string)("Cancel"), (FlowHandler)(new FlowHandler(obj.<RegisterPorts>b__2)), (string)(""));
						return;
					}
					IL_0132:
					flowOutput2 = flowOutput;
					gS_WaitEx3 = gS_WaitEx2;
					num = 0;
					continue;
					IL_014e:
					valueInput = valueInput2;
					gS_WaitEx = gS_WaitEx4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((80800020));
			goto IL_009a;
		}

		public override void OnGraphStoped(GS_WaitEx self)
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
				GS_WaitExHandler.CancelWait((GS_WaitEx)(self));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-805717942), (-561194933))));
			goto IL_0029;
		}

		[AsyncStateMachine(typeof(<Wait>d__2))]
		public unsafe ETTask Wait(GS_WaitEx self, Flow f)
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
				<Wait>d__2 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.self = self;
				obj.f = f;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(GS_WaitExHandler.<Wait>d__2*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E0((458176030));
			goto IL_0040;
		}

		private static void CancelWait(GS_WaitEx self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_008d;
			IL_008d:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj = default;
			GS_WaitEx gS_WaitEx = default;
			ETCancellationToken eTCancellationToken3 = default;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				ETCancellationToken eTCancellationToken4;
				GS_WaitEx gS_WaitEx2;
				object obj2;
				switch (num)
				{
				case 1:
					eTCancellationToken4 = self.WaitCancellation;
					gS_WaitEx2 = self;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						gS_WaitEx = gS_WaitEx2;
						eTCancellationToken3 = eTCancellationToken4;
						num = 3;
						continue;
					}
					goto IL_00aa;
				case 3:
					eTCancellationToken4 = eTCancellationToken3;
					gS_WaitEx2 = gS_WaitEx;
					obj2 = obj;
					TraceRt.WO((obj2), (216872559));
					goto IL_00aa;
				case 0:
				{
					ETCancellationToken eTCancellationToken2 = eTCancellationToken3;
					gS_WaitEx.WaitCancellation = (ETCancellationToken)obj;
					if (eTCancellationToken2 == null)
					{
						eTCancellationToken = eTCancellationToken2;
						num = 4;
					}
					else
					{
						eTCancellationToken = eTCancellationToken2;
						num = 2;
					}
					continue;
				}
				case 4:
					return;
				case 2:
					{
						((ETCancellationToken)(eTCancellationToken)).Cancel();
						return;
					}
					IL_00aa:
					obj = obj2;
					gS_WaitEx = gS_WaitEx2;
					eTCancellationToken3 = eTCancellationToken4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((22890096));
			goto IL_008d;
		}

		private static void Finish(GS_WaitEx self, Flow f)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0080;
			IL_0080:
			num = 1;
			goto IL_0008;
			IL_0008:
			GS_WaitEx gS_WaitEx = default;
			int num2 = default;
			while (true)
			{
				GS_WaitEx gS_WaitEx2;
				int num3;
				switch (num)
				{
				case 1:
					if (self.bFinish)
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					gS_WaitEx2 = gS_WaitEx;
					num3 = TraceRt.WI((num2), (401870109));
					goto IL_00ac;
				case 4:
					gS_WaitEx2 = self;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						gS_WaitEx = gS_WaitEx2;
						num = 0;
						continue;
					}
					goto IL_00ac;
				case 2:
					{
						gS_WaitEx.bFinish = (byte)num2 != 0;
						((FlowOutput)(self.finishPort)).Call((f));
						return;
					}
					IL_00ac:
					num2 = num3;
					gS_WaitEx = gS_WaitEx2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((127496190));
			goto IL_0080;
		}
	}
}
