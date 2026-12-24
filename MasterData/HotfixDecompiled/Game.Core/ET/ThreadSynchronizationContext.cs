namespace ET
{
	public class ThreadSynchronizationContext : SynchronizationContext
	{
		private readonly ConcurrentQueue<Action> queue = new ConcurrentQueue<Action>();

		private Action a;

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(500))
			{
				WrappersManagerImpl.GetPatch(500).__Gen_Wrap_4(this);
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
		public override void Post(SendOrPostCallback callback, object state)
		{
			if (WrappersManagerImpl.IsPatched(501))
			{
				WrappersManagerImpl.GetPatch(501).__Gen_Wrap_33(this, callback, state);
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
			if (WrappersManagerImpl.IsPatched(504))
			{
				WrappersManagerImpl.GetPatch(504).__Gen_Wrap_23(this, action);
			}
			else
			{
				queue.Enqueue(action);
			}
		}

		public void <>iFixBaseProxy_Post(SendOrPostCallback P0, object P1)
		{
			base.Post(P0, P1);
		}
	}
}
