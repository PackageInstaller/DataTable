namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ImmutableHashSetFormatter<T> : MemoryPackFormatter<ImmutableHashSet<T?>>
	{
		private readonly IEqualityComparer<T?>? equalityComparer;

		public ImmutableHashSetFormatter()
			: this((IEqualityComparer<T?>?)null)
		{
		}

		public ImmutableHashSetFormatter(IEqualityComparer<T?>? equalityComparer)
		{
			this.equalityComparer = equalityComparer;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ImmutableHashSet<T?>? value)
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
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ImmutableHashSet<T?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			switch (length)
			{
			case 0:
				value = ImmutableHashSet<T>.Empty;
				if (equalityComparer != null)
				{
					value = value.WithComparer(equalityComparer);
				}
				return;
			case 1:
			{
				T item = reader.ReadValue<T>();
				value = ImmutableHashSet.Create(equalityComparer, item);
				return;
			}
			}
			IMemoryPackFormatter<T> formatter = reader.GetFormatter<T>();
			ImmutableHashSet<T>.Builder builder = ImmutableHashSet.CreateBuilder(equalityComparer);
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
