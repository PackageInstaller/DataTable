using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameReplayComponent : BaseComponent
{
	public bool RunAsReplayMode;

	public bool EnableAIDecisionOnReplay;

	public string CurrentVersion;

	public GameRecordFileFormat RecordFileFormat;

	public string RecordBasePath;

	public string RecordFileName;

	public GameRecordHeader RecordHeader = new GameRecordHeader();

	public GameRecordsPerFrame FrameRecords = new GameRecordsPerFrame();

	public ZZBitStream SnapshotCache = new ZZBitStream(1024, MemStatNameLabel.Default);

	public IExternalSnapshot LocalSnapshots = ExternalSnapshot.CreateSnapshot();

	public IGameRecordReader GameRecordReader;

	public override void OnReset()
	{
		RunAsReplayMode = false;
		EnableAIDecisionOnReplay = false;
		CurrentVersion = string.Empty;
		RecordBasePath = string.Empty;
		RecordFileName = string.Empty;
		RecordHeader.Reset();
		FrameRecords.Reset(RecordFileFormat);
		RecordFileFormat = GameRecordFileFormat.Binary;
		SnapshotCache.Reset();
		LocalSnapshots.Clear();
		GameRecordReader = null;
	}

	public override void ResetInUsing()
	{
		FrameRecords.Reset(RecordFileFormat);
	}
}
