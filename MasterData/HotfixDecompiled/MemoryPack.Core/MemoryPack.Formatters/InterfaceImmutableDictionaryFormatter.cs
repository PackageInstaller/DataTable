namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class InterfaceImmutableDictionaryFormatter<TKey, TValue> : MemoryPackFormatter<IImmutableDictionary<TKey, TValue?>?> where TKey : notnull
	{
		private readonly IEqualityComparer<TKey>? keyEqualityComparer;

		private readonly IEqualityComparer<TValue?>? valueEqualityComparer;

		public InterfaceImmutableDictionaryFormatter()
			: this((IEqualityComparer<TKey>?)null, (IEqualityComparer<TValue?>?)null)
		{
		}

		public InterfaceImmutableDictionaryFormatter(IEqualityComparer<TKey>? keyEqualityComparer, IEqualityComparer<TValue?>? valueEqualityComparer)
		{
			this.keyEqualityComparer = keyEqualityComparer;
			this.valueEqualityComparer = valueEqualityComparer;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref IImmutableDictionary<TKey, TValue?>? value)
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
		public override void Deserialize(ref MemoryPackReader reader, scoped ref IImmutableDictionary<TKey, TValue?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			if (length == 0)
			{
				if (keyEqualityComparer != null || valueEqualityComparer != null)
				{
					value = ImmutableDictionary<TKey, TValue>.Empty.WithComparers(keyEqualityComparer, valueEqualityComparer);
				}
				else
				{
					value = ImmutableDictionary<TKey, TValue>.Empty;
				}
				return;
			}
			IMemoryPackFormatter<TKey> formatter = reader.GetFormatter<TKey>();
			IMemoryPackFormatter<TValue> formatter2 = reader.GetFormatter<TValue>();
			ImmutableDictionary<TKey, TValue>.Builder builder = ImmutableDictionary.CreateBuilder(keyEqualityComparer, valueEqualityComparer);
			for (int i = 0; i < length; i++)
			{
				KeyValuePairFormatter.Deserialize(formatter, formatter2, ref reader, out TKey key, out TValue value2);
				builder.Add(key, value2);
			}
			value = builder.ToImmutable();
		}
	}
}
