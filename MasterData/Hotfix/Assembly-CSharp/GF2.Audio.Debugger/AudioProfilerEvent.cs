using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;

namespace GF2.Audio.Debugger;

[Serializable]
public sealed class AudioProfilerEvent
{
	[JsonProperty(Required = Required.Always)]
	public int schemaVersion = 1;

	[JsonProperty(Required = Required.Always)]
	public string sessionId;

	public string carriedFromSessionId;

	[JsonProperty(Required = Required.Always)]
	public long sequence;

	public long monotonicUs;

	public long utcTicks;

	public int utcOffsetMinutes;

	public int frame = -1;

	public int thread;

	[JsonProperty(Required = Required.Always)]
	public string kind;

	public string stage;

	public string result;

	public string reason;

	public string evidence = "RecordedOperation";

	public string availability;

	public string detail;

	public long requestId;

	public long originId;

	public long attemptId;

	public long operationId;

	public long parentOperationId;

	public long playbackSerial;

	public uint rawPlaybackId;

	public long actorId;

	public long ownerId;

	public long sourceId;

	public long playerId;

	public long contextId;

	public long audioEpochId;

	public long stackId;

	public int audioId;

	public string scope;

	public string path;

	public string cueSheet;

	public string cue;

	public string audioType;

	public long[] related;

	public long[] stateSequences;

	public Dictionary<string, string> values;

	public AudioProfilerParameterBatch parameterBatch;

	internal int NNPHANMOKMK()
	{
		long num = 768 + ((related == null) ? 0 : ((long)related.Length * 16L)) + ((stateSequences == null) ? 0 : (32 + (long)stateSequences.Length * 8L));
		num += NIFBJLPFKLC(sessionId) + NIFBJLPFKLC(kind) + NIFBJLPFKLC(stage) + NIFBJLPFKLC(result);
		num += NIFBJLPFKLC(reason) + NIFBJLPFKLC(evidence) + NIFBJLPFKLC(availability) + NIFBJLPFKLC(detail);
		num += NIFBJLPFKLC(scope) + NIFBJLPFKLC(path) + NIFBJLPFKLC(cueSheet) + NIFBJLPFKLC(cue) + NIFBJLPFKLC(audioType);
		if (values != null)
		{
			foreach (KeyValuePair<string, string> value in values)
			{
				num += 96 + NIFBJLPFKLC(value.Key) + NIFBJLPFKLC(value.Value);
			}
		}
		if (parameterBatch != null)
		{
			num += parameterBatch.NNPHANMOKMK();
		}
		return (int)Math.Min(2147483647L, num);
	}

	private static long NIFBJLPFKLC(string IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH != null)
		{
			return 32 + (long)IMBDBDFDNLH.Length * 6L;
		}
		return 0L;
	}

	internal AudioProfilerEvent KHAEHALNBEA(string IHCHOJFOAAJ)
	{
		AudioProfilerEvent audioProfilerEvent = (AudioProfilerEvent)MemberwiseClone();
		audioProfilerEvent.carriedFromSessionId = sessionId;
		audioProfilerEvent.sessionId = IHCHOJFOAAJ;
		return audioProfilerEvent;
	}

	internal AudioProfilerEvent EILPDOLCJPH(int CCFNJIAIHMB, long LAPECPONGPF, long NHLLDNKMFMG)
	{
		AudioProfilerEvent audioProfilerEvent = (AudioProfilerEvent)MemberwiseClone();
		audioProfilerEvent.sequence = 0L;
		audioProfilerEvent.monotonicUs = NHLLDNKMFMG;
		audioProfilerEvent.utcTicks = 0L;
		audioProfilerEvent.frame = -1;
		audioProfilerEvent.thread = 0;
		audioProfilerEvent.values = ((values == null) ? new Dictionary<string, string>() : new Dictionary<string, string>(values));
		audioProfilerEvent.values.set_Item("repeatCount", CCFNJIAIHMB.ToString(CultureInfo.InvariantCulture));
		audioProfilerEvent.values.set_Item("firstUs", LAPECPONGPF.ToString(CultureInfo.InvariantCulture));
		audioProfilerEvent.values.set_Item("lastUs", NHLLDNKMFMG.ToString(CultureInfo.InvariantCulture));
		return audioProfilerEvent;
	}

	internal bool JBNAKDPJGAK()
	{
		switch (kind)
		{
		case "RequestStarted":
		case "RequestResult":
		case "StageStarted":
		case "Decision":
		case "SubmissionFailed":
		case "Submitted":
		case "Observation":
		case "Control":
		case "ScopeMismatch":
		case "Marker":
		case "Gap":
		case "ObservationBoundary":
		case "SessionEnding":
			return true;
		case "OperationEnd":
			return result == "NoTarget";
		default:
			return false;
		}
	}

	internal AudioProfilerEvent ILLDDFGNKKC()
	{
		AudioProfilerEvent audioProfilerEvent = (AudioProfilerEvent)MemberwiseClone();
		audioProfilerEvent.parameterBatch = null;
		audioProfilerEvent.scope = null;
		audioProfilerEvent.frame = (audioProfilerEvent.thread = 0);
		audioProfilerEvent.rawPlaybackId = 0u;
		if (kind != "ObjectDefined" && kind != "SdkError" && kind != "Gap" && kind != "Marker")
		{
			audioProfilerEvent.detail = null;
		}
		if (kind != "ObjectDefined" && !JBNAKDPJGAK())
		{
			audioProfilerEvent.path = (audioProfilerEvent.audioType = (audioProfilerEvent.availability = (audioProfilerEvent.evidence = null)));
		}
		if (kind != "Gap" && kind != "Marker" && !DNPEAKBCMIP.COBLLEIEGND(this))
		{
			audioProfilerEvent.values = ((kind == "Observation" && values != null && values.TryGetValue("paused", out var value)) ? new Dictionary<string, string> { { "paused", value } } : null);
		}
		return audioProfilerEvent;
	}

	internal AudioProfilerEvent OLCLBKFKHEN(string IHCHOJFOAAJ)
	{
		if (sessionId == IHCHOJFOAAJ)
		{
			return this;
		}
		AudioProfilerEvent audioProfilerEvent = (AudioProfilerEvent)MemberwiseClone();
		audioProfilerEvent.sessionId = IHCHOJFOAAJ;
		return audioProfilerEvent;
	}
}
