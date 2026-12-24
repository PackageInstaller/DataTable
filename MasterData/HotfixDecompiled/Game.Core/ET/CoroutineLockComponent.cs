namespace ET
{
	public class CoroutineLockComponent : Singleton<CoroutineLockComponent>, ISingletonUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<CoroutineLock> <>t__builder;

			public CoroutineLockComponent <>4__this;

			public int coroutineLockType;

			public long key;

			public int time;

			public string caller;

			public int callerLine;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				CoroutineLockComponent coroutineLockComponent = <>4__this;
				CoroutineLock result;
				try
				{
					ETTask<CoroutineLock> awaiter;
					if (num != 0)
					{
						awaiter = coroutineLockComponent.list[coroutineLockType].Wait(key, time, caller, callerLine).GetAwaiter();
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

		private readonly List<CoroutineLockQueueType> list = new List<CoroutineLockQueueType>(100);

		private readonly Queue<(int, long, int)> nextFrameRun = new Queue<(int, long, int)>();

		public CoroutineLockComponent()
		{
			for (int i = 0; i < 100; i++)
			{
				CoroutineLockQueueType item = new CoroutineLockQueueType(i);
				list.Add(item);
			}
		}

		public override void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(132))
			{
				WrappersManagerImpl.GetPatch(132).__Gen_Wrap_4(this);
				return;
			}
			list.Clear();
			nextFrameRun.Clear();
		}

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(133))
			{
				WrappersManagerImpl.GetPatch(133).__Gen_Wrap_4(this);
				return;
			}
			while (nextFrameRun.Count > 0)
			{
				var (coroutineLockType, key, level) = nextFrameRun.Dequeue();
				Notify(coroutineLockType, key, level);
			}
		}

		public void RunNextCoroutine(int coroutineLockType, long key, int level)
		{
			if (WrappersManagerImpl.IsPatched(131))
			{
				WrappersManagerImpl.GetPatch(131).__Gen_Wrap_69(this, coroutineLockType, key, level);
				return;
			}
			if (level == 100)
			{
				Log.Warning($"too much coroutine level: {coroutineLockType} {key}");
			}
			nextFrameRun.Enqueue((coroutineLockType, key, level));
		}

		[AsyncStateMachine(typeof(<Wait>d__6))]
		public ETTask<CoroutineLock> Wait(int coroutineLockType, long key, int time = 0, [CallerMemberName] string caller = "", [CallerLineNumber] int callerLine = 0)
		{
			if (WrappersManagerImpl.IsPatched(147))
			{
				return WrappersManagerImpl.GetPatch(147).__Gen_Wrap_88(this, coroutineLockType, key, time, caller, callerLine);
			}
			<Wait>d__6 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<CoroutineLock>.Create();
			stateMachine.<>4__this = this;
			stateMachine.coroutineLockType = coroutineLockType;
			stateMachine.key = key;
			stateMachine.time = time;
			stateMachine.caller = caller;
			stateMachine.callerLine = callerLine;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public string DescribeHolder(int coroutineLockType, long key)
		{
			if (WrappersManagerImpl.IsPatched(170))
			{
				return WrappersManagerImpl.GetPatch(170).__Gen_Wrap_90(this, coroutineLockType, key);
			}
			return list[coroutineLockType].DescribeHolder(key);
		}

		private void Notify(int coroutineLockType, long key, int level)
		{
			if (WrappersManagerImpl.IsPatched(134))
			{
				WrappersManagerImpl.GetPatch(134).__Gen_Wrap_69(this, coroutineLockType, key, level);
			}
			else
			{
				list[coroutineLockType].Notify(key, level);
			}
		}

		public void <>iFixBaseProxy_Dispose()
		{
			Dispose();
		}
	}
}
