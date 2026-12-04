#define LOG_PUBLISH
using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

internal class BinaryGameRecordWriter : IGameRecordWriter, IDisposable
{
	private FileStream _fileStream;

	private BinaryWriter _binaryWriter;

	private string _recordFileName;

	private bool _isRunningClient;

	public bool IsWriting { get; private set; }

	public BinaryGameRecordWriter(World world, string recordFileName)
	{
		_isRunningClient = world.IsRunningClient();
		_recordFileName = recordFileName;
	}

	~BinaryGameRecordWriter()
	{
		Dispose();
	}

	public void BeginWriting(GameRecordsComponent recordsComponent)
	{
		if (IsWriting)
		{
			return;
		}
		Log.Publish("begin writing binary record. fileName: " + _recordFileName);
		try
		{
			Dispose();
			_fileStream = new FileStream(_recordFileName, FileMode.Create, FileAccess.Write);
			_binaryWriter = new BinaryWriter(_fileStream);
			recordsComponent.RecordHeader.Write(_binaryWriter);
			IsWriting = true;
		}
		catch (Exception ex)
		{
			Log.Error("BinaryGameRecorder initialize fail! " + ex.Message);
			Dispose();
		}
	}

	public void WriteFrame(GameRecordsComponent recordsComponent)
	{
		if (IsWriting)
		{
			recordsComponent.FrameRecords.Write(_binaryWriter, _isRunningClient);
		}
	}

	public void EndWriting(GameRecordsComponent recordsComponent)
	{
		Log.Publish("end writing binary record. fileName: " + _recordFileName);
		IsWriting = false;
		Dispose();
	}

	public void Dispose()
	{
		if (_binaryWriter != null)
		{
			_binaryWriter.Flush();
			_binaryWriter.Close();
			_binaryWriter = null;
		}
		if (_fileStream != null)
		{
			_fileStream.Close();
			_fileStream = null;
		}
		IsWriting = false;
	}
}
