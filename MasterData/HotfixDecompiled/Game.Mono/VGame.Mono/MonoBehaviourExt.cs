namespace VGame.Mono
{
	public static class MonoBehaviourExt
	{
		[CompilerGenerated]
		private sealed class <CoroutineWithTask>d__1 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public IEnumerator coroutine;

			public ETTask task;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <CoroutineWithTask>d__1(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 4);
						break;
					case 3:
						<>1__state = -1;
						<>2__current = coroutine;
						<>1__state = 1;
						return (byte)(1) != 0;
					case 4:
						return (byte)(0) != 0;
					default:
						num2 = <>1__state;
						num = ((num2 == 0) ? 3 : 0);
						break;
					case 1:
						<>1__state = -1;
						((ETTask)(task)).SetResult();
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StartCoroutineAsTask>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MonoBehaviour self;

			public IEnumerator coroutine;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0107;
						default:
						{
							ETTask eTTask2 = ETTask.Create((((byte)(1))) != 0);
							((MonoBehaviour)(self)).StartCoroutine((IEnumerator)(MonoBehaviourExt.CoroutineWithTask((IEnumerator)(coroutine), (ETTask)(eTTask2))));
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0107;
						}
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0107:
							num2 = 0;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[AsyncStateMachine(typeof(<StartCoroutineAsTask>d__0))]
		public unsafe static ETTask StartCoroutineAsTask(this MonoBehaviour self, IEnumerator coroutine)
		{
			<StartCoroutineAsTask>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.coroutine = coroutine;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(MonoBehaviourExt.<StartCoroutineAsTask>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[IteratorStateMachine(typeof(<CoroutineWithTask>d__1))]
		private static IEnumerator CoroutineWithTask(IEnumerator coroutine, ETTask task)
		{
			return new <CoroutineWithTask>d__1(ExprUtility.Multiply((-1691519837), (0)))
			{
				coroutine = coroutine,
				task = task
			};
		}
	}
}
