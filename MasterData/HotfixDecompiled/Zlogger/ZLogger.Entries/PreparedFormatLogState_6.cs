namespace ZLogger.Entries
{
	public struct PreparedFormatLogState<TPayload, T1, T2, T3, T4, T5, T6>([AllowNull] TPayload payload, Utf8PreparedFormat<T1, T2, T3, T4, T5, T6> format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6) : IZLoggerState
	{
		public static readonly Func<PreparedFormatLogState<TPayload, T1, T2, T3, T4, T5, T6>, LogInfo, IZLoggerEntry> Factory = factory;

		public readonly TPayload Payload = payload;

		public readonly Utf8PreparedFormat<T1, T2, T3, T4, T5, T6> Format = format;

		public readonly T1 Arg1 = arg1;

		public readonly T2 Arg2 = arg2;

		public readonly T3 Arg3 = arg3;

		public readonly T4 Arg4 = arg4;

		public readonly T5 Arg5 = arg5;

		public readonly T6 Arg6 = arg6;

		private static IZLoggerEntry factory(PreparedFormatLogState<TPayload, T1, T2, T3, T4, T5, T6> self, LogInfo logInfo)
		{
			return self.CreateLogEntry(logInfo);
		}

		public IZLoggerEntry CreateLogEntry(LogInfo logInfo)
		{
			return PreparedFormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6>.Create(in logInfo, this);
		}
	}
}
