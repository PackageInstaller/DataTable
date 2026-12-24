namespace ET
{
	public static class ETTaskHelper
	{
		private class CoroutineBlocker
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <RunSubCoroutineAsync>d__3 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public ETTask task;

				public CoroutineBlocker <>4__this;

				private object <>u__1;

				private void MoveNext()
				{
					int num = <>1__state;
					CoroutineBlocker coroutineBlocker = <>4__this;
					try
					{
						try
						{
							ETTask awaiter;
							if (num != 0)
							{
								awaiter = task.GetAwaiter();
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
								coroutineBlocker.count--;
								if (coroutineBlocker.count <= 0 && coroutineBlocker.tcs != null)
								{
									ETTask tcs = coroutineBlocker.tcs;
									coroutineBlocker.tcs = null;
									tcs.SetResult();
								}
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
			private struct <WaitAsync>d__5 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public CoroutineBlocker <>4__this;

				private object <>u__1;

				private void MoveNext()
				{
					int num = <>1__state;
					CoroutineBlocker coroutineBlocker = <>4__this;
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0078;
						}
						if (coroutineBlocker.count > 0)
						{
							coroutineBlocker.tcs = ETTask.Create(fromPool: true);
							awaiter = coroutineBlocker.tcs.GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (<>1__state = 0);
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0078;
						}
						goto end_IL_000e;
						IL_0078:
						awaiter.GetResult();
						end_IL_000e:;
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

			private int count;

			private ETTask tcs;

			public CoroutineBlocker(int count)
			{
				this.count = count;
			}

			[AsyncStateMachine(typeof(<RunSubCoroutineAsync>d__3))]
			public ETTask RunSubCoroutineAsync(ETTask task)
			{
				if (WrappersManagerImpl.IsPatched(343))
				{
					return WrappersManagerImpl.GetPatch(343).__Gen_Wrap_124(this, task);
				}
				<RunSubCoroutineAsync>d__3 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.task = task;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}

			public async ETTask RunSubCoroutineAsync<T>(ETTask<T> task)
			{
				try
				{
					await task;
				}
				finally
				{
					count--;
					if (count <= 0 && tcs != null)
					{
						ETTask eTTask = tcs;
						tcs = null;
						eTTask.SetResult();
					}
				}
			}

			[AsyncStateMachine(typeof(<WaitAsync>d__5))]
			public ETTask WaitAsync()
			{
				if (WrappersManagerImpl.IsPatched(346))
				{
					return WrappersManagerImpl.GetPatch(346).__Gen_Wrap_116(this);
				}
				<WaitAsync>d__5 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.<>4__this = this;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return stateMachine.<>t__builder.Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <WaitAll>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask[] tasks;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00a1;
					}
					if (tasks.Length != 0)
					{
						CoroutineBlocker coroutineBlocker = new CoroutineBlocker(tasks.Length);
						ETTask[] array = tasks;
						foreach (ETTask task in array)
						{
							coroutineBlocker.RunSubCoroutineAsync(task).Coroutine();
						}
						awaiter = coroutineBlocker.WaitAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a1;
					}
					goto end_IL_0007;
					IL_00a1:
					awaiter.GetResult();
					end_IL_0007:;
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
		private struct <WaitAll>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<ETTask> tasks;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00c3;
					}
					if (tasks.Count != 0)
					{
						CoroutineBlocker coroutineBlocker = new CoroutineBlocker(tasks.Count);
						List<ETTask>.Enumerator enumerator = tasks.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								ETTask current = enumerator.Current;
								coroutineBlocker.RunSubCoroutineAsync(current).Coroutine();
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						awaiter = coroutineBlocker.WaitAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00c3;
					}
					goto end_IL_0007;
					IL_00c3:
					awaiter.GetResult();
					end_IL_0007:;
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
		private struct <WaitAny>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<ETTask> tasks;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_00b9;
					}
					if (tasks.Count != 0)
					{
						CoroutineBlocker coroutineBlocker = new CoroutineBlocker(1);
						List<ETTask>.Enumerator enumerator = tasks.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								ETTask current = enumerator.Current;
								coroutineBlocker.RunSubCoroutineAsync(current).Coroutine();
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						awaiter = coroutineBlocker.WaitAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00b9;
					}
					goto end_IL_0007;
					IL_00b9:
					awaiter.GetResult();
					end_IL_0007:;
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
		private struct <WaitAny>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ETTask[] tasks;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				try
				{
					ETTask awaiter;
					if (num == 0)
					{
						awaiter = (ETTask)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
						goto IL_009a;
					}
					if (tasks.Length != 0)
					{
						CoroutineBlocker coroutineBlocker = new CoroutineBlocker(1);
						ETTask[] array = tasks;
						foreach (ETTask task in array)
						{
							coroutineBlocker.RunSubCoroutineAsync(task).Coroutine();
						}
						awaiter = coroutineBlocker.WaitAsync().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = 0);
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_009a;
					}
					goto end_IL_0007;
					IL_009a:
					awaiter.GetResult();
					end_IL_0007:;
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

		public static async ETTask<T> GetContextAsync<T>() where T : class
		{
			ETTask<object> eTTask = ETTask<object>.Create(fromPool: true);
			eTTask.TaskType = TaskType.ContextTask;
			object obj = await eTTask;
			if (obj == null)
			{
				return null;
			}
			return (T)obj;
		}

		public static bool IsCancel(this ETCancellationToken self)
		{
			if (WrappersManagerImpl.IsPatched(305))
			{
				return WrappersManagerImpl.GetPatch(305).__Gen_Wrap_22(self);
			}
			return self?.IsDispose() ?? false;
		}

		[IDTag(0)]
		[AsyncStateMachine(typeof(<WaitAny>d__3))]
		public static ETTask WaitAny(List<ETTask> tasks)
		{
			if (WrappersManagerImpl.IsPatched(341))
			{
				return WrappersManagerImpl.GetPatch(341).__Gen_Wrap_116(tasks);
			}
			<WaitAny>d__3 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.tasks = tasks;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<WaitAny>d__4))]
		[IDTag(1)]
		public static ETTask WaitAny(ETTask[] tasks)
		{
			if (WrappersManagerImpl.IsPatched(350))
			{
				return WrappersManagerImpl.GetPatch(350).__Gen_Wrap_116(tasks);
			}
			<WaitAny>d__4 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.tasks = tasks;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<WaitAll>d__5))]
		[IDTag(0)]
		public static ETTask WaitAll(ETTask[] tasks)
		{
			if (WrappersManagerImpl.IsPatched(353))
			{
				return WrappersManagerImpl.GetPatch(353).__Gen_Wrap_116(tasks);
			}
			<WaitAll>d__5 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.tasks = tasks;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		[AsyncStateMachine(typeof(<WaitAll>d__6))]
		[IDTag(1)]
		public static ETTask WaitAll(List<ETTask> tasks)
		{
			if (WrappersManagerImpl.IsPatched(356))
			{
				return WrappersManagerImpl.GetPatch(356).__Gen_Wrap_116(tasks);
			}
			<WaitAll>d__6 stateMachine = default;
			stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			stateMachine.tasks = tasks;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public static async ETTask WaitAll<T>(List<ETTask<T>> tasks)
		{
			if (tasks.Count == 0)
			{
				return;
			}
			CoroutineBlocker coroutineBlocker = new CoroutineBlocker(tasks.Count);
			foreach (ETTask<T> task in tasks)
			{
				coroutineBlocker.RunSubCoroutineAsync(task).Coroutine();
			}
			await coroutineBlocker.WaitAsync();
		}
	}
}
