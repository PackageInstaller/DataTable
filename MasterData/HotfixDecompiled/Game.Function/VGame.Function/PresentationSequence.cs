namespace VGame.Function
{
	public class PresentationSequence
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public IPresentationAct act;

			public PresentationContext context;

			public bool signaled;

			public ETTask<EActResult> tcs;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ExecuteSafe>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public IPresentationAct act;

			public PresentationContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EActResult eActResult;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 3 : 1);
							ETTask<EActResult> eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<EActResult>*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 1:
									eTTask = (ETTask<EActResult>)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0098;
								default:
									eTTask = ((ETTask<EActResult>)(((IPresentationAct)(act)).Execute((PresentationContext)(context)))).GetAwaiter();
									if (!((ETTask<EActResult>)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0098;
								case 2:
									{
										eActResult = ((ETTask<EActResult>)(eTTask)).GetResult();
										break;
									}
									IL_0098:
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
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)("[Presentation] 演出原子执行异常: act={0}, msg={1}"), (string)(((IPresentationAct)(act)).DebugName), (string)(ex2.Message));
								eActResult = (EActResult)2;
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PresentationSequence <>4__this;

			public PresentationContext context;

			private int <i>5__2;

			private IPresentationAct <act>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PresentationSequence presentationSequence = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 7);
					ETTask<EActResult> eTTask = default;
					EActResult eActResult = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (((PresentationSequence)(presentationSequence)).AbortOnFailure)
							{
								break;
							}
							goto IL_008a;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<EActResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = ((ETTask<EActResult>)(PresentationSequence.RunWithTimeout((IPresentationAct)(<act>5__3), (PresentationContext)(context)))).GetAwaiter();
							if (!((ETTask<EActResult>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_006f;
						case 5:
							<act>5__3 = presentationSequence._acts[<i>5__2];
							num2 = (((PresentationContext)(context)).IsValid ? 0 : 9);
							continue;
						case 1:
							if (<i>5__2 < presentationSequence._acts.Count)
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask<EActResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 3:
							eActResult = ((ETTask<EActResult>)(eTTask)).GetResult();
							Log.LogInfo((string)("[Presentation] 序列步骤: seq={0}, act={1}, result={2}, step={3}/{4}"), (string)(((PresentationSequence)(presentationSequence)).DebugName), (string)(((IPresentationAct)(<act>5__3)).DebugName), (EActResult)((int)eActResult), (<i>5__2 + ExprUtility.Xor((-2097817526), (-2097817525))), (presentationSequence._acts.Count));
							if (eActResult == (EActResult)ExprUtility.Add((2018297415), (-2018297411)))
							{
								break;
							}
							num2 = 10;
							continue;
						case 10:
							if (eActResult == (EActResult)2)
							{
								num2 = 4;
								continue;
							}
							goto IL_008a;
						default:
							<i>5__2 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0183;
						case 9:
							Log.LogInfo((string)("[Presentation] 上下文失效，中止序列: seq={0}, stopAt={1}, step={2}/{3}"), (string)(((PresentationSequence)(presentationSequence)).DebugName), (string)(((IPresentationAct)(<act>5__3)).DebugName), (ExprUtility.Add((<i>5__2), (1))), (presentationSequence._acts.Count));
							break;
						case 6:
							{
								<act>5__3 = null;
								int num3 = <i>5__2;
								<i>5__2 = num3 + (1);
								goto IL_0183;
							}
							IL_0183:
							num2 = 1;
							continue;
							IL_008a:
							num2 = 6;
							continue;
							IL_006f:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunWithTimeout>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<EActResult> <>t__builder;

			public IPresentationAct act;

			public PresentationContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				EActResult eActResult;
				try
				{
					int num2 = ((num == 0) ? 3 : 5);
					<>c__DisplayClass13_0 obj = default;
					ETTask<EActResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							obj.tcs = ETTask<EActResult>.Create((((byte)(0))) != 0);
							obj.signaled = (byte)(0) != 0;
							((ETTask)(ExecuteBranch())).Coroutine();
							((ETTask)(TimeoutBranch())).Coroutine();
							eTTask = ((ETTask<EActResult>)(obj.tcs)).GetAwaiter();
							if (!((ETTask<EActResult>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0130;
						case 1:
							eTTask = (ETTask<EActResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0130;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 2);
							continue;
						case 8:
							eTTask = ((ETTask<EActResult>)(PresentationSequence.ExecuteSafe((IPresentationAct)(obj.act), (PresentationContext)(obj.context)))).GetAwaiter();
							if (!((ETTask<EActResult>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01b7;
						case 3:
							eTTask = (ETTask<EActResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b7;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<EActResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							eActResult = ((ETTask<EActResult>)(eTTask)).GetResult();
							break;
						case 2:
							obj = new <>c__DisplayClass13_0();
							obj.act = act;
							obj.context = context;
							num2 = ((((IPresentationAct)(obj.act)).TimeoutMs > ExprUtility.Multiply((-1691519837), (0))) ? 6 : 8);
							continue;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<EActResult>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<EActResult>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							{
								eActResult = ((ETTask<EActResult>)(eTTask)).GetResult();
								break;
							}
							IL_0130:
							num2 = 9;
							continue;
							IL_01b7:
							num2 = 7;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private readonly List<IPresentationAct> _acts = new List<IPresentationAct>();

		public string DebugName { get; set; }

		public bool AbortOnFailure { get; set; }

		public bool HasActs => _acts.Count > ExprUtility.Multiply((-1691519837), (0));

		public PresentationSequence Then(IPresentationAct act)
		{
			if (act != null)
			{
				switch (0)
				{
				}
				_acts.Add(act);
			}
			return this;
		}

		[AsyncStateMachine(typeof(<Run>d__12))]
		public unsafe ETTask Run(PresentationContext context)
		{
			<Run>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(PresentationSequence.<Run>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RunWithTimeout>d__13))]
		private unsafe static ETTask<EActResult> RunWithTimeout(IPresentationAct act, PresentationContext context)
		{
			<RunWithTimeout>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			obj.act = act;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(PresentationSequence.<RunWithTimeout>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ExecuteSafe>d__14))]
		private unsafe static ETTask<EActResult> ExecuteSafe(IPresentationAct act, PresentationContext context)
		{
			<ExecuteSafe>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<EActResult>.Create();
			obj.act = act;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Start(ref *(PresentationSequence.<ExecuteSafe>d__14*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<EActResult>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
