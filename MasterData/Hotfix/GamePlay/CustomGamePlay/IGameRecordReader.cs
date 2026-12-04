using System;

namespace CustomGamePlay;

public interface IGameRecordReader : IDisposable
{
	bool IsReading { get; }

	void BeginReading(GameReplayComponent replayComponent);

	bool ReadFrame(GameReplayComponent replayComponent);

	void EndReading(GameReplayComponent replayComponent);
}
