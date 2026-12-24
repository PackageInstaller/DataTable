namespace ZLogger.Entries
{
	public class FormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> : IZLoggerEntry
	{
		private static readonly ConcurrentQueue<FormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>> cache = new ConcurrentQueue<FormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>>();

		private FormatLogState<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> state;

		public LogInfo LogInfo { get; private set; }

		private FormatLogEntry()
		{
		}

		public static FormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> Create(in LogInfo logInfo, in FormatLogState<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14> state)
		{
			if (!cache.TryDequeue(out var result))
			{
				result = new FormatLogEntry<TPayload, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>();
			}
			result.LogInfo = logInfo;
			result.state = state;
			return result;
		}

		public void FormatUtf8(IBufferWriter<byte> writer, ZLoggerOptions options, Utf8JsonWriter jsonWriter)
		{
			if (options.EnableStructuredLogging && jsonWriter != null)
			{
				options.StructuredLoggingFormatter(jsonWriter, LogInfo);
				using (Utf8ValueStringBuilder utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder(notNested: true))
				{
					utf8ValueStringBuilder.AppendFormat(state.Format, state.Arg1, state.Arg2, state.Arg3, state.Arg4, state.Arg5, state.Arg6, state.Arg7, state.Arg8, state.Arg9, state.Arg10, state.Arg11, state.Arg12, state.Arg13, state.Arg14);
					jsonWriter.WriteString(options.MessagePropertyName, utf8ValueStringBuilder.AsSpan());
				}
				jsonWriter.WritePropertyName(options.PayloadPropertyName);
				JsonSerializer.Serialize(jsonWriter, state.Payload, options.JsonSerializerOptions);
			}
			else
			{
				options.PrefixFormatter?.Invoke(writer, LogInfo);
				ZString.Utf8Format(writer, state.Format, state.Arg1, state.Arg2, state.Arg3, state.Arg4, state.Arg5, state.Arg6, state.Arg7, state.Arg8, state.Arg9, state.Arg10, state.Arg11, state.Arg12, state.Arg13, state.Arg14);
				options.SuffixFormatter?.Invoke(writer, LogInfo);
				if (LogInfo.Exception != null)
				{
					options.ExceptionFormatter(writer, LogInfo.Exception);
				}
			}
		}

		public void Return()
		{
			state = default;
			LogInfo = default;
			cache.Enqueue(this);
		}

		public void SwitchCasePayload<TPayload1>(Action<IZLoggerEntry, TPayload1, object> payloadCallback, object state)
		{
			if (typeof(TPayload1) == typeof(TPayload))
			{
				payloadCallback(this, Unsafe.As<TPayload, TPayload1>(ref Unsafe.AsRef(in this.state.Payload)), state);
			}
		}

		public object GetPayload()
		{
			return state.Payload;
		}
	}
}
