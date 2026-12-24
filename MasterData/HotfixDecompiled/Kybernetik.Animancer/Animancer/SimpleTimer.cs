namespace Animancer
{
	public struct SimpleTimer : IDisposable
	{
		private const string Format3DP = "0.000";

		public static SimpleTimer Default = new SimpleTimer(null);

		public static readonly Stopwatch Stopwatch = Stopwatch.StartNew();

		public string name;

		public string format;

		public long startTicks;

		public long totalTicks;

		private static StringBuilder _StringBuilder;

		public readonly double StartTimeSeconds => (double)startTicks / (double)Stopwatch.Frequency;

		public readonly double TotalTimeSeconds => (double)totalTicks / (double)Stopwatch.Frequency;

		public readonly bool IsStarted => startTicks != -1;

		[MethodImpl((MethodImplOptions)256)]
		public SimpleTimer(string name, string format = "0.000")
		{
			this.name = name;
			this.format = format;
			startTicks = -1L;
			totalTicks = 0L;
		}

		[MethodImpl((MethodImplOptions)256)]
		public static SimpleTimer Start(string name = null, string format = "0.000")
		{
			return new SimpleTimer
			{
				name = name,
				format = format,
				startTicks = Stopwatch.ElapsedTicks
			};
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Start()
		{
			startTicks = Stopwatch.ElapsedTicks;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void Cancel()
		{
			startTicks = -1L;
		}

		[MethodImpl((MethodImplOptions)256)]
		public long Count()
		{
			long elapsedTicks = Stopwatch.ElapsedTicks;
			long num;
			if (startTicks >= 0)
			{
				num = elapsedTicks - startTicks;
				totalTicks += num;
			}
			else
			{
				num = -1L;
			}
			startTicks = elapsedTicks;
			return num;
		}

		public override string ToString()
		{
			long num = Count();
			if (_StringBuilder == null)
			{
				_StringBuilder = new StringBuilder();
			}
			else
			{
				_StringBuilder.Length = 0;
			}
			if (!string.IsNullOrEmpty(name))
			{
				_StringBuilder.Append(name).Append(": ");
			}
			if (num != totalTicks && num >= 0)
			{
				_StringBuilder.Append("Count ").Append(Format(num)).Append(", Total ");
			}
			_StringBuilder.Append(Format(totalTicks));
			return _StringBuilder.ToString();
		}

		public readonly string Format(long ticks)
		{
			if (format != null)
			{
				return ((double)ticks / (double)Stopwatch.Frequency).ToString(format) + "s";
			}
			return $"{ticks} Ticks";
		}

		public void Dispose()
		{
			UnityEngine.Debug.Log(ToString());
			Cancel();
			totalTicks = 0L;
		}
	}
}
