#define LOG_PUBLISH
using System;
using System.IO;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class GameReplaySystem : SystemBase, IPreExecuteSystem, ISystem, IInitializeSystem, ITearDownSystem
{
	private World _world;

	private NetworkBridge _networkBridge;

	private GameReplayComponent _gameReplayComponent;

	private bool replayFinished;

	public void Initialize()
	{
		_world = GetWorld();
		ReplicatedSessionComponent singletonComponent = GetSingletonComponent<ReplicatedSessionComponent>();
		singletonComponent.ConnectionState = EConnectionState.Connected;
		singletonComponent.PendingConnectionState = EConnectionState.Connected;
		_networkBridge = GetSingletonComponent<NetworkBridge>();
		_gameReplayComponent = GetWorld().GetSingletonComponent<GameReplayComponent>();
		replayFinished = false;
		_gameReplayComponent.RunAsReplayMode = true;
		_gameReplayComponent.RecordFileFormat = GameRecordFileFormat.Binary;
		_gameReplayComponent.RecordBasePath = GameRecordUtil.RecordFilePath;
		if (!_gameReplayComponent.RunAsReplayMode || _gameReplayComponent.GameRecordReader != null)
		{
			return;
		}
		GameRecordFileFormat recordFileFormat = _gameReplayComponent.RecordFileFormat;
		string recordBasePath = _gameReplayComponent.RecordBasePath;
		string text = recordBasePath;
		int num = recordBasePath.LastIndexOf(".gz");
		if (num != -1)
		{
			text = recordBasePath.Substring(0, num);
		}
		if (!File.Exists(text ?? ""))
		{
			Log.Error("record in file not exists :" + recordBasePath);
			return;
		}
		switch (recordFileFormat)
		{
		case GameRecordFileFormat.Binary:
			_gameReplayComponent.GameRecordReader = new BinaryGameRecordReader(GetWorld(), text);
			break;
		case GameRecordFileFormat.Json:
			_gameReplayComponent.GameRecordReader = new JsonGameRecordReader(GetWorld(), text);
			break;
		default:
			Log.Error($"Unsupported GameRecord file format {recordFileFormat}");
			return;
		}
		_gameReplayComponent.GameRecordReader.BeginReading(_gameReplayComponent);
		if (_gameReplayComponent.GameRecordReader.IsReading && _gameReplayComponent.RecordHeader.Version != _gameReplayComponent.CurrentVersion)
		{
			Log.Error("Ds Version does not match. record: " + _gameReplayComponent.RecordHeader.Version + ", current: " + _gameReplayComponent.CurrentVersion);
		}
	}

	private void ClientReplayUpwardSnapshot(ZZBitStream stream)
	{
		ReplicatedSessionComponent singletonComponent = GetSingletonComponent<ReplicatedSessionComponent>();
		CommonPackageHeader commonHeader = default;
		commonHeader.Read(stream);
		IExternalSnapshot localSnapshots = _gameReplayComponent.LocalSnapshots;
		localSnapshots.ReadFromStream(GetWorld(), stream, commonHeader, EReplicationComponentType.UpwardSnap, singletonComponent.PlayerId);
		localSnapshots.ApplySnapshot(GetWorld(), GetWorld().CommandFrame, EReplicationComponentType.UpwardSnap, EReplicationComponentType.UpwardSnap, createUnExsistEntity: false, removeUncontainedEntity: false, EReadSnapShotType.kNormalApply);
	}

	private void ClientReplayReliableEvent(ZZBitStream stream)
	{
		ReplicatedSessionComponent singletonComponent = GetSingletonComponent<ReplicatedSessionComponent>();
		ReliableEventHeader reliableEventHeader = default;
		reliableEventHeader.Read(stream);
		ComponentSerializer serializer = ReliableMsgManager.GetSerializer(reliableEventHeader.index);
		IReliableEvent reliableEvent = ReliableMsgManager.Alloc(reliableEventHeader.index);
		DLBitStream instance = DeltaStream.Instance;
		instance.Init(null, stream, null);
		serializer.ReadFromSnapshot(reliableEvent, instance, EReadSnapShotType.kDeSerializedReliableMsg, GetWorld(), 0u);
		ReliableMsgBaseComponent singletonComponent2 = GetSingletonComponent<ReliableMsgBaseComponent>();
		singletonComponent.ReliableEventDispatcher.EnqueueEvent(reliableEventHeader.index, reliableEvent, singletonComponent2);
	}

	private void ClientReplaySendedNetPackage()
	{
		ZZBitStream snapshotCache = _gameReplayComponent.SnapshotCache;
		foreach (NetPackageRecord sendedNetPackageRecord in _gameReplayComponent.FrameRecords.SendedNetPackageRecords)
		{
			ReadOnlySpan<byte> dataSpan = new ReadOnlySpan<byte>(sendedNetPackageRecord.ByteArray);
			snapshotCache.BeginWriting();
			snapshotCache.AddBytes(ref dataSpan, 0, sendedNetPackageRecord.ByteArray.Length);
			snapshotCache.BeginReading();
			PackageHeader packageHeader = default;
			packageHeader.Read(snapshotCache);
			switch (packageHeader.packageType)
			{
			case EPackageType.Snapshot:
			case EPackageType.ReliableSnapshot:
				ClientReplayUpwardSnapshot(snapshotCache);
				break;
			case EPackageType.ReliableEvent:
			case EPackageType.SequencedReliableEvent:
				ClientReplayReliableEvent(snapshotCache);
				break;
			}
		}
	}

	private void ReplayReceivedNetPackage()
	{
		foreach (NetPackageRecord receivedNetPackageRecord in _gameReplayComponent.FrameRecords.ReceivedNetPackageRecords)
		{
			ZZBitStream zZBitStream = BitStreamCache.Shared.GetZZBitStream(receivedNetPackageRecord.MsgLen, MemStatNameLabel.Default);
			ReadOnlySpan<byte> dataSpan = new ReadOnlySpan<byte>(receivedNetPackageRecord.ByteArray);
			zZBitStream.AddBytes(ref dataSpan, 0, receivedNetPackageRecord.MsgLen);
			_networkBridge.ReceivedBuffer.Enqueue(new ReceivedNetPackage
			{
				RecievePkgTime = DateTime.Now.Ticks,
				RoundTripTime = 0u,
				ConnectId = receivedNetPackageRecord.ConnectId,
				Stream = zZBitStream
			});
		}
	}

	private void ReplayConnectChangedEvent()
	{
		foreach (ConnectChangedEventRecord connectChangedEventRecord in _gameReplayComponent.FrameRecords.ConnectChangedEventRecords)
		{
			ConnectChangedEvent item = new ConnectChangedEvent
			{
				Event = connectChangedEventRecord.Event,
				ConnectId = connectChangedEventRecord.ConnectId,
				PlayerId = connectChangedEventRecord.PlayerId
			};
			_networkBridge.ConnectChangedEvents.Enqueue(item);
		}
	}

	private void ReplayNetworkCommandResults()
	{
		foreach (NetworkCommandRecord networkCommandRecord in _gameReplayComponent.FrameRecords.NetworkCommandRecords)
		{
			NetworkCommandResult item = new NetworkCommandResult
			{
				Command = networkCommandRecord.Command,
				Result = networkCommandRecord.Result
			};
			_networkBridge.CommandResults.Enqueue(item);
		}
	}

	private void ReplayDsaMsg()
	{
	}

	private void ReplayRandomSeed()
	{
		foreach (RandomSeedRecord randomSeedRecord in _gameReplayComponent.FrameRecords.RandomSeedRecords)
		{
			GameReplayUtil.ReplayRandomSeed(_world, randomSeedRecord);
		}
	}

	private void ReplayGameRecord()
	{
		ReplayRandomSeed();
		ReplayReceivedNetPackage();
		ReplayConnectChangedEvent();
		ReplayNetworkCommandResults();
		if (GetWorld().IsRunningDedicatedServer())
		{
			ReplayDsaMsg();
		}
	}

	public void PreExecute()
	{
		if (!_gameReplayComponent.RunAsReplayMode)
		{
			return;
		}
		uint commandFrame = GetWorld().CommandFrame;
		do
		{
			if (_gameReplayComponent.FrameRecords.CommandFrame >= commandFrame)
			{
				continue;
			}
			_gameReplayComponent.ResetInUsing();
			if (!_gameReplayComponent.GameRecordReader.ReadFrame(_gameReplayComponent))
			{
				if (!replayFinished)
				{
					replayFinished = true;
					GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(9989u);
				}
				return;
			}
		}
		while (_gameReplayComponent.FrameRecords.CommandFrame < commandFrame);
		if (_gameReplayComponent.FrameRecords.CommandFrame == commandFrame)
		{
			ReplayGameRecord();
		}
	}

	public void TearDown()
	{
		if (_gameReplayComponent.GameRecordReader != null)
		{
			_gameReplayComponent.GameRecordReader.EndReading(_gameReplayComponent);
		}
	}
}
