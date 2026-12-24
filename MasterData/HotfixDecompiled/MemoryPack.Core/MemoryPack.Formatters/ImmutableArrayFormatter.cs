namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ImmutableArrayFormatter<T> : MemoryPackFormatter<ImmutableArray<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ImmutableArray<T?> value)
		{
			if (value.IsDefault)
			{
				writer.WriteNullCollectionHeader();
			}
			else
			{
				writer.WriteSpan(value.AsSpan());
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ImmutableArray<T?> value)
		{
			T[] array = reader.ReadArray<T>();
			if (array == null)
			{
				value = default;
				return;
			}
			if (array.Length == 0)
			{
				value = ImmutableArray<T>.Empty;
				return;
			}
			value = ImmutableArray.Create<T>();
			Unsafe.As<ImmutableArray<T>, ImmutableArrayView<T>>(ref value).array = array;
		}
	}
}
