namespace YIUIFramework
{
	public class ETTaskWaitCallback
	{
		public class ETTaskWaitCallbackHandler : IRefPool
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitCallback>d__1 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public ETTaskWaitCallbackHandler <>4__this;

				public IWaitCallback waitCallback;

				private object <>u__1;

				private void MoveNext()
				{
					int num = <>1__state;
					ETTaskWaitCallbackHandler eTTaskWaitCallbackHandler = <>4__this;
					try
					{
						ETTask awaiter;
						if (num != 0)
						{
							eTTaskWaitCallbackHandler.task = ETTask.Create();
							waitCallback.Callback = eTTaskWaitCallbackHandler.OnCallback;
							awaiter = eTTaskWaitCallbackHandler.task.GetAwaiter();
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

			private ETTask task;

			[AsyncStateMachine(typeof(<WaitCallback>d__1))]
			public ETTask WaitCallback(IWaitCallback waitCallback)
			{
				if (WrappersManagerImpl.IsPatched(1575))
				{
					return WrappersManagerImpl.GetPatch(1575).__Gen_Wrap_275(this, waitCallback);
				}
				<WaitCallback>d__1 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.waitCallback = waitCallback;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}

			private void OnCallback()
			{
				if (WrappersManagerImpl.IsPatched(1577))
				{
					WrappersManagerImpl.GetPatch(1577).__Gen_Wrap_11(this);
					return;
				}
				task?.SetResult();
				task = null;
				RefPool.Put(this);
			}

			public void Recycle()
			{
				if (WrappersManagerImpl.IsPatched(1580))
				{
					WrappersManagerImpl.GetPatch(1580).__Gen_Wrap_11(this);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitCallback>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IWaitCallback callback;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = RefPool.Get<ETTaskWaitCallbackHandler>().WaitCallback(callback).GetAwaiter();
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

		[AsyncStateMachine(typeof(<WaitCallback>d__1))]
		public static ETTask WaitCallback(IWaitCallback callback)
		{
			if (WrappersManagerImpl.IsPatched(1573))
			{
				return WrappersManagerImpl.GetPatch(1573).__Gen_Wrap_265(callback);
			}
			<WaitCallback>d__1 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.callback = callback;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
