#define LOG_PUBLISH
using System;
using System.IO;
using CSnap.Core;

namespace CustomGamePlay;

internal sealed class JsonGameRecordWriter : IGameRecordWriter, IDisposable
{
	private FileStream _jsonFileStream;

	private StreamWriter _jsonStreamWriter;

	private IAsioService _asioService;

	private string _recordFileName;

	public bool IsWriting { get; private set; }

	public JsonGameRecordWriter(World world, string recordFileName)
	{
		_recordFileName = recordFileName;
	}

	~JsonGameRecordWriter()
	{
		Dispose();
	}

	public void BeginWriting(GameRecordsComponent recordsComponent)
	{
		if (IsWriting)
		{
			return;
		}
		try
		{
			Dispose();
			_jsonFileStream = new FileStream(_recordFileName, FileMode.Create, FileAccess.Write);
			_jsonStreamWriter = new StreamWriter(_jsonFileStream);
			_asioService.WriteJson(recordsComponent.RecordHeader, _jsonStreamWriter);
			IsWriting = true;
		}
		catch (Exception ex)
		{
			Log.Error("JsonGameRecordWriter begin writing fail! " + ex.Message);
			Dispose();
		}
	}

	public void WriteFrame(GameRecordsComponent recordsComponent)
	{
		if (IsWriting)
		{
			_asioService.WriteJson(recordsComponent.FrameRecords, _jsonStreamWriter);
		}
	}

	public void EndWriting(GameRecordsComponent recordsComponent)
	{
		IsWriting = false;
		Dispose();
	}

	public void Dispose()
	{
		if (_jsonStreamWriter != null)
		{
			_jsonStreamWriter.Close();
			_jsonStreamWriter = null;
		}
		if (_jsonFileStream != null)
		{
			_jsonFileStream.Close();
			_jsonFileStream = null;
		}
		IsWriting = false;
	}
}
