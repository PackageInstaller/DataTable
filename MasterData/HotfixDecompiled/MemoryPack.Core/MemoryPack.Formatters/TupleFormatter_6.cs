namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class TupleFormatter<T1, T2, T3, T4, T5, T6> : MemoryPackFormatter<Tuple<T1?, T2?, T3?, T4?, T5?, T6?>>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref Tuple<T1?, T2?, T3?, T4?, T5?, T6?>? value)
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			writer.WriteObjectHeader(6);
			writer.WriteValue<T1>(value.Item1);
			writer.WriteValue<T2>(value.Item2);
			writer.WriteValue<T3>(value.Item3);
			writer.WriteValue<T4>(value.Item4);
			writer.WriteValue<T5>(value.Item5);
			writer.WriteValue<T6>(value.Item6);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref Tuple<T1?, T2?, T3?, T4?, T5?, T6?>? value)
		{
			if (!reader.TryReadObjectHeader(out var memberCount))
			{
				value = null;
				return;
			}
			if (memberCount != 6)
			{
				MemoryPackSerializationException.ThrowInvalidPropertyCount(6, memberCount);
			}
			value = new Tuple<T1, T2, T3, T4, T5, T6>(reader.ReadValue<T1>(), reader.ReadValue<T2>(), reader.ReadValue<T3>(), reader.ReadValue<T4>(), reader.ReadValue<T5>(), reader.ReadValue<T6>());
		}
	}
}
