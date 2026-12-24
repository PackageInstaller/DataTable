namespace RemoteFileExplorer
{
	public abstract class Command : ISerialize
	{
		public bool IsFinished = true;

		public uint Seq;

		public uint Ack;

		public string Error = "";

		public virtual CommandType Type { get; protected set; }

		public virtual Octets Serialize()
		{
			Octets octets = Singleton<OctetsPool>.Instance.Get();
			Packer.Bind(octets);
			Seq = UniqueSeq.Get();
			Packer.WriteUInt(Seq);
			Packer.WriteUInt(Ack);
			Packer.WriteBool(IsFinished);
			Packer.WriteString(Error);
			Packer.Unbind();
			return octets;
		}

		public virtual int Deserialize(Octets octets)
		{
			Unpacker.Bind(octets);
			Seq = Unpacker.ReadUInt();
			Ack = Unpacker.ReadUInt();
			IsFinished = Unpacker.ReadBool();
			Error = Unpacker.ReadString();
			return Unpacker.Unbind();
		}
	}
}
