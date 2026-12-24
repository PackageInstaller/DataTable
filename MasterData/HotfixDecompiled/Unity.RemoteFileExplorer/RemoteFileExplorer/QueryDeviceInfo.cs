namespace RemoteFileExplorer
{
	public class QueryDeviceInfo
	{
		public class Req : Command
		{
			public override CommandType Type => CommandType.QueryDeviceInfoReq;
		}

		public class Rsp : Command
		{
			public string Name;

			public string Model;

			public string System;

			public string Paths;

			public override CommandType Type => CommandType.QueryDeviceInfoRsp;

			public override Octets Serialize()
			{
				Octets octets = base.Serialize();
				Packer.Bind(octets);
				Packer.WriteString(Name);
				Packer.WriteString(Model);
				Packer.WriteString(System);
				Packer.WriteString(Paths);
				Packer.Unbind();
				return octets;
			}

			public override int Deserialize(Octets octets)
			{
				Unpacker.Bind(octets, base.Deserialize(octets));
				Name = Unpacker.ReadString();
				Model = Unpacker.ReadString();
				System = Unpacker.ReadString();
				Paths = Unpacker.ReadString();
				return Unpacker.Unbind();
			}
		}
	}
}
