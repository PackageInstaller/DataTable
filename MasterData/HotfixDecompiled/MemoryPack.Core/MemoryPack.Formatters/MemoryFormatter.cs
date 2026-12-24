namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class MemoryFormatter<T> : MemoryPackFormatter<Memory<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Memory<T?> value)
		{
			writer.WriteSpan(value.Span);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref Memory<T?> value)
		{
			value = reader.ReadArray<T>();
		}
	}
}
