namespace YIUIFramework
{
	public sealed class RepeatedTimer : IDisposable, IRefPool
	{
		private LinkedListNode<Action> updateHandle;

		private float leftTime;

		private float repeatTime;

		private bool unscaled;

		private float speed = 1f;

		private Action task;

		public float Speed
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2510))
				{
					return WrappersManagerImpl.GetPatch(2510).__Gen_Wrap_15(this);
				}
				return speed;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2511))
				{
					WrappersManagerImpl.GetPatch(2511).__Gen_Wrap_16(this, value);
				}
				else
				{
					speed = value;
				}
			}
		}

		public float LeftTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2512))
				{
					return WrappersManagerImpl.GetPatch(2512).__Gen_Wrap_15(this);
				}
				return leftTime;
			}
		}

		public float RepeatTime
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2513))
				{
					return WrappersManagerImpl.GetPatch(2513).__Gen_Wrap_15(this);
				}
				return repeatTime;
			}
		}

		[IDTag(0)]
		public static RepeatedTimer Repeat(float interval, Action task)
		{
			if (WrappersManagerImpl.IsPatched(1588))
			{
				return WrappersManagerImpl.GetPatch(1588).__Gen_Wrap_288(interval, task);
			}
			RepeatedTimer repeatedTimer = RefPool.Get<RepeatedTimer>();
			repeatedTimer.leftTime = interval;
			repeatedTimer.repeatTime = interval;
			repeatedTimer.unscaled = false;
			repeatedTimer.task = task;
			repeatedTimer.Start();
			return repeatedTimer;
		}

		[IDTag(1)]
		public static RepeatedTimer Repeat(float delay, float interval, Action task)
		{
			if (WrappersManagerImpl.IsPatched(2514))
			{
				return WrappersManagerImpl.GetPatch(2514).__Gen_Wrap_491(delay, interval, task);
			}
			RepeatedTimer repeatedTimer = RefPool.Get<RepeatedTimer>();
			repeatedTimer.leftTime = delay;
			repeatedTimer.repeatTime = interval;
			repeatedTimer.unscaled = false;
			repeatedTimer.task = task;
			repeatedTimer.Start();
			return repeatedTimer;
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1586))
			{
				WrappersManagerImpl.GetPatch(1586).__Gen_Wrap_11(this);
				return;
			}
			SchedulerMgr.RemoveFrameListener(updateHandle);
			updateHandle = null;
			task = null;
			leftTime = 0f;
			RefPool.Put(this);
		}

		public void Recycle()
		{
			if (WrappersManagerImpl.IsPatched(2515))
			{
				WrappersManagerImpl.GetPatch(2515).__Gen_Wrap_11(this);
			}
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(1589))
			{
				WrappersManagerImpl.GetPatch(1589).__Gen_Wrap_11(this);
			}
			else
			{
				updateHandle = SchedulerMgr.AddFrameListener(Update);
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1590))
			{
				WrappersManagerImpl.GetPatch(1590).__Gen_Wrap_11(this);
				return;
			}
			if (unscaled)
			{
				leftTime -= Time.unscaledDeltaTime * speed;
			}
			else
			{
				leftTime -= Time.deltaTime * speed;
			}
			if (!(leftTime <= 0f))
			{
				return;
			}
			try
			{
				task();
			}
			catch (Exception message)
			{
				Logger.LogError(message);
			}
			finally
			{
				leftTime = repeatTime;
			}
		}
	}
}
