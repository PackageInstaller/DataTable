using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameRecordsComponent : BaseComponent
{
	public bool EnableRecording;

	public bool EnableAIInputRecord = true;

	public bool RecordSendedNetPackage;

	public GameRecordFileFormat RecordFileFormat;

	public string RecordBasePath;

	public string RecordFileName;

	public GameRecordHeader RecordHeader = new GameRecordHeader();

	public GameRecordsPerFrame FrameRecords = new GameRecordsPerFrame();

	public IGameRecordWriter GameRecordWriter;

	public override void OnReset()
	{
		EnableRecording = false;
		EnableAIInputRecord = true;
		RecordSendedNetPackage = false;
		RecordBasePath = string.Empty;
		RecordFileName = string.Empty;
		RecordHeader.Reset();
		FrameRecords.Reset(RecordFileFormat);
		RecordFileFormat = GameRecordFileFormat.Binary;
		GameRecordWriter = null;
	}

	public override void ResetInUsing()
	{
		FrameRecords.Reset(RecordFileFormat);
	}
}
