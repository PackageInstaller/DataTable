namespace StoryFlowSequencer
{
	public static class StoryFlowSequencerDebug
	{
		public static Action<string, UnityEngine.Object> LogAction { get; set; }

		public static Action<string, UnityEngine.Object> WarningAction { get; set; }

		public static Action<string, UnityEngine.Object> ErrorAction { get; set; }

		public static void Log(string message, UnityEngine.Object context = null)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((StoryFlowSequencerDebug.LogAction == null) ? 0 : 2);
					break;
				case 2:
					StoryFlowSequencerDebug.LogAction(message, context);
					return;
				case 0:
					UnityEngine.Debug.Log((message), (UnityEngine.Object)(context));
					return;
				}
			}
		}

		public static void LogWarning(string message, UnityEngine.Object context = null)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((StoryFlowSequencerDebug.WarningAction != null) ? 0 : 1);
					break;
				case 0:
					StoryFlowSequencerDebug.WarningAction(message, context);
					return;
				case 1:
					UnityEngine.Debug.LogWarning((message), (UnityEngine.Object)(context));
					return;
				}
			}
		}

		public static void LogError(string message, UnityEngine.Object context = null)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					StoryFlowSequencerDebug.ErrorAction(message, context);
					return;
				default:
					num = ((StoryFlowSequencerDebug.ErrorAction == null) ? 1 : 0);
					break;
				case 1:
					UnityEngine.Debug.LogError((message), (UnityEngine.Object)(context));
					return;
				}
			}
		}
	}
}
