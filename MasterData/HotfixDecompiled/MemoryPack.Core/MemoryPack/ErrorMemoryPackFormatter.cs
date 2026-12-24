namespace MemoryPack
{
	internal sealed class ErrorMemoryPackFormatter : IMemoryPackFormatter
	{
		private readonly Type type;

		private readonly string? message;

		public ErrorMemoryPackFormatter(Type type)
		{
			this.type = type;
			message = null;
		}

		public ErrorMemoryPackFormatter(Type type, string message)
		{
			this.type = type;
			this.message = message;
		}

		public void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref object? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			Throw();
		}

		public void Deserialize(ref MemoryPackReader reader, scoped ref object? value)
		{
			Throw();
		}

		[DoesNotReturn]
		private void Throw()
		{
			if (message != null)
			{
				MemoryPackSerializationException.ThrowMessage(message);
			}
			else
			{
				MemoryPackSerializationException.ThrowNotRegisteredInProvider(type);
			}
		}
	}
}
