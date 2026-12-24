namespace ZLogger.Entries
{
	public struct PreparedFormatLogState<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>([AllowNull] TPayload payload, Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> format, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7, T8 arg8, T9 arg9, T10 arg10, T11 arg11, T12 arg12, T13 arg13, T14 arg14) : IZLoggerState
	{
		public static readonly Func<PreparedFormatLogState<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>, LogInfo, IZLoggerEntry> Factory = factory;

		public readonly TPayload Payload = payload;

		public readonly Utf8PreparedFormat<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> Format = format;

		public readonly T1 Arg1 = arg1;

		public readonly T2 Arg2 = arg2;

		public readonly T3 Arg3 = arg3;

		public readonly T4 Arg4 = arg4;

		public readonly T5 Arg5 = arg5;

		public readonly T6 Arg6 = arg6;

		public readonly T7 Arg7 = arg7;

		public readonly T8 Arg8 = arg8;

		public readonly T9 Arg9 = arg9;

		public readonly T10 Arg10 = arg10;

		public readonly T11 Arg11 = arg11;

		public readonly T12 Arg12 = arg12;

		public readonly T13 Arg13 = arg13;

		public readonly T14 Arg14 = arg14;

		private static IZLoggerEntry factory(PreparedFormatLogState<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> self, LogInfo logInfo)
		{
			return self.CreateLogEntry(logInfo);
		}

		public IZLoggerEntry CreateLogEntry(LogInfo logInfo)
		{
			return PreparedFormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>.Create(in logInfo, this);
		}
	}
}
