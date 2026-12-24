namespace StoryFlowSys
{
	public static class StoryFlowResourceManager
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadAsync>d__6<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private TaskAwaiter<T> <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					TaskAwaiter<T> awaiter;
					if (num != 0)
					{
						awaiter = StoryFlowResourceManager.GetCurrentLoader().LoadAsync<T>(path).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = <>u__1;
						<>u__1 = default;
						num = (<>1__state = -1);
					}
					result = awaiter.GetResult();
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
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

		private static IResourceLoader _resourceLoader;

		public static bool HasRegister = (byte)(0) != 0;

		private static readonly IResourceLoader DefaultResourceLoader = new DefaultResourceLoader();

		public static void RegisterResourceLoader(IResourceLoader loader)
		{
			_resourceLoader = loader;
		}

		public static void UnregisterResourceLoader()
		{
			_resourceLoader = null;
		}

		public static T LoadSync<T>(string path) where T : class
		{
			return StoryFlowResourceManager.GetCurrentLoader().LoadSync<T>(path);
		}

		[AsyncStateMachine(typeof(<LoadAsync>d__6<>))]
		public static Task<T> LoadAsync<T>(string path) where T : class
		{
			<LoadAsync>d__6<T> stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}

		private static IResourceLoader GetCurrentLoader()
		{
			int num = 2;
			IResourceLoader result = default;
			while (true)
			{
				IResourceLoader resourceLoader;
				switch (num)
				{
				default:
					resourceLoader = _resourceLoader;
					if (resourceLoader == null)
					{
						result = resourceLoader;
						num = 1;
						break;
					}
					goto IL_003e;
				case 1:
					resourceLoader = DefaultResourceLoader;
					goto IL_003e;
				case 0:
					{
						return result;
					}
					IL_003e:
					result = resourceLoader;
					num = 0;
					break;
				}
			}
		}
	}
}
