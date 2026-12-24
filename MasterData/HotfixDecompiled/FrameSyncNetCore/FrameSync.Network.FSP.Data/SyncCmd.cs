namespace FrameSync.Network.FSP.Data
{
	public class SyncCmd
	{
		public static readonly int[] DefaultArg = new int[1];

		public int vkey;

		public int playerId;

		public int clientFrameId;

		public int[] args;

		public int arg => (args != null && args.Length != 0) ? args[0] : 0;

		public SyncCmd()
		{
			args = new int[1];
		}

		public object GetArgsObject()
		{
			if (args != null)
			{
				if (args.Length > 1)
				{
					return args;
				}
				if (args.Length == 1)
				{
					return args[0];
				}
			}
			return null;
		}

		public void WriteToBufferS2C(NetBuffer buffer)
		{
			buffer.WriteUShort((ushort)vkey);
			buffer.WriteByte((byte)playerId);
			int num = ((args != null) ? args.Length : 0);
			buffer.WriteByte((byte)num);
			for (int i = 0; i < num; i++)
			{
				buffer.WriteInt(args[i]);
			}
		}

		public void ReadFromBufferS2C(NetBuffer buffer)
		{
			vkey = buffer.ReadUShort();
			playerId = buffer.ReadByte();
			byte b = buffer.ReadByte();
			args = new int[b];
			for (int i = 0; i != b; i++)
			{
				args[i] = buffer.ReadInt();
			}
		}

		public void ReadFromBufferC2S(NetBuffer buffer)
		{
			vkey = buffer.ReadUShort();
			clientFrameId = buffer.ReadUShort();
			byte b = buffer.ReadByte();
			args = new int[b];
			for (int i = 0; i < b; i++)
			{
				args[i] = buffer.ReadInt();
			}
		}

		public void WriteToBufferC2S(NetBuffer buffer)
		{
			buffer.WriteShort((short)vkey);
			buffer.WriteShort((short)clientFrameId);
			int num = ((args != null) ? args.Length : 0);
			buffer.WriteByte((byte)num);
			for (int i = 0; i != num; i++)
			{
				buffer.WriteInt(args[i]);
			}
		}

		public new string ToString()
		{
			int num = ((args != null) ? args.Length : 0);
			StringBuilder stringBuilder = new StringBuilder($"{{VKey:{vkey}, ArgCnt:{num}, Arg:");
			for (int i = 0; i != num; i++)
			{
				stringBuilder.AppendFormat(" {0},", args[i]);
			}
			stringBuilder.AppendFormat(" playerId:{0} }}", playerId);
			return stringBuilder.ToString();
		}
	}
}
