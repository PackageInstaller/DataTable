namespace System.Threading.Tasks
{
	[DebuggerDisplay("Id = {Id}, Status = {Status}, Method = {DebuggerDisplayMethodDescription}, Result = {DebuggerDisplayResultDescription}")]
	[DebuggerTypeProxy(typeof(SystemThreadingTasks_FutureDebugView<>))]
	public class Task<TResult> : Task
	{
		internal static class TaskWhenAnyCast
		{
			internal static readonly Func<Task<Task>, Task<TResult>> Value = (Task<Task> completed) => (Task<TResult>)completed.Result;
		}

		internal TResult m_result;

		private static TaskFactory<TResult> s_defaultFactory;

		private string DebuggerDisplayResultDescription
		{
			get
			{
				if (!IsCompletedSuccessfully)
				{
					return "{Not yet computed}";
				}
				TResult result = m_result;
				return result?.ToString() ?? "";
			}
		}

		private string DebuggerDisplayMethodDescription
		{
			get
			{
				Delegate action = m_action;
				if ((object)action == null)
				{
					return "{null}";
				}
				return "0x" + action.GetNativeFunctionPointer().ToString("x");
			}
		}

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public TResult Result
		{
			get
			{
				if (!IsWaitNotificationEnabledOrNotRanToCompletion)
				{
					return m_result;
				}
				return GetResultCore(waitCompletionNotification: true);
			}
		}

		internal TResult ResultOnSuccess => m_result;

		public new static TaskFactory<TResult> Factory
		{
			get
			{
				if (s_defaultFactory == null)
				{
					Interlocked.CompareExchange(ref s_defaultFactory, new TaskFactory<TResult>(), null);
				}
				return s_defaultFactory;
			}
		}

		internal Task()
		{
		}

		internal Task(object state, TaskCreationOptions options)
			: base(state, options, promiseStyle: true)
		{
		}

		internal Task(TResult result)
			: base(canceled: false, TaskCreationOptions.None, default)
		{
			m_result = result;
		}

		internal Task(bool canceled, TResult result, TaskCreationOptions creationOptions, CancellationToken ct)
			: base(canceled, creationOptions, ct)
		{
			if (!canceled)
			{
				m_result = result;
			}
		}

		public Task(Func<TResult> function)
			: this(function, (Task)null, default(CancellationToken), TaskCreationOptions.None, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<TResult> function, CancellationToken cancellationToken)
			: this(function, (Task)null, cancellationToken, TaskCreationOptions.None, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<TResult> function, TaskCreationOptions creationOptions)
			: this(function, Task.InternalCurrentIfAttached(creationOptions), default(CancellationToken), creationOptions, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions)
			: this(function, Task.InternalCurrentIfAttached(creationOptions), cancellationToken, creationOptions, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<object, TResult> function, object state)
			: this((Delegate)function, state, (Task)null, default(CancellationToken), TaskCreationOptions.None, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<object, TResult> function, object state, CancellationToken cancellationToken)
			: this((Delegate)function, state, (Task)null, cancellationToken, TaskCreationOptions.None, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<object, TResult> function, object state, TaskCreationOptions creationOptions)
			: this((Delegate)function, state, Task.InternalCurrentIfAttached(creationOptions), default(CancellationToken), creationOptions, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		public Task(Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions)
			: this((Delegate)function, state, Task.InternalCurrentIfAttached(creationOptions), cancellationToken, creationOptions, InternalTaskOptions.None, (TaskScheduler)null)
		{
		}

		internal Task(Func<TResult> valueSelector, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
			: base(valueSelector, null, parent, cancellationToken, creationOptions, internalOptions, scheduler)
		{
		}

		internal Task(Delegate valueSelector, object state, Task parent, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
			: base(valueSelector, state, parent, cancellationToken, creationOptions, internalOptions, scheduler)
		{
		}

		internal static Task<TResult> StartNew(Task parent, Func<TResult> function, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
			if (function == null)
			{
				throw new ArgumentNullException("function");
			}
			if (scheduler == null)
			{
				throw new ArgumentNullException("scheduler");
			}
			Task<TResult> task = new Task<TResult>(function, parent, cancellationToken, creationOptions, internalOptions | InternalTaskOptions.QueuedByRuntime, scheduler);
			task.ScheduleAndStart(needsProtection: false);
			return task;
		}

		internal static Task<TResult> StartNew(Task parent, Func<object, TResult> function, object state, CancellationToken cancellationToken, TaskCreationOptions creationOptions, InternalTaskOptions internalOptions, TaskScheduler scheduler)
		{
			if (function == null)
			{
				throw new ArgumentNullException("function");
			}
			if (scheduler == null)
			{
				throw new ArgumentNullException("scheduler");
			}
			Task<TResult> task = new Task<TResult>(function, state, parent, cancellationToken, creationOptions, internalOptions | InternalTaskOptions.QueuedByRuntime, scheduler);
			task.ScheduleAndStart(needsProtection: false);
			return task;
		}

		internal bool TrySetResult(TResult result)
		{
			if (IsCompleted)
			{
				return false;
			}
			if (AtomicStateUpdate(67108864, 90177536))
			{
				m_result = result;
				Interlocked.Exchange(ref m_stateFlags, m_stateFlags | 0x1000000);
				m_contingentProperties?.SetCompleted();
				FinishStageThree();
				return true;
			}
			return false;
		}

		internal void DangerousSetResult(TResult result)
		{
			if (m_parent != null)
			{
				TrySetResult(result);
				return;
			}
			m_result = result;
			m_stateFlags |= 16777216;
		}

		internal TResult GetResultCore(bool waitCompletionNotification)
		{
			if (!IsCompleted)
			{
				InternalWait(-1, default);
			}
			if (waitCompletionNotification)
			{
				NotifyDebuggerOfWaitCompletionIfNecessary();
			}
			if (!IsCompletedSuccessfully)
			{
				ThrowIfExceptional(includeTaskCanceledExceptions: true);
			}
			return m_result;
		}

		internal override void InnerInvoke()
		{
			if (m_action is Func<TResult> func)
			{
				m_result = func();
			}
			else if (m_action is Func<object, TResult> func2)
			{
				m_result = func2(m_stateObject);
			}
		}

		public new TaskAwaiter<TResult> GetAwaiter()
		{
			return new TaskAwaiter<TResult>(this);
		}

		public new ConfiguredTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext)
		{
			return new ConfiguredTaskAwaitable<TResult>(this, continueOnCapturedContext);
		}

		public Task ContinueWith(Action<Task<TResult>> continuationAction)
		{
			return ContinueWith(continuationAction, TaskScheduler.Current, default, TaskContinuationOptions.None);
		}

		public Task ContinueWith(Action<Task<TResult>> continuationAction, CancellationToken cancellationToken)
		{
			return ContinueWith(continuationAction, TaskScheduler.Current, cancellationToken, TaskContinuationOptions.None);
		}

		public Task ContinueWith(Action<Task<TResult>> continuationAction, TaskScheduler scheduler)
		{
			return ContinueWith(continuationAction, scheduler, default, TaskContinuationOptions.None);
		}

		public Task ContinueWith(Action<Task<TResult>> continuationAction, TaskContinuationOptions continuationOptions)
		{
			return ContinueWith(continuationAction, TaskScheduler.Current, default, continuationOptions);
		}

		public Task ContinueWith(Action<Task<TResult>> continuationAction, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
			return ContinueWith(continuationAction, scheduler, cancellationToken, continuationOptions);
		}

		internal Task ContinueWith(Action<Task<TResult>> continuationAction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			if (continuationAction == null)
			{
				throw new ArgumentNullException("continuationAction");
			}
			if (scheduler == null)
			{
				throw new ArgumentNullException("scheduler");
			}
			Task.CreationOptionsFromContinuationOptions(continuationOptions, out var creationOptions, out var internalOptions);
			Task task = new ContinuationTaskFromResultTask<TResult>(this, continuationAction, null, creationOptions, internalOptions);
			ContinueWithCore(task, scheduler, cancellationToken, continuationOptions);
			return task;
		}

		public Task ContinueWith(Action<Task<TResult>, object> continuationAction, object state)
		{
			return ContinueWith(continuationAction, state, TaskScheduler.Current, default, TaskContinuationOptions.None);
		}

		public Task ContinueWith(Action<Task<TResult>, object> continuationAction, object state, CancellationToken cancellationToken)
		{
			return ContinueWith(continuationAction, state, TaskScheduler.Current, cancellationToken, TaskContinuationOptions.None);
		}

		public Task ContinueWith(Action<Task<TResult>, object> continuationAction, object state, TaskScheduler scheduler)
		{
			return ContinueWith(continuationAction, state, scheduler, default, TaskContinuationOptions.None);
		}

		public Task ContinueWith(Action<Task<TResult>, object> continuationAction, object state, TaskContinuationOptions continuationOptions)
		{
			return ContinueWith(continuationAction, state, TaskScheduler.Current, default, continuationOptions);
		}

		public Task ContinueWith(Action<Task<TResult>, object> continuationAction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
			return ContinueWith(continuationAction, state, scheduler, cancellationToken, continuationOptions);
		}

		internal Task ContinueWith(Action<Task<TResult>, object> continuationAction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			if (continuationAction == null)
			{
				throw new ArgumentNullException("continuationAction");
			}
			if (scheduler == null)
			{
				throw new ArgumentNullException("scheduler");
			}
			Task.CreationOptionsFromContinuationOptions(continuationOptions, out var creationOptions, out var internalOptions);
			Task task = new ContinuationTaskFromResultTask<TResult>(this, continuationAction, state, creationOptions, internalOptions);
			ContinueWithCore(task, scheduler, cancellationToken, continuationOptions);
			return task;
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction)
		{
			return ContinueWith(continuationFunction, TaskScheduler.Current, default, TaskContinuationOptions.None);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, CancellationToken cancellationToken)
		{
			return ContinueWith(continuationFunction, TaskScheduler.Current, cancellationToken, TaskContinuationOptions.None);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskScheduler scheduler)
		{
			return ContinueWith(continuationFunction, scheduler, default, TaskContinuationOptions.None);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskContinuationOptions continuationOptions)
		{
			return ContinueWith(continuationFunction, TaskScheduler.Current, default, continuationOptions);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
			return ContinueWith(continuationFunction, scheduler, cancellationToken, continuationOptions);
		}

		internal Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, TNewResult> continuationFunction, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			if (continuationFunction == null)
			{
				throw new ArgumentNullException("continuationFunction");
			}
			if (scheduler == null)
			{
				throw new ArgumentNullException("scheduler");
			}
			Task.CreationOptionsFromContinuationOptions(continuationOptions, out var creationOptions, out var internalOptions);
			Task<TNewResult> task = new ContinuationResultTaskFromResultTask<TResult, TNewResult>(this, continuationFunction, null, creationOptions, internalOptions);
			ContinueWithCore(task, scheduler, cancellationToken, continuationOptions);
			return task;
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, object, TNewResult> continuationFunction, object state)
		{
			return ContinueWith(continuationFunction, state, TaskScheduler.Current, default, TaskContinuationOptions.None);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, object, TNewResult> continuationFunction, object state, CancellationToken cancellationToken)
		{
			return ContinueWith(continuationFunction, state, TaskScheduler.Current, cancellationToken, TaskContinuationOptions.None);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, object, TNewResult> continuationFunction, object state, TaskScheduler scheduler)
		{
			return ContinueWith(continuationFunction, state, scheduler, default, TaskContinuationOptions.None);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, object, TNewResult> continuationFunction, object state, TaskContinuationOptions continuationOptions)
		{
			return ContinueWith(continuationFunction, state, TaskScheduler.Current, default, continuationOptions);
		}

		public Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, object, TNewResult> continuationFunction, object state, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions, TaskScheduler scheduler)
		{
			return ContinueWith(continuationFunction, state, scheduler, cancellationToken, continuationOptions);
		}

		internal Task<TNewResult> ContinueWith<TNewResult>(Func<Task<TResult>, object, TNewResult> continuationFunction, object state, TaskScheduler scheduler, CancellationToken cancellationToken, TaskContinuationOptions continuationOptions)
		{
			if (continuationFunction == null)
			{
				throw new ArgumentNullException("continuationFunction");
			}
			if (scheduler == null)
			{
				throw new ArgumentNullException("scheduler");
			}
			Task.CreationOptionsFromContinuationOptions(continuationOptions, out var creationOptions, out var internalOptions);
			Task<TNewResult> task = new ContinuationResultTaskFromResultTask<TResult, TNewResult>(this, continuationFunction, state, creationOptions, internalOptions);
			ContinueWithCore(task, scheduler, cancellationToken, continuationOptions);
			return task;
		}
	}
}
