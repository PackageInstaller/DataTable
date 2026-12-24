namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class ValueTupleFormatter<T1> : MemoryPackFormatter<ValueTuple<T1?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref ValueTuple<T1?> value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<ValueTuple<T1>>())
			{
				writer.DangerousWriteUnmanaged(in value);
			}
			else
			{
				writer.WriteValue(in value.Item1);
			}
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref ValueTuple<T1?> value)
		{
			if (!RuntimeHelpers.IsReferenceOrContainsReferences<ValueTuple<T1>>())
			{
				reader.DangerousReadUnmanaged<ValueTuple<T1>>(out value);
			}
			else
			{
				value = new ValueTuple<T1>(reader.ReadValue<T1>());
			}
		}
	}
}
