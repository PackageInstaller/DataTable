using System;
using System.IO;

namespace CustomGamePlay;

[Serializable]
public class GameRecordHeader : IGameRecordEntry
{
	public string Version;

	public uint MapId;

	public uint PlayerId;

	public uint RandomSeed;

	public void Write(BinaryWriter binaryWriter)
	{
		if (Version == null)
		{
			binaryWriter.Write("");
		}
		else
		{
			binaryWriter.Write(Version);
		}
		binaryWriter.Write(MapId);
		binaryWriter.Write(PlayerId);
		binaryWriter.Write(RandomSeed);
	}

	public void Read(BinaryReader binaryReader)
	{
		Version = binaryReader.ReadString();
		MapId = binaryReader.ReadUInt32();
		PlayerId = binaryReader.ReadUInt32();
		RandomSeed = binaryReader.ReadUInt32();
	}

	public void Reset()
	{
		Version = string.Empty;
		MapId = 0u;
		PlayerId = 0u;
		RandomSeed = 0u;
	}
}
