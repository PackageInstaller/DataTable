namespace VGame.AutoTest
{
	public static class AutoTestLog
	{
		private static readonly List<string> s_pending = new List<string>(256);

		private static readonly StringBuilder s_sb = new StringBuilder(256);

		private static string s_filePath;

		private static bool s_active;

		private static int s_writtenLines;

		private const int FlushEveryLines = 50;

		public static string CurrentFilePath => s_filePath;

		public static bool IsActive => s_active;

		public static void Begin(string caseName)
		{
			if (s_active)
			{
				End("superseded by a new replay session");
			}
			s_pending.Clear();
			s_writtenLines = 0;
			s_filePath = BuildFilePath();
			s_active = true;
			try
			{
				string directoryName = Path.GetDirectoryName(s_filePath);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				File.WriteAllText(s_filePath, string.Empty, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError("[AutoTest] Cannot create log file '" + s_filePath + "': " + ex.Message + ". Replay continues; file logging is disabled for this run.");
				s_active = false;
				s_filePath = null;
				return;
			}
			Info("===== AutoTest replay log =====");
			Info("case      : " + (caseName ?? "(unnamed)"));
			Info($"started   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
			Info($"platform  : {Application.platform}  unity {Application.unityVersion}");
			Info("file      : " + s_filePath);
			Info("================================");
		}

		public static void End(string reason)
		{
			if (s_active)
			{
				Info("================================");
				Info($"ended     : {DateTime.Now:yyyy-MM-dd HH:mm:ss}  ({reason})");
				Flush();
				s_active = false;
				UnityEngine.Debug.Log(string.Format("{0} Replay log saved ({1} lines): {2}", "[AutoTest]", s_writtenLines, s_filePath));
				s_filePath = null;
			}
		}

		public static void Info(string message)
		{
			Write("INFO ", message, LogType.Log);
		}

		public static void Warn(string message)
		{
			Write("WARN ", message, LogType.Warning);
		}

		public static void Error(string message)
		{
			if (s_active)
			{
				Append("ERROR", message);
				Flush();
			}
			UnityEngine.Debug.LogError("[AutoTest] " + message);
		}

		public static void Flush()
		{
			if (s_pending.Count == 0 || string.IsNullOrEmpty(s_filePath))
			{
				return;
			}
			try
			{
				File.AppendAllLines(s_filePath, s_pending, Encoding.UTF8);
				s_writtenLines += s_pending.Count;
				s_pending.Clear();
			}
			catch (Exception ex)
			{
				s_pending.Clear();
				UnityEngine.Debug.LogWarning("[AutoTest] Log flush failed, dropped buffered lines: " + ex.Message);
			}
		}

		private static void Write(string level, string message, LogType consoleType)
		{
			if (s_active)
			{
				Append(level, message);
				return;
			}
			string message2 = "[AutoTest] " + message;
			if (consoleType == LogType.Warning)
			{
				UnityEngine.Debug.LogWarning(message2);
			}
			else
			{
				UnityEngine.Debug.Log(message2);
			}
		}

		private static void Append(string level, string message)
		{
			s_sb.Clear();
			s_sb.Append(DateTime.Now.ToString("HH:mm:ss.fff"));
			s_sb.Append(" [").Append(level).Append("] ");
			s_sb.Append(message ?? string.Empty);
			s_pending.Add(s_sb.ToString());
			if (s_pending.Count >= 50)
			{
				Flush();
			}
		}

		private static string BuildFilePath()
		{
			string path = Path.Combine(Application.persistentDataPath, "Logs");
			DateTime now = DateTime.Now;
			string path2 = $"AutoTest-{now:MM-dd-HH-mm}.log";
			return Path.Combine(path, path2);
		}
	}
}
