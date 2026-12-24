namespace YIUIFramework
{
	public class AsyncLockMgr : MgrSingleton<AsyncLockMgr>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Wait>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<AsyncLockComponent> <>t__builder;

			public AsyncLockMgr <>4__this;

			public long key;

			public int millisecondsTimeout;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				AsyncLockMgr asyncLockMgr = <>4__this;
				AsyncLockComponent result;
				try
				{
					ETTask<AsyncLockComponent> awaiter;
					if (num != 0)
					{
						if (!asyncLockMgr.m_SemaphoreSlims.TryGetValue(key, out var value))
						{
							value = RefPool.Get<AsyncLockComponent>();
							value.Reset(key, millisecondsTimeout);
							asyncLockMgr.m_SemaphoreSlims.Add(key, value);
							asyncLockMgr.m_SemaphoreSlimsRefCount.Add(key, 0);
						}
						asyncLockMgr.m_SemaphoreSlimsRefCount[key]++;
						awaiter = value.WaitAsync().GetAwaiter();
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
						awaiter = (ETTask<AsyncLockComponent>)<>u__1;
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

		private readonly Dictionary<long, AsyncLockComponent> m_SemaphoreSlims = new Dictionary<long, AsyncLockComponent>();

		private readonly Dictionary<long, int> m_SemaphoreSlimsRefCount = new Dictionary<long, int>();

		internal bool Release(long key)
		{
			if (WrappersManagerImpl.IsPatched(2443))
			{
				return WrappersManagerImpl.GetPatch(2443).__Gen_Wrap_244(this, key);
			}
			if (m_SemaphoreSlimsRefCount.ContainsKey(key))
			{
				m_SemaphoreSlimsRefCount[key]--;
				if (m_SemaphoreSlimsRefCount[key] <= 0)
				{
					m_SemaphoreSlimsRefCount.Remove(key);
					m_SemaphoreSlims.Remove(key);
					return true;
				}
			}
			return false;
		}

		[AsyncStateMachine(typeof(<Wait>d__3))]
		public ETTask<AsyncLockComponent> Wait(long key, int millisecondsTimeout = -1)
		{
			if (WrappersManagerImpl.IsPatched(1768))
			{
				return WrappersManagerImpl.GetPatch(1768).__Gen_Wrap_325(this, key, millisecondsTimeout);
			}
			<Wait>d__3 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<AsyncLockComponent>.Create();
			stateMachine.<>4__this = this;
			stateMachine.key = key;
			stateMachine.millisecondsTimeout = millisecondsTimeout;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
