namespace YIUIFramework
{
	public sealed class DelayTimer : IDisposable
	{
		private LinkedListNode<Action> updateHandle;

		private float delayTime;

		private float leftTime;

		private Action task;

		public static DelayTimer Delay(float delay, Action task)
		{
			if (WrappersManagerImpl.IsPatched(2433))
			{
				return WrappersManagerImpl.GetPatch(2433).__Gen_Wrap_455(delay, task);
			}
			DelayTimer delayTimer = new DelayTimer();
			delayTimer.delayTime = delay;
			delayTimer.task = task;
			delayTimer.Start();
			return delayTimer;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2436))
			{
				WrappersManagerImpl.GetPatch(2436).__Gen_Wrap_11(this);
				return;
			}
			SchedulerMgr.RemoveFrameListener(updateHandle);
			updateHandle = null;
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2434))
			{
				WrappersManagerImpl.GetPatch(2434).__Gen_Wrap_11(this);
				return;
			}
			leftTime = delayTime;
			updateHandle = SchedulerMgr.AddFrameListener(Update);
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(2435))
			{
				WrappersManagerImpl.GetPatch(2435).__Gen_Wrap_11(this);
				return;
			}
			leftTime -= Time.deltaTime;
			if (!(leftTime <= 0f))
			{
				return;
			}
			try
			{
				task?.Invoke();
			}
			catch (Exception message)
			{
				Logger.LogError(message);
			}
			finally
			{
				Dispose();
			}
		}
	}
}
