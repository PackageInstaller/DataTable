namespace StoryFlowSequencer
{
	internal sealed class StoryFlowSequencerDefaultResourceLoader : IStoryFlowSequencerResourceLoader
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__1<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private ResourceRequest <request>5__2;

			private YieldAwaitable.YieldAwaiter <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					YieldAwaitable.YieldAwaiter awaiter;
					if (num == 0)
					{
						awaiter = <>u__1;
						<>u__1 = default;
						num = (<>1__state = -1);
						goto IL_00a9;
					}
					if (!string.IsNullOrEmpty(path))
					{
						<request>5__2 = Resources.LoadAsync((string)(path));
						goto IL_00b0;
					}
					result = null;
					goto end_IL_0007;
					IL_00b0:
					if (!((AsyncOperation)(<request>5__2)).isDone)
					{
						awaiter = System.Threading.Tasks.Task.Yield().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00a9;
					}
					result = ((ResourceRequest)(<request>5__2)).asset as T;
					goto end_IL_0007;
					IL_00a9:
					awaiter.GetResult();
					goto IL_00b0;
					end_IL_0007:;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<request>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<request>5__2 = null;
				<>t__builder.SetResult(result);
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

		public T LoadSync<T>(string path) where T : class
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			return Resources.Load((string)(path)) as T;
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__1<>))]
		public Task<T> LoadAsync<T>(string path) where T : class
		{
			<LoadAsync>d__1<T> stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		public void UnloadAsset(UnityEngine.Object asset)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(asset) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					Resources.UnloadAsset((UnityEngine.Object)(asset));
					return;
				}
				num = 1;
			}
		}
	}
}
