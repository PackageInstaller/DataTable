namespace RemoteFileExplorer
{
	public class QueryPathInfo
	{
		public class Req : Command
		{
			public string Path;

			public override CommandType Type => CommandType.QueryPathInfoReq;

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

		public class Rsp : Command
		{
			public bool Exists;

			public bool IsFile;

			public string[] Directories;

			public string[] Files;

			public override CommandType Type => CommandType.QueryPathInfoRsp;

			public override Octets Serialize()
			{
				Octets octets = base.Serialize();
				Packer.Bind(octets);
				Packer.WriteBool(Exists);
				Packer.WriteBool(IsFile);
				Packer.WriteStringArray(Directories);
				Packer.WriteStringArray(Files);
				Packer.Unbind();
				return octets;
			}

			public override int Deserialize(Octets octets)
			{
				Unpacker.Bind(octets, base.Deserialize(octets));
				Exists = Unpacker.ReadBool();
				IsFile = Unpacker.ReadBool();
				Directories = Unpacker.ReadStringArray();
				Files = Unpacker.ReadStringArray();
				return Unpacker.Unbind();
			}
		}
	}
}
