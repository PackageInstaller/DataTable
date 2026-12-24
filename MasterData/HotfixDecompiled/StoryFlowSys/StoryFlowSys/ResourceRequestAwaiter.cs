namespace StoryFlowSys
{
	public class ResourceRequestAwaiter : INotifyCompletion
	{
		public Action Continuation;

		public ResourceRequest resourceRequest;

		public bool IsCompleted => ((AsyncOperation)(resourceRequest)).isDone;

		public ResourceRequestAwaiter(ResourceRequest resourceRequest)
		{
			this.resourceRequest = resourceRequest;
			((AsyncOperation)(this.resourceRequest)).completed += (Action<AsyncOperation>)(new Action<AsyncOperation>(Accomplish));
		}

		public void OnCompleted(Action continuation)
		{
			Continuation = continuation;
		}

		public void Accomplish(AsyncOperation asyncOperation)
		{
			int num = 1;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				Action continuation = Continuation;
				if (continuation == null)
				{
					action = continuation;
					num = 0;
				}
				else
				{
					action = continuation;
					num = 2;
				}
			}
		}

		public void GetResult()
		{
		}
	}
}
