namespace YIUIFramework
{
	public class ETTaskWaitUntil
	{
		public class ETTaskWaitUntilHandler : IRefPool
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <WaitUntil>d__3 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public ETTaskWaitUntilHandler <>4__this;

				public Func<bool> predicate;

				public ETCancellationToken cancellationToken;

				private object <>u__1;

				private void MoveNext()
				{
					int num = <>1__state;
					ETTaskWaitUntilHandler CS$<>8__locals6 = <>4__this;
					try
					{
						if (num != 0)
						{
							CS$<>8__locals6.task = ETTask.Create();
							CS$<>8__locals6._predicate = predicate;
							CS$<>8__locals6.repeatedTimer = RepeatedTimer.Repeat(0f, CS$<>8__locals6.RepeatAction);
						}
						try
						{
							ETTask awaiter;
							if (num != 0)
							{
								cancellationToken?.Add(CancelAction);
								awaiter = CS$<>8__locals6.task.GetAwaiter();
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
						finally
						{
							if (num < 0)
							{
								cancellationToken?.Remove(CancelAction);
							}
						}
					}
					catch (Exception exception)
					{
						<>1__state = -2;
						<>t__builder.SetException(exception);
						return;
					}
					<>1__state = -2;
					<>t__builder.SetResult();
					void CancelAction()
					{
						CS$<>8__locals6.task.SetResult();
					}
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

			private Func<bool> _predicate;

			private ETTask task;

			private RepeatedTimer repeatedTimer;

			[AsyncStateMachine(typeof(<WaitUntil>d__3))]
			public ETTask WaitUntil(Func<bool> predicate, ETCancellationToken cancellationToken = null)
			{
				if (WrappersManagerImpl.IsPatched(1583))
				{
					return WrappersManagerImpl.GetPatch(1583).__Gen_Wrap_289(this, predicate, cancellationToken);
				}
				<WaitUntil>d__3 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.predicate = predicate;
				stateMachine.cancellationToken = cancellationToken;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}

			private void RepeatAction()
			{
				if (WrappersManagerImpl.IsPatched(1585))
				{
					WrappersManagerImpl.GetPatch(1585).__Gen_Wrap_11(this);
					return;
				}
				bool? flag = _predicate?.Invoke();
				if (flag.HasValue && flag.Value)
				{
					if (!task.IsCompleted)
					{
						task.SetResult();
						task = null;
					}
					repeatedTimer.Dispose();
					RefPool.Put(this);
				}
			}

			public void Recycle()
			{
				if (WrappersManagerImpl.IsPatched(1595))
				{
					WrappersManagerImpl.GetPatch(1595).__Gen_Wrap_11(this);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitUntil>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<bool> predicate;

			public ETCancellationToken cancellationToken;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num != 0)
					{
						awaiter = RefPool.Get<ETTaskWaitUntilHandler>().WaitUntil(predicate, cancellationToken).GetAwaiter();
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

		[AsyncStateMachine(typeof(<WaitUntil>d__1))]
		public static ETTask WaitUntil(Func<bool> predicate, ETCancellationToken cancellationToken = null)
		{
			if (WrappersManagerImpl.IsPatched(1581))
			{
				return WrappersManagerImpl.GetPatch(1581).__Gen_Wrap_275(predicate, cancellationToken);
			}
			<WaitUntil>d__1 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.predicate = predicate;
			stateMachine.cancellationToken = cancellationToken;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
