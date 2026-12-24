namespace GCloud.UQM
{
	internal class UQMLog
	{
		public enum Level
		{
			None,
			Log,
			Warning,
			Error
		}

		private static Level level = Level.Error;

		private const string header = "[CrashSightPlugin-Unity]";

		public static void SetLevel(Level l)
		{
			level = l;
		}

		public static void Log(string message)
		{
			if (level <= Level.Log)
			{
				UnityEngine.Debug.Log("[CrashSightPlugin-Unity]" + message);
			}
		}

		public static void LogWarning(string message)
		{
			if (level <= Level.Warning)
			{
				UnityEngine.Debug.LogWarning("[CrashSightPlugin-Unity]" + message);
			}
		}

		public static void LogError(string message)
		{
			if (level <= Level.Error)
			{
				UnityEngine.Debug.LogError("[CrashSightPlugin-Unity]" + message);
			}
		}

		public static void FullLog(string message)
		{
			try
			{
				int i = 0;
				for (int length = message.Length; i < length; i += 512)
				{
					int num = i;
					int length2 = ((num + 512 > length) ? (length - num) : 512);
					UnityEngine.Debug.Log("[CrashSightPlugin-Unity]" + message.Substring(num, length2));
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning(ex.Message);
			}
		}
	}
}
