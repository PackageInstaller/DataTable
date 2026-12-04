using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class AISenseGlobalSight : AISense
{
	protected HashSet<uint> systemAllListener = new HashSet<uint>();

	public override PerceptionSourceType SourceType { get; protected set; } = PerceptionSourceType.kGlobalSenseSight;

	protected HashSet<uint> SourceContainer { get; } = new HashSet<uint>();

	public override void RegisterSource(uint inEntityId)
	{
		Entity entity = AttachedWorld.GetEntity(inEntityId);
		if (entity == null)
		{
			UnregisterSource(inEntityId);
			return;
		}
		if (!SourceContainer.Contains(inEntityId))
		{
			SourceContainer.Add(inEntityId);
		}
		float3 logicPosition = entity.GetComponent<TransformPositionComponent>().LogicPosition;
		foreach (uint item in systemAllListener)
		{
			Entity entity2 = AttachedWorld.GetEntity(item);
			if (entity2 != null)
			{
				TransformPositionComponent component = entity2.GetComponent<TransformPositionComponent, Game>();
				AIPerceptionComponent component2 = entity2.GetComponent<AIPerceptionComponent, Game>();
				AIStimulus stimulus = new AIStimulus(this, 1f, logicPosition, component.LogicPosition, AIStimulusResult.Success, 100f);
				SetStimulusThreatValue(ref stimulus);
				AIPerceptionUtility.RegisterStimulusToListener(new FAISenseSourceId(inEntityId), component2, ref stimulus);
			}
		}
	}

	public override void UnregisterSource(uint inEntityId)
	{
		if (SourceContainer.Contains(inEntityId))
		{
			SourceContainer.Remove(inEntityId);
		}
	}

	public override void OnListenerAdded(uint listenerEntityId)
	{
		Entity entity = AttachedWorld.GetEntity(listenerEntityId);
		if (entity == null)
		{
			OnListenerRemoved(listenerEntityId);
			return;
		}
		if (!systemAllListener.Contains(listenerEntityId))
		{
			systemAllListener.Add(listenerEntityId);
		}
		TransformPositionComponent component = entity.GetComponent<TransformPositionComponent, Game>();
		AIPerceptionComponent component2 = entity.GetComponent<AIPerceptionComponent, Game>();
		foreach (uint item in SourceContainer)
		{
			Entity entity2 = AttachedWorld.GetEntity(item);
			if (entity2 != null)
			{
				float3 logicPosition = entity2.GetComponent<TransformPositionComponent>().LogicPosition;
				AIStimulus stimulus = new AIStimulus(this, 100f, logicPosition, component.LogicPosition, AIStimulusResult.Success, 100f);
				SetStimulusThreatValue(ref stimulus);
				AIPerceptionUtility.RegisterStimulusToListener(new FAISenseSourceId(item), component2, ref stimulus);
			}
		}
	}

	public override void OnListenerRemoved(uint listeneEntityId)
	{
		if (systemAllListener.Contains(listeneEntityId))
		{
			systemAllListener.Remove(listeneEntityId);
		}
	}
}
