using System;

namespace CustomGamePlay;

public interface IGameRecordWriter : IDisposable
{
	bool IsWriting { get; }

	void BeginWriting(GameRecordsComponent recordsComponent);

	void WriteFrame(GameRecordsComponent recordsComponent);

	void EndWriting(GameRecordsComponent recordsComponent);
}
