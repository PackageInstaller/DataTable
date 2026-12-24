namespace StoryFlowSys
{
	public static class StoryDebug
	{
		public static Action<string> LogAction;

		public static Action<string> WarningAction;

		public static Action<string> ErrorAction;

		public static void Log(string message, bool showInRelease = false)
		{
			if (showInRelease)
			{
				switch ((LogAction == null) ? 1 : 0)
				{
				default:
					LogAction(message);
					break;
				case 1:
					UnityEngine.Debug.Log((message));
					break;
				}
			}
		}

		public static void LogWarning(string message, bool showInRelease = false)
		{
			if (showInRelease)
			{
				switch ((WarningAction == null) ? 1 : 0)
				{
				default:
					WarningAction(message);
					break;
				case 1:
					UnityEngine.Debug.LogWarning((message));
					break;
				}
			}
		}

		public static void LogError(string message, bool showInRelease = true)
		{
			if (showInRelease)
			{
				switch ((ErrorAction == null) ? 1 : 0)
				{
				default:
					ErrorAction(message);
					break;
				case 1:
					UnityEngine.Debug.LogError((message));
					break;
				}
			}
		}

		public static void LogException(Exception exception)
		{
			UnityEngine.Debug.LogException((Exception)(exception));
		}
	}
}
