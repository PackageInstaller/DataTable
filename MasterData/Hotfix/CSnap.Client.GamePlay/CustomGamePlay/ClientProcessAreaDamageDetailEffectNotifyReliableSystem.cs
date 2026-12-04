using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public class ClientProcessAreaDamageDetailEffectNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<AreaDamageDetailEffectNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(AreaDamageDetailEffectNotifyReliable _msg)
	{
		World world = GetWorld();
		int configID = _msg.ConfigID;
		Tables tables = world?.GetService<IPbConfigService>(EServiceType.PbConfig)?.GetTables();
		if (tables == null)
		{
			return true;
		}
		if (!tables.TbSkillDamageCfg.DataMap.TryGetValue(configID, out var value))
		{
			return true;
		}
		HandleSpawnSpawnEffect(value, _msg.OwnerEntityId, _msg.SpawnHitEffect.Scale, _msg.WorldPosition);
		for (int i = 0; i < _msg.HitEffects.Count; i++)
		{
			HandleHitEffect(value, _msg.HitEffects.get_Item(i));
		}
		HandleAudioEffect(value, _msg.WorldPosition);
		HandleCameraShake(value, _msg.WorldPosition);
		return true;
	}

	private void HandleSpawnSpawnEffect(SkillDamageCfg config, uint OwnerEntityId, float3 scale, float3 WorldPosition)
	{
		if (config.EffectIndex != 0)
		{
			VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
			oneObject.VFXTypeId = 0u;
			oneObject.VFXIndexId = config.EffectIndex;
			oneObject.Position = WorldPosition;
			oneObject.Rotation = quaternion.identity;
			oneObject.ReceiverEntityId = OwnerEntityId;
			oneObject.SpawnerEntityId = OwnerEntityId;
			oneObject.Scale = scale;
			oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
			{
				Source = EVFXSpawnSource.AreaDamageDetail,
				HintID = config.Id
			};
			VFXUtils.SpawnAsyncVFX(GetWorld(), oneObject);
		}
	}

	private void HandleHitEffect(SkillDamageCfg config, AreaDamageDetailHitEffectParam hitEffectParam)
	{
		if (hitEffectParam.EffectIndex == 0)
		{
			return;
		}
		World world = GetWorld();
		Entity entity = world.GetEntity(hitEffectParam.TargetEntityId);
		if (entity != null && PawnUtil.ShouldPlayEffect(world, entity))
		{
			IBasePawnActor entityActor = world.GetEntityActor<IBasePawnActor>(entity);
			if (entityActor != null)
			{
				string socketNameByIndex = GamePlayStaticUtils.GetSocketNameByIndex(world, hitEffectParam.SocketNameIndex);
				VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
				oneObject.Position = float3.zero;
				oneObject.Rotation = quaternion.identity;
				oneObject.ReceiverEntityId = hitEffectParam.TargetEntityId;
				oneObject.SpawnerEntityId = hitEffectParam.TargetEntityId;
				oneObject.Scale = hitEffectParam.Scale;
				oneObject.VFXTypeId = 0u;
				oneObject.VFXIndexId = hitEffectParam.EffectIndex;
				oneObject.DebugInfo = new VFXBaseSpawnDebugInfo
				{
					Source = EVFXSpawnSource.AreaDamageDetail,
					HintID = config.Id
				};
				oneObject.SocketName = socketNameByIndex;
				entityActor.AttachEffectTo(oneObject);
			}
		}
	}

	private void HandleAudioEffect(SkillDamageCfg config, float3 WorldPosition)
	{
		if (!string.IsNullOrEmpty(config.SoundEffectFadein))
		{
			AudioUtil.PostEvent(GetWorld(), config.SoundEffectFadein, WorldPosition);
		}
	}

	private void HandleCameraShake(SkillDamageCfg config, float3 WorldPosition)
	{
		Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
		if (((entity != null) ? entity.GetComponent<BaseCombatActorComponent>() : null) != null)
		{
			string createCameraShake = config.CreateCameraShake;
			float3 logicPos = entity.GetComponent<BaseCombatActorComponent>().BaseCombatActor.GetLogicPos();
			if (!string.IsNullOrEmpty(createCameraShake))
			{
				float num = math.distance(logicPos, WorldPosition) * ((float)config.ShakeScale / 1000f);
				num = Mathf.Clamp(1f - num, 0f, 1f);
				CameraUtil.AddCameraEffect(entity, createCameraShake, num);
			}
		}
	}
}
