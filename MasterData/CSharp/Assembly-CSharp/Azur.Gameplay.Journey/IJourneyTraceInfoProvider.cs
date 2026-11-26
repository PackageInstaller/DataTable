namespace Azur.Gameplay.Journey;

public interface IJourneyTraceInfoProvider
{
	int CurrentTraceJourneyTaskId { get; }

	int CurrentTraceJourneyTargetId { get; }

	bool IsTracing(int journeyTargetId);

	bool TryGetTraceInfo(int journeyTargetId, out JourneyTraceInfo traceInfo);

	bool TryGetCurrentTraceInfo(out JourneyTraceInfo traceInfo);
}
