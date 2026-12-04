using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public static class AIPerceptionUtility
{
	public static float ThreatDecayK = 0.6f;

	public static void ForgetSource(Entity listenerEntity, uint forgetEntityId)
	{
		if (listenerEntity != null)
		{
			listenerEntity.GetComponent<AIPerceptionComponent>()?.WaitForgetSourceIds.Add(new FAISenseSourceId(forgetEntityId));
		}
	}

	public static void ForgetSourceNow(World world, Entity listenerEntity, uint forgetEntityId)
	{
		if (listenerEntity != null)
		{
			AIPerceptionComponent component = listenerEntity.GetComponent<AIPerceptionComponent>();
			if (component != null)
			{
				ForgetSource(world, new FAISenseSourceId(forgetEntityId), component, listenerEntity.ID);
			}
		}
	}

	internal static void ForgetSource(World world, FAISenseSourceId forgetSourceId, AIPerceptionComponent perceptionComponent, uint listenerEntityId)
	{
		if (perceptionComponent.GameObjectPerceptionInfoContainer.Count > 0)
		{
			OnListenerForgetSource(world, listenerEntityId, forgetSourceId);
			perceptionComponent.GameObjectPerceptionInfoContainer.Remove(forgetSourceId);
		}
	}

	private static void OnListenerForgetSource(World world, uint listenerEntityID, FAISenseSourceId forgetSourceId)
	{
		AIPerceptionSingletonComponent singletonComponent = world.GetSingletonComponent<AIPerceptionSingletonComponent>();
		PerceptionSourceType perceptionSourceType = singletonComponent.ListenerContainer[listenerEntityID];
		foreach (KeyValuePair<PerceptionSourceType, AISense> sense in singletonComponent.Senses)
		{
			if (sense.Value.NeedsForgettingNotification && perceptionSourceType.HasFlag(sense.Key))
			{
				sense.Value.OnListenerForgetSource(listenerEntityID, forgetSourceId);
			}
		}
	}

	public static void ForgetAll(Entity listenerEntity)
	{
		if (listenerEntity == null)
		{
			return;
		}
		AIPerceptionComponent component = listenerEntity.GetComponent<AIPerceptionComponent>();
		if (component == null)
		{
			return;
		}
		foreach (AIPerceptionInfo value in component.GameObjectPerceptionInfoContainer.Values)
		{
			component.WaitForgetSourceIds.Add(value.SourceId);
		}
	}

	public static void InitAIPerceptionSenses(World world)
	{
		AIPerceptionSingletonComponent singletonComponent = world.GetSingletonComponent<AIPerceptionSingletonComponent>();
		singletonComponent.OnReset();
		singletonComponent.Senses.Add(PerceptionSourceType.kSenseDamage, new AISenseDamage());
		singletonComponent.Senses.Add(PerceptionSourceType.kSenseHearing, new AISenseHearing());
		singletonComponent.Senses.Add(PerceptionSourceType.kSenseSight, new AISenseSight());
		singletonComponent.Senses.Add(PerceptionSourceType.kGlobalSenseSight, new AISenseGlobalSight());
		foreach (KeyValuePair<PerceptionSourceType, AISense> sense in singletonComponent.Senses)
		{
			sense.Value.Init(world);
		}
		ThreatDecayK = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameConst.Get(40002).FloatData;
	}

	public static NamedIDUint<AISenseIDCounter> GetAISenseID(World world, PerceptionSourceType sourceType)
	{
		if (IsSenseInstantiate(world, sourceType, out NamedIDUint<AISenseIDCounter> AISenseID))
		{
			return AISenseID;
		}
		PerceptionSourceType[] array = new PerceptionSourceType[4]
		{
			PerceptionSourceType.kSenseDamage,
			PerceptionSourceType.kSenseHearing,
			PerceptionSourceType.kSenseSight,
			PerceptionSourceType.kGlobalSenseSight
		};
		AIPerceptionSingletonComponent singletonComponent = world.GetSingletonComponent<AIPerceptionSingletonComponent>();
		PerceptionSourceType[] array2 = array;
		foreach (PerceptionSourceType perceptionSourceType in array2)
		{
			if (sourceType.HasFlag(perceptionSourceType))
			{
				AISense aISense = CreateNewSense(perceptionSourceType);
				aISense.Init(world);
				singletonComponent.Senses.Add(perceptionSourceType, aISense);
			}
		}
		IsSenseInstantiate(world, sourceType, out NamedIDUint<AISenseIDCounter> AISenseID2);
		return AISenseID2;
	}

	private static AISense CreateNewSense(PerceptionSourceType type)
	{
		return type switch
		{
			PerceptionSourceType.kSenseDamage => (AISense)new AISenseDamage(), 
			PerceptionSourceType.kSenseHearing => new AISenseHearing(), 
			PerceptionSourceType.kSenseSight => new AISenseSight(), 
			PerceptionSourceType.kGlobalSenseSight => new AISenseGlobalSight(), 
			_ => throw new ArgumentException($"Unsupported PerceptionSourceType: {type}", "type"), 
		};
	}

	public static bool IsSenseInstantiate(World world, PerceptionSourceType sourceType, out NamedIDUint<AISenseIDCounter> AISenseID)
	{
		AISenseID = NamedIDUint<AISenseIDCounter>.GetInvalidID();
		if (GetData(world).Senses.TryGetValue(sourceType, out AISense value))
		{
			AISenseID = value.SenseID;
			return true;
		}
		return false;
	}

	public static AISenseConfig GetSenseConfig(World world, AIPerceptionComponent perceptionComponent, PerceptionSourceType source)
	{
		foreach (AISenseConfig item in perceptionComponent.SensesConfig)
		{
			if (source == item.SourceType)
			{
				return item;
			}
		}
		return null;
	}

	public static void ConfigureSense(World world, AIPerceptionComponent perceptionComponent, Entity entity, AISenseConfig senseConfig)
	{
		RegisterSenseConfig(world, entity, perceptionComponent, senseConfig);
	}

	public static void RegisterSenseConfig(World world, Entity entity, AIPerceptionComponent perceptionComponent, AISenseConfig inSenseConfig)
	{
		if (inSenseConfig != null)
		{
			AISenseConfig aISenseConfig = GetSenseConfig(world, perceptionComponent, inSenseConfig.SourceType);
			if (aISenseConfig == null)
			{
				perceptionComponent.SensesConfig.Add(inSenseConfig);
				aISenseConfig = inSenseConfig;
			}
			else
			{
				aISenseConfig.MaxAge = inSenseConfig.MaxAge;
			}
			UpdateSenseConfig(world, entity, perceptionComponent, aISenseConfig);
		}
	}

	public static void UpdateSenseConfig(World world, Entity entity, AIPerceptionComponent perceptionComponent, AISenseConfig senseConfig)
	{
		if ((entity.GetComponent<AIPerceptionListenerComponent, Game>().SourceType & senseConfig.SourceType) == senseConfig.SourceType)
		{
			perceptionComponent.MaxExpirationAge[senseConfig.SourceType] = senseConfig.MaxAge;
		}
	}

	public static void UpdateAllSenseConfig(World world, Entity entity, AIPerceptionComponent perceptionComponent)
	{
		foreach (AISenseConfig item in perceptionComponent.SensesConfig)
		{
			UpdateSenseConfig(world, entity, perceptionComponent, item);
		}
	}

	public static bool GetSourceTransform(World world, FAISenseSourceId sourceId, out float3 pos)
	{
		pos = float3.zero;
		Entity entity = world.GetEntity(sourceId.EntityId);
		if (entity == null)
		{
			return false;
		}
		if (GetData(world).AllSources.TryGetValue(sourceId.EntityId, out var _))
		{
			pos = entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
			return true;
		}
		return false;
	}

	public static bool CheckSourceValid(World world, uint entityId)
	{
		return GetData(world).AllSources.ContainsKey(entityId);
	}

	public static void RegisterStimulusToListener(FAISenseSourceId sourceId, AIPerceptionComponent perceptionComponent, ref AIStimulus stimulus)
	{
		if (!(FAISenseSourceId.InvalidSource == sourceId))
		{
			perceptionComponent.HaveStimulusToProcess = true;
			RegisterStimulus(sourceId, stimulus, perceptionComponent);
		}
	}

	public static bool GetSenseSourceLastSenseStimuli(AIPerceptionComponent perceptionComponent, FAISenseSourceId sourceID, out List<AIStimulus> outStimuli)
	{
		if (perceptionComponent.GameObjectPerceptionInfoContainer.TryGetValue(sourceID, out AIPerceptionInfo value))
		{
			outStimuli = value.SenseLastSensedStimuli;
			return true;
		}
		outStimuli = new List<AIStimulus>();
		return false;
	}

	public static bool GetSenseSourceIsHostile(AIPerceptionComponent perceptionComponent, FAISenseSourceId sourceID)
	{
		if (perceptionComponent.GameObjectPerceptionInfoContainer.TryGetValue(sourceID, out AIPerceptionInfo value) && value != null)
		{
			return value.IsHostile;
		}
		return false;
	}

	public static void GetLocationAndRotation(World world, Entity entity, out float3 originLocation, out float3 location, out float3 direction, bool addHalfHeight = true)
	{
		location = float3.zero;
		direction = float3.forward;
		originLocation = float3.zero;
		if (entity != null)
		{
			ITransformView transformView = entity.GetEntityActor<IEntityActor>() as ITransformView;
			location = transformView.GetPosition();
			if (addHalfHeight)
			{
				location += new float3(0f, AIViewUtility.GetEyeHeight(entity), 0f);
			}
			direction = transformView.GetForward();
		}
	}

	public static AIPerceptionSingletonComponent GetData(World world)
	{
		return world.GetSingletonComponent<AIPerceptionSingletonComponent>();
	}

	public static void RegisterDelayedStimulus(World world, uint inListenerEntityId, float currentTime, float delay, FAISenseSourceId instigatorSourceId, ref AIStimulus stimulus)
	{
		AIStimulusDelayed item = new AIStimulusDelayed
		{
			deliveryTime = currentTime + delay,
			listenerID = inListenerEntityId,
			instigatorId = instigatorSourceId,
			stimulus = stimulus
		};
		GetData(world).DelayedStimuli.Add(item);
	}

	public static void RegisterStimulus(FAISenseSourceId sourceId, AIStimulus stimulus, AIPerceptionComponent perceptionComponent)
	{
		if (perceptionComponent.MaxExpirationAge.TryGetValue(stimulus.SenseSourceType, out var value))
		{
			stimulus.SetExpirationAge(value);
			perceptionComponent.StimulusToProcess.Add(new AIStimulusToProcess(sourceId, ref stimulus));
		}
	}

	public static bool CheckIsTargetInSightCone(World world, float3 startLocation, float3 coneDirectionNormal, float peripheralVisionAngleCos, float coneDirectionBackwardOffset, float nearClippingRadiusSq, float farClippingRadiusSq, float3 targetLocation, int layerFlags, bool shouldCheckLineTrace = false)
	{
		return CheckIsTargetInCone(world, startLocation, coneDirectionNormal, peripheralVisionAngleCos, coneDirectionBackwardOffset, nearClippingRadiusSq, farClippingRadiusSq, targetLocation, layerFlags, shouldCheckLineTrace);
	}

	public static bool CheckIsTargetInCone(World world, float3 startLocation, float3 coneDirectionNormal, float peripheralVisionAngleCos, float coneDirectionBackwardOffset, float nearClippingRadiusSq, float farClippingRadiusSq, float3 targetLocation, int layerFlags, bool checkRayHit = false)
	{
		float3 float5 = ((math.abs(coneDirectionBackwardOffset - 0f) <= 0.0001f) ? startLocation : (startLocation - math.normalizesafe(coneDirectionNormal) * coneDirectionBackwardOffset));
		float3 x = targetLocation - float5;
		float num = math.sqrMagnitude(x);
		if (num <= farClippingRadiusSq && num >= nearClippingRadiusSq)
		{
			if (num < 1E-08f)
			{
				return true;
			}
			if (math.dot(math.normalize(x), math.normalize(coneDirectionNormal)) > peripheralVisionAngleCos)
			{
				if (checkRayHit)
				{
					ImpactInfo impactInfo = new ImpactInfo();
					if (world.GetService<IPhysicsService>(EServiceType.PhysicsService).SingleLineCheck(world, startLocation, targetLocation, layerFlags, ref impactInfo))
					{
						if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem && impactInfo.ObstacleOcclusionType == EObstacleItemOcclusionType.Transparent)
						{
							return true;
						}
						return false;
					}
					return true;
				}
				return true;
			}
		}
		return false;
	}

	public static AISenseConfig GetPerceptionSense(PerceptionSourceType PerceptionType)
	{
		return PerceptionType switch
		{
			PerceptionSourceType.kSenseDamage => (AISenseConfig)new AISenseDamageConfig(), 
			PerceptionSourceType.kSenseHearing => new AISenseHearingConfig(), 
			PerceptionSourceType.kSenseSight => new AISenseSightConfig(), 
			PerceptionSourceType.kGlobalSenseSight => new AISenseGlobalSightConfig(), 
			_ => null, 
		};
	}

	public static bool HasPerceptionSource(Entity entity)
	{
		bool flag = false;
		if (entity != null)
		{
			flag = entity.HasComponent<AIPerceptionSourceComponent, Game>();
			if (flag)
			{
				flag = entity.GetComponent<AIPerceptionSourceComponent, Game>().SourceType != PerceptionSourceType.kSenseNone;
			}
		}
		return flag;
	}

	public static bool HasSense(AIPerceptionListenerComponent listenerComponent, PerceptionSourceType sourceType)
	{
		return (listenerComponent.SourceType & sourceType) == sourceType;
	}
}
