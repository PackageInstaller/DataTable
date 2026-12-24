namespace MemoryPack
{
	internal sealed class ErrorMemoryPackFormatter<T> : MemoryPackFormatter<T>
	{
		private readonly Exception? exception;

		private readonly string? message;

		public ErrorMemoryPackFormatter()
		{
			exception = null;
			message = null;
		}

		public ErrorMemoryPackFormatter(Exception exception)
		{
			this.exception = exception;
			message = null;
		}

		public ErrorMemoryPackFormatter(string message)
		{
			exception = null;
			this.message = message;
		}

		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value)
		{
			Throw();
		}

		public override void Deserialize(ref MemoryPackReader reader, scoped ref T? value)
		{
			Throw();
		}

		[DoesNotReturn]
		private void Throw()
		{
			if (exception != null)
			{
				MemoryPackSerializationException.ThrowRegisterInProviderFailed(typeof(T), exception);
			}
			else if (message != null)
			{
				MemoryPackSerializationException.ThrowMessage(message);
			}
			else
			{
				MemoryPackSerializationException.ThrowNotRegisteredInProvider(typeof(T));
			}
		}
	}
}
