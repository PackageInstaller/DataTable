namespace MemoryPack.Formatters
{
	[Preserve]
	public static class KeyValuePairFormatter
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Preserve]
		public static void Serialize<TKey, TValue, TBufferWriter>(IMemoryPackFormatter<TKey> keyFormatter, IMemoryPackFormatter<TValue> valueFormatter, ref MemoryPackWriter<TBufferWriter> writer, KeyValuePair<TKey?, TValue?> value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<TKey, TValue>>())
			{
				writer.DangerousWriteUnmanaged(in value);
				return;
			}
			value.Deconstruct(out TKey key, out TValue value2);
			keyFormatter.Serialize(ref writer, ref key);
			valueFormatter.Serialize(ref writer, ref value2);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Preserve]
		public static void Deserialize<TKey, TValue>(IMemoryPackFormatter<TKey> keyFormatter, IMemoryPackFormatter<TValue> valueFormatter, ref MemoryPackReader reader, out TKey? key, out TValue? value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<TKey, TValue>>())
			{
				reader.DangerousReadUnmanaged<KeyValuePair<TKey, TValue>>(out var value2);
				key = value2.Key;
				value = value2.Value;
			}
			else
			{
				key = default;
				value = default;
				keyFormatter.Deserialize(ref reader, ref key);
				valueFormatter.Deserialize(ref reader, ref value);
			}
		}
	}
}
