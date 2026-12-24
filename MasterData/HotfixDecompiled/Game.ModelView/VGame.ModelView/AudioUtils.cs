namespace VGame.ModelView
{
	public static class AudioUtils
	{
		public static bool AudioLog;

		public const string AudioLogTag = "[VGameAudio]";

		public const string SignalLogTag = "[Signal]";

		public static void AudioLogInfo(string message, bool logOnToolBox = false)
		{
			if (AudioLog)
			{
				switch (0)
				{
				}
				Log.Info((string)(ZString.Concat((string)("[VGameAudio]"), (string)(message))));
			}
		}

		public static void AudioLogWarning(string message, bool forceLog = false, bool logOnToolBox = false)
		{
			if (forceLog || AudioLog)
			{
				switch (0)
				{
				}
				Log.Info((string)(ZString.Concat((string)("[VGameAudio]"), (string)(message))));
			}
		}

		public static void AudioLogError(string message, bool logOnToolBox = false)
		{
			Log.Error((string)(ZString.Concat((string)("[VGameAudio]"), (string)(message))));
		}

		public static void AudioSignalLogInfo(string message, bool logOnToolBox = false)
		{
			if (AudioLog)
			{
				switch (0)
				{
				}
				Log.Info((string)(ZString.Concat((string)("[VGameAudio]"), (string)("[Signal]"), (string)(message))));
			}
		}
	}
}
