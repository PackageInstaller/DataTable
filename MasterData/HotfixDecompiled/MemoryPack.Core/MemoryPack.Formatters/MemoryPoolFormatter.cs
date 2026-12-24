namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class MemoryPoolFormatter<T> : MemoryPackFormatter<Memory<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Memory<T?> value)
		{
			writer.WriteSpan(value.Span);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref Memory<T?> value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			if (length == 0)
			{
				value = Memory<T>.Empty;
				return;
			}
			Memory<T> memory = MemoryExtensions.AsMemory(ArrayPool<T>.Shared.Rent(length), 0, length);
			Span<T> value2 = memory.Span;
			reader.ReadSpanWithoutReadLengthHeader(length, ref value2);
			value = memory;
		}
	}
}
