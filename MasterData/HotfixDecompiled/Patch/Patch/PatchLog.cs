namespace Patch
{
	public static class PatchLog
	{
		private static LogLevel _logLevel = LogLevel.Info;

		private static bool _writeToFile = false;

		private static string _logFilePath;

		private static StreamWriter _writer;

		private static readonly object _locker = new object();

		public static void Initialize(LogLevel level = LogLevel.Info, bool enableFileLog = false)
		{
			if (WrappersManagerImpl.IsPatched(339))
			{
				WrappersManagerImpl.GetPatch(339).__Gen_Wrap_94(level, enableFileLog);
				return;
			}
			_logLevel = level;
			_writeToFile = enableFileLog;
			if (!_writeToFile)
			{
				return;
			}
			try
			{
				string text = Path.Combine(PatchPathLayout.DataRootPath, "PatchLogs");
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string path = $"patch_log_{DateTime.Now:yyyyMMdd}.txt";
				_logFilePath = Path.Combine(text, path);
				lock (_locker)
				{
					_writer?.Flush();
					_writer?.Close();
					_writer = null;
				}
				Thread thread = new Thread(() =>
				{
					try
					{
						lock (_locker)
						{
							_writer = new StreamWriter(new FileStream(_logFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), Encoding.UTF8)
							{
								AutoFlush = true
							};
						}
					}
					catch (Exception ex2)
					{
						_writeToFile = false;
						UnityEngine.Debug.LogError("[PatchLog] Init writer failed: " + ex2.Message);
					}
				});
				thread.IsBackground = true;
				thread.Start();
			}
			catch (Exception ex)
			{
				_writeToFile = false;
				UnityEngine.Debug.LogError("[PatchLog] Initialize failed: " + ex.Message);
			}
		}

		public static void Info(object message)
		{
			if (WrappersManagerImpl.IsPatched(8))
			{
				WrappersManagerImpl.GetPatch(8).__Gen_Wrap_4(message);
			}
			else if (_logLevel >= LogLevel.Info)
			{
				WriteLog("[INFO] ", message);
			}
		}

		public static void Warning(object message)
		{
			if (WrappersManagerImpl.IsPatched(14))
			{
				WrappersManagerImpl.GetPatch(14).__Gen_Wrap_4(message);
			}
			else if (_logLevel >= LogLevel.Warning)
			{
				WriteLog("[WARN] ", message);
			}
		}

		public static void Error(object message)
		{
			if (WrappersManagerImpl.IsPatched(11))
			{
				WrappersManagerImpl.GetPatch(11).__Gen_Wrap_4(message);
			}
			else if (_logLevel >= LogLevel.Error)
			{
				WriteLog("[ERROR]", message);
			}
		}

		private static void WriteLog(string prefix, object message)
		{
			if (WrappersManagerImpl.IsPatched(9))
			{
				WrappersManagerImpl.GetPatch(9).__Gen_Wrap_3(prefix, message);
				return;
			}
			UnityEngine.Debug.Log($"{DateTime.Now:HH:mm:ss} {prefix} {message}");
			if (!_writeToFile || _writer == null)
			{
				return;
			}
			lock (_locker)
			{
				try
				{
					string value = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {prefix} {message}";
					_writer.WriteLine(value);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("日志写入失败: " + ex.Message);
				}
			}
		}

		public static void Shutdown()
		{
			if (WrappersManagerImpl.IsPatched(343))
			{
				WrappersManagerImpl.GetPatch(343).__Gen_Wrap_17();
				return;
			}
			lock (_locker)
			{
				if (_writer != null)
				{
					_writer.Flush();
					_writer.Close();
					_writer = null;
				}
			}
		}
	}
}
