namespace VGame.Model.Network
{
	public class ClientHead : IClientHead
	{
		public uint bodyLen;

		public uint cmdId;

		public int zoneId;

		public ClientHeadFormatType format;

		public uint serial;

		public uint MessageId;

		public ushort magic = (ushort)43947;

		public static int HeadLength => ExprUtility.Xor((-1461353317), (-1461353341));

		public static bool CheckMagicCode(byte[] result)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return result[23] == ExprUtility.Multiply((361452421), (702333551));
				default:
					num = ((result.Length < ClientHead.HeadLength) ? 0 : 3);
					break;
				case 3:
					num = ((result[ExprUtility.Multiply((-1705688535), (-2088206810))] == 171) ? 4 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		public byte[] ConvertToByte()
		{
			byte[] array = new byte[ClientHead.HeadLength];
			((ClientHead)(this)).WriteBytes((array));
			return array;
		}

		public void WriteBytes(byte[] result)
		{
			NetBufferWriter dEFAULT = NetBufferWriter.DEFAULT;
			((VGame.Model.Network.NetBuffer)(dEFAULT)).Attach((result), (0));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteUInt((bodyLen), (-1));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteUInt((cmdId), (-1));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteInt((zoneId), (-1));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteShort((((short)format)), (-1));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteUInt((serial), (-1));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteUInt((MessageId), (-1));
			((VGame.Model.Network.NetBuffer)(dEFAULT)).WriteUShort(((magic)), (-1));
		}

		public static ClientHead ConvertFromByte(byte[] source)
		{
			ClientHead clientHead = new ClientHead();
			NetBufferReader dEFAULT = NetBufferReader.DEFAULT;
			((VGame.Model.Network.NetBuffer)(dEFAULT)).Attach((source), (source.Length));
			clientHead.bodyLen = ((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadUInt();
			clientHead.cmdId = ((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadUInt();
			clientHead.zoneId = ((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadInt();
			clientHead.format = (ClientHeadFormatType)((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadShort();
			clientHead.serial = ((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadUInt();
			clientHead.MessageId = ((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadUInt();
			clientHead.magic = ((VGame.Model.Network.NetBuffer)(dEFAULT)).ReadUShort();
			return clientHead;
		}
	}
}
