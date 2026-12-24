namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ValueTupleFormatter<T1, T2> : MemoryPackFormatter<(T1?, T2?)>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref (T1?, T2?) value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<(T1, T2)>())
			{
				writer.DangerousWriteUnmanaged(in value);
				return;
			}
			writer.WriteValue(in value.Item1);
			writer.WriteValue(in value.Item2);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref (T1?, T2?) value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<(T1, T2)>())
			{
				reader.DangerousReadUnmanaged<(T1, T2)>(out value);
			}
			else
			{
				value = (reader.ReadValue<T1>(), reader.ReadValue<T2>());
			}
		}
	}
}
