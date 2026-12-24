namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ValueTupleFormatter<T1, T2, T3, T4, T5, T6> : MemoryPackFormatter<(T1?, T2?, T3?, T4?, T5?, T6?)>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref (T1?, T2?, T3?, T4?, T5?, T6?) value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<(T1, T2, T3, T4, T5, T6)>())
			{
				writer.DangerousWriteUnmanaged(in value);
				return;
			}
			writer.WriteValue(in value.Item1);
			writer.WriteValue(in value.Item2);
			writer.WriteValue(in value.Item3);
			writer.WriteValue(in value.Item4);
			writer.WriteValue(in value.Item5);
			writer.WriteValue(in value.Item6);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref (T1?, T2?, T3?, T4?, T5?, T6?) value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<(T1, T2, T3, T4, T5, T6)>())
			{
				reader.DangerousReadUnmanaged<(T1, T2, T3, T4, T5, T6)>(out value);
			}
			else
			{
				value = (reader.ReadValue<T1>(), reader.ReadValue<T2>(), reader.ReadValue<T3>(), reader.ReadValue<T4>(), reader.ReadValue<T5>(), reader.ReadValue<T6>());
			}
		}
	}
}
