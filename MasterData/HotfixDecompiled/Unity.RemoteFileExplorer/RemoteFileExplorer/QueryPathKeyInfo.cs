namespace RemoteFileExplorer
{
	public class QueryPathKeyInfo
	{
		public class Req : Command
		{
			public string PathKey;

			public override CommandType Type => CommandType.QueryPathKeyInfoReq;

			public override Octets Serialize()
			{
				Octets octets = base.Serialize();
				Packer.Bind(octets);
				Packer.WriteString(PathKey);
				Packer.Unbind();
				return octets;
			}

			public override int Deserialize(Octets octets)
			{
				Unpacker.Bind(octets, base.Deserialize(octets));
				PathKey = Unpacker.ReadString();
				return Unpacker.Unbind();
			}
		}

		public class Rsp : QueryPathInfo.Rsp
		{
			public string Path;

			public override CommandType Type => CommandType.QueryPathKeyInfoRsp;

			public override Octets Serialize()
			{
				Octets octets = base.Serialize();
				Packer.Bind(octets);
				Packer.WriteString(Path);
				Packer.Unbind();
				return octets;
			}

			public override int Deserialize(Octets octets)
			{
				Unpacker.Bind(octets, base.Deserialize(octets));
				Path = Unpacker.ReadString();
				return Unpacker.Unbind();
			}
		}
	}
}
