namespace ET
{
	public struct ETAsyncTaskMethodBuilder
	{
		private IStateMachineWrap iStateMachineWrap;

		private ETTask tcs;

		[DebuggerHidden]
		public ETTask Task
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(300))
				{
					return WrappersManagerImpl.GetPatch(300).__Gen_Wrap_120(ref this);
				}
				return tcs;
			}
		}

		[DebuggerHidden]
		public static ETAsyncTaskMethodBuilder Create()
		{
			if (WrappersManagerImpl.IsPatched(299))
			{
				return WrappersManagerImpl.GetPatch(299).__Gen_Wrap_119();
			}
			return new ETAsyncTaskMethodBuilder
			{
				tcs = ETTask.Create(fromPool: true)
			};
		}

		[DebuggerHidden]
		public void SetException(Exception exception)
		{
			if (WrappersManagerImpl.IsPatched(294))
			{
				WrappersManagerImpl.GetPatch(294).__Gen_Wrap_117(ref this, exception);
				return;
			}
			if (iStateMachineWrap != null)
			{
				iStateMachineWrap.Recycle();
				iStateMachineWrap = null;
			}
			tcs.SetException(exception);
		}

		[DebuggerHidden]
		public void SetResult()
		{
			if (WrappersManagerImpl.IsPatched(296))
			{
				WrappersManagerImpl.GetPatch(296).__Gen_Wrap_118(ref this);
				return;
			}
			if (iStateMachineWrap != null)
			{
				iStateMachineWrap.Recycle();
				iStateMachineWrap = null;
			}
			tcs.SetResult();
		}

		[DebuggerHidden]
		public void AwaitOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : class, IETTask, INotifyCompletion where TStateMachine : IAsyncStateMachine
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
			if (WrappersManagerImpl.IsPatched(298))
			{
				WrappersManagerImpl.GetPatch(298).__Gen_Wrap_117(ref this, stateMachine);
			}
		}
	}
}
