using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AIPerceptionInfo : IResetable
{
	public List<AIStimulus> SenseLastSensedStimuli;

	public NamedIDUint<AISenseIDCounter> DominantSense;

	public FAISenseSourceId SourceId { get; private set; }

	public bool IsHostile { get; set; }

	public void Reset()
	{
		if (SenseLastSensedStimuli != null)
		{
			CollectionPool<List<AIStimulus>, AIStimulus>.Release(SenseLastSensedStimuli);
		}
		SourceId = FAISenseSourceId.InvalidSource;
		DominantSense = NamedIDUint<AISenseIDCounter>.GetInvalidID();
		IsHostile = false;
	}

	public void InitAIPerceptionInfo(FAISenseSourceId inSourceId)
	{
		SourceId = inSourceId;
		DominantSense = NamedIDUint<AISenseIDCounter>.GetInvalidID();
		SenseLastSensedStimuli = CollectionPool<List<AIStimulus>, AIStimulus>.Get();
		IsHostile = false;
		uint num = NamedIDUint<AISenseIDCounter>.GetSize() + 1;
		SenseLastSensedStimuli.Capacity = (int)num;
		for (int i = 0; i < num; i++)
		{
			SenseLastSensedStimuli.Add(default);
		}
	}

	public bool HasAnyKnownStimulus()
	{
		if (SenseLastSensedStimuli.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < SenseLastSensedStimuli.Count; i++)
		{
			if (SenseLastSensedStimuli[i].ActiveAndSuccessfullySensed)
			{
				return true;
			}
		}
		return false;
	}
}
