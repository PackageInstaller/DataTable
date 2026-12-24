namespace GCloud.MSDK
{
	internal class MSDKLog
	{
		public enum Level
		{
			None,
			Log,
			Warning,
			Error
		}

		private static Level level = Level.Log;

		private const string header = "MSDK : ";

		public static void SetLevel(Level l)
		{
			level = l;
		}

		public static void Log(string message)
		{
			if (level <= Level.Log)
			{
				UnityEngine.Debug.Log("MSDK : " + message);
			}
		}

		public static void LogWarning(string message)
		{
			if (level <= Level.Warning)
			{
				UnityEngine.Debug.LogWarning("MSDK : " + message);
			}
		}

		public static void LogError(string message)
		{
			if (level <= Level.Error)
			{
				UnityEngine.Debug.LogError("MSDK : " + message);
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
					UnityEngine.Debug.Log("MSDK : " + message.Substring(num, length2));
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning(ex.Message);
			}
		}
	}
}
