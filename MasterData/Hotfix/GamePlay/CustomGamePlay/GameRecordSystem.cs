#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class GameRecordSystem : SystemBase, IPostExecuteSystem, ISystem, IInitializeSystem, ITearDownSystem
{
	private GameRecordsComponent _gameRecordsComponent;

	public void Initialize()
	{
		_gameRecordsComponent = GetWorld().GetSingletonComponent<GameRecordsComponent>();
		if (_gameRecordsComponent.EnableRecording)
		{
			GameRecordCacheMgr.RecordCoreUtil = new GameRecordCoreUtil();
			PostInit();
		}
	}

	public void PostInit()
	{
		GameRecordFileFormat recordFileFormat = _gameRecordsComponent.RecordFileFormat;
		string text = GameRecordUtil.BuildRecordFullFileName(GetWorld(), _gameRecordsComponent.RecordBasePath, null, recordFileFormat);
		_gameRecordsComponent.RecordFileName = text;
		switch (recordFileFormat)
		{
		case GameRecordFileFormat.Binary:
			_gameRecordsComponent.GameRecordWriter = new BinaryGameRecordWriter(GetWorld(), text);
			break;
		case GameRecordFileFormat.Json:
			_gameRecordsComponent.GameRecordWriter = new JsonGameRecordWriter(GetWorld(), text);
			break;
		default:
			Log.Error($"Unsupported GameRecord file format {recordFileFormat}");
			return;
		}
		_gameRecordsComponent.RecordHeader.PlayerId = GlobalDatastore.LocalPlayerId;
		_gameRecordsComponent.RecordHeader.Version = GlobalDatastore.BuildVersion;
		_gameRecordsComponent.RecordHeader.MapId = GlobalDatastore.GameMapId;
		_gameRecordsComponent.RecordHeader.RandomSeed = 1851936439u;
		_gameRecordsComponent.GameRecordWriter.BeginWriting(_gameRecordsComponent);
		if (_gameRecordsComponent.GameRecordWriter.IsWriting)
		{
			Log.Publish("start game recording succ. version:" + _gameRecordsComponent.RecordHeader.Version + ", recordFile:" + text + ", " + $"fileFormat:{recordFileFormat}");
		}
		else
		{
			Log.Error("start game recording fail. version:" + _gameRecordsComponent.RecordHeader.Version + ", recordFile:" + text + ", " + $"fileFormat:{recordFileFormat}");
		}
	}

	public void PostExecute()
	{
	}

	public void TearDown()
	{
		if (_gameRecordsComponent.GameRecordWriter != null)
		{
			if (GetWorld().CommandFrame == _gameRecordsComponent.FrameRecords.CommandFrame)
			{
				_gameRecordsComponent.GameRecordWriter.WriteFrame(_gameRecordsComponent);
				_gameRecordsComponent.ResetInUsing();
			}
			_gameRecordsComponent.GameRecordWriter.EndWriting(_gameRecordsComponent);
		}
	}
}
