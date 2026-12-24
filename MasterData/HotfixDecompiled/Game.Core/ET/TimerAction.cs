namespace ET
{
	public class TimerAction
	{
		private static Stack<TimerAction> _pool = new Stack<TimerAction>();

		public long Id;

		public TimerClass TimerClass;

		public object Object;

		public long StartTime;

		public long Time;

		public int Type;

		public static TimerAction Create(long id, TimerClass timerClass, long startTime, long time, int type, object obj)
		{
			if (WrappersManagerImpl.IsPatched(160))
			{
				return WrappersManagerImpl.GetPatch(160).__Gen_Wrap_81(id, timerClass, startTime, time, type, obj);
			}
			TimerAction fromPool = GetFromPool();
			fromPool.Id = id;
			fromPool.TimerClass = timerClass;
			fromPool.StartTime = startTime;
			fromPool.Object = obj;
			fromPool.Time = time;
			fromPool.Type = type;
			return fromPool;
		}

		public void Recycle()
		{
			if (WrappersManagerImpl.IsPatched(165))
			{
				WrappersManagerImpl.GetPatch(165).__Gen_Wrap_4(this);
				return;
			}
			Id = 0L;
			Object = null;
			StartTime = 0L;
			Time = 0L;
			TimerClass = TimerClass.None;
			Type = 0;
			lock (_pool)
			{
				_pool.Push(this);
			}
		}

		private static TimerAction GetFromPool()
		{
			if (WrappersManagerImpl.IsPatched(161))
			{
				return WrappersManagerImpl.GetPatch(161).__Gen_Wrap_80();
			}
			lock (_pool)
			{
				if (_pool.Count > 0)
				{
					return _pool.Pop();
				}
			}
			return new TimerAction();
		}
	}
}
