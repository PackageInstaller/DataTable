namespace Exceptionless.Logging
{
	public class FileExceptionlessLog : IExceptionlessLog, IDisposable
	{
		private class LogEntry
		{
			public DateTime Timestamp { get; set; }

			public LogLevel LogLevel { get; set; }

			public string Message { get; set; }

			public LogEntry(LogLevel level, string message)
			{
				LogLevel = level;
				Message = message;
				Timestamp = DateTime.Now;
			}
		}

		private static Mutex _flushLock = new Mutex(initiallyOwned: false, "FileExceptionlessLog");

		private Timer _flushTimer;

		private readonly bool _append;

		private bool _firstWrite = true;

		private bool _isFlushing;

		private bool _isCheckingFileSize;

		private readonly ConcurrentQueue<LogEntry> _buffer = new ConcurrentQueue<LogEntry>();

		private DateTime _lastSizeCheck = DateTime.UtcNow;

		protected const long FIVE_MB = 5242880L;

		public string FilePath { get; private set; }

		public LogLevel MinimumLogLevel { get; set; }

		public FileExceptionlessLog(string filePath, bool append = false)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				throw new ArgumentNullException("filePath");
			}
			FilePath = filePath;
			MinimumLogLevel = LogLevel.Trace;
			_append = append;
			Init();
			_flushTimer = new Timer(OnFlushTimer, null, TimeSpan.FromSeconds(3.0), TimeSpan.FromSeconds(3.0));
		}

		protected virtual void Init()
		{
			if (!Path.IsPathRooted(FilePath))
			{
				FilePath = Path.GetFullPath(FilePath);
			}
			string directoryName = Path.GetDirectoryName(FilePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
		}

		protected virtual WrappedDisposable<StreamWriter> GetWriter(bool append = false)
		{
			return new WrappedDisposable<StreamWriter>(new StreamWriter(FilePath, append, Encoding.UTF8));
		}

		protected virtual WrappedDisposable<Stream> GetReader()
		{
			return new WrappedDisposable<Stream>(new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
		}

		protected internal virtual string GetFileContents()
		{
			try
			{
				if (File.Exists(FilePath))
				{
					return File.ReadAllText(FilePath);
				}
			}
			catch (IOException)
			{
			}
			return string.Empty;
		}

		protected internal virtual long GetFileSize()
		{
			try
			{
				if (File.Exists(FilePath))
				{
					return new FileInfo(FilePath).Length;
				}
			}
			catch (Exception)
			{
			}
			return -1L;
		}

		public void Error(string message, string source = null, Exception exception = null)
		{
			if (source != null)
			{
				WriteEntry(LogLevel.Error, source + ": " + message);
			}
			else
			{
				WriteEntry(LogLevel.Error, message);
			}
			if (exception != null)
			{
				WriteEntry(LogLevel.Error, exception.ToString());
			}
		}

		public void Info(string message, string source = null)
		{
			if (source != null)
			{
				WriteEntry(LogLevel.Info, source + ": " + message);
			}
			else
			{
				WriteEntry(LogLevel.Info, message);
			}
		}

		public void Debug(string message, string source = null)
		{
			if (source != null)
			{
				WriteEntry(LogLevel.Debug, source + ": " + message);
			}
			else
			{
				WriteEntry(LogLevel.Debug, message);
			}
		}

		public void Warn(string message, string source = null)
		{
			if (source != null)
			{
				WriteEntry(LogLevel.Warn, source + ": " + message);
			}
			else
			{
				WriteEntry(LogLevel.Warn, message);
			}
		}

		public void Trace(string message, string source = null)
		{
			if (source != null)
			{
				WriteEntry(LogLevel.Trace, source + ": " + message);
			}
			else
			{
				WriteEntry(LogLevel.Trace, message);
			}
		}

		public void Flush()
		{
			if (_isFlushing || _buffer.IsEmpty)
			{
				return;
			}
			if ((_append || !_firstWrite) && DateTime.UtcNow.Subtract(_lastSizeCheck).TotalSeconds > 120.0)
			{
				CheckFileSize();
			}
			if (_isFlushing || _buffer.IsEmpty)
			{
				return;
			}
			bool hasFlushLock = false;
			try
			{
				_isFlushing = true;
				Run.WithRetries(() =>
				{
					if (!_flushLock.WaitOne(TimeSpan.FromSeconds(5.0)))
					{
						return;
					}
					hasFlushLock = true;
					bool append = _append || !_firstWrite;
					_firstWrite = false;
					try
					{
						using WrappedDisposable<StreamWriter> wrappedDisposable = GetWriter(append);
						LogEntry result;
						while (_buffer.TryDequeue(out result))
						{
							if (result != null && result.LogLevel >= MinimumLogLevel)
							{
								wrappedDisposable.Value.WriteLine(FormatLongDate(result.Timestamp) + " " + result.LogLevel.ToString().PadRight(5) + " " + result.Message);
							}
						}
					}
					catch (Exception)
					{
						LogEntry result2;
						while (_buffer.TryDequeue(out result2))
						{
						}
					}
				});
			}
			catch (Exception)
			{
			}
			finally
			{
				if (hasFlushLock)
				{
					_flushLock.ReleaseMutex();
				}
				_isFlushing = false;
			}
		}

		private string FormatLongDate(DateTime timestamp)
		{
			StringBuilder builder = new StringBuilder();
			Append4DigitsZeroPadded(timestamp.Year);
			builder.Append('-');
			Append2DigitsZeroPadded(timestamp.Month);
			builder.Append('-');
			Append2DigitsZeroPadded(timestamp.Day);
			builder.Append(' ');
			Append2DigitsZeroPadded(timestamp.Hour);
			builder.Append(':');
			Append2DigitsZeroPadded(timestamp.Minute);
			builder.Append(':');
			Append2DigitsZeroPadded(timestamp.Second);
			builder.Append('.');
			Append4DigitsZeroPadded((int)(timestamp.Ticks % 10000000) / 1000);
			return builder.ToString();
			void Append2DigitsZeroPadded(int number)
			{
				builder.Append((char)(number / 10 + 48));
				builder.Append((char)(number % 10 + 48));
			}
			void Append4DigitsZeroPadded(int number)
			{
				builder.Append((char)(number / 1000 % 10 + 48));
				builder.Append((char)(number / 100 % 10 + 48));
				builder.Append((char)(number / 10 % 10 + 48));
				builder.Append((char)(number / 1 % 10 + 48));
			}
		}

		private void WriteEntry(LogLevel level, string entry)
		{
			_buffer.Enqueue(new LogEntry(level, entry));
		}

		internal void CheckFileSize()
		{
			if (_isCheckingFileSize)
			{
				return;
			}
			_isCheckingFileSize = true;
			_lastSizeCheck = DateTime.UtcNow;
			if (GetFileSize() <= 5242880)
			{
				_isCheckingFileSize = false;
				return;
			}
			string lastLines = string.Empty;
			try
			{
				Run.WithRetries(() =>
				{
					if (_flushLock.WaitOne(TimeSpan.FromSeconds(5.0)))
					{
						lastLines = GetLastLinesFromFile(FilePath);
						_flushLock.ReleaseMutex();
					}
				});
			}
			catch (Exception)
			{
			}
			if (string.IsNullOrEmpty(lastLines))
			{
				_isCheckingFileSize = false;
				return;
			}
			try
			{
				Run.WithRetries(() =>
				{
					if (_flushLock.WaitOne(TimeSpan.FromSeconds(5.0)))
					{
						using (WrappedDisposable<StreamWriter> wrappedDisposable = GetWriter(append: true))
						{
							wrappedDisposable.Value.Write(lastLines);
						}
						_flushLock.ReleaseMutex();
					}
				});
			}
			catch (Exception)
			{
			}
			_isCheckingFileSize = false;
		}

		private void OnFlushTimer(object state)
		{
			Flush();
		}

		public virtual void Dispose()
		{
			if (_flushTimer != null)
			{
				_flushTimer.Change(-1, -1);
				_flushTimer.Dispose();
				_flushTimer = null;
			}
			Flush();
		}

		protected string GetLastLinesFromFile(string path, int lines = 100)
		{
			byte[] bytes = Encoding.ASCII.GetBytes("\n");
			using WrappedDisposable<Stream> wrappedDisposable = GetReader();
			long num = 0L;
			long length = wrappedDisposable.Value.Length;
			for (long num2 = 1L; num2 < length; num2++)
			{
				wrappedDisposable.Value.Seek(-num2, SeekOrigin.End);
				wrappedDisposable.Value.Read(bytes, 0, 1);
				if (bytes[0] == 10)
				{
					num++;
					if (num == lines)
					{
						byte[] array = new byte[wrappedDisposable.Value.Length - wrappedDisposable.Value.Position];
						wrappedDisposable.Value.Read(array, 0, array.Length);
						return Encoding.ASCII.GetString(array);
					}
				}
			}
			wrappedDisposable.Value.Seek(0L, SeekOrigin.Begin);
			bytes = new byte[wrappedDisposable.Value.Length];
			wrappedDisposable.Value.Read(bytes, 0, bytes.Length);
			return Encoding.ASCII.GetString(bytes);
		}
	}
}
