namespace HybridCLR.Runtime
{
	public class DifferentialHybridAssemblyOptions
	{
		public const uint Signature = 2882382797u;

		public string OldDllMD5;

		public string NewDllMD5;

		public bool ForceAllChanged;

		public List<uint> ChangedMethodTokens;

		public List<uint> ChangedStructTokens;

		public byte[] Marshal()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(2882382797u);
			if (OldDllMD5.Length != 32 || NewDllMD5.Length != 32)
			{
				throw new BadOptionDataException("bad md5 length");
			}
			binaryWriter.Write(Encoding.UTF8.GetBytes(OldDllMD5));
			binaryWriter.Write(Encoding.UTF8.GetBytes(NewDllMD5));
			binaryWriter.Write(ForceAllChanged);
			binaryWriter.Write((uint)ChangedMethodTokens.Count);
			foreach (uint changedMethodToken in ChangedMethodTokens)
			{
				binaryWriter.Write(changedMethodToken);
			}
			binaryWriter.Write((uint)ChangedStructTokens.Count);
			foreach (uint changedStructToken in ChangedStructTokens)
			{
				binaryWriter.Write(changedStructToken);
			}
			binaryWriter.Flush();
			memoryStream.Flush();
			byte[] array = new byte[memoryStream.Length];
			memoryStream.Position = 0L;
			memoryStream.Read(array, 0, array.Length);
			return array;
		}

		public void Unmarshal(byte[] bytes)
		{
			BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
			if (binaryReader.ReadUInt32() != 2882382797u)
			{
				throw new BadOptionDataException("bad signature");
			}
			OldDllMD5 = Encoding.UTF8.GetString(binaryReader.ReadBytes(32));
			NewDllMD5 = Encoding.UTF8.GetString(binaryReader.ReadBytes(32));
			ForceAllChanged = binaryReader.ReadBoolean();
			uint num = binaryReader.ReadUInt32();
			ChangedMethodTokens = new List<uint>();
			for (int i = 0; i < num; i++)
			{
				ChangedMethodTokens.Add(binaryReader.ReadUInt32());
			}
			uint num2 = binaryReader.ReadUInt32();
			ChangedStructTokens = new List<uint>();
			for (int j = 0; j < num2; j++)
			{
				ChangedStructTokens.Add(binaryReader.ReadUInt32());
			}
			if (binaryReader.BaseStream.Position != binaryReader.BaseStream.Length)
			{
				throw new BadOptionDataException("remain unread bytes");
			}
		}
	}
}
