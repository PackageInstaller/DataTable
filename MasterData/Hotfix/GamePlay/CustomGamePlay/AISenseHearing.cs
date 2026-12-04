using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public sealed class AISenseHearing : AISense
{
	public struct AIHearingDigestedProperties(ref AISenseHearingConfig hearingConfig)
	{
		public readonly float HearingRangeSq = hearingConfig.HearingRange * hearingConfig.HearingRange;

		public readonly float LoseHearingRangeSq = hearingConfig.LoseHearingRange * hearingConfig.LoseHearingRange;

		public readonly int AffiliationFlags = hearingConfig.DetectionByAffiliation.GetAsFlags();

		public readonly bool UseLoseHearing = hearingConfig.UseLoseHearing;
	}

	protected List<AINoiseEvent> noiseEvents = new List<AINoiseEvent>();

	public float SpeedOfSoundSq = 115600f;

	protected Dictionary<uint, AIHearingDigestedProperties> DigestedPropertyContainer = new Dictionary<uint, AIHearingDigestedProperties>();

	public override PerceptionSourceType SourceType { get; protected set; } = PerceptionSourceType.kSenseHearing;

	public override void DrawDebugForPerceptionListener(uint listenerID)
	{
		if (AIPerceptionUtility.GetData(AttachedWorld).ListenerContainer.TryGetValue(listenerID, out var _))
		{
			Entity entity = AttachedWorld.GetEntity(listenerID);
			AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
			AISenseHearingConfig aISenseHearingConfig = (AISenseHearingConfig)GetSenseConfig(component, SourceType);
			AIPerceptionUtility.GetLocationAndRotation(AttachedWorld, entity, out var _, out var location, out var direction);
			AIDebugger.DrawCircle(location, location, direction, aISenseHearingConfig.HearingRange, 0.1f);
		}
	}

	public override void Clear()
	{
		DigestedPropertyContainer.Clear();
		noiseEvents.Clear();
		base.Clear();
	}

	public void RegisterEvent(AINoiseEvent noiseEvent)
	{
		noiseEvents.Add(noiseEvent);
		RequestImmediateUpdate();
	}

	public void RegisterEventBatch(List<AINoiseEvent> inNoiseEvents)
	{
		noiseEvents.AddRange(inNoiseEvents);
		RequestImmediateUpdate();
	}

	public static void ReportNoiseEvent(World world, uint instigatorEntityId, float3 inNoiseLocation, uint reportEntityId = 0u, float inLoudness = 1f, float inMaxRange = 0f, bool forceIgnoreHearRange = false, string inOptionalTag = "", int hearFlags = 0, float addDelay = 0f)
	{
		AINoiseEvent noiseEvent = new AINoiseEvent(world, instigatorEntityId, reportEntityId, inNoiseLocation, inLoudness, inMaxRange, forceIgnoreHearRange, inOptionalTag, hearFlags, addDelay);
		(AIPerceptionUtility.GetData(world).Senses[PerceptionSourceType.kSenseHearing] as AISenseHearing)?.RegisterEvent(noiseEvent);
	}

	public override void OnListenerAdded(uint listenerEntityId)
	{
		Entity entity = AttachedWorld.GetEntity(listenerEntityId);
		AISenseConfig senseConfig = GetSenseConfig(entity.GetComponent<AIPerceptionComponent, Game>(), SourceType);
		if (senseConfig != null)
		{
			AISenseHearingConfig hearingConfig = senseConfig as AISenseHearingConfig;
			DigestedPropertyContainer.Add(listenerEntityId, new AIHearingDigestedProperties(ref hearingConfig));
		}
	}

	public override void OnListenerRemoved(uint listenerId)
	{
		if (DigestedPropertyContainer.ContainsKey(listenerId))
		{
			DigestedPropertyContainer.Remove(listenerId);
		}
	}

	public override void OnListenerUpdate(uint listenerId)
	{
	}

	public override float OnUpdate(float deltaTime)
	{
		if (AttachedWorld == null)
		{
			return float.MaxValue;
		}
		float num = ((SpeedOfSoundSq > 0f) ? (1f / SpeedOfSoundSq) : 0f);
		foreach (KeyValuePair<uint, AIHearingDigestedProperties> item in DigestedPropertyContainer)
		{
			uint key = item.Key;
			AIHearingDigestedProperties value = item.Value;
			Entity entity = AttachedWorld.GetEntity(key);
			if (entity == null || !PawnUtil.IsAlive(entity))
			{
				continue;
			}
			foreach (AINoiseEvent noiseEvent in noiseEvents)
			{
				if (noiseEvent.InstigatorEntityId == key)
				{
					continue;
				}
				Entity entity2 = AttachedWorld.GetEntity(noiseEvent.InstigatorEntityId);
				if (entity2 == null || !PawnUtil.IsAlive(entity2))
				{
					continue;
				}
				AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
				if (AISenseAffiliationFilter.ShouldSenseTeam(AttachedWorld, component.TeamId, noiseEvent.ReportTeamId, value.AffiliationFlags) && ((noiseEvent.flags & 1) == 0 || !(component.TeamId != noiseEvent.InstigatorTeamId)))
				{
					TransformPositionComponent component2 = entity.GetComponent<TransformPositionComponent, Game>();
					float num2 = math.max(0f, noiseEvent.Loudness);
					float num3 = num2 * num2;
					float num4 = math.distance(noiseEvent.NoiseLocation, component2.LogicPosition);
					num4 *= num4;
					if ((!(num4 > value.HearingRangeSq * num3) || noiseEvent.forceIgnoreHearRange) && (!(noiseEvent.MaxRange > 0f) || !(num4 > num3 * noiseEvent.MaxRange * noiseEvent.MaxRange)))
					{
						float delay = math.sqrt(num4 * num) + noiseEvent.AddDelay;
						AIStimulus stimulus = new AIStimulus(this, num2, noiseEvent.NoiseLocation, component2.LogicPosition, AIStimulusResult.Success, 0f, closeSightTag: false, noiseEvent.flags);
						AIPerceptionUtility.RegisterDelayedStimulus(AttachedWorld, key, AttachedWorld.CommandFrameTime, delay, new FAISenseSourceId(noiseEvent.ReportEntityId), ref stimulus);
					}
				}
			}
		}
		noiseEvents.Clear();
		return float.MaxValue;
	}
}
