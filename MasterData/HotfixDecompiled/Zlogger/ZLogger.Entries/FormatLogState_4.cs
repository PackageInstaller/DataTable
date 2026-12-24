namespace ZLogger.Entries
{
	public struct FormatLogState<TPayload, T1, T2, T3, T4>([AllowNull] TPayload payload, string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4) : IZLoggerState
	{
		public static readonly Func<FormatLogState<TPayload, T1, T2, T3, T4>, LogInfo, IZLoggerEntry> Factory = factory;

		public readonly TPayload Payload = payload;

		public readonly string Format = format;

		public readonly T1 Arg1 = arg1;

		public readonly T2 Arg2 = arg2;

		public readonly T3 Arg3 = arg3;

		public readonly T4 Arg4 = arg4;

		private static IZLoggerEntry factory(FormatLogState<TPayload, T1, T2, T3, T4> self, LogInfo logInfo)
		{
			return self.CreateLogEntry(logInfo);
		}

		public IZLoggerEntry CreateLogEntry(LogInfo logInfo)
		{
			return FormatLogEntry<TPayload, T1, T2, T3, T4>.Create(in logInfo, this);
		}
	}
}
