namespace ET
{
	[AsyncMethodBuilder(typeof(ETAsyncTaskMethodBuilder<>))]
	public class ETTask<T> : ICriticalNotifyCompletion, INotifyCompletion, IETTask
	{
		[StaticField]
		private static readonly Queue<ETTask<T>> queue = new Queue<ETTask<T>>();

		private bool fromPool;

		private AwaiterStatus state;

		private T value;

		private object callback;

		public bool IsCompleted
		{
			[DebuggerHidden]
			get
			{
				return state != AwaiterStatus.Pending;
			}
		}

		public TaskType TaskType { get; set; }

		public object Context { get; set; }

		[DebuggerHidden]
		public static ETTask<T> Create(bool fromPool = false)
		{
			if (!fromPool)
			{
				return new ETTask<T>();
			}
			lock (queue)
			{
				if (!queue.TryDequeue(out var result))
				{
					return new ETTask<T>
					{
						fromPool = true
					};
				}
				return result;
			}
		}

		[DebuggerHidden]
		private void Recycle()
		{
			if (!fromPool)
			{
				return;
			}
			callback = null;
			value = default;
			state = AwaiterStatus.Pending;
			Context = null;
			TaskType = TaskType.Common;
			lock (queue)
			{
				if (queue.Count <= 1000)
				{
					queue.Enqueue(this);
				}
			}
		}

		[DebuggerHidden]
		private ETTask()
		{
			TaskType = TaskType.Common;
		}

		[DebuggerHidden]
		private async ETVoid InnerCoroutine()
		{
			await this;
		}

		[DebuggerHidden]
		public void Coroutine()
		{
			this.SetContext(null);
			InnerCoroutine().Coroutine();
		}

		[DebuggerHidden]
		public void WithContext(object context)
		{
			this.SetContext(context);
			InnerCoroutine().Coroutine();
		}

		[DebuggerHidden]
		public async ETTask<T> NewContext(object context)
		{
			this.SetContext(context);
			return await this;
		}

		[DebuggerHidden]
		public ETTask<T> GetAwaiter()
		{
			return this;
		}

		[DebuggerHidden]
		public T GetResult()
		{
			switch (state)
			{
			case AwaiterStatus.Succeeded:
			{
				T result = value;
				Recycle();
				return result;
			}
			case AwaiterStatus.Faulted:
			{
				ExceptionDispatchInfo obj = callback as ExceptionDispatchInfo;
				callback = null;
				Recycle();
				obj?.Throw();
				return default;
			}
			default:
				throw new NotSupportedException("ETask does not allow call GetResult directly when task not completed. Please use 'await'.");
			}
		}

		[DebuggerHidden]
		public void UnsafeOnCompleted(Action action)
		{
			if (state != AwaiterStatus.Pending)
			{
				action?.Invoke();
			}
			else
			{
				callback = action;
			}
		}

		[DebuggerHidden]
		public void OnCompleted(Action action)
		{
			UnsafeOnCompleted(action);
		}

		[DebuggerHidden]
		public void SetResult(T result)
		{
			if (state != AwaiterStatus.Pending)
			{
				throw new InvalidOperationException("TaskT_TransitionToFinal_AlreadyCompleted");
			}
			state = AwaiterStatus.Succeeded;
			value = result;
			Action obj = callback as Action;
			callback = null;
			obj?.Invoke();
		}

		[DebuggerHidden]
		public void SetException(Exception e)
		{
			if (state != AwaiterStatus.Pending)
			{
				throw new InvalidOperationException("TaskT_TransitionToFinal_AlreadyCompleted");
			}
			state = AwaiterStatus.Faulted;
			Action obj = callback as Action;
			callback = ExceptionDispatchInfo.Capture(e);
			obj?.Invoke();
		}
	}
}
