namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class LinkedListFormatter<T> : MemoryPackFormatter<LinkedList<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref LinkedList<T?>? value)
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
		public override void Deserialize(ref MemoryPackReader reader, scoped ref LinkedList<T?>? value)
		{
			if (!reader.TryReadCollectionHeader(out var length))
			{
				value = null;
				return;
			}
			if (value == null)
			{
				value = new LinkedList<T>();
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
				value.AddLast(value2);
			}
		}
	}
}
