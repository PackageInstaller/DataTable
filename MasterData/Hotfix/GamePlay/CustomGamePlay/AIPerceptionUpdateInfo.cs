using CSnap.Math;

namespace CustomGamePlay;

public struct AIPerceptionUpdateInfo
{
	public FAISenseSourceId SourceId { get; set; }

	public AIStimulus Stimulus { get; set; }

	public float ThreatValue
	{
		get
		{
			return Stimulus.ThreatValue;
		}
		set
		{
			Stimulus.SetThreatValue(value);
		}
	}

	public float3 LastSenseLocation => Stimulus.StimulusLocation;

	public AIPerceptionUpdateInfo(FAISenseSourceId inSourceId, AIStimulus inStimulus)
	{
		SourceId = inSourceId;
		Stimulus = inStimulus;
	}
}
