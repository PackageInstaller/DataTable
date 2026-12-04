using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.CreateAoeOnPosition)]
public class CreateAoeOnPositionAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		int byIndex2 = Config.ActionParamA.GetByIndex(1);
		float delayTime = (float)Config.ActionParamA.GetByIndex(2) * 0.001f;
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		int byIndex3 = Config.ActionParamC.GetByIndex(0);
		int byIndex4 = Config.ActionParamC.GetByIndex(1);
		bool isAreaDetailCheck = Config.ActionParamD.GetByIndex(0) != 0;
		World ownerWorld = OwnerWorld;
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex5 = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex5, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealCreateAoe(executeParam, ownerWorld, list[i].ID, byIndex3, byIndex4, byIndex2, byIndex, delayTime, senderId, entityId, isAreaDetailCheck, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealCreateAoe(executeParam, ownerWorld, num, byIndex3, byIndex4, byIndex2, byIndex, delayTime, senderId, entityId, isAreaDetailCheck, Config);
		}
	}

	private void RealCreateAoe(FSkillActionExecuteParam executeParam, World world, uint targetEntityId, int spawnPositionType, int spawnDirectionType, int aoeNum, int aoeID, float delayTime, uint senderEntityId, uint ownerId, bool isAreaDetailCheck, SkillActionConfig Config)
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
		float num = (float)Config.ActionParamC.GetByIndex(2) * 0.001f;
		float num2 = (float)Config.ActionParamC.GetByIndex(3) * 0.001f;
		float num3 = (float)Config.ActionParamC.GetByIndex(4) * 0.001f;
		switch (spawnDirectionType)
		{
		case 0:
		{
			float num4 = 0f;
			float num5 = 360f / (float)aoeNum;
			float3 float7 = component.BaseCombatActor.GetLogicRotation().ToEular();
			for (int i = 0; i < aoeNum; i++)
			{
				float3 float8 = math.mul(quaternion.Euler(new float3(0f, float7.y + math.radians(num4), 0f)), float3.forward);
				float3 spawnPosition = float5 + math.cross(float3.up, float8) * num + float3.up * num2 + float8 * num3;
				FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
				{
					RankFactorThousand = executeParam.RankFactor.RankFactorThousand
				};
				AOEFromParams aoeFromParams = new AOEFromParams
				{
					AOEId = aoeID,
					OwnerId = ownerId,
					BDSource = executeParam.BDSource,
					CasterId = ownerId,
					ReferId = 0u,
					CreateType = (isAreaDetailCheck ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
					CreateFromType = AOECreateFromType.FromCreateAoeOnPositionAction,
					spawnPosition = spawnPosition,
					spawnRotation = quaternion.identity,
					forwardVector = float8,
					DebugIntParams1 = spawnDirectionType,
					dynParams = dynParams
				};
				EntitySpawnUtil.SpawnAoeEntity(world, aoeFromParams, delayTime);
				num4 += num5;
			}
			break;
		}
		case 1:
		case 2:
		{
			float3 logicForwardVector = component.BaseCombatActor.GetLogicForwardVector();
			float3 realSpawnPosition2 = float5 + math.cross(float3.up, logicForwardVector) * num + float3.up * num2 + logicForwardVector * num3;
			if (spawnDirectionType == 2)
			{
				logicForwardVector *= -1f;
			}
			RealSpawnAoe(world, executeParam, aoeNum, aoeID, delayTime, ownerId, targetEntityId, isAreaDetailCheck, realSpawnPosition2, logicForwardVector, spawnDirectionType);
			break;
		}
		case 3:
		{
			float3 float6 = math.mul(quaternion.Euler(math.radians(world.GetEntity(ownerId).GetComponent<PlayerAimViewComponent, Game>().AbilityTargetRotation)), float3.forward);
			float3 realSpawnPosition = float5 + math.cross(float3.up, float6) * num + float3.up * num2 + float6 * num3;
			RealSpawnAoe(world, executeParam, aoeNum, aoeID, delayTime, ownerId, ownerId, isAreaDetailCheck, realSpawnPosition, float6, spawnDirectionType);
			break;
		}
		}
	}

	private void RealSpawnAoe(World world, FSkillActionExecuteParam executeParam, int aoeNum, int aoeID, float delayTime, uint ownerId, uint referId, bool isAreaDetailCheck, float3 realSpawnPosition, float3 targetForward, int spawnDirectionType)
	{
		for (int i = 0; i < aoeNum; i++)
		{
			FAoeDynSpawnParameter dynParams = new FAoeDynSpawnParameter
			{
				RankFactorThousand = executeParam.RankFactor.RankFactorThousand
			};
			AOEFromParams aoeFromParams = new AOEFromParams
			{
				AOEId = aoeID,
				OwnerId = ownerId,
				BDSource = executeParam.BDSource,
				CasterId = ownerId,
				ReferId = referId,
				CreateType = (isAreaDetailCheck ? AOECreateType.AreaDetailCheck : AOECreateType.Normal),
				CreateFromType = AOECreateFromType.FromCreateAoeOnPositionAction,
				spawnPosition = realSpawnPosition,
				spawnRotation = quaternion.identity,
				forwardVector = targetForward,
				DebugIntParams1 = spawnDirectionType,
				dynParams = dynParams
			};
			EntitySpawnUtil.SpawnAoeEntity(world, aoeFromParams, delayTime);
		}
	}

	private void RealCreateAoe()
	{
	}
}
