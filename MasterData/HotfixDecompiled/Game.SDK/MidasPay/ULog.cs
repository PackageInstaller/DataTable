namespace MidasPay
{
	internal class ULog
	{
		public enum Level
		{
			None,
			Log,
			Warning,
			Error
		}

		private static Level level = Level.Error;

		private const string header = "TencentPay : ";

		public static void setLevel(Level l)
		{
			level = l;
		}

		public static void Log(string message)
		{
			if (level <= Level.Log)
			{
				UnityEngine.Debug.Log("TencentPay : " + message);
			}
		}

		public static void LogWarning(string message)
		{
			if (level <= Level.Warning)
			{
				UnityEngine.Debug.LogWarning("TencentPay : " + message);
			}
		}

		public static void LogError(string message)
		{
			if (level <= Level.Error)
			{
				UnityEngine.Debug.LogError("TencentPay : " + message);
			}
		}
	}
}
