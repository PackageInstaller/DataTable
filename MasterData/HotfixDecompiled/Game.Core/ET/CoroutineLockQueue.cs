namespace ET
{
	public class CoroutineLockQueue
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CoroutineLock> <>t__builder;

			public CoroutineLockQueue <>4__this;

			public string caller;

			public int callerLine;

			public int time;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				CoroutineLockQueue coroutineLockQueue = <>4__this;
				CoroutineLock result;
				try
				{
					ETTask<CoroutineLock> awaiter;
					if (num == 0)
					{
						awaiter = (ETTask<CoroutineLock>)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00d6;
					}
					if (coroutineLockQueue.currentCoroutineLock != null)
					{
						WaitCoroutineLock waitCoroutineLock = WaitCoroutineLock.Create(coroutineLockQueue.type, coroutineLockQueue.key, caller, callerLine);
						coroutineLockQueue.queue.Enqueue(waitCoroutineLock);
						awaiter = waitCoroutineLock.Wait(time).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d6;
					}
					coroutineLockQueue.currentCoroutineLock = CoroutineLock.Create(coroutineLockQueue.type, coroutineLockQueue.key, 1);
					coroutineLockQueue.SetHolder(caller, callerLine);
					result = coroutineLockQueue.currentCoroutineLock;
					goto end_IL_000e;
					IL_00d6:
					result = awaiter.GetResult();
					end_IL_000e:;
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

		private int type;

		private long key;

		private CoroutineLock currentCoroutineLock;

		private string holderCaller;

		private int holderLine;

		private long holderSinceMs;

		private readonly Queue<WaitCoroutineLock> queue = new Queue<WaitCoroutineLock>();

		public int Count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(173))
				{
					return WrappersManagerImpl.GetPatch(173).__Gen_Wrap_71(this);
				}
				return queue.Count;
			}
		}

		public static CoroutineLockQueue Create(int type, long key)
		{
			if (WrappersManagerImpl.IsPatched(152))
			{
				return WrappersManagerImpl.GetPatch(152).__Gen_Wrap_78(type, key);
			}
			CoroutineLockQueue coroutineLockQueue = Singleton<Pools>.Instance.Fetch<CoroutineLockQueue>();
			coroutineLockQueue.type = type;
			coroutineLockQueue.key = key;
			return coroutineLockQueue;
		}

		[AsyncStateMachine(typeof(<Wait>d__10))]
		public ETTask<CoroutineLock> Wait(int time, string caller, int callerLine)
		{
			if (WrappersManagerImpl.IsPatched(153))
			{
				return WrappersManagerImpl.GetPatch(153).__Gen_Wrap_86(this, time, caller, callerLine);
			}
			<Wait>d__10 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<CoroutineLock>.Create();
			stateMachine.<>4__this = this;
			stateMachine.time = time;
			stateMachine.caller = caller;
			stateMachine.callerLine = callerLine;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public bool Notify(int level)
		{
			if (WrappersManagerImpl.IsPatched(137))
			{
				return WrappersManagerImpl.GetPatch(137).__Gen_Wrap_75(this, level);
			}
			int num = 0;
			while (queue.Count > 0)
			{
				WaitCoroutineLock waitCoroutineLock = queue.Dequeue();
				if (waitCoroutineLock.IsDisposed())
				{
					num++;
					continue;
				}
				CoroutineLock result = (currentCoroutineLock = CoroutineLock.Create(type, key, level));
				SetHolder(waitCoroutineLock.Caller, waitCoroutineLock.CallerLine);
				if (num > 0)
				{
					Log.Warning($"[CoroutineLock][SkipExpired] type={type} key={key} expiredWaiters={num} result=HandedOff remaining={queue.Count}");
				}
				waitCoroutineLock.SetResult(result);
				return true;
			}
			currentCoroutineLock = null;
			SetHolder(null, 0);
			if (num > 0)
			{
				Log.Warning($"[CoroutineLock][SkipExpired] type={type} key={key} expiredWaiters={num} result=Idle remaining=0");
			}
			return false;
		}

		public string DescribeHolder()
		{
			if (WrappersManagerImpl.IsPatched(172))
			{
				return WrappersManagerImpl.GetPatch(172).__Gen_Wrap_7(this);
			}
			if (currentCoroutineLock == null)
			{
				return ZString.Format("holder=none queued={0}", queue.Count);
			}
			long arg = TimeHelper.ClientFrameTime() - holderSinceMs;
			return ZString.Format("holder={0}:{1} holdMs={2} queued={3}", holderCaller, holderLine, arg, queue.Count);
		}

		public void Recycle()
		{
			if (WrappersManagerImpl.IsPatched(146))
			{
				WrappersManagerImpl.GetPatch(146).__Gen_Wrap_4(this);
				return;
			}
			queue.Clear();
			key = 0L;
			type = 0;
			currentCoroutineLock = null;
			SetHolder(null, 0);
			Singleton<Pools>.Instance.Recycle(this);
		}

		private void SetHolder(string caller, int callerLine)
		{
			if (WrappersManagerImpl.IsPatched(141))
			{
				WrappersManagerImpl.GetPatch(141).__Gen_Wrap_74(this, caller, callerLine);
				return;
			}
			holderCaller = caller;
			holderLine = callerLine;
			holderSinceMs = ((caller == null) ? 0 : TimeHelper.ClientFrameTime());
		}
	}
}
