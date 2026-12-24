namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ValueTupleFormatter<T1, T2, T3, T4, T5, T6, T7, TRest> : MemoryPackFormatter<ValueTuple<T1?, T2?, T3?, T4?, T5?, T6?, T7?, TRest>> where TRest : struct
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ValueTuple<T1?, T2?, T3?, T4?, T5?, T6?, T7?, TRest> value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>>())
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
			writer.WriteValue(in value.Item7);
			writer.WriteValue(in value.Rest);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ValueTuple<T1?, T2?, T3?, T4?, T5?, T6?, T7?, TRest> value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>>())
			{
				reader.DangerousReadUnmanaged<ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>>(out value);
			}
			else
			{
				value = new ValueTuple<T1, T2, T3, T4, T5, T6, T7, TRest>(reader.ReadValue<T1>(), reader.ReadValue<T2>(), reader.ReadValue<T3>(), reader.ReadValue<T4>(), reader.ReadValue<T5>(), reader.ReadValue<T6>(), reader.ReadValue<T7>(), reader.ReadValue<TRest>());
			}
		}
	}
}
