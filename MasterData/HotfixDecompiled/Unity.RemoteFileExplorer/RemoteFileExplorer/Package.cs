namespace RemoteFileExplorer
{
	public class Package : ISerialize
	{
		public class Header : ISerialize
		{
			public uint Size;

			public uint Type;

			public static int Length => 8;

			public Octets Serialize()
			{
				Octets octets = Singleton<OctetsPool>.Instance.Get();
				Packer.Bind(octets);
				Packer.WriteUInt(Size);
				Packer.WriteUInt(Type);
				Packer.Unbind();
				return octets;
			}

			public int Deserialize(Octets octets)
			{
				Unpacker.Bind(octets);
				Size = Unpacker.ReadUInt();
				Type = Unpacker.ReadUInt();
				return Unpacker.Unbind();
			}
		}

		public Header Head;

		public Octets Body;

		public Octets Serialize()
		{
			Octets octets = Head.Serialize();
			octets.Push(Body);
			Singleton<OctetsPool>.Instance.Release(Body);
			Body = null;
			return octets;
		}

		public int Deserialize(Octets octets)
		{
			Head = new Header();
			int length = Head.Deserialize(octets);
			octets.Erase(0, length);
			Body = octets;
			return 0;
		}
	}
}
