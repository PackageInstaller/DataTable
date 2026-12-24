namespace ZLogger.Entries
{
	public struct PreparedFormatLogState<TPayload, T1>([AllowNull] TPayload payload, Utf8PreparedFormat<T1> format, T1 arg1) : IZLoggerState
	{
		public static readonly Func<PreparedFormatLogState<TPayload, T1>, LogInfo, IZLoggerEntry> Factory = factory;

		public readonly TPayload Payload = payload;

		public readonly Utf8PreparedFormat<T1> Format = format;

		public readonly T1 Arg1 = arg1;

		private static IZLoggerEntry factory(PreparedFormatLogState<TPayload, T1> self, LogInfo logInfo)
		{
			return self.CreateLogEntry(logInfo);
		}

		public IZLoggerEntry CreateLogEntry(LogInfo logInfo)
		{
			return PreparedFormatLogEntry<TPayload, T1>.Create(in logInfo, this);
		}
	}
}
