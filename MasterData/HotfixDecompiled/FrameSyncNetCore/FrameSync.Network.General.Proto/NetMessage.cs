namespace FrameSync.Network.General.Proto
{
	public class NetMessage
	{
		public ProtocolHead head = new ProtocolHead();

		public byte[] content;

		public uint Length => head.dataSize + 44;

		public bool Deserialize(NetBuffer buffer)
		{
			if (head.Deserialize(buffer) && buffer.BytesAvailable >= head.dataSize)
			{
				content = new byte[head.dataSize];
				buffer.ReadBytes(content, 0, (int)head.dataSize);
				return true;
			}
			return false;
		}

		public NetBuffer Serialize(NetBuffer buffer)
		{
			head.Serialize(buffer);
			buffer.WriteBytes(content, 0, (int)head.dataSize);
			return buffer;
		}
	}
}
