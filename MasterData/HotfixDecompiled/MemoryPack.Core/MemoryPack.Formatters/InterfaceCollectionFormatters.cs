namespace MemoryPack.Formatters
{
	internal static class <InterfaceCollectionFormatters>F0628620B82DA3B77340F4406F0C7D58BD34A60BA3EA16ACDC80F776A58904FE2__InterfaceCollectionFormatterUtils
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool TrySerializeOptimized<TBufferWriter, TCollection, TElement>(ref MemoryPackWriter<TBufferWriter> writer, [NotNullWhen(false)] scoped ref TCollection? value) where TBufferWriter : class, IBufferWriter<byte> where TCollection : IEnumerable<TElement>
		{
			if (value == null)
			{
				writer.WriteNullCollectionHeader();
				return true;
			}
			if (value is TElement[] value2)
			{
				writer.WriteArray(value2);
				return true;
			}
			return false;
		}

		public static void SerializeCollection<TBufferWriter, TCollection, TElement>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref TCollection? value) where TBufferWriter : class, IBufferWriter<byte> where TCollection : ICollection<TElement>
		{
			if (TrySerializeOptimized<TBufferWriter, TCollection, TElement>(ref writer, ref value))
			{
				return;
			}
			IMemoryPackFormatter<TElement> formatter = writer.GetFormatter<TElement>();
			writer.WriteCollectionHeader(value.Count);
			foreach (TElement item in value)
			{
				TElement value2 = item;
				formatter.Serialize(ref writer, ref value2);
			}
		}

		public static void SerializeReadOnlyCollection<TBufferWriter, TCollection, TElement>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref TCollection? value) where TBufferWriter : class, IBufferWriter<byte> where TCollection : IReadOnlyCollection<TElement>
		{
			if (TrySerializeOptimized<TBufferWriter, TCollection, TElement>(ref writer, ref value))
			{
				return;
			}
			IMemoryPackFormatter<TElement> formatter = writer.GetFormatter<TElement>();
			writer.WriteCollectionHeader(value.Count);
			foreach (TElement item in value)
			{
				TElement value2 = item;
				formatter.Serialize(ref writer, ref value2);
			}
		}

		public static List<T?>? ReadList<T>(ref MemoryPackReader reader)
		{
			IMemoryPackFormatter<List<T>> formatter = reader.GetFormatter<List<T>>();
			List<T> value = null;
			formatter.Deserialize(ref reader, ref value);
			return value;
		}
	}
}
