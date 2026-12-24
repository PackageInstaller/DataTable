namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class KeyValuePairFormatter<TKey, TValue> : MemoryPackFormatter<KeyValuePair<TKey?, TValue?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref KeyValuePair<TKey?, TValue?> value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<TKey, TValue>>())
			{
				writer.DangerousWriteUnmanaged(in value);
				return;
			}
			writer.WriteValue<TKey>(value.Key);
			writer.WriteValue<TValue>(value.Value);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref KeyValuePair<TKey?, TValue?> value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<KeyValuePair<TKey, TValue>>())
			{
				reader.DangerousReadUnmanaged<KeyValuePair<TKey, TValue>>(out value);
			}
			else
			{
				value = new KeyValuePair<TKey, TValue>(reader.ReadValue<TKey>(), reader.ReadValue<TValue>());
			}
		}
	}
}
