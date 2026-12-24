namespace MemoryPack.Formatters
{
	[Preserve]
	public sealed class TimeZoneInfoFormatter : MemoryPackFormatter<TimeZoneInfo>
	{
		[Preserve]
		public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, scoped ref TimeZoneInfo? value)
		{
			writer.WriteString(value?.ToSerializedString());
		}

		[Preserve]
		public override void Deserialize(ref MemoryPackReader reader, scoped ref TimeZoneInfo? value)
		{
			string text = reader.ReadString();
			if (text == null)
			{
				value = null;
			}
			else
			{
				value = TimeZoneInfo.FromSerializedString(text);
			}
		}
	}
}
