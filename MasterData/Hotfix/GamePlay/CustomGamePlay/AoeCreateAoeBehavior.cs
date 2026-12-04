#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.CreateAoe)]
public class AoeCreateAoeBehavior : AoeBenchMarkBehavior
{
	private int aoeID;

	private int aoeNum;

	private float delayTime;

	private int targetType;

	private int spawnPositionType;

	private int spawnDirectionType;

	private float3 spawnOffset = float3.zero;

	private bool isAreaDetailCheck;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
		{
			aoeID = paramA.GetByIndex(0);
			aoeNum = paramA.GetByIndex(1);
			delayTime = (float)paramA.GetByIndex(2) * 0.001f;
			targetType = paramB.GetByIndex(0);
			spawnPositionType = paramC.GetByIndex(0);
			spawnDirectionType = paramC.GetByIndex(1);
			spawnOffset = new float3(paramC.GetByIndex(2), paramC.GetByIndex(3), paramC.GetByIndex(4)) * 0.001f;
			isAreaDetailCheck = paramD.GetByIndex(0) > 0;
		}
	}

	public override void OnReset()
	{
		aoeID = 0;
		aoeNum = 0;
		delayTime = 0f;
		targetType = 0;
		spawnPositionType = 0;
		spawnDirectionType = 0;
		spawnOffset = float3.zero;
		isAreaDetailCheck = false;
	}

	public override void DoExecute(EAoeBehaviorType executeType)
	{
		_ = OwnerWorld;
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		AoeModel modelData = singletonComponent.GetAoeModelInfoWithEntity(entity.ID);
		AoeNetDataComponent component = entity.GetComponent<AoeNetDataComponent>();
		if (aoeID == modelData.AoeId)
		{
			Log.Error($"[AoeCreateAoeBehavior][exception] repeat create self!!!! aoeId:{aoeID}");
		}
		else if (targetType == 1)
		{
			for (int i = 0; i < aoeDataInfoWithEntity.EntityInRange.Count; i++)
			{
				RealCreateAoe(OwnerWorld, aoeDataInfoWithEntity.EntityInRange[i], aoeDataInfoWithEntity.OwnerId, aoeDataInfoWithEntity.ForwardVector, component.BDSource, ref modelData);
			}
		}
		else
		{
			uint targetEntityId = ((targetType == 2) ? aoeDataInfoWithEntity.OwnerId : OwnerEntityId);
			RealCreateAoe(OwnerWorld, targetEntityId, aoeDataInfoWithEntity.OwnerId, aoeDataInfoWithEntity.ForwardVector, component.BDSource, ref modelData);
		}
	}

	private void RealCreateAoe(World world, uint targetEntityId, uint ownerId, float3 aoeForward, BDSource BDSource, ref AoeModel modelData)
	{
		Entity entity = world.GetEntity(targetEntityId);
		float3 float5 = float3.zero;
		BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent>();
		if (spawnPositionType == 0)
		{
			float5 = component.BaseCombatActor.GetLogicPos();
		}
		if (spawnPositionType == 1)
		{
			float5 = world.GetEntity(ownerId).GetComponent<PlayerAimViewComponent, Game>().AbilityTargetPosition;
		}
		float x = spawnOffset.x;
		float y = spawnOffset.y;
		float z = spawnOffset.z;
		if (spawnDirectionType == 0)
		{
			float num = 0f;
			float num2 = 360f / (float)aoeNum;
			float3 float6 = quaternion.LookRotation(aoeForward, float3.up).ToEular();
			for (int i = 0; i < aoeNum; i++)
			{
				float3 float7 = math.mul(quaternion.Euler(new float3(0f, float6.y + math.radians(num), 0f)), float3.forward);
				float3 spawnPosition = float5 + math.cross(float3.up, float7) * x + float3.up * y + float7 * z;
				FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
				{
					RankFactorThousand = modelData.RankFactor.RankFactorThousand
				};
				AOEFromParams aoeFromParams = new AOEFromParams
				{
					AOEId = aoeID,
					OwnerId = ownerId,
					BDSource = BDSource,
					CasterId = ownerId,
					ReferId = 0u,
					CreateType = (isAreaDetailCheck ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
					CreateFromType = AOECreateFromType.FromAoeCreateAoeBehavior,
					spawnPosition = spawnPosition,
					spawnRotation = quaternion.identity,
					forwardVector = float7,
					DebugIntParams1 = spawnDirectionType,
					dynParams = dynParams
				};
				EntitySpawnUtil.SpawnAoeEntity(world, aoeFromParams, delayTime);
				num += num2;
			}
		}
		else if (spawnDirectionType == 1 || spawnDirectionType == 2)
		{
			float3 float8 = float3.forward;
			if (component != null && component.BaseCombatActor != null)
			{
				float8 = component.BaseCombatActor.GetLogicForwardVector();
			}
			float3 realSpawnPosition = float5 + math.cross(float3.up, float8) * x + float3.up * y + float8 * z;
			if (spawnDirectionType == 2)
			{
				float8 *= -1f;
			}
			RealSpawnAoe(world, BDSource, aoeNum, aoeID, delayTime, ownerId, targetEntityId, isAreaDetailCheck, realSpawnPosition, float8, spawnDirectionType, ref modelData);
		}
		else if (spawnDirectionType == 3)
		{
			float3 realSpawnPosition2 = float5 + math.cross(float3.up, aoeForward) * x + float3.up * y + aoeForward * z;
			RealSpawnAoe(world, BDSource, aoeNum, aoeID, delayTime, ownerId, targetEntityId, isAreaDetailCheck, realSpawnPosition2, aoeForward, spawnDirectionType, ref modelData);
		}
	}

	private void RealSpawnAoe(World world, BDSource BDSource, int aoeNum, int aoeID, float delayTime, uint ownerId, uint referId, bool isAreaDetailCheck, float3 realSpawnPosition, float3 targetForward, int spawnDirectionType, ref AoeModel modelData)
	{
		for (int i = 0; i < aoeNum; i++)
		{
			FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
			{
				RankFactorThousand = modelData.RankFactor.RankFactorThousand
			};
			AOEFromParams aoeFromParams = new AOEFromParams
			{
				AOEId = aoeID,
				OwnerId = ownerId,
				BDSource = BDSource,
				CasterId = ownerId,
				ReferId = referId,
				CreateType = (isAreaDetailCheck ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
				CreateFromType = AOECreateFromType.FromAoeCreateAoeBehavior,
				spawnPosition = realSpawnPosition,
				spawnRotation = quaternion.identity,
				forwardVector = targetForward,
				DebugIntParams1 = spawnDirectionType,
				dynParams = dynParams
			};
			EntitySpawnUtil.SpawnAoeEntity(world, aoeFromParams, delayTime);
		}
	}
}
