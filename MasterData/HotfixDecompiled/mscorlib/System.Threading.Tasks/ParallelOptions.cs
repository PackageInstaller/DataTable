namespace System.Threading.Tasks
{
	public class ParallelOptions
	{
		private TaskScheduler _scheduler;

		private int _maxDegreeOfParallelism;

		private CancellationToken _cancellationToken;

		public TaskScheduler TaskScheduler => _scheduler;

		internal TaskScheduler EffectiveTaskScheduler
		{
			get
			{
				if (_scheduler == null)
				{
					return TaskScheduler.Current;
				}
				return _scheduler;
			}
		}

		public int MaxDegreeOfParallelism
		{
			get
			{
				return _maxDegreeOfParallelism;
			}
			set
			{
				if (value == 0 || value < -1)
				{
					throw new ArgumentOutOfRangeException("MaxDegreeOfParallelism");
				}
				_maxDegreeOfParallelism = value;
			}
		}

		public CancellationToken CancellationToken => _cancellationToken;

		internal int EffectiveMaxConcurrencyLevel
		{
			get
			{
				int num = MaxDegreeOfParallelism;
				int maximumConcurrencyLevel = EffectiveTaskScheduler.MaximumConcurrencyLevel;
				if (maximumConcurrencyLevel > 0 && maximumConcurrencyLevel != int.MaxValue)
				{
					num = ((num == -1) ? maximumConcurrencyLevel : Math.Min(maximumConcurrencyLevel, num));
				}
				return num;
			}
		}

		public ParallelOptions()
		{
			_scheduler = TaskScheduler.Default;
			_maxDegreeOfParallelism = -1;
			_cancellationToken = CancellationToken.None;
		}
	}
}
