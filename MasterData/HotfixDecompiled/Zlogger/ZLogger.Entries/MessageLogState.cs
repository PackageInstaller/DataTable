namespace ZLogger.Entries
{
	public struct MessageLogState<TPayload>([AllowNull] TPayload payload, string message) : IZLoggerState
	{
		public static readonly Func<MessageLogState<TPayload>, LogInfo, IZLoggerEntry> Factory = factory;

		public readonly TPayload Payload = payload;

		public readonly string Message = message;

		private static IZLoggerEntry factory(MessageLogState<TPayload> self, LogInfo logInfo)
		{
			return self.CreateLogEntry(logInfo);
		}

		public IZLoggerEntry CreateLogEntry(LogInfo logInfo)
		{
			return MessageLogEntry<TPayload>.Create(in logInfo, this);
		}
	}
}
