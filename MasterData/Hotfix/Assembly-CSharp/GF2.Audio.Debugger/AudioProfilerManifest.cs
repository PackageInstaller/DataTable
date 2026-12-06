using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace GF2.Audio.Debugger;

[Serializable]
public sealed class AudioProfilerManifest
{
	[JsonProperty(Required = Required.Always)]
	public int schemaVersion = 1;

	[JsonProperty(Required = Required.Always)]
	public string producer = "GF2.AudioProfiler/1";

	[JsonProperty(Required = Required.Always)]
	public string sessionId;

	public string storageFormat;

	public string previousSessionId;

	public string recordingId;

	public int? partNumber;

	public long? partStartUs;

	public int? startUtcOffsetMinutes;

	public string recordingStartedUtc;

	public List<AudioProfilerEvent> continuation;

	public bool? continuationLimited;

	public string retentionStatus;

	public Dictionary<string, long[]> cueSheetFirst;

	public Dictionary<long, long[]> overviewBuckets;

	public long[] firstClock;

	public long[] lastClock;

	public string startedUtc;

	public string endedUtc;

	public string platform;

	public string applicationVersion;

	public string unityVersion;

	public string buildId;

	public string resourceVersion = "Unavailable";

	public string symbolAvailability = "ManagedStackRuntimeDependent";

	public string diskSpaceAvailability = "NotChecked";

	public string language;

	public string state = "Recording";

	public string coverageStatus = "PartialCoverage";

	public string fault;

	public bool closed;

	public bool partial;

	public long bytes;

	public long committedSequence;

	public long committedUs;

	public long liveUs;

	public long droppedEvents;

	public AudioProfilerConfig config;

	public string[] coverage;

	public string[] exclusions;

	public List<AudioProfilerSegment> segments = new List<AudioProfilerSegment>();

	internal AudioProfilerManifest POINAMEMHCJ(long IKNHCBANBBN, DateTimeOffset NPCCFMGCDCI)
	{
		AudioProfilerManifest audioProfilerManifest = (AudioProfilerManifest)MemberwiseClone();
		audioProfilerManifest.previousSessionId = sessionId;
		audioProfilerManifest.sessionId = Guid.NewGuid().ToString("N");
		audioProfilerManifest.partNumber = checked(partNumber.Value + 1);
		audioProfilerManifest.partStartUs = IKNHCBANBBN;
		audioProfilerManifest.PDOIEGMCDJL(NPCCFMGCDCI);
		audioProfilerManifest.endedUtc = null;
		audioProfilerManifest.closed = (audioProfilerManifest.partial = false);
		audioProfilerManifest.fault = null;
		audioProfilerManifest.continuation = null;
		audioProfilerManifest.continuationLimited = null;
		audioProfilerManifest.cueSheetFirst = null;
		audioProfilerManifest.overviewBuckets = null;
		audioProfilerManifest.firstClock = (audioProfilerManifest.lastClock = null);
		audioProfilerManifest.bytes = (audioProfilerManifest.committedSequence = (audioProfilerManifest.liveUs = (audioProfilerManifest.droppedEvents = 0L)));
		audioProfilerManifest.committedUs = IKNHCBANBBN;
		audioProfilerManifest.segments = new List<AudioProfilerSegment>();
		return audioProfilerManifest;
	}

	internal void PDOIEGMCDJL(DateTimeOffset NPCCFMGCDCI)
	{
		startedUtc = NPCCFMGCDCI.UtcDateTime.ToString("o", CultureInfo.InvariantCulture);
		startUtcOffsetMinutes = (int)NPCCFMGCDCI.Offset.TotalMinutes;
	}
}
