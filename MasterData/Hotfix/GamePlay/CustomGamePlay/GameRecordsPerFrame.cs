#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

[Serializable]
public class GameRecordsPerFrame
{
	public uint CommandFrame;

	public PlayerMoveInputRecord MoveInputRecord = new PlayerMoveInputRecord();

	public PlayerFireInputRecord FireInputRecord = new PlayerFireInputRecord();

	public List<NetPackageRecord> SendedNetPackageRecords = new List<NetPackageRecord>();

	public List<NetPackageRecord> ReceivedNetPackageRecords = new List<NetPackageRecord>();

	public List<ConnectChangedEventRecord> ConnectChangedEventRecords = new List<ConnectChangedEventRecord>();

	public List<NetworkCommandRecord> NetworkCommandRecords = new List<NetworkCommandRecord>();

	public List<RandomSeedRecord> RandomSeedRecords = new List<RandomSeedRecord>();

	public List<DsaMsgRecord> DsaMsgRecords = new List<DsaMsgRecord>();

	public void Reset(GameRecordFileFormat recordFileFormat)
	{
		CommandFrame = 0u;
		if (recordFileFormat == GameRecordFileFormat.Binary)
		{
			foreach (NetPackageRecord sendedNetPackageRecord in SendedNetPackageRecords)
			{
				GameRecordObjectCacheMgr.PushNetPackageRecord(sendedNetPackageRecord);
			}
			foreach (NetPackageRecord receivedNetPackageRecord in ReceivedNetPackageRecords)
			{
				GameRecordObjectCacheMgr.PushNetPackageRecord(receivedNetPackageRecord);
			}
			foreach (ConnectChangedEventRecord connectChangedEventRecord in ConnectChangedEventRecords)
			{
				GameRecordObjectCacheMgr.PushConnectChangedEventRecord(connectChangedEventRecord);
			}
			foreach (NetworkCommandRecord networkCommandRecord in NetworkCommandRecords)
			{
				GameRecordObjectCacheMgr.PushNetworkCommandRecord(networkCommandRecord);
			}
			foreach (DsaMsgRecord dsaMsgRecord in DsaMsgRecords)
			{
				GameRecordObjectCacheMgr.PushDsaMsgRecord(dsaMsgRecord);
			}
			foreach (RandomSeedRecord randomSeedRecord in RandomSeedRecords)
			{
				GameRecordObjectCacheMgr.PushRandomSeedRecord(randomSeedRecord);
			}
		}
		SendedNetPackageRecords.Clear();
		ReceivedNetPackageRecords.Clear();
		ConnectChangedEventRecords.Clear();
		NetworkCommandRecords.Clear();
		DsaMsgRecords.Clear();
		RandomSeedRecords.Clear();
		MoveInputRecord.Reset();
		FireInputRecord.Reset();
	}

	public void Write(BinaryWriter binaryWriter, bool isRunningClient)
	{
		binaryWriter.Write(CommandFrame);
		if (isRunningClient)
		{
			MoveInputRecord.Write(binaryWriter);
			FireInputRecord.Write(binaryWriter);
		}
		if (SendedNetPackageRecords.Count > 0)
		{
			binaryWriter.Write((byte)1);
			binaryWriter.Write(SendedNetPackageRecords.Count);
			for (int i = 0; i < SendedNetPackageRecords.Count; i++)
			{
				SendedNetPackageRecords[i].Write(binaryWriter);
			}
		}
		if (ReceivedNetPackageRecords.Count > 0)
		{
			binaryWriter.Write((byte)2);
			binaryWriter.Write(ReceivedNetPackageRecords.Count);
			for (int j = 0; j < ReceivedNetPackageRecords.Count; j++)
			{
				ReceivedNetPackageRecords[j].Write(binaryWriter);
			}
		}
		if (ConnectChangedEventRecords.Count > 0)
		{
			binaryWriter.Write((byte)3);
			binaryWriter.Write(ConnectChangedEventRecords.Count);
			for (int k = 0; k < ConnectChangedEventRecords.Count; k++)
			{
				ConnectChangedEventRecords[k].Write(binaryWriter);
			}
		}
		if (NetworkCommandRecords.Count > 0)
		{
			binaryWriter.Write((byte)4);
			binaryWriter.Write(NetworkCommandRecords.Count);
			for (int l = 0; l < NetworkCommandRecords.Count; l++)
			{
				NetworkCommandRecords[l].Write(binaryWriter);
			}
		}
		if (DsaMsgRecords.Count > 0)
		{
			binaryWriter.Write((byte)5);
			binaryWriter.Write(DsaMsgRecords.Count);
			for (int m = 0; m < DsaMsgRecords.Count; m++)
			{
				DsaMsgRecords[m].Write(binaryWriter);
			}
		}
		if (RandomSeedRecords.Count > 0)
		{
			binaryWriter.Write((byte)6);
			binaryWriter.Write(RandomSeedRecords.Count);
			for (int n = 0; n < RandomSeedRecords.Count; n++)
			{
				RandomSeedRecords[n].Write(binaryWriter);
			}
		}
		binaryWriter.Write((byte)128);
	}

	private void ReadGameRecord(GameRecordType recordType, BinaryReader binaryReader)
	{
		if (recordType == GameRecordType.Max)
		{
			return;
		}
		int num = binaryReader.ReadInt32();
		switch (recordType)
		{
		case GameRecordType.SendedNetPackage:
		{
			for (int l = 0; l < num; l++)
			{
				NetPackageRecord netPackageRecord = GameRecordObjectCacheMgr.GetNetPackageRecord();
				netPackageRecord.Read(binaryReader);
				SendedNetPackageRecords.Add(netPackageRecord);
			}
			break;
		}
		case GameRecordType.ReceivedNetPackage:
		{
			for (int n = 0; n < num; n++)
			{
				NetPackageRecord netPackageRecord2 = GameRecordObjectCacheMgr.GetNetPackageRecord();
				netPackageRecord2.Read(binaryReader);
				ReceivedNetPackageRecords.Add(netPackageRecord2);
			}
			break;
		}
		case GameRecordType.ConnectionChange:
		{
			for (int j = 0; j < num; j++)
			{
				ConnectChangedEventRecord connectChangedEventRecord = GameRecordObjectCacheMgr.GetConnectChangedEventRecord();
				connectChangedEventRecord.Read(binaryReader);
				ConnectChangedEventRecords.Add(connectChangedEventRecord);
			}
			break;
		}
		case GameRecordType.NetworkCommand:
		{
			for (int m = 0; m < num; m++)
			{
				NetworkCommandRecord networkCommandRecord = GameRecordObjectCacheMgr.GetNetworkCommandRecord();
				networkCommandRecord.Read(binaryReader);
				NetworkCommandRecords.Add(networkCommandRecord);
			}
			break;
		}
		case GameRecordType.DsaMsg:
		{
			for (int k = 0; k < num; k++)
			{
				DsaMsgRecord dsaMsgRecord = GameRecordObjectCacheMgr.GetDsaMsgRecord();
				dsaMsgRecord.Read(binaryReader);
				DsaMsgRecords.Add(dsaMsgRecord);
			}
			break;
		}
		case GameRecordType.RandomSeed:
		{
			for (int i = 0; i < num; i++)
			{
				RandomSeedRecord randomSeedRecord = GameRecordObjectCacheMgr.GetRandomSeedRecord();
				randomSeedRecord.Read(binaryReader);
				RandomSeedRecords.Add(randomSeedRecord);
			}
			break;
		}
		default:
			Log.Error($"Unsupported GameRecordType: {recordType}");
			break;
		}
	}

	public void Read(BinaryReader binaryReader, bool isRunningClient)
	{
		CommandFrame = binaryReader.ReadUInt32();
		if (isRunningClient)
		{
			MoveInputRecord.Read(binaryReader);
			FireInputRecord.Read(binaryReader);
		}
		for (GameRecordType gameRecordType = (GameRecordType)binaryReader.ReadByte(); gameRecordType != GameRecordType.Max; gameRecordType = (GameRecordType)binaryReader.ReadByte())
		{
			ReadGameRecord(gameRecordType, binaryReader);
		}
	}
}
