namespace ET
{
	internal struct AsyncETVoidMethodBuilder
	{
		private IStateMachineWrap iStateMachineWrap;

		[DebuggerHidden]
		public ETVoid Task
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(317))
				{
					return WrappersManagerImpl.GetPatch(317).__Gen_Wrap_132(ref this);
				}
				return default;
			}
		}

		[DebuggerHidden]
		public static AsyncETVoidMethodBuilder Create()
		{
			if (WrappersManagerImpl.IsPatched(316))
			{
				return WrappersManagerImpl.GetPatch(316).__Gen_Wrap_131();
			}
			return default;
		}

		[DebuggerHidden]
		public void SetException(Exception e)
		{
			if (WrappersManagerImpl.IsPatched(318))
			{
				WrappersManagerImpl.GetPatch(318).__Gen_Wrap_133(ref this, e);
				return;
			}
			if (iStateMachineWrap != null)
			{
				iStateMachineWrap.Recycle();
				iStateMachineWrap = null;
			}
			ETTask.ExceptionHandler?.Invoke(e);
		}

		[DebuggerHidden]
		public void SetResult()
		{
			if (WrappersManagerImpl.IsPatched(319))
			{
				WrappersManagerImpl.GetPatch(319).__Gen_Wrap_134(ref this);
			}
			else if (iStateMachineWrap != null)
			{
				iStateMachineWrap.Recycle();
				iStateMachineWrap = null;
			}
		}

		[DebuggerHidden]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : IETTask, INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			if (iStateMachineWrap == null)
			{
				iStateMachineWrap = StateMachineWrap<TStateMachine>.Fetch(ref stateMachine);
			}
			Action moveNext = iStateMachineWrap.MoveNext;
			awaiter.OnCompleted(moveNext);
		}

		[DebuggerHidden]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : IETTask, ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			if (iStateMachineWrap == null)
			{
				iStateMachineWrap = StateMachineWrap<TStateMachine>.Fetch(ref stateMachine);
			}
			Action moveNext = iStateMachineWrap.MoveNext;
			awaiter.UnsafeOnCompleted(moveNext);
		}

		[DebuggerHidden]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			stateMachine.MoveNext();
		}

		[DebuggerHidden]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			if (WrappersManagerImpl.IsPatched(320))
			{
				WrappersManagerImpl.GetPatch(320).__Gen_Wrap_133(ref this, stateMachine);
			}
		}
	}
}
