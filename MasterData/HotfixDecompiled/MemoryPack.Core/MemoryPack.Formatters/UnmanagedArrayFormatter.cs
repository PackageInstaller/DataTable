namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class UnmanagedArrayFormatter<T> : MemoryPackFormatter<T[]> where T : unmanaged
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref T[]? value)
		{
			writer.WriteUnmanagedArray(value);
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref T[]? value)
		{
			reader.ReadUnmanagedArray(ref value);
		}
	}
}
