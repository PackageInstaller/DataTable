#define LOG_PUBLISH
using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

internal class BinaryGameRecordReader : IGameRecordReader, IDisposable
{
	private FileStream _fileStream;

	private BinaryReader _binaryReader;

	private string _recordFileName;

	private bool _isRunningClient;

	public bool IsReading { get; private set; }

	public BinaryGameRecordReader(World world, string recordFileName)
	{
		_isRunningClient = world.IsRunningClient();
		_recordFileName = recordFileName;
	}

	~BinaryGameRecordReader()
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
			_fileStream = new FileStream(_recordFileName, FileMode.Open, FileAccess.Read);
			_binaryReader = new BinaryReader(_fileStream);
			replayComponent.RecordHeader.Read(_binaryReader);
			IsReading = true;
		}
		catch (Exception ex)
		{
			Log.Error("BinaryGameRecordReader start reading fail: " + ex.Message);
			Dispose();
		}
	}

	public bool ReadFrame(GameReplayComponent replayComponent)
	{
		if (!IsReading)
		{
			return false;
		}
		if (_binaryReader.BaseStream.Position >= _binaryReader.BaseStream.Length)
		{
			return false;
		}
		replayComponent.FrameRecords.Read(_binaryReader, _isRunningClient);
		return true;
	}

	public void EndReading(GameReplayComponent replayComponent)
	{
		IsReading = false;
		Dispose();
	}

	public void Dispose()
	{
		if (_binaryReader != null)
		{
			_binaryReader.Close();
			_binaryReader = null;
		}
		if (_fileStream != null)
		{
			_fileStream.Close();
			_fileStream = null;
		}
		IsReading = false;
	}
}
