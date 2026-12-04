#define LOG_PUBLISH
using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

internal class JsonGameRecordReader : IGameRecordReader, IDisposable
{
	private FileStream _jsonFileStream;

	private StreamReader _jsonStreamReader;

	private World _world;

	private string _recordFileName;

	public bool IsReading { get; private set; }

	public JsonGameRecordReader(World world, string recordFileName)
	{
		_recordFileName = recordFileName;
		_world = world;
	}

	~JsonGameRecordReader()
	{
		Dispose();
	}

	public void BeginReading(GameReplayComponent replayComponent)
	{
		if (IsReading)
		{
			return;
		}
		try
		{
			Dispose();
			_jsonFileStream = new FileStream(_recordFileName, FileMode.Open, FileAccess.Read);
			_jsonStreamReader = new StreamReader(_jsonFileStream);
			IAsioService service = _world.GetService<IAsioService>(EServiceType.AsioService);
			replayComponent.RecordHeader = service.FromJson<GameRecordHeader>(_jsonStreamReader.ReadToEnd());
			IsReading = true;
		}
		catch (Exception ex)
		{
			Log.Error("JsonGameRecordReader begin reading fail! " + ex.Message);
			Dispose();
		}
	}

	public bool ReadFrame(GameReplayComponent replayComponent)
	{
		if (!IsReading)
		{
			return false;
		}
		if (_jsonStreamReader.EndOfStream)
		{
			return false;
		}
		IAsioService service = _world.GetService<IAsioService>(EServiceType.AsioService);
		if (service == null)
		{
			return false;
		}
		replayComponent.FrameRecords = service.ReadJson<GameRecordsPerFrame>(_jsonStreamReader);
		return true;
	}

	public void EndReading(GameReplayComponent recordsComponent)
	{
		IsReading = false;
		Dispose();
	}

	public void Dispose()
	{
		if (_jsonStreamReader != null)
		{
			_jsonStreamReader.Close();
			_jsonStreamReader = null;
		}
		if (_jsonFileStream != null)
		{
			_jsonFileStream.Close();
			_jsonFileStream = null;
		}
		IsReading = false;
	}
}
