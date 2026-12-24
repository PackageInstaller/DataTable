namespace YIUIFramework
{
	public class AsyncLockComponent : IDisposable, IRefPool
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<AsyncLockComponent> <>t__builder;

			public AsyncLockComponent <>4__this;

			private TaskAwaiter<bool> <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				AsyncLockComponent asyncLockComponent = <>4__this;
				AsyncLockComponent result;
				try
				{
					TaskAwaiter<bool> awaiter;
					if (num != 0)
					{
						awaiter = asyncLockComponent.m_Semaphore.WaitAsync(asyncLockComponent.m_MillisecondsTimeout).GetAwaiter();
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
						awaiter = <>u__1;
						<>u__1 = default;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
					result = asyncLockComponent;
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

		private readonly SemaphoreSlim m_Semaphore = new SemaphoreSlim(1, 1);

		private long m_Key;

		private int m_MillisecondsTimeout;

		public void Reset(long key, int millisecondsTimeout = -1)
		{
			if (WrappersManagerImpl.IsPatched(1770))
			{
				WrappersManagerImpl.GetPatch(1770).__Gen_Wrap_323(this, key, millisecondsTimeout);
				return;
			}
			m_Key = key;
			m_MillisecondsTimeout = millisecondsTimeout;
		}

		[AsyncStateMachine(typeof(<WaitAsync>d__5))]
		public ETTask<AsyncLockComponent> WaitAsync()
		{
			if (WrappersManagerImpl.IsPatched(1771))
			{
				return WrappersManagerImpl.GetPatch(1771).__Gen_Wrap_324(this);
			}
			<WaitAsync>d__5 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder<AsyncLockComponent>.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2442))
			{
				WrappersManagerImpl.GetPatch(2442).__Gen_Wrap_11(this);
				return;
			}
			m_Semaphore.Release();
			if (Singleton<AsyncLockMgr>.Inst.Release(m_Key))
			{
				RefPool.Put(this);
			}
		}

		public void Recycle()
		{
			if (WrappersManagerImpl.IsPatched(2444))
			{
				WrappersManagerImpl.GetPatch(2444).__Gen_Wrap_11(this);
			}
			else
			{
				Reset(0L);
			}
		}
	}
}
