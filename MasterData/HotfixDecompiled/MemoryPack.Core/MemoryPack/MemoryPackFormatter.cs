namespace MemoryPack
{
	[Preserve]
	public abstract class MemoryPackFormatter<T> : IMemoryPackFormatter<T>, IMemoryPackFormatter
	{
		[Preserve]
		public abstract void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T? value) where TBufferWriter : class, IBufferWriter<byte>;

		[Preserve]
		public abstract void Deserialize(ref MemoryPackReader reader, scoped ref T? value);

		[Preserve]
		void IMemoryPackFormatter.Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref object? value)
		{
			T value2 = ((value == null) ? default(T) : ((T)value));
			Serialize(ref writer, ref value2);
		}

		[Preserve]
		void IMemoryPackFormatter.Deserialize(ref MemoryPackReader reader, scoped ref object? value)
		{
			T value2 = ((value == null) ? default(T) : ((T)value));
			Deserialize(ref reader, ref value2);
			value = value2;
		}
	}
}
