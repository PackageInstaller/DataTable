using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
[Singleton]
public class AIPerceptionSingletonComponent : BaseComponent
{
	public Dictionary<uint, PerceptionSourceType> AllSources = new Dictionary<uint, PerceptionSourceType>();

	public Dictionary<uint, uint> SenseReplaceContainer = new Dictionary<uint, uint>();

	public Dictionary<uint, PerceptionSourceType> ListenerContainer { get; protected set; } = new Dictionary<uint, PerceptionSourceType>();

	public Dictionary<PerceptionSourceType, AISense> Senses { get; set; } = new Dictionary<PerceptionSourceType, AISense>();

	public List<AIStimulusDelayed> DelayedStimuli { get; set; } = new List<AIStimulusDelayed>();

	public float NextStimulusTickTime { get; set; }

	public float StimulusTickInterval { get; set; } = 1f / 3f;

	public void ReplaceSourceSense(uint originalId, uint targetId)
	{
		if (SenseReplaceContainer.ContainsKey(originalId))
		{
			SenseReplaceContainer[originalId] = targetId;
		}
		else
		{
			SenseReplaceContainer.Add(originalId, targetId);
		}
	}

	public override void OnReset()
	{
		NextStimulusTickTime = 0f;
		AllSources.Clear();
		Senses.Clear();
		DelayedStimuli.Clear();
		ListenerContainer.Clear();
		SenseReplaceContainer.Clear();
	}
}
