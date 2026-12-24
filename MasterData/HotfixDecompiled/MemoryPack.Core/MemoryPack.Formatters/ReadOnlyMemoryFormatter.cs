namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ReadOnlyMemoryFormatter<T> : MemoryPackFormatter<ReadOnlyMemory<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ReadOnlyMemory<T?> value)
		{
			writer.WriteSpan(value.Span);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ReadOnlyMemory<T?> value)
		{
			value = reader.ReadArray<T>();
		}
	}
}
