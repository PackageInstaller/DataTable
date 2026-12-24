namespace RemoteFileExplorer
{
	public class TransferFile
	{
		public class Req : Command
		{
			public string Path;

			public byte[] Content;

			public override CommandType Type => CommandType.TransferFileReq;

			public override Octets Serialize()
			{
				Octets octets = base.Serialize();
				Packer.Bind(octets);
				Packer.WriteString(Path);
				Packer.WriteByteArray(Content);
				Packer.Unbind();
				return octets;
			}

			public override int Deserialize(Octets octets)
			{
				Unpacker.Bind(octets, base.Deserialize(octets));
				Path = Unpacker.ReadString();
				Content = Unpacker.ReadByteArray();
				return Unpacker.Unbind();
			}
		}

		public class Rsp : Command
		{
			public override CommandType Type => CommandType.TransferFileRsp;
		}
	}
}
