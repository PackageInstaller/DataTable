namespace FrameSync.Network.General.Proto
{
	public class ProtocolHead
	{
		public const int Length = 44;

		public uint sid = 0u;

		public uint token = 0u;

		public uint cmd = 0u;

		public uint index = 0u;

		public ulong player = 0uL;

		public int zone = 0;

		public ulong runner = 0uL;

		public uint dataSize = 0u;

		public uint checksum = 0u;

		public override string ToString()
		{
			return $"sid:{sid}, token:{token}, cmd:{cmd}, index:{index}, player:{player}, zone:{zone}, runner:{runner}, dataSize:{dataSize}, checksum:{checksum}";
		}

		public bool Deserialize(NetBuffer buffer)
		{
			if (buffer.BytesAvailable >= 44)
			{
				sid = buffer.ReadUInt();
				token = buffer.ReadUInt();
				cmd = buffer.ReadUInt();
				index = buffer.ReadUInt();
				player = buffer.ReadULong();
				zone = buffer.ReadInt();
				runner = buffer.ReadULong();
				dataSize = buffer.ReadUInt();
				checksum = buffer.ReadUInt();
				return true;
			}
			return false;
		}

		public NetBuffer Serialize(NetBuffer buffer)
		{
			buffer.WriteUInt(sid);
			buffer.WriteUInt(token);
			buffer.WriteUInt(cmd);
			buffer.WriteUInt(index);
			buffer.WriteULong(player);
			buffer.WriteInt(zone);
			buffer.WriteULong(runner);
			buffer.WriteUInt(dataSize);
			buffer.WriteUInt(checksum);
			return buffer;
		}
	}
}
