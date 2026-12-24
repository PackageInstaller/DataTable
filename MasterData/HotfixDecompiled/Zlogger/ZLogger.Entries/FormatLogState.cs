namespace ZLogger.Entries
{
	public struct FormatLogState<TPayload, T1>([AllowNull] TPayload payload, string format, T1 arg1) : IZLoggerState
	{
		public static readonly Func<FormatLogState<TPayload, T1>, LogInfo, IZLoggerEntry> Factory = factory;

		public readonly TPayload Payload = payload;

		public readonly string Format = format;

		public readonly T1 Arg1 = arg1;

		private static IZLoggerEntry factory(FormatLogState<TPayload, T1> self, LogInfo logInfo)
		{
			return self.CreateLogEntry(logInfo);
		}

		public IZLoggerEntry CreateLogEntry(LogInfo logInfo)
		{
			return FormatLogEntry<TPayload, T1>.Create(in logInfo, this);
		}
	}
}
