namespace System.Runtime.CompilerServices
{
	public struct AsyncTaskMethodBuilder
	{
		private static readonly Task<VoidTaskResult> s_cachedCompleted = AsyncTaskMethodBuilder<VoidTaskResult>.s_defaultResultTask;

		private AsyncTaskMethodBuilder<VoidTaskResult> m_builder;

		public Task Task => m_builder.Task;

		internal object ObjectIdForDebugger => Task;

		public static AsyncTaskMethodBuilder Create()
		{
			return default;
		}

		[DebuggerStepThrough]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			if (stateMachine == null)
			{
				throw new ArgumentNullException("stateMachine");
			}
			ExecutionContextSwitcher ecsw = default;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				ExecutionContext.EstablishCopyOnWriteScope(ref ecsw);
				stateMachine.MoveNext();
			}
			finally
			{
				ecsw.Undo();
			}
		}

		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			m_builder.SetStateMachine(stateMachine);
		}

		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			m_builder.AwaitOnCompleted(ref awaiter, ref stateMachine);
		}

		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			m_builder.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
		}

		public void SetResult()
		{
			m_builder.SetResult(s_cachedCompleted);
		}

		public void SetException(Exception exception)
		{
			m_builder.SetException(exception);
		}

		internal void SetNotificationForWaitCompletion(bool enabled)
		{
			m_builder.SetNotificationForWaitCompletion(enabled);
		}
	}
}
