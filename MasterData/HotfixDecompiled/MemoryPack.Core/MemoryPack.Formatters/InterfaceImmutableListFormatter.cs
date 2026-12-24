namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class InterfaceImmutableListFormatter<T> : MemoryPackFormatter<IImmutableList<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref IImmutableList<T?>? value)
		{
			if (value == null)
			{
				writer.WriteNullCollectionHeader();
				return;
			}
			IMemoryPackFormatter<T> formatter = writer.GetFormatter<T>();
			writer.WriteCollectionHeader(value.Count);
			foreach (T item in value)
			{
				T value2 = item;
				formatter.Serialize(ref writer, ref value2);
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref IImmutableList<T?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			switch (length)
			{
			case 0:
				value = ImmutableList<T>.Empty;
				return;
			case 1:
			{
				T item = reader.ReadValue<T>();
				value = ImmutableList.Create(item);
				return;
			}
			}
			IMemoryPackFormatter<T> formatter = reader.GetFormatter<T>();
			ImmutableList<T>.Builder builder = ImmutableList.CreateBuilder<T>();
			for (int i = 0; i < length; i++)
			{
				T value2 = default;
				formatter.Deserialize(ref reader, ref value2);
				builder.Add(value2);
			}
			value = builder.ToImmutable();
		}
	}
}
