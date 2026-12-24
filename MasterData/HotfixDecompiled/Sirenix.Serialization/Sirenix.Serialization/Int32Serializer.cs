namespace Sirenix.Serialization
{
	public sealed class Int32Serializer : Serializer<int>
	{
		public override int ReadValue(IDataReader reader)
		{
			EntryType entryType = reader.PeekEntry(out var name);
			if (entryType == EntryType.Integer)
			{
				if (!reader.ReadInt32(out var value))
				{
					reader.Context.Config.DebugContext.LogWarning("Failed to read entry '" + name + "' of type " + entryType);
				}
				return value;
			}
			reader.Context.Config.DebugContext.LogWarning("Expected entry of type " + EntryType.Integer.ToString() + ", but got entry '" + name + "' of type " + entryType);
			reader.SkipEntry();
			return 0;
		}

		public override void WriteValue(string name, int value, IDataWriter writer)
		{
			writer.WriteInt32(name, value);
		}
	}
}
