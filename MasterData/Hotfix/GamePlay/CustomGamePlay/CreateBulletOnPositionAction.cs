using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnapCheat;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.CreateBulletOnPosition)]
public class CreateBulletOnPositionAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		World ownerWorld = OwnerWorld;
		Entity entity = ownerWorld.GetEntity(entityId);
		if (entity == null)
		{
			return;
		}
		if (ownerWorld.IsRunningDedicatedServer())
		{
			if (!entity.HasTag(35))
			{
				return;
			}
		}
		else if (!ownerWorld.GetEntity(entityId).IsAutonomousEntity(ownerWorld))
		{
			return;
		}
		int byIndex = Config.ActionParamA.GetByIndex(0);
		int byIndex2 = Config.ActionParamA.GetByIndex(1);
		bool flag = Config.ActionParamA.GetByIndex(2) == 1;
		float originValue = (float)Config.ActionParamA.GetByIndex(3) * 0.001f;
		Config.ActionParamA.GetByIndex(4);
		Config.ActionParamA.GetByIndex(5);
		Config.ActionParamA.GetByIndex(6);
		float num = (float)Config.ActionParamA.GetByIndex(7, 1000) * 0.001f;
		uint num2 = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		Config.ActionParamC.GetByIndex(0);
		bool flag2 = Config.ActionParamC.GetByIndex(0) == 1;
		Config.ActionParamC.GetByIndex(0);
		bool flag3 = Config.ActionParamC.GetByIndex(0) == 3;
		bool flag4 = Config.ActionParamC.GetByIndex(0) == 4;
		float horizontalBias = (float)Config.ActionParamC.GetByIndex(1) * 0.001f;
		float verticalBias = (float)Config.ActionParamC.GetByIndex(2) * 0.001f;
		float originValue2 = Config.ActionParamC.GetByIndex(3);
		int byIndex3 = Config.ActionParamC.GetByIndex(4);
		int byIndex4 = Config.ActionParamC.GetByIndex(5);
		float pitchAngle = (float)Config.ActionParamC.GetByIndex(6) * 1f;
		int byIndex5 = Config.ActionParamC.GetByIndex(7);
		float endBiasY = (float)Config.ActionParamD.GetByIndex(0) * 0.001f;
		GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, num2, EPropertyEnum.BulletExtraAutoAimRepeat);
		_ = 1E-05f;
		GamePlayTagContainerCfg obj = null;
		if (ownerWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbBullet.DataMap.TryGetValue(byIndex, out var value))
		{
			obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
			obj.AddTagListToContainer(ownerWorld, value.BulletTags);
		}
		byIndex2 = (int)GamePlayStaticUtils.ApplyPropertyModifier(ownerWorld, EPropertyEnum.CreateBulletActionNum, byIndex2, num2, obj);
		originValue = GamePlayStaticUtils.ApplyPropertyModifier(ownerWorld, EPropertyEnum.CreateBulletActionRate, originValue, num2, obj);
		originValue2 = GamePlayStaticUtils.ApplyPropertyModifier(ownerWorld, EPropertyEnum.CreateBulletActionRandomAngle, originValue2, num2, obj);
		if (obj != null)
		{
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		Entity entity2 = ownerWorld.GetEntity(num2);
		float3 spawnPosition = float3.zero;
		BaseCombatActorComponent component = entity2.GetComponent<BaseCombatActorComponent, Game>();
		float3 pos;
		quaternion rot;
		if (byIndex4 == 0 && component != null && component.BaseCombatActor != null)
		{
			spawnPosition = component.BaseCombatActor.GetLogicPos();
		}
		else if (byIndex4 == 2 && TryGetSpawnPosAndRotBySocket(ownerWorld, entity2, "Foot", out pos, out rot))
		{
			spawnPosition = pos;
		}
		int num3 = byIndex2;
		if (flag && RandomUtil.worldRandomFloat(0f, 1f) > originValue)
		{
			num3 = 1;
		}
		if (flag3)
		{
			float num4 = 0f;
			float num5 = 360f / (float)num3;
			for (int i = 0; i < num3; i++)
			{
				float3 forwardVector = (Quaternion.AngleAxis(num4, Vector3.up) * Vector3.forward).ToFloat3();
				FBulletDynamicParam dynamicParam = new FBulletDynamicParam
				{
					BDSource = executeParam.BDSource,
					RankFactorThousand = executeParam.RankFactor.RankFactorThousand
				};
				BulletFromParams bulletFromParams = new BulletFromParams
				{
					spawnPosition = spawnPosition,
					spawnRotation = float3.zero,
					forwardVector = forwardVector,
					casterId = entityId,
					ownerId = entityId,
					bulletId = byIndex,
					bIsClientEntity = true,
					dynamicParam = dynamicParam
				};
				Entity entity3 = EntitySpawnUtil.SpawnBulletEntity(ownerWorld, bulletFromParams);
				if (entity3 != null)
				{
					BulletModelDataComponent component2 = entity3.GetComponent<BulletModelDataComponent, Game>();
					if (component2 != null)
					{
						ref ObscuredFloat baseDamage = ref component2.Model.BaseDamage;
						baseDamage = (float)baseDamage * num;
						component2.Model.BDSource = executeParam.BDSource;
					}
				}
				num4 += num5;
			}
		}
		else if (flag2 | flag4)
		{
			SpawnBullet(ownerWorld, byIndex, entity2, entityId, originValue2, num3, horizontalBias, verticalBias, byIndex3, num, pitchAngle, byIndex4, ref executeParam, flag4, byIndex5, endBiasY, "Foot", Config);
		}
	}

	private void SpawnBullet(World world, int bulletID, Entity targetEntity, uint entityId, float angleBias, int realBulletNum, float horizontalBias, float verticalBias, int isRandomAngle, float DamageRatio, float PitchAngle, int spawnPositionType, ref FSkillActionExecuteParam executeParam, bool IsUseTargetFilter, int targetFilterId, float EndBiasY, string socketName, SkillActionConfig Config)
	{
		WeaponUtil.GetFireSocketTransformInfo(OwnerWorld, targetEntity.ID, out var pos, out var forward, out var up, out var endPos);
		float3 float5 = forward;
		if (IsUseTargetFilter && targetFilterId != 0)
		{
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, entityId, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, targetFilterId, targetFilterContext, list);
			if (list.Count > 0 && list[0] != null)
			{
				CombatActor combatActor = list[0].GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
				if (combatActor != null)
				{
					endPos = combatActor.GetLogicPos();
					forward = math.normalizesafe(endPos - pos, float3.forward);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		switch (spawnPositionType)
		{
		case 0:
		{
			CombatActor combatActor2 = targetEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
			if (combatActor2 != null)
			{
				pos = combatActor2.GetLogicPos();
				forward = combatActor2.GetLogicForwardVector();
				up = combatActor2.GetLogicUpVector();
			}
			break;
		}
		case 2:
		{
			if (TryGetSpawnPosAndRotBySocket(world, targetEntity, socketName, out var pos2, out var rot))
			{
				pos = pos2;
				forward = math.mul(rot, new float3(0f, 0f, 1f));
				up = math.mul(rot, new float3(0f, 1f, 0f));
			}
			break;
		}
		}
		float3 float6 = math.cross(up, forward);
		float num = (float)Config.ActionParamD.GetByIndex(1) * 0.001f;
		float num2 = (float)Config.ActionParamD.GetByIndex(2) * 0.001f;
		float num3 = (float)Config.ActionParamD.GetByIndex(3) * 0.001f;
		pos += float6 * num + up * num2 + forward * num3;
		if (EndBiasY > 0.001f)
		{
			endPos.y += EndBiasY;
		}
		float5 = math.normalizesafe(endPos - pos, float3.forward);
		int num4 = 1;
		int num5 = 1;
		int num6 = 0;
		float num7 = ((realBulletNum > 1) ? (-2f * angleBias / (float)(realBulletNum - 1)) : 0f);
		float3 spawnRotation = MathExtendUtils.GetNormalizeEulerAngle(quaternion.LookRotation(float5, up)) * 57.29578f;
		spawnRotation.x -= PitchAngle;
		float5 = math.mul(quaternion.Euler(math.radians(spawnRotation.x), math.radians(spawnRotation.y), math.radians(spawnRotation.z)), new float3(0f, 0f, 1f));
		for (int i = 0; i < realBulletNum; i++)
		{
			float3 float7 = pos;
			float3 float8 = num5 * float6 * num4 * horizontalBias;
			float3 float9 = num5 * up * num4 * verticalBias;
			float3 spawnPosition = float7 + float8 + float9;
			float3 forwardVector = float5;
			if (angleBias != 0f)
			{
				forwardVector = ((isRandomAngle <= 0) ? math.mul(quaternion.AxisAngle(up, math.radians(angleBias + num7 * (float)i)), float5) : MathExtendUtils.RandomUnitVectorInConeInDegrees(float5, angleBias));
			}
			FBulletDynamicParam dynamicParam = new FBulletDynamicParam
			{
				EndPosition = endPos,
				BDSource = executeParam.BDSource,
				RankFactorThousand = executeParam.RankFactor.RankFactorThousand
			};
			BulletFromParams bulletFromParams = new BulletFromParams
			{
				spawnPosition = spawnPosition,
				spawnRotation = spawnRotation,
				forwardVector = forwardVector,
				casterId = entityId,
				ownerId = entityId,
				bulletId = bulletID,
				dynamicParam = dynamicParam,
				bIsClientEntity = true
			};
			Entity entity = EntitySpawnUtil.SpawnBulletEntity(world, bulletFromParams);
			if (entity != null)
			{
				BulletModelDataComponent component = entity.GetComponent<BulletModelDataComponent, Game>();
				if (component != null)
				{
					ref ObscuredFloat baseDamage = ref component.Model.BaseDamage;
					baseDamage = (float)baseDamage * DamageRatio;
					component.Model.BDSource = executeParam.BDSource;
				}
			}
			num6++;
			if (num6 >= 2)
			{
				num5++;
				num6 = 0;
			}
			num4 *= -1;
		}
	}

	private bool TryGetSpawnPosAndRotBySocket(World world, Entity targetEntity, string socketName, out float3 pos, out quaternion rot)
	{
		pos = float3.zero;
		rot = quaternion.identity;
		if (world.IsRunningClient())
		{
			if (!string.IsNullOrEmpty(socketName) && targetEntity.GetEntityActor<IEntityActor>() is ISocketActor socketActor)
			{
				socketActor.TryGetSocketPosition(socketName, out pos);
				socketActor.TryGetSocketRotation(socketName, out rot);
				return true;
			}
		}
		else
		{
			CombatActor combatActor = targetEntity.GetComponent<BaseCombatActorComponent, Game>()?.BaseCombatActor;
			if (combatActor != null)
			{
				pos = combatActor.GetLogicPos();
				float3 logicForwardVector = combatActor.GetLogicForwardVector();
				rot = quaternion.LookRotationSafe(logicForwardVector, float3.up);
				return true;
			}
		}
		return false;
	}
}
