namespace ET
{
	public class WaitCoroutineLock
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CoroutineLock> <>t__builder;

			public WaitCoroutineLock <>4__this;

			public int time;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				WaitCoroutineLock waitCoroutineLock = <>4__this;
				CoroutineLock result;
				try
				{
					if (num != 0)
					{
						waitCoroutineLock.timeoutAtMs = ((time > 0) ? (waitCoroutineLock.waitSinceMs + time) : 0);
						int num2 = ((time > 0) ? Math.Min(time, 60000) : 60000);
						waitCoroutineLock.timerId = Singleton<TimerComponent>.Instance.NewOnceTimer(waitCoroutineLock.waitSinceMs + num2, 1, waitCoroutineLock);
					}
					try
					{
						ETTask<CoroutineLock> awaiter;
						if (num != 0)
						{
							awaiter = waitCoroutineLock.tcs.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = (ETTask<CoroutineLock>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
						}
						result = awaiter.GetResult();
					}
					finally
					{
						if (num < 0)
						{
							Singleton<TimerComponent>.Instance.Remove(ref waitCoroutineLock.timerId);
						}
					}
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult(result);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int LongWaitWarningMs = 60000;

		private ETTask<CoroutineLock> tcs;

		private int type;

		private long key;

		private string caller;

		private int callerLine;

		private long waitSinceMs;

		private long timeoutAtMs;

		private long timerId;

		public string Caller
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(139))
				{
					return WrappersManagerImpl.GetPatch(139).__Gen_Wrap_7(this);
				}
				return caller;
			}
		}

		public int CallerLine
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(140))
				{
					return WrappersManagerImpl.GetPatch(140).__Gen_Wrap_71(this);
				}
				return callerLine;
			}
		}

		public static WaitCoroutineLock Create(int type, long key, string caller, int callerLine)
		{
			if (WrappersManagerImpl.IsPatched(155))
			{
				return WrappersManagerImpl.GetPatch(155).__Gen_Wrap_79(type, key, caller, callerLine);
			}
			return new WaitCoroutineLock
			{
				tcs = ETTask<CoroutineLock>.Create(fromPool: true),
				type = type,
				key = key,
				caller = caller,
				callerLine = callerLine,
				waitSinceMs = TimeHelper.ClientFrameTime()
			};
		}

		public string BuildTimeoutMessage()
		{
			if (WrappersManagerImpl.IsPatched(176))
			{
				return WrappersManagerImpl.GetPatch(176).__Gen_Wrap_7(this);
			}
			return "coroutine is timeout! " + DescribeWait();
		}

		private string DescribeWait()
		{
			if (WrappersManagerImpl.IsPatched(177))
			{
				return WrappersManagerImpl.GetPatch(177).__Gen_Wrap_7(this);
			}
			long arg = TimeHelper.ClientFrameTime() - waitSinceMs;
			string arg2 = Singleton<CoroutineLockComponent>.Instance.DescribeHolder(type, key);
			return ZString.Format("type={0} key={1} waiter={2}:{3} waitMs={4} {5}", type, key, caller, callerLine, arg, arg2);
		}

		public void SetResult(CoroutineLock coroutineLock)
		{
			if (WrappersManagerImpl.IsPatched(144))
			{
				WrappersManagerImpl.GetPatch(144).__Gen_Wrap_23(this, coroutineLock);
				return;
			}
			if (tcs == null)
			{
				throw new NullReferenceException("SetResult tcs is null");
			}
			ETTask<CoroutineLock> eTTask = tcs;
			tcs = null;
			eTTask.SetResult(coroutineLock);
		}

		public void SetException(Exception exception)
		{
			if (WrappersManagerImpl.IsPatched(178))
			{
				WrappersManagerImpl.GetPatch(178).__Gen_Wrap_23(this, exception);
				return;
			}
			if (tcs == null)
			{
				throw new NullReferenceException("SetException tcs is null");
			}
			ETTask<CoroutineLock> eTTask = tcs;
			tcs = null;
			eTTask.SetException(exception);
		}

		public bool IsDisposed()
		{
			if (WrappersManagerImpl.IsPatched(138))
			{
				return WrappersManagerImpl.GetPatch(138).__Gen_Wrap_22(this);
			}
			return tcs == null;
		}

		internal void OnWaitTimer()
		{
			if (WrappersManagerImpl.IsPatched(175))
			{
				WrappersManagerImpl.GetPatch(175).__Gen_Wrap_4(this);
				return;
			}
			if (timeoutAtMs > 0 && TimeHelper.ClientFrameTime() >= timeoutAtMs)
			{
				SetException(new Exception(BuildTimeoutMessage()));
				return;
			}
			if (timeoutAtMs > 0)
			{
				timerId = Singleton<TimerComponent>.Instance.NewOnceTimer(timeoutAtMs, 1, this);
			}
			Log.Warning("[CoroutineLock][LongWait] " + DescribeWait());
		}

		[AsyncStateMachine(typeof(<Wait>d__20))]
		public ETTask<CoroutineLock> Wait(int time = 0)
		{
			if (WrappersManagerImpl.IsPatched(156))
			{
				return WrappersManagerImpl.GetPatch(156).__Gen_Wrap_85(this, time);
			}
			<Wait>d__20 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<CoroutineLock>.Create();
			stateMachine.<>4__this = this;
			stateMachine.time = time;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
