namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class Utf16StringFormatter : MemoryPackFormatter<string>
	{
		public static readonly Utf16StringFormatter Default = new Utf16StringFormatter();

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref string? value)
		{
			writer.WriteUtf16(value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref string? value)
		{
			value = reader.ReadString();
		}
	}
}
