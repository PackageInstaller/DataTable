using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

[Serializable]
public class ConnectChangedEventRecord : IGameRecordEntry
{
	public EConnectChangeEvent Event;

	public uint ConnectId;

	public uint PlayerId;

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write(ConnectId);
		binaryWriter.Write(PlayerId);
	}

	public void Read(BinaryReader binaryReader)
	{
		ConnectId = binaryReader.ReadUInt32();
		PlayerId = binaryReader.ReadUInt32();
	}

	public void PopulateData(ref ConnectChangedEvent connectChangedEvent)
	{
		Event = connectChangedEvent.Event;
		ConnectId = connectChangedEvent.ConnectId;
		PlayerId = connectChangedEvent.PlayerId;
	}

	public void Reset()
	{
	}
}
