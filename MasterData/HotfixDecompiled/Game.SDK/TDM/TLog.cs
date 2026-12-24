namespace TDM
{
	public class TLog
	{
		private static TLogPriority tLevel;

		public static TLogPriority Level
		{
			get
			{
				return tLevel;
			}
			set
			{
				tLevel = value;
			}
		}

		[Conditional("DEBUG")]
		public static void TDebug(object message)
		{
			if (tLevel <= TLogPriority.Debug)
			{
				UnityEngine.Debug.Log(message);
			}
		}

		[Conditional("DEBUG")]
		public static void TInfo(object message)
		{
			if (tLevel <= TLogPriority.Info)
			{
				UnityEngine.Debug.Log(message);
			}
		}

		[Conditional("DEBUG")]
		public static void TWarning(object message)
		{
			if (tLevel <= TLogPriority.Warning)
			{
				UnityEngine.Debug.LogWarning(message);
			}
		}

		[Conditional("DEBUG")]
		public static void TError(object message)
		{
			if (tLevel <= TLogPriority.Error)
			{
				UnityEngine.Debug.LogError(message);
			}
		}

		[Conditional("DEBUG")]
		public static void TException(Exception exception)
		{
			if (tLevel <= TLogPriority.Error)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
	}
}
