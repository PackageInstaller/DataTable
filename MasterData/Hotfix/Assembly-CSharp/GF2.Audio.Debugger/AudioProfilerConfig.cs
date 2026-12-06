using System;

namespace GF2.Audio.Debugger;

[Serializable]
public sealed class AudioProfilerConfig
{
	public int maxPendingEvents = 8192;

	public int maxPendingBytes = 8388608;

	public int maxDefinitions = 4096;

	public int maxDefinitionBytes = 4194304;

	public int maxPlaybacks = 4096;

	public int maxStackBytes = 65536;

	public int maxLiveEvents = 8192;

	public int maxLiveBytes = 16777216;

	public int segmentBytes = 16777216;

	public long sessionBytes = 1073741824L;

	public long partBytes = 134217728L;

	public long partDurationUs = 1800000000L;

	public long recordingRetainedBytes = 536870912L;

	public long retainedBytes = 4294967296L;

	public long minimumFreeBytes = 536870912L;

	public int retainedDays = 14;

	public int flushMilliseconds = 1000;

	public int queriesPerFrame = 64;

	public double observationSeconds = 0.1;

	public string capturePolicy;
}
