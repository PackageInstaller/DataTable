namespace ET
{
	public class Logger : Singleton<Logger>
	{
		private ILog iLog;

		private const int TraceLevel = 1;

		private const int DebugLevel = 2;

		private const int InfoLevel = 3;

		private const int WarningLevel = 4;

		public ILog ILog
		{
			set
			{
				if (WrappersManagerImpl.IsPatched(461))
				{
					WrappersManagerImpl.GetPatch(461).__Gen_Wrap_23(this, value);
				}
				else
				{
					iLog = value;
				}
			}
		}

		public int LogLevel { get; set; }

		private bool CheckLogLevel(int level)
		{
			if (WrappersManagerImpl.IsPatched(462))
			{
				return WrappersManagerImpl.GetPatch(462).__Gen_Wrap_75(this, level);
			}
			return LogLevel <= level;
		}
	}
}
