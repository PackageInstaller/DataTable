namespace StoryFlowSys
{
	public static class ExtensionsResources
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadResourcesAsync>d__1<T> : IAsyncStateMachine where T : class
		{
			public int <>1__state;

			public AsyncTaskMethodBuilder<T> <>t__builder;

			public string path;

			private ResourceRequest <gres>5__2;

			private object <>u__1;

			private void MoveNext()
			{
				int num = <>1__state;
				T result;
				try
				{
					ResourceRequestAwaiter awaiter;
					if (num != 0)
					{
						<gres>5__2 = Resources.LoadAsync((string)(path));
						awaiter = ((ResourceRequest)(<gres>5__2)).GetAwaiter();
						if (!((ResourceRequestAwaiter)(awaiter)).IsCompleted)
						{
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = awaiter;
							<>t__builder.AwaitOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = (ResourceRequestAwaiter)<>u__1;
						<>u__1 = null;
						num = (<>1__state = -1);
					}
					((ResourceRequestAwaiter)(awaiter)).GetResult();
					result = ((ResourceRequest)(<gres>5__2)).asset as T;
				}
				catch (Exception exception)
				{
					<>1__state = -2;
					<gres>5__2 = null;
					<>t__builder.SetException(exception);
					return;
				}
				<>1__state = -2;
				<gres>5__2 = null;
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

		public static ResourceRequestAwaiter GetAwaiter(this ResourceRequest request)
		{
			return new ResourceRequestAwaiter(request);
		}

		[AsyncStateMachine(typeof(<LoadResourcesAsync>d__1<>))]
		public static Task<T> LoadResourcesAsync<T>(string path) where T : class
		{
			<LoadResourcesAsync>d__1<T> stateMachine = default;
			stateMachine.<>t__builder = AsyncTaskMethodBuilder<T>.Create();
			stateMachine.path = path;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
			return stateMachine.<>t__builder.Task;
		}
	}
}
