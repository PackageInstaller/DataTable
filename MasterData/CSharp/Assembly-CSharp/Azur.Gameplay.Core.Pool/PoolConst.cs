namespace Azur.Gameplay.Core.Pool;

public class PoolConst
{
	public struct LruStrategy
	{
		public float DelayTime;

		public float Interval;

		public int DestroyFixedNum;

		public int DestroyRate;

		public int DeadLineNum;

		public float DeadLineInterval;

		public int DeadLineDestroyNum;

		public static LruStrategy FastReact = new LruStrategy
		{
			DelayTime = 10f,
			Interval = 3f,
			DestroyFixedNum = 1,
			DestroyRate = 3,
			DeadLineNum = 0,
			DeadLineInterval = 0f,
			DeadLineDestroyNum = 1
		};

		public static LruStrategy SlowReact = new LruStrategy
		{
			DelayTime = 60f,
			Interval = 1f,
			DestroyFixedNum = 3,
			DestroyRate = 3,
			DeadLineNum = 0,
			DeadLineInterval = 0f,
			DeadLineDestroyNum = 1
		};
	}

	public enum ELruPoolUpdateMode
	{
		Auto,
		Manual
	}

	public const float FREQUENCY_INTERVAL = 30f;

	public const int HIGH_FREQUENCY = 10;

	public const int MIN_CACHE = 10;

	public const float POOL_CHECK_INTERVAL = 20f;

	public const float POOL_CHECK_INTERVAL_MEMORY_LOW = 10f;

	public const float CLEAR_INTERVAL = 30f;
}
