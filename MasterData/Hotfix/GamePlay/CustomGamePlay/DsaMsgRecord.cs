using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

[Serializable]
public class DsaMsgRecord : IGameRecordEntry
{
	public long RecieveMsgTime;

	public int MsgLen;

	public byte[] ByteArray;

	public void Write(BinaryWriter binaryWriter)
	{
		binaryWriter.Write(RecieveMsgTime);
		binaryWriter.Write(MsgLen);
		binaryWriter.Write(ByteArray.Length);
		binaryWriter.Write(ByteArray);
	}

	public void Read(BinaryReader binaryReader)
	{
		RecieveMsgTime = binaryReader.ReadInt64();
		MsgLen = binaryReader.ReadInt32();
		int num = binaryReader.ReadInt32();
		ByteArray = GameRecordCacheMgr.GetByteArray(num);
		binaryReader.Read(ByteArray, 0, num);
	}

	public void PopulateData(ref ReceivedDsaMsg dsaMsg)
	{
	}

	public void Reset()
	{
		MsgLen = 0;
		if (ByteArray != null)
		{
			GameRecordCacheMgr.PushByteArray(ByteArray);
			ByteArray = null;
		}
	}
}
