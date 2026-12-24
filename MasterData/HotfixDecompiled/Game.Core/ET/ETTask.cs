namespace ET
{
	[AsyncMethodBuilder(typeof(ETAsyncTaskMethodBuilder))]
	public class ETTask : ICriticalNotifyCompletion, INotifyCompletion, IETTask
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <InnerCoroutine>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncETVoidMethodBuilder <>t__builder;

			public ETTask <>4__this;

			private object <>u__1;

			[DebuggerHidden]
			private void MoveNext()
			{
				int num = <>1__state;
				ETTask eTTask = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = eTTask.GetAwaiter();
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
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <NewContext>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask <>4__this;

			public object context;

			private object <>u__1;

			[DebuggerHidden]
			private void MoveNext()
			{
				int num = <>1__state;
				ETTask eTTask = <>4__this;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						eTTask.SetContext(context);
						awaiter = eTTask.GetAwaiter();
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
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<>t__builder.SetResult();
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

		[StaticField]
		public static Action<Exception> ExceptionHandler;

		[StaticField]
		private static ETTask completedTask;

		[StaticField]
		private static readonly Queue<ETTask> queue = new Queue<ETTask>();

		private bool fromPool;

		private AwaiterStatus state;

		private object callback;

		[StaticField]
		public static ETTask CompletedTask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(280))
				{
					return WrappersManagerImpl.GetPatch(280).__Gen_Wrap_114();
				}
				ETTask eTTask = completedTask;
				if (eTTask == null)
				{
					eTTask = new ETTask
					{
						state = AwaiterStatus.Succeeded
					};
					completedTask = eTTask;
				}
				return eTTask;
			}
		}

		public bool IsCompleted
		{
			[DebuggerHidden]
			get
			{
				if (WrappersManagerImpl.IsPatched(288))
				{
					return WrappersManagerImpl.GetPatch(288).__Gen_Wrap_22(this);
				}
				return state != AwaiterStatus.Pending;
			}
		}

		public TaskType TaskType { get; set; }

		public object Context { get; set; }

		[IDTag(0)]
		[DebuggerHidden]
		public static ETTask Create(bool fromPool = false)
		{
			if (WrappersManagerImpl.IsPatched(285))
			{
				return WrappersManagerImpl.GetPatch(285).__Gen_Wrap_115(fromPool);
			}
			if (!fromPool)
			{
				return new ETTask();
			}
			lock (queue)
			{
				if (!queue.TryDequeue(out var result))
				{
					return new ETTask
					{
						fromPool = true
					};
				}
				return result;
			}
		}

		[IDTag(1)]
		public static ETTask Create(Func<ETTask> factory)
		{
			if (WrappersManagerImpl.IsPatched(324))
			{
				return WrappersManagerImpl.GetPatch(324).__Gen_Wrap_116(factory);
			}
			return factory();
		}

		[DebuggerHidden]
		private void Recycle()
		{
			if (WrappersManagerImpl.IsPatched(290))
			{
				WrappersManagerImpl.GetPatch(290).__Gen_Wrap_4(this);
			}
			else
			{
				if (!fromPool)
				{
					return;
				}
				state = AwaiterStatus.Pending;
				callback = null;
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
		}

		[DebuggerHidden]
		private ETTask()
		{
			TaskType = TaskType.Common;
		}

		[AsyncStateMachine(typeof(<InnerCoroutine>d__12))]
		[DebuggerHidden]
		private ETVoid InnerCoroutine()
		{
			if (WrappersManagerImpl.IsPatched(325))
			{
				return WrappersManagerImpl.GetPatch(325).__Gen_Wrap_135(this);
			}
			<InnerCoroutine>d__12 stateMachine = default;
			stateMachine.<>t__builder = AsyncETVoidMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[DebuggerHidden]
		public void Coroutine()
		{
			if (WrappersManagerImpl.IsPatched(328))
			{
				WrappersManagerImpl.GetPatch(328).__Gen_Wrap_4(this);
				return;
			}
			this.SetContext(null);
			InnerCoroutine().Coroutine();
		}

		[DebuggerHidden]
		public void WithContext(object context)
		{
			if (WrappersManagerImpl.IsPatched(330))
			{
				WrappersManagerImpl.GetPatch(330).__Gen_Wrap_23(this, context);
				return;
			}
			this.SetContext(context);
			InnerCoroutine().Coroutine();
		}

		[DebuggerHidden]
		[AsyncStateMachine(typeof(<NewContext>d__15))]
		public ETTask NewContext(object context)
		{
			if (WrappersManagerImpl.IsPatched(331))
			{
				return WrappersManagerImpl.GetPatch(331).__Gen_Wrap_124(this, context);
			}
			<NewContext>d__15 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.<>4__this = this;
			stateMachine.context = context;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[DebuggerHidden]
		public ETTask GetAwaiter()
		{
			if (WrappersManagerImpl.IsPatched(287))
			{
				return WrappersManagerImpl.GetPatch(287).__Gen_Wrap_116(this);
			}
			return this;
		}

		[DebuggerHidden]
		public void UnsafeOnCompleted(Action action)
		{
			if (WrappersManagerImpl.IsPatched(334))
			{
				WrappersManagerImpl.GetPatch(334).__Gen_Wrap_23(this, action);
			}
			else if (state != AwaiterStatus.Pending)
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
			if (WrappersManagerImpl.IsPatched(335))
			{
				WrappersManagerImpl.GetPatch(335).__Gen_Wrap_23(this, action);
			}
			else
			{
				UnsafeOnCompleted(action);
			}
		}

		[DebuggerHidden]
		public void GetResult()
		{
			if (WrappersManagerImpl.IsPatched(289))
			{
				WrappersManagerImpl.GetPatch(289).__Gen_Wrap_4(this);
				return;
			}
			switch (state)
			{
			case AwaiterStatus.Succeeded:
				Recycle();
				break;
			case AwaiterStatus.Faulted:
			{
				ExceptionDispatchInfo obj = callback as ExceptionDispatchInfo;
				callback = null;
				Recycle();
				obj?.Throw();
				break;
			}
			default:
				throw new NotSupportedException("ETTask does not allow call GetResult directly when task not completed. Please use 'await'.");
			}
		}

		[DebuggerHidden]
		public void SetResult()
		{
			if (WrappersManagerImpl.IsPatched(278))
			{
				WrappersManagerImpl.GetPatch(278).__Gen_Wrap_4(this);
				return;
			}
			if (state != AwaiterStatus.Pending)
			{
				throw new InvalidOperationException("TaskT_TransitionToFinal_AlreadyCompleted");
			}
			state = AwaiterStatus.Succeeded;
			Action obj = callback as Action;
			callback = null;
			obj?.Invoke();
		}

		[MethodImpl((MethodImplOptions)256)]
		[DebuggerHidden]
		public void SetException(Exception e)
		{
			if (WrappersManagerImpl.IsPatched(295))
			{
				WrappersManagerImpl.GetPatch(295).__Gen_Wrap_23(this, e);
				return;
			}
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
