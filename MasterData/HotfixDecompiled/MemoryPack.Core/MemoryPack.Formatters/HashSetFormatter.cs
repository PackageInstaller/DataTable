namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class HashSetFormatter<T> : MemoryPackFormatter<HashSet<T?>>
	{
		private readonly IEqualityComparer<T?>? equalityComparer;

		public HashSetFormatter()
			: this((IEqualityComparer<T?>?)null)
		{
		}

		public HashSetFormatter(IEqualityComparer<T?>? equalityComparer)
		{
			this.equalityComparer = equalityComparer;
		}

		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref HashSet<T?>? value)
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
		public override void Deserialize(ref MemoryPackReader reader, scoped ref HashSet<T?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			if (value == null)
			{
				value = new HashSet<T>(length, equalityComparer);
			}
			else
			{
				value.Clear();
			}
			IMemoryPackFormatter<T> formatter = reader.GetFormatter<T>();
			for (int i = 0; i < length; i++)
			{
				T value2 = default;
				formatter.Deserialize(ref reader, ref value2);
				value.Add(value2);
			}
		}
	}
}
