namespace MemoryPack
{
	[Preserve]
	public interface IMemoryPackFormatter
	{
		[Preserve]
		void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref object? value) where TBufferWriter : class, IBufferWriter<byte>;

		[Preserve]
		void Deserialize(ref MemoryPackReader reader, scoped ref object? value);
	}
}
