namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ImmutableSortedDictionaryFormatter<TKey, TValue> : MemoryPackFormatter<ImmutableSortedDictionary<TKey, TValue?>?> where TKey : notnull
	{
		private readonly IComparer<TKey>? keyComparer;

		private readonly IEqualityComparer<TValue?>? valueEqualityComparer;

		public ImmutableSortedDictionaryFormatter()
			: this((IComparer<TKey>?)null, (IEqualityComparer<TValue?>?)null)
		{
		}

		public ImmutableSortedDictionaryFormatter(IComparer<TKey>? keyComparer, IEqualityComparer<TValue?>? valueEqualityComparer)
		{
			this.keyComparer = keyComparer;
			this.valueEqualityComparer = valueEqualityComparer;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ImmutableSortedDictionary<TKey, TValue?>? value)
		{
			if (value == null)
			{
				writer.WriteNullCollectionHeader();
				return;
			}
			IMemoryPackFormatter<TKey> formatter = writer.GetFormatter<TKey>();
			IMemoryPackFormatter<TValue> formatter2 = writer.GetFormatter<TValue>();
			writer.WriteCollectionHeader(value.Count);
			foreach (KeyValuePair<TKey, TValue> item in value)
			{
				KeyValuePairFormatter.Serialize(formatter, formatter2, ref writer, item);
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ImmutableSortedDictionary<TKey, TValue?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			if (length == 0)
			{
				value = ImmutableSortedDictionary<TKey, TValue>.Empty;
				if (keyComparer != null || valueEqualityComparer != null)
				{
					value = value.WithComparers(keyComparer, valueEqualityComparer);
				}
				return;
			}
			IMemoryPackFormatter<TKey> formatter = reader.GetFormatter<TKey>();
			IMemoryPackFormatter<TValue> formatter2 = reader.GetFormatter<TValue>();
			ImmutableSortedDictionary<TKey, TValue>.Builder builder = ImmutableSortedDictionary.CreateBuilder(keyComparer, valueEqualityComparer);
			for (int i = 0; i < length; i++)
			{
				KeyValuePairFormatter.Deserialize(formatter, formatter2, ref reader, out TKey key, out TValue value2);
				builder.Add(key, value2);
			}
			value = builder.ToImmutable();
		}
	}
}
