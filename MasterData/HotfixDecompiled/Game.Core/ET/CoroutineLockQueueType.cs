namespace ET
{
	public class CoroutineLockQueueType
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CoroutineLock> <>t__builder;

			public CoroutineLockQueueType <>4__this;

			public long key;

			public int time;

			public string caller;

			public int callerLine;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				CoroutineLockQueueType coroutineLockQueueType = <>4__this;
				CoroutineLock result;
				try
				{
					ETTask<CoroutineLock> awaiter;
					if (num != 0)
					{
						awaiter = (coroutineLockQueueType.Get(key) ?? coroutineLockQueueType.New(key)).Wait(time, caller, callerLine).GetAwaiter();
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

		private readonly int type;

		private readonly Dictionary<long, CoroutineLockQueue> coroutineLockQueues = new Dictionary<long, CoroutineLockQueue>();

		public CoroutineLockQueueType(int type)
		{
			this.type = type;
		}

		private CoroutineLockQueue Get(long key)
		{
			if (WrappersManagerImpl.IsPatched(136))
			{
				return WrappersManagerImpl.GetPatch(136).__Gen_Wrap_70(this, key);
			}
			coroutineLockQueues.TryGetValue(key, out var value);
			return value;
		}

		private CoroutineLockQueue New(long key)
		{
			if (WrappersManagerImpl.IsPatched(151))
			{
				return WrappersManagerImpl.GetPatch(151).__Gen_Wrap_70(this, key);
			}
			CoroutineLockQueue coroutineLockQueue = CoroutineLockQueue.Create(type, key);
			coroutineLockQueues.Add(key, coroutineLockQueue);
			return coroutineLockQueue;
		}

		private void Remove(long key)
		{
			CoroutineLockQueue value;
			if (WrappersManagerImpl.IsPatched(145))
			{
				WrappersManagerImpl.GetPatch(145).__Gen_Wrap_76(this, key);
			}
			else if (coroutineLockQueues.Remove(key, out value))
			{
				value.Recycle();
			}
		}

		[AsyncStateMachine(typeof(<Wait>d__6))]
		public ETTask<CoroutineLock> Wait(long key, int time, string caller, int callerLine)
		{
			if (WrappersManagerImpl.IsPatched(149))
			{
				return WrappersManagerImpl.GetPatch(149).__Gen_Wrap_87(this, key, time, caller, callerLine);
			}
			<Wait>d__6 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<CoroutineLock>.Create();
			stateMachine.<>4__this = this;
			stateMachine.key = key;
			stateMachine.time = time;
			stateMachine.caller = caller;
			stateMachine.callerLine = callerLine;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public string DescribeHolder(long key)
		{
			if (WrappersManagerImpl.IsPatched(171))
			{
				return WrappersManagerImpl.GetPatch(171).__Gen_Wrap_89(this, key);
			}
			CoroutineLockQueue coroutineLockQueue = Get(key);
			if (coroutineLockQueue != null)
			{
				return coroutineLockQueue.DescribeHolder();
			}
			return "holder=none";
		}

		public void Notify(long key, int level)
		{
			if (WrappersManagerImpl.IsPatched(135))
			{
				WrappersManagerImpl.GetPatch(135).__Gen_Wrap_77(this, key, level);
				return;
			}
			CoroutineLockQueue coroutineLockQueue = Get(key);
			if (coroutineLockQueue != null && !coroutineLockQueue.Notify(level))
			{
				Remove(key);
			}
		}
	}
}
