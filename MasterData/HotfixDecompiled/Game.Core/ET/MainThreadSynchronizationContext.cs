namespace ET
{
	public class MainThreadSynchronizationContext : Singleton<MainThreadSynchronizationContext>, ISingletonUpdate
	{
		private readonly ConcurrentQueue<Action> queue = new ConcurrentQueue<Action>();

		private Action a;

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(495))
			{
				WrappersManagerImpl.GetPatch(495).__Gen_Wrap_4(this);
				return;
			}
			while (queue.TryDequeue(out a))
			{
				try
				{
					a();
				}
				catch (Exception e)
				{
					Log.Error(e);
				}
			}
		}

		[IDTag(1)]
		public void Post(SendOrPostCallback callback, object state)
		{
			if (WrappersManagerImpl.IsPatched(496))
			{
				WrappersManagerImpl.GetPatch(496).__Gen_Wrap_33(this, callback, state);
				return;
			}
			SendOrPostCallback callback2 = callback;
			object state2 = state;
			Post(() =>
			{
				callback2(state2);
			});
		}

		[IDTag(0)]
		public void Post(Action action)
		{
			if (WrappersManagerImpl.IsPatched(499))
			{
				WrappersManagerImpl.GetPatch(499).__Gen_Wrap_23(this, action);
			}
			else
			{
				queue.Enqueue(action);
			}
		}
	}
}
