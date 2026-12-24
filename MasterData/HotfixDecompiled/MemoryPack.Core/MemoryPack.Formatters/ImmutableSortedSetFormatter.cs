namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ImmutableSortedSetFormatter<T> : MemoryPackFormatter<ImmutableSortedSet<T?>>
	{
		private readonly IComparer<T?>? keyComparer;

		public ImmutableSortedSetFormatter()
			: this((IComparer<T?>?)null)
		{
		}

		public ImmutableSortedSetFormatter(IComparer<T?>? keyComparer)
		{
			this.keyComparer = keyComparer;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ImmutableSortedSet<T?>? value)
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
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ImmutableSortedSet<T?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			switch (length)
			{
			case 0:
				value = ImmutableSortedSet<T>.Empty;
				if (keyComparer != null)
				{
					value = value.WithComparer(keyComparer);
				}
				return;
			case 1:
			{
				T item = reader.ReadValue<T>();
				value = ImmutableSortedSet.Create(keyComparer, item);
				return;
			}
			}
			IMemoryPackFormatter<T> formatter = reader.GetFormatter<T>();
			ImmutableSortedSet<T>.Builder builder = ImmutableSortedSet.CreateBuilder(keyComparer);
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
