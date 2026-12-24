namespace VGame.YIUI.ActivityCenter
{
	internal sealed class ActivityCrossDayWatcher
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public long timeOfDaySeconds;

			public ETCancellationToken token;

			public System.Action onCrossDay;

			private long <timeOfDayMs>5__2;

			private long <target>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 9);
					ETTask eTTask = default;
					long num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 6:
							((ETTask)(eTTask)).GetResult();
							if (((ETCancellationToken)(token)).IsCancel())
							{
								goto end_IL_0030;
							}
							num2 = 5;
							break;
						default:
							<timeOfDayMs>5__2 = timeOfDaySeconds * ExprUtility.Multiply((654786763), (-1431824712));
							goto IL_0217;
						case 7:
							<target>5__3 = ExprUtility.Add((<target>5__3), (86400000));
							goto IL_016a;
						case 3:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Subtract((<target>5__3), (num3))), (ETCancellationToken)(token), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_010b;
						case 5:
							if (TimeHelper.ClientFrameTime() >= <target>5__3)
							{
								num2 = 1;
								break;
							}
							goto IL_0217;
						case 8:
							if (!((ETCancellationToken)(token)).IsCancel())
							{
								num2 = 2;
								break;
							}
							goto end_IL_0030;
						case 1:
							onCrossDay();
							goto end_IL_0030;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								num3 = TimeHelper.ClientFrameTime();
								<target>5__3 = num3 - num3 % (86400000) + <timeOfDayMs>5__2;
								if (<target>5__3 <= num3)
								{
									num2 = 7;
									break;
								}
								goto IL_016a;
							}
							IL_0217:
							num2 = 8;
							break;
							IL_010b:
							num2 = 6;
							break;
							IL_016a:
							num2 = 3;
							break;
						}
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

		private ETCancellationToken m_Token;

		public void Start(long timeOfDaySeconds, System.Action onCrossDay)
		{
			((ActivityCrossDayWatcher)(this)).Stop();
			((ETTask)(ActivityCrossDayWatcher.WaitAsync((timeOfDaySeconds), (System.Action)(onCrossDay), (ETCancellationToken)(m_Token = new ETCancellationToken())))).Coroutine();
		}

		public void Stop()
		{
			int num = 2;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				case 0:
					num = 1;
					continue;
				case 1:
					m_Token = null;
					return;
				}
				ETCancellationToken token = m_Token;
				if (token == null)
				{
					eTCancellationToken = token;
					num = 0;
				}
				else
				{
					eTCancellationToken = token;
					num = 3;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitAsync>d__3))]
		private unsafe static ETTask WaitAsync(long timeOfDaySeconds, System.Action onCrossDay, ETCancellationToken token)
		{
			<WaitAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.timeOfDaySeconds = timeOfDaySeconds;
			obj.onCrossDay = onCrossDay;
			obj.token = token;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
