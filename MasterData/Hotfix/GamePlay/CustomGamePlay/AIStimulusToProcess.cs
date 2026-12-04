namespace CustomGamePlay;

public struct AIStimulusToProcess
{
	public AIStimulus Stimulus { get; set; }

	public FAISenseSourceId SourceID { get; set; }

	public AIStimulusToProcess(FAISenseSourceId inSourceId, ref AIStimulus inStimulus)
	{
		Stimulus = inStimulus;
		SourceID = inSourceId;
	}
}
