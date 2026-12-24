namespace ET
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct AsyncETTaskCompletedMethodBuilder
	{
		public ETTaskCompleted Task
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(312))
				{
					return WrappersManagerImpl.GetPatch(312).__Gen_Wrap_128(ref this);
				}
				return default;
			}
		}

		[DebuggerHidden]
		public static AsyncETTaskCompletedMethodBuilder Create()
		{
			if (WrappersManagerImpl.IsPatched(311))
			{
				return WrappersManagerImpl.GetPatch(311).__Gen_Wrap_127();
			}
			return default;
		}

		[DebuggerHidden]
		public void SetException(Exception e)
		{
			if (WrappersManagerImpl.IsPatched(313))
			{
				WrappersManagerImpl.GetPatch(313).__Gen_Wrap_129(ref this, e);
			}
			else
			{
				ETTask.ExceptionHandler(e);
			}
		}

		[DebuggerHidden]
		public void SetResult()
		{
			if (WrappersManagerImpl.IsPatched(314))
			{
				WrappersManagerImpl.GetPatch(314).__Gen_Wrap_130(ref this);
			}
		}

		[DebuggerHidden]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			Action continuation = ((IAsyncStateMachine)stateMachine).MoveNext;
			awaiter.OnCompleted(continuation);
		}

		[DebuggerHidden]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			Action continuation = ((IAsyncStateMachine)stateMachine).MoveNext;
			awaiter.UnsafeOnCompleted(continuation);
		}

		[DebuggerHidden]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			stateMachine.MoveNext();
		}

		[DebuggerHidden]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			if (WrappersManagerImpl.IsPatched(315))
			{
				WrappersManagerImpl.GetPatch(315).__Gen_Wrap_129(ref this, stateMachine);
			}
		}
	}
}
