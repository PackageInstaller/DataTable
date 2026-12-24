namespace Exceptionless.Logging
{
	public class InMemoryExceptionlessLog : IExceptionlessLog
	{
		public class LogEntry
		{
			public DateTime Date { get; set; }

			public LogLevel Level { get; set; }

			public string Source { get; set; }

			public string Message { get; set; }

			public Exception Exception { get; set; }

			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(Date.ToString("mm:ss")).Append(' ');
				stringBuilder.Append(Level.ToString().PadRight(5)).Append(' ');
				stringBuilder.Append(Source).Append(" - ");
				stringBuilder.Append(Message);
				return stringBuilder.ToString();
			}
		}

		public const int DEFAULT_MAX_ENTRIES_TO_STORE = 250;

		private readonly Queue<LogEntry> _innerList;

		private int _maxEntriesToStore;

		public int MaxEntriesToStore
		{
			get
			{
				return _maxEntriesToStore;
			}
			set
			{
				_maxEntriesToStore = value;
				if (_maxEntriesToStore <= 0)
				{
					InnerList.Clear();
				}
			}
		}

		private Queue<LogEntry> InnerList => _innerList;

		public LogLevel MinimumLogLevel { get; set; }

		public InMemoryExceptionlessLog()
		{
			_innerList = new Queue<LogEntry>();
			MaxEntriesToStore = 250;
		}

		public InMemoryExceptionlessLog(int maxEntriesToStore)
			: this()
		{
			MaxEntriesToStore = maxEntriesToStore;
		}

		public InMemoryExceptionlessLog(string maxEntriesToStore)
			: this()
		{
			if (int.TryParse(maxEntriesToStore, out var result))
			{
				MaxEntriesToStore = result;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (LogEntry inner in InnerList)
			{
				stringBuilder.Append(inner);
			}
			return stringBuilder.ToString();
		}

		public List<LogEntry> GetLogEntries(int entryCount = 10)
		{
			return new List<LogEntry>(InnerList.OrderByDescending((LogEntry l) => l.Date).Take(entryCount).ToArray());
		}

		private void Write(LogEntry entry)
		{
			if (MaxEntriesToStore > 0 && entry != null && !(entry.Level < MinimumLogLevel))
			{
				entry.Date = DateTime.Now;
				InnerList.Enqueue(entry);
				while (InnerList.Count > Math.Max(0, MaxEntriesToStore))
				{
					InnerList.Dequeue();
				}
			}
		}

		public void Error(string message, string source = null, Exception exception = null)
		{
			Write(new LogEntry
			{
				Level = LogLevel.Error,
				Source = source,
				Message = message,
				Exception = exception
			});
		}

		public void Info(string message, string source = null)
		{
			Write(new LogEntry
			{
				Level = LogLevel.Info,
				Source = source,
				Message = message
			});
		}

		public void Debug(string message, string source = null)
		{
			Write(new LogEntry
			{
				Level = LogLevel.Debug,
				Source = source,
				Message = message
			});
		}

		public void Warn(string message, string source = null)
		{
			Write(new LogEntry
			{
				Level = LogLevel.Warn,
				Source = source,
				Message = message
			});
		}

		public void Trace(string message, string source = null)
		{
			Write(new LogEntry
			{
				Level = LogLevel.Trace,
				Source = source,
				Message = message
			});
		}

		public void Flush()
		{
		}
	}
}
