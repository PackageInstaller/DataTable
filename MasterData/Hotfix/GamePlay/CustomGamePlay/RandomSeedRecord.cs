using System;
using System.IO;

namespace CustomGamePlay;

[Serializable]
public class RandomSeedRecord : IGameRecordEntry
{
	public uint ID;

	public uint Seed;

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write(ID);
		binaryWriter.Write(Seed);
	}

	public void Read(BinaryReader binaryReader)
	{
		ID = binaryReader.ReadUInt32();
		Seed = binaryReader.ReadUInt32();
	}

	public void PopulateData(uint id, uint seed)
	{
		ID = id;
		Seed = seed;
	}

	public void Reset()
	{
		ID = 0u;
		Seed = 0u;
	}
}
