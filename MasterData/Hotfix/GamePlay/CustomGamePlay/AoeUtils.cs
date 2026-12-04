#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public static class AoeUtils
{
	public static List<FDelaySpawnAoeHandle> DelaySpawnAoeHandles = new List<FDelaySpawnAoeHandle>();

	public static void SpawnAoe(World world, AOEFromParams aoeFromParams, float delayCreateTime)
	{
		if (aoeFromParams.CreateType == AOECreateType.AreaDetailCheck)
		{
			if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbSkillDamageCfg.DataMap.ContainsKey(aoeFromParams.AOEId))
			{
				Log.Error($"[Aoe]Config is Wrong,AreaDamageDetail Don't have Aoe ID:{aoeFromParams.AOEId}");
				return;
			}
		}
		else if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap.ContainsKey(aoeFromParams.AOEId))
		{
			Log.Error($"[Aoe]Config is Wrong,Excel Don't have Aoe ID:{aoeFromParams.AOEId}");
			return;
		}
		if ((int)aoeFromParams.dynParams.RankFactorThousand == 0)
		{
			Log.Error($"[AoeUtils][exception] RankFactorThousand is 0, aoeId:{aoeFromParams.AOEId}");
		}
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			SpawnAoe_Server(world, aoeFromParams, delayCreateTime);
		}
		else if (world.IsRunningClient())
		{
			SpawnAoe_Client(world, aoeFromParams, delayCreateTime);
		}
	}

	public static void SpawnAoeWithOutAutoDetermine(World world, AOEFromParams fromParams, float delayCreateTime)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateAoeInfoReliable>.Index) is SendCreateAoeInfoReliable sendCreateAoeInfoReliable)
		{
			sendCreateAoeInfoReliable.aoeId = fromParams.AOEId;
			sendCreateAoeInfoReliable.casterId = fromParams.CasterId;
			sendCreateAoeInfoReliable.referId = fromParams.ReferId;
			sendCreateAoeInfoReliable.ownerId = fromParams.OwnerId;
			sendCreateAoeInfoReliable.BDSource = fromParams.BDSource;
			sendCreateAoeInfoReliable.forwardVector = fromParams.forwardVector;
			sendCreateAoeInfoReliable.spawnPosition = fromParams.spawnPosition;
			sendCreateAoeInfoReliable.spawnRotation = fromParams.spawnRotation;
			sendCreateAoeInfoReliable.delayCreateTime = delayCreateTime;
			sendCreateAoeInfoReliable.CreateFromType = (int)fromParams.CreateFromType;
			sendCreateAoeInfoReliable.CreateAOEType = (int)fromParams.CreateType;
			sendCreateAoeInfoReliable.AoeDynSpawnParameter = fromParams.dynParams;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateAoeInfoReliable);
		}
	}

	private static void SpawnAoe_Server(World world, AOEFromParams aoeFromParams, float delayCreateTime)
	{
		if (world.IsRunningDedicatedServer())
		{
			if (AOEDataAnalysis._AoeDataAnalysis == null)
			{
				AOEDataAnalysis._AoeDataAnalysis = new AOEDataAnalysis();
			}
			AOEDataAnalysis._AoeDataAnalysis.AddAoeAnalysis(world, aoeFromParams);
		}
		if (delayCreateTime <= 0.0001f)
		{
			AoeSpawnParameter aoeSpawnParameter = world.AcquireEntitySpawnParameters<AoeEntityFactory, AoeSpawnParameter>(0u);
			aoeSpawnParameter.SpawnPosition = aoeFromParams.spawnPosition;
			aoeSpawnParameter.SpawnRotation = aoeFromParams.spawnRotation;
			aoeSpawnParameter.CasterEntityId = aoeFromParams.CasterId;
			aoeSpawnParameter.OwnerEntityId = aoeFromParams.OwnerId;
			aoeSpawnParameter.ReferEntityId = aoeFromParams.ReferId;
			aoeSpawnParameter.BDSource = aoeFromParams.BDSource;
			aoeSpawnParameter.ForwardVector = aoeFromParams.forwardVector;
			aoeSpawnParameter.AoeId = aoeFromParams.AOEId;
			aoeSpawnParameter.AoeDynSpawnParameter = aoeFromParams.dynParams;
			if (aoeFromParams.CreateType == AOECreateType.AreaDetailCheck)
			{
				world.GetSingletonComponent<GameFaceDataComponent>()?.IAOETriggerHitDurationParams.Add(aoeFromParams);
			}
			else
			{
				world.CreateEntity<Game>(EEntityUsage.Replicated, aoeSpawnParameter);
			}
		}
		else
		{
			FDelaySpawnAoeHandle item = new FDelaySpawnAoeHandle
			{
				DelayTimeHandle = delayCreateTime,
				AoeFromParams = aoeFromParams
			};
			DelaySpawnAoeHandles.Add(item);
		}
	}

	private static void SpawnAoe_Client(World world, AOEFromParams aoeFromParams, float delayCreateTime)
	{
		if (world.GetEntity(aoeFromParams.OwnerId) != null && world.GetEntity(aoeFromParams.OwnerId).IsAutonomousEntity(world) && ReliableMsgManager.Alloc(ReliableEventIndex<SendCreateAoeInfoReliable>.Index) is SendCreateAoeInfoReliable sendCreateAoeInfoReliable)
		{
			sendCreateAoeInfoReliable.aoeId = aoeFromParams.AOEId;
			sendCreateAoeInfoReliable.casterId = aoeFromParams.CasterId;
			sendCreateAoeInfoReliable.ownerId = aoeFromParams.OwnerId;
			sendCreateAoeInfoReliable.referId = aoeFromParams.ReferId;
			sendCreateAoeInfoReliable.BDSource = aoeFromParams.BDSource;
			sendCreateAoeInfoReliable.forwardVector = aoeFromParams.forwardVector;
			sendCreateAoeInfoReliable.spawnPosition = aoeFromParams.spawnPosition;
			sendCreateAoeInfoReliable.spawnRotation = aoeFromParams.spawnRotation;
			sendCreateAoeInfoReliable.CreateFromType = (int)aoeFromParams.CreateFromType;
			sendCreateAoeInfoReliable.CreateAOEType = (int)aoeFromParams.CreateType;
			sendCreateAoeInfoReliable.delayCreateTime = delayCreateTime;
			sendCreateAoeInfoReliable.AoeDynSpawnParameter = aoeFromParams.dynParams;
			ReliableEventUtil.ClientSendReliableEvent(world, sendCreateAoeInfoReliable);
		}
	}

	public static void MarkAoeRemove(World world, uint aoeEntityID)
	{
		AoeDataInfo aoeDataInfoWithEntity = world.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(aoeEntityID);
		if (aoeDataInfoWithEntity != null)
		{
			aoeDataInfoWithEntity.bIsNeedForceRemove = true;
		}
	}

	public static AoeModel GetAoeModel_Factory(World world, int aoeID, Entity aoeEntity, AoeSpawnParameter aoeSpawnParameter)
	{
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap.ContainsKey(aoeID))
		{
			Log.Error("[Aoe]Aoe配置错误，表中没有Aoe字段ID:" + aoeID);
			return default;
		}
		Aoe aoe = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoe.DataMap[aoeID];
		AoeModel aoeModel = new AoeModel
		{
			AoeId = aoe.Id,
			AoeEffectIndex = aoe.AoeEffectIndex,
			Radius = (float)aoe.Radius / 1000f,
			LifeTime = (float)aoe.LifeTime / 1000f,
			TickTime = (float)aoe.TickTime / 1000f,
			MoveSpeed = (float)aoe.MoveSpeed / 1000f,
			bIsNeedCreateOnGround = (aoe.IsNeedCreateOnGourd != 0),
			bIsDestroyWithCaster = (aoe.DestroyWithCaster == 1),
			bIsDestroyWithOwner = (aoe.DestroyWithOwner == 1),
			bIsDestroyWhenPoiJump = (aoe.PoiNotDestory == 0),
			AoeCheckRangeFuncList = CollectionPool<List<AoeCheckRangeBehaviorBase>, AoeCheckRangeBehaviorBase>.Get(),
			AoeOnTweenFuncList = CollectionPool<List<AoeTweenBehaviorBase>, AoeTweenBehaviorBase>.Get(),
			AoeBehaviorDic = AoeBehaviorLibrary.AllocBenchMarkBehavior(),
			AoeTags = CollectionPool<List<int>, int>.Get(),
			AoeHitEffectIndex = aoe.AoeHitEffect,
			HitEffectSocketNameIndex = aoe.SocketNameIndex,
			SoundEffectFadein = aoe.SoundEffectFadein,
			SoundEffectFadeout = aoe.SoundEffectFadeout,
			SoundEffectHit = aoe.SoundEffectHit,
			SpawnNumLimit = aoe.SpawnNumLimit,
			RankFactor = new RankFactor(aoeSpawnParameter.AoeDynSpawnParameter.RankFactorThousand),
			bIsNeedSyncInRangeList = (aoe.AtmosphereEffectIndex > 0 && aoe.AtmosphereEffectEntityChooseType == 0),
			bIsNeedSyncCreateInRangeList = (aoe.AtmosphereEffectIndex > 0 && aoe.AtmosphereEffectEntityChooseType == 1)
		};
		if (aoe.AoeTagList != null)
		{
			for (int i = 0; i < aoe.AoeTagList.Count; i++)
			{
				aoeModel.AoeTags.Add(aoe.AoeTagList[i]);
			}
		}
		int behaviorGroup = aoe.BehaviorGroup;
		AddAoeBehaviorGroupToModel(world, aoeEntity, ref aoeModel, behaviorGroup, aoeSpawnParameter);
		aoeModel.isInit = true;
		return aoeModel;
	}

	public static void AddAoeBehaviorGroupToModel(World world, Entity aoeEntity, ref AoeModel aoeModel, int behaviorGroupId, AoeSpawnParameter aoeSpawnParameter)
	{
		if (!world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoeBehaviorGroupConfig.DataMap.ContainsKey(behaviorGroupId))
		{
			Log.Error("[Aoe]Aoe Don't Contains BehaviorGroupConfig on Excel:" + behaviorGroupId + " ,Please Check,AoeID:" + aoeModel.AoeId);
			return;
		}
		AoeBehaviorGroupConfig aoeBehaviorGroupConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoeBehaviorGroupConfig.Get(behaviorGroupId);
		if (aoeBehaviorGroupConfig != null)
		{
			AssembleAoeBehavior(world, aoeEntity, ref aoeModel, aoeModel.AoeCheckRangeFuncList, aoeBehaviorGroupConfig.CheckRangeList, EAoeBehaviorType.AoeCheckRange, aoeSpawnParameter);
			AssembleAoeBehavior(world, aoeEntity, ref aoeModel, aoeModel.AoeOnTweenFuncList, aoeBehaviorGroupConfig.OnAoeTweenList, EAoeBehaviorType.AoeOnTween, aoeSpawnParameter);
			AssembleAoeBenchMarkBehavior(world, aoeEntity, ref aoeModel, aoeSpawnParameter, aoeBehaviorGroupConfig);
		}
		else
		{
			Log.Error($"[Aoe]Read DataTable Wrong！Please Check aoeId:{aoeModel.AoeId}");
		}
	}

	private static void AssembleAoeBehavior<T>(World world, Entity aoeEntity, ref AoeModel aoeModel, List<T>? targetList, List<int> sourceList, EAoeBehaviorType behaviorType, AoeSpawnParameter aoeSpawnParameter) where T : AoeBehaviorBase
	{
		if (targetList == null)
		{
			return;
		}
		TbAoeBehaviorConfig tbAoeBehaviorConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoeBehaviorConfig;
		for (int i = 0; i < sourceList.Count; i++)
		{
			AoeBehaviorConfig aoeBehaviorConfig = tbAoeBehaviorConfig.Get(sourceList[i]);
			if (aoeBehaviorConfig == null)
			{
				Log.Error("[Aoe]BehaviorID：" + sourceList[i] + " Not exist in Excel,Please Check");
			}
			else if (aoeBehaviorConfig.BehaviorIndex != 0)
			{
				AoeBehaviorBase aoeBehaviorBase = SpawnNewBehaviorClassWithParamAndInit(world, aoeEntity, ref aoeModel, behaviorType, aoeSpawnParameter, aoeBehaviorConfig.BehaviorIndex, aoeBehaviorConfig.ParamA, aoeBehaviorConfig.ParamB, aoeBehaviorConfig.ParamC, aoeBehaviorConfig.ParamD);
				if (aoeBehaviorBase != null)
				{
					targetList.Add((T)aoeBehaviorBase);
				}
				else
				{
					Log.Error("[Bullet]Behavior build fail,behavior" + behaviorType.ToString() + " Index:" + aoeBehaviorConfig.BehaviorIndex);
				}
			}
		}
	}

	private static void AssembleAoeBenchMarkBehavior(World world, Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, AoeBehaviorGroupConfig behaviorGroupConfig)
	{
		TbAoeBehaviorConfig tbAoeBehaviorConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAoeBehaviorConfig;
		List<int> benchMarkBehaviorList = behaviorGroupConfig.BenchMarkBehaviorList;
		for (int i = 0; i < benchMarkBehaviorList.Count; i++)
		{
			if (tbAoeBehaviorConfig.DataMap.ContainsKey(benchMarkBehaviorList[i]))
			{
				AoeBehaviorConfig aoeBehaviorConfig = tbAoeBehaviorConfig.DataMap[benchMarkBehaviorList[i]];
				AoeBenchMarkBehavior aoeBenchMarkBehavior = SpawnNewBenchMarkBehavior((EAoeBenchMarkBehaviorType)aoeBehaviorConfig.BehaviorIndex);
				if (aoeBenchMarkBehavior != null)
				{
					EAoeBehaviorType behaviorType = (EAoeBehaviorType)aoeBehaviorConfig.BehaviorType;
					aoeBenchMarkBehavior.Init(aoeEntity, ref aoeModel, world);
					aoeBenchMarkBehavior.SetBehaviorType(behaviorType);
					aoeBenchMarkBehavior.AnalysisLogicParam(aoeEntity, ref aoeModel, aoeSpawnParameter, behaviorType, aoeBehaviorConfig.LogicParamA, aoeBehaviorConfig.LogicParamB, aoeBehaviorConfig.LogicParamC, aoeBehaviorConfig.LogicParamD);
					aoeBenchMarkBehavior.AnalysisParam(aoeEntity, ref aoeModel, aoeSpawnParameter, aoeBehaviorConfig.ParamA, aoeBehaviorConfig.ParamB, aoeBehaviorConfig.ParamC, aoeBehaviorConfig.ParamD);
					if (!aoeModel.AoeBehaviorDic.ContainsKey(behaviorType))
					{
						List<AoeBenchMarkBehavior> value = CollectionPool<List<AoeBenchMarkBehavior>, AoeBenchMarkBehavior>.Get();
						aoeModel.AoeBehaviorDic.TryAdd(behaviorType, value);
					}
					aoeModel.AoeBehaviorDic[behaviorType].Add(aoeBenchMarkBehavior);
				}
				else if (aoeBehaviorConfig.BehaviorIndex != 0)
				{
					Log.Error($"[Aoe]InitBenchMarkBehavior Failed,AoeID{aoeModel.AoeId},BehaviorIndexID{aoeBehaviorConfig.BehaviorIndex}");
				}
			}
			else
			{
				Log.Error($"[Aoe]TbAoeBehaviorConfig Don't Contains behavior {benchMarkBehaviorList[i]}");
			}
		}
	}

	private static AoeBenchMarkBehavior? SpawnNewBenchMarkBehavior(EAoeBenchMarkBehaviorType aoeBenchMarkBehaviorType)
	{
		if (AoeBehaviorLibrary.AoeBenchMarkBehaviorDic.TryGetValue(aoeBenchMarkBehaviorType, out AoeBenchMarkBehavior value))
		{
			return CommonObjectPool.Instance().GetOneObject(value.GetType()) as AoeBenchMarkBehavior;
		}
		if (aoeBenchMarkBehaviorType != EAoeBenchMarkBehaviorType.None)
		{
			Log.Error("Try to Spawn New BenchMarkBehavior Failed,Please Check:" + aoeBenchMarkBehaviorType);
		}
		return null;
	}

	private static AoeBehaviorBase? SpawnNewBehaviorClassWithParamAndInit(World world, Entity aoeEntity, ref AoeModel aoeModel, EAoeBehaviorType aoeBehaviorType, AoeSpawnParameter aoeSpawnParameter, int behaviorIndex, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		AoeBehaviorBase aoeBehaviorBase = SpawnNewBehaviorClass(aoeBehaviorType, behaviorIndex);
		if (aoeBehaviorBase != null)
		{
			aoeBehaviorBase.Init(aoeEntity, ref aoeModel, world);
			aoeBehaviorBase.AnalysisParam(aoeEntity, ref aoeModel, aoeSpawnParameter, paramA, paramB, paramC, paramD);
			return aoeBehaviorBase;
		}
		return null;
	}

	public static AoeBehaviorBase? SpawnNewBehaviorClass(EAoeBehaviorType bulletBehaviorType, int behaviorIndex)
	{
		if (AoeBehaviorLibrary.AoeBehaviorDic.ContainsKey(bulletBehaviorType) && AoeBehaviorLibrary.AoeBehaviorDic[bulletBehaviorType].ContainsKey(behaviorIndex))
		{
			return CommonObjectPool.Instance().GetOneObject(AoeBehaviorLibrary.AoeBehaviorDic[bulletBehaviorType][behaviorIndex].GetType()) as AoeBehaviorBase;
		}
		Log.Error("尝试获取行为失败，请检查，枚举:" + bulletBehaviorType.ToString() + " Index：" + behaviorIndex);
		return null;
	}

	public static bool CheckEntityAttackableToAoe(World world, Entity entity)
	{
		return ((entity == null) ? null : entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor)?.IsAttackableToAoe() ?? false;
	}

	public static bool CheckEntityBlockAoeCheck(World world, Entity entity)
	{
		return ((entity == null) ? null : entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor)?.IsBlockAoeCheck() ?? false;
	}
}
