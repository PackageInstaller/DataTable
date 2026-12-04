using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

public class GameRecordUtil
{
	public static bool ClientRecordEnabled = false;

	public static string RecordFilePath = "";

	public static int BattleId = 0;

	public static string DsVersion = "";

	private static ZZBitStream _tempBitStream = new ZZBitStream(1024, MemStatNameLabel.Default);

	public static readonly DLBitStream DeltaStreamCache = new DLBitStream();

	private static GameRecordsPerFrame GetCurrentFrameRecords(World world, uint commandFrame)
	{
		GameRecordsComponent singletonComponent = world.GetSingletonComponent<GameRecordsComponent>();
		if (!singletonComponent.EnableRecording)
		{
			return null;
		}
		if (commandFrame != singletonComponent.FrameRecords.CommandFrame)
		{
			if (singletonComponent.GameRecordWriter != null)
			{
				singletonComponent.GameRecordWriter.WriteFrame(singletonComponent);
			}
			singletonComponent.ResetInUsing();
		}
		singletonComponent.FrameRecords.CommandFrame = commandFrame;
		return singletonComponent.FrameRecords;
	}

	public static void RecordPlayerMoveInput(World world, uint commandFrame, PlayerInputComponent moveInputComponent)
	{
		GetCurrentFrameRecords(world, commandFrame)?.MoveInputRecord.PopulateData(moveInputComponent);
	}

	public static void RecordPlayerFireInput(World world, uint CommandFrame, PlayerInputComponent inputComponent)
	{
		GetCurrentFrameRecords(world, CommandFrame)?.FireInputRecord.PopulateData(inputComponent);
	}

	public static void RecordSendedNetPackage(World world, uint commandFrame, ref SendNetPackage package)
	{
		GameRecordsComponent singletonComponent = world.GetSingletonComponent<GameRecordsComponent>();
		if (singletonComponent.EnableRecording && singletonComponent.RecordSendedNetPackage)
		{
			GameRecordsPerFrame currentFrameRecords = GetCurrentFrameRecords(world, commandFrame);
			if (currentFrameRecords != null)
			{
				NetPackageRecord netPackageRecord = GameRecordObjectCacheMgr.GetNetPackageRecord();
				netPackageRecord.PopulateData(ref package);
				currentFrameRecords.SendedNetPackageRecords.Add(netPackageRecord);
			}
		}
	}

	public static void RecordReceivedNetPackage(World world, uint commandFrame, ref ReceivedNetPackage package)
	{
		GameRecordsPerFrame currentFrameRecords = GetCurrentFrameRecords(world, commandFrame);
		if (currentFrameRecords != null)
		{
			NetPackageRecord netPackageRecord = GameRecordObjectCacheMgr.GetNetPackageRecord();
			netPackageRecord.PopulateData(ref package);
			currentFrameRecords.ReceivedNetPackageRecords.Add(netPackageRecord);
		}
	}

	public static void RecordConnectChangedEvent(World world, uint commandFrame, ref ConnectChangedEvent connectChangedEvent)
	{
		GameRecordsPerFrame currentFrameRecords = GetCurrentFrameRecords(world, commandFrame);
		if (currentFrameRecords != null)
		{
			ConnectChangedEventRecord connectChangedEventRecord = GameRecordObjectCacheMgr.GetConnectChangedEventRecord();
			connectChangedEventRecord.PopulateData(ref connectChangedEvent);
			currentFrameRecords.ConnectChangedEventRecords.Add(connectChangedEventRecord);
		}
	}

	public static void RecordNetworkCommandResult(World world, uint commandFrame, ref NetworkCommandResult commandResult)
	{
		if (commandResult.Command != ENetworkCommand.Start)
		{
			GameRecordsPerFrame currentFrameRecords = GetCurrentFrameRecords(world, commandFrame);
			if (currentFrameRecords != null)
			{
				NetworkCommandRecord networkCommandRecord = GameRecordObjectCacheMgr.GetNetworkCommandRecord();
				networkCommandRecord.PopulateData(ref commandResult);
				currentFrameRecords.NetworkCommandRecords.Add(networkCommandRecord);
			}
		}
	}

	public static void RecordDsaMsg(World world, uint commandFrame, ref ReceivedDsaMsg dsaMsg)
	{
		GameRecordsPerFrame currentFrameRecords = GetCurrentFrameRecords(world, commandFrame);
		if (currentFrameRecords != null)
		{
			DsaMsgRecord dsaMsgRecord = GameRecordObjectCacheMgr.GetDsaMsgRecord();
			dsaMsgRecord.PopulateData(ref dsaMsg);
			currentFrameRecords.DsaMsgRecords.Add(dsaMsgRecord);
		}
	}

	public static string BuildRecordFullFileName(World world, string basePath, string filename, GameRecordFileFormat fileFormat = GameRecordFileFormat.Binary, bool createDirectory = true)
	{
		string path = ((!string.IsNullOrEmpty(basePath)) ? Path.Combine(basePath, "records") : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "records"));
		path = Path.Combine(path, DateTime.Now.ToString("yyyy-MM-dd"));
		if (createDirectory && !Directory.Exists(path))
		{
			Directory.CreateDirectory(path);
		}
		if (string.IsNullOrEmpty(filename))
		{
			string arg = GlobalDatastore.BuildVersion;
			uint battleId = world.GetSingletonComponent<NetworkBridge>().BattleId;
			uint num = 0u;
			uint gameMapId = GlobalDatastore.GameMapId;
			if (!world.IsRunningClient())
			{
				CommandLineArgsInfo cmdLineArgs = world.GetGlobalComponent<GlobalContextComponent>().CmdLineArgs;
				SpawnMatchRoomArgs spawnArgs = world.GetSingletonComponent<MatchRoomComponent>().SpawnArgs;
				arg = cmdLineArgs.ClientVersion;
				battleId = spawnArgs.BattleId;
				num = cmdLineArgs.Pid;
			}
			filename = ((fileFormat != GameRecordFileFormat.Json) ? $"V[{arg}]_M[{gameMapId}]_Id[{battleId}].record" : $"Json.{arg}.{num}.{battleId}.record.json");
		}
		return Path.Combine(path, filename);
	}

	public static string BuildReplayFullFileName(string basePath, string filename, bool isRunningClient)
	{
		string path;
		if (string.IsNullOrEmpty(basePath))
		{
			path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "records");
		}
		else
		{
			path = ((!isRunningClient) ? Path.Combine(basePath, "records") : basePath);
		}
		return Path.Combine(path, filename);
	}

	public static void RecordReliableMsg<T>(World world, uint connectId, T eventObj) where T : IReliableEvent
	{
		_tempBitStream.Clear();
		PackageHeader packageHeader = default;
		packageHeader.packageType = EPackageType.SequencedReliableEvent;
		packageHeader.Write(_tempBitStream);
		ReliableEventHeader reliableEventHeader = default;
		int index = (reliableEventHeader.index = ReliableEventIndex<T>.Index);
		reliableEventHeader.Write(_tempBitStream);
		ComponentSerializer serializer = ReliableMsgManager.GetSerializer(index);
		DLBitStream deltaStreamCache = DeltaStreamCache;
		deltaStreamCache.Init(null, _tempBitStream, null);
		serializer.WriteToSnapshot(eventObj, deltaStreamCache, EWriteSnapShotType.kWriteForCapture, null, 0u);
		ReceivedNetPackage package = new ReceivedNetPackage
		{
			RecievePkgTime = DateTime.Now.Ticks,
			RoundTripTime = 0u,
			ConnectId = connectId,
			Stream = _tempBitStream
		};
		RecordReceivedNetPackage(world, world.CommandFrame, ref package);
	}

	public static void RecordRandomSeed(World world, uint id, uint seed)
	{
		GameRecordsPerFrame currentFrameRecords = GetCurrentFrameRecords(world, world.CommandFrame);
		if (currentFrameRecords != null)
		{
			RandomSeedRecord randomSeedRecord = GameRecordObjectCacheMgr.GetRandomSeedRecord();
			randomSeedRecord.PopulateData(id, seed);
			currentFrameRecords.RandomSeedRecords.Add(randomSeedRecord);
		}
	}
}
