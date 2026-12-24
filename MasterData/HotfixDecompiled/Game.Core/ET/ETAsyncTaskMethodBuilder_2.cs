namespace ET
{
	public struct ETAsyncTaskMethodBuilder<T>
	{
		private IStateMachineWrap iStateMachineWrap;

		private ETTask<T> tcs;

		[DebuggerHidden]
		public ETTask<T> Task => tcs;

		[DebuggerHidden]
		public static ETAsyncTaskMethodBuilder<T> Create()
		{
			return new ETAsyncTaskMethodBuilder<T>
			{
				tcs = ETTask<T>.Create(fromPool: true)
			};
		}

		[DebuggerHidden]
		public void SetException(Exception exception)
		{
			if (iStateMachineWrap != null)
			{
				iStateMachineWrap.Recycle();
				iStateMachineWrap = null;
			}
			tcs.SetException(exception);
		}

		[DebuggerHidden]
		public void SetResult(T ret)
		{
			if (iStateMachineWrap != null)
			{
				iStateMachineWrap.Recycle();
				iStateMachineWrap = null;
			}
			tcs.SetResult(ret);
		}

		[DebuggerHidden]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : INotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			if (iStateMachineWrap == null)
			{
				iStateMachineWrap = StateMachineWrap<TStateMachine>.Fetch(ref stateMachine);
			}
			Action moveNext = iStateMachineWrap.MoveNext;
			awaiter.OnCompleted(moveNext);
		}

		[DebuggerHidden]
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			if (iStateMachineWrap == null)
			{
				iStateMachineWrap = StateMachineWrap<TStateMachine>.Fetch(ref stateMachine);
			}
			Action moveNext = iStateMachineWrap.MoveNext;
			awaiter.UnsafeOnCompleted(moveNext);
			if (awaiter is IETTask iETTask)
			{
				if (tcs.TaskType == TaskType.WithContext)
				{
					iETTask.SetContext(tcs.Context);
				}
				else
				{
					tcs.Context = iETTask;
				}
			}
		}

		[DebuggerHidden]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			stateMachine.MoveNext();
		}

		[DebuggerHidden]
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}
}
