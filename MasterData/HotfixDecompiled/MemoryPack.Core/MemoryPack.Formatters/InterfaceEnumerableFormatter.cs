namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class InterfaceEnumerableFormatter<T> : MemoryPackFormatter<IEnumerable<T?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref IEnumerable<T?>? value)
		{
			if (<InterfaceCollectionFormatters>F0628620B82DA3B77340F4406F0C7D58BD34A60BA3EA16ACDC80F776A58904FE2__InterfaceCollectionFormatterUtils.TrySerializeOptimized<TBufferWriter, IEnumerable<T>, T>(ref writer, ref value))
			{
				return;
			}
			if (value.TryGetNonEnumeratedCountEx(out var count))
			{
				IMemoryPackFormatter<T> formatter = writer.GetFormatter<T>();
				writer.WriteCollectionHeader(count);
				{
					foreach (T item in value)
					{
						T value2 = item;
						formatter.Serialize(ref writer, ref value2);
					}
					return;
				}
			}
			ReusableLinkedArrayBufferWriter writer2 = ReusableLinkedArrayBufferWriterPool.Rent();
			try
			{
				MemoryPackWriter<ReusableLinkedArrayBufferWriter> writer3 = new MemoryPackWriter<ReusableLinkedArrayBufferWriter>(ref writer2, writer.OptionalState);
				count = 0;
				IMemoryPackFormatter<T> formatter2 = writer.GetFormatter<T>();
				foreach (T item2 in value)
				{
					count++;
					T value3 = item2;
					formatter2.Serialize(ref writer3, ref value3);
				}
				writer3.Flush();
				writer.WriteCollectionHeader(count);
				writer2.WriteToAndReset(ref writer);
			}
			finally
			{
				ReusableLinkedArrayBufferWriterPool.Return(writer2);
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref IEnumerable<T?>? value)
		{
			value = reader.ReadArray<T>();
		}
	}
}
