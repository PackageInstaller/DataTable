using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

[Serializable]
public class NetworkCommandRecord : IGameRecordEntry
{
	public ENetworkCommand Command;

	public bool Result;

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write((byte)Command);
		binaryWriter.Write(Result);
	}

	public void Read(BinaryReader binaryReader)
	{
		Command = (ENetworkCommand)binaryReader.ReadByte();
		Result = binaryReader.ReadBoolean();
	}

	public void PopulateData(ref NetworkCommandResult commandResult)
	{
		Command = commandResult.Command;
		Result = commandResult.Result;
	}

	public void Reset()
	{
	}
}
