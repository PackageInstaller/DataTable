namespace Exceptionless.Diagnostics
{
	public class ExceptionlessTraceListener : TraceListener
	{
		public const int DEFAULT_MAX_ENTRIES_TO_STORE = 250;

		private readonly Queue<string> _innerList;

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

		private Queue<string> InnerList => _innerList;

		public ExceptionlessTraceListener()
		{
			_innerList = new Queue<string>();
			MaxEntriesToStore = 250;
		}

		public ExceptionlessTraceListener(int maxEntriesToStore)
			: this()
		{
			MaxEntriesToStore = maxEntriesToStore;
		}

		public ExceptionlessTraceListener(string maxEntriesToStore)
			: this()
		{
			if (int.TryParse(maxEntriesToStore, out var result))
			{
				MaxEntriesToStore = result;
			}
		}

		public override void WriteLine(string message)
		{
			Write(message);
		}

		public override void Write(string message)
		{
			if (MaxEntriesToStore > 0 && !string.IsNullOrEmpty(message))
			{
				InnerList.Enqueue(message);
				while (InnerList.Count > Math.Max(0, MaxEntriesToStore))
				{
					InnerList.Dequeue();
				}
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string inner in InnerList)
			{
				stringBuilder.Append(inner);
			}
			return stringBuilder.ToString();
		}
	}
}
