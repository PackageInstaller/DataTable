namespace System.Diagnostics
{
	internal static class TraceInternal
	{
		private static volatile string appName = null;

		private static volatile TraceListenerCollection listeners;

		private static volatile bool autoFlush;

		private static volatile bool useGlobalLock;

		[ThreadStatic]
		private static int indentLevel;

		private static volatile int indentSize;

		internal static readonly object critSec = new object();

		public static TraceListenerCollection Listeners
		{
			get
			{
				InitializeSettings();
				if (listeners == null)
				{
					lock (critSec)
					{
						if (listeners == null)
						{
							listeners = new TraceListenerCollection();
							TraceListener traceListener = new DefaultTraceListener();
							traceListener.IndentLevel = indentLevel;
							traceListener.IndentSize = indentSize;
							listeners.Add(traceListener);
						}
					}
				}
				return listeners;
			}
		}

		public static bool AutoFlush
		{
			get
			{
				InitializeSettings();
				return autoFlush;
			}
		}

		public static bool UseGlobalLock
		{
			get
			{
				InitializeSettings();
				return useGlobalLock;
			}
		}

		public static int IndentLevel => indentLevel;

		public static int IndentSize
		{
			get
			{
				InitializeSettings();
				return indentSize;
			}
		}

		public static void Assert(bool condition)
		{
			if (!condition)
			{
				Fail(string.Empty);
			}
		}

		public static void Assert(bool condition, string message)
		{
			if (!condition)
			{
				Fail(message);
			}
		}

		public static void Fail(string message)
		{
			if (UseGlobalLock)
			{
				lock (critSec)
				{
					foreach (TraceListener listener in Listeners)
					{
						listener.Fail(message);
						if (AutoFlush)
						{
							listener.Flush();
						}
					}
					return;
				}
			}
			foreach (TraceListener listener2 in Listeners)
			{
				if (!listener2.IsThreadSafe)
				{
					lock (listener2)
					{
						listener2.Fail(message);
						if (AutoFlush)
						{
							listener2.Flush();
						}
					}
				}
				else
				{
					listener2.Fail(message);
					if (AutoFlush)
					{
						listener2.Flush();
					}
				}
			}
		}

		private static void InitializeSettings()
		{
		}

		public static void WriteLine(string message)
		{
			if (UseGlobalLock)
			{
				lock (critSec)
				{
					foreach (TraceListener listener in Listeners)
					{
						listener.WriteLine(message);
						if (AutoFlush)
						{
							listener.Flush();
						}
					}
					return;
				}
			}
			foreach (TraceListener listener2 in Listeners)
			{
				if (!listener2.IsThreadSafe)
				{
					lock (listener2)
					{
						listener2.WriteLine(message);
						if (AutoFlush)
						{
							listener2.Flush();
						}
					}
				}
				else
				{
					listener2.WriteLine(message);
					if (AutoFlush)
					{
						listener2.Flush();
					}
				}
			}
		}
	}
}
