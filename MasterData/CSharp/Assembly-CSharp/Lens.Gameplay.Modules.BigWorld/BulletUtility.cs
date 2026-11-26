using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class BulletUtility
{
	public static List<EntityHandle> tempCollisionTargets = new List<EntityHandle>();

	public static List<string> defaultHitPoint = new List<string> { "HitPoint" };

	public static bool CheckGmBlockBulletEffect(EntityHandle bulletEntity)
	{
		if (bulletEntity == null || !bulletEntity.IsValid())
		{
			return false;
		}
		BaseData data = bulletEntity.entity.data;
		if (data.entityType == EEntityType.Bullet && data is BulletData { owner: not null } bulletData && bulletData.owner.IsValid())
		{
			data = bulletData.owner.entity.data;
		}
		switch (data.entityType)
		{
		case EEntityType.Hero:
		case EEntityType.Independent:
			return DebugCmdManager.blockHeroBulletEffect;
		case EEntityType.Monster:
			return DebugCmdManager.blockMonsterBulletEffect;
		case EEntityType.Pet:
			return DebugCmdManager.blockPetBulletEffect;
		default:
			return false;
		}
	}

	public static EntityHandle GetTargetInAttackRange(AliveData aliveData, ETargetType targetCampType, MyFloat range, List<EntityHandle> targets)
	{
		ECampTypeFilter targetCampType2 = LockUtility.GetTargetCampType(aliveData.campType, targetCampType);
		bool flag = targetCampType == ETargetType.Any;
		Vector3 position = aliveData.transform.position;
		if (aliveData.entityType == EEntityType.Bullet)
		{
			EntityHandle owner = aliveData.owner;
			if (owner != null && owner.IsValid())
			{
				position = owner.GetData<AliveData>().transform.position;
			}
		}
		MyFloat myFloat = 999;
		EntityHandle result = null;
		tempCollisionTargets.Clear();
		List<CollisionInfo> list = CollisionManager.SphereOverlap(new SphereRaycast
		{
			center = aliveData.transform.position,
			radius = range
		}, new CollisionFilter
		{
			typeFilter = -1L,
			campMask = targetCampType2
		}, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter: true);
		for (int i = 0; i < list.Count; i++)
		{
			tempCollisionTargets.Add(list.get_Item(i).entity);
		}
		for (int j = 0; j < tempCollisionTargets.Count; j++)
		{
			AliveEntity entity = tempCollisionTargets.get_Item(j).GetEntity<AliveEntity>();
			if (entity == null)
			{
				continue;
			}
			AliveData data = entity.data;
			if (entity.data.entityType != EEntityType.BreakableItem && entity.data.entityType != EEntityType.Item && entity.data.entityType != EEntityType.PuzzleItem && entity.data.entityType != EEntityType.WorldItem && data.aliveState == EEntityAliveState.Alive && data.entityId != aliveData.entityId && data.banishProperty.canBeSelected && !targets.Contains(tempCollisionTargets.get_Item(j)) && (((int)((uint)(1 << (int)data.campType) & (uint)targetCampType2) > 0) | flag))
			{
				MyFloat myFloat2 = MyVector3.Distance(entity.data.transform.position, position);
				if (myFloat2 < myFloat)
				{
					myFloat = myFloat2;
					result = tempCollisionTargets.get_Item(j);
				}
			}
		}
		return result;
	}

	public static bool CheckLayer(int configLayer, int collisionLayer)
	{
		if ((configLayer & 1) != 0 && (collisionLayer & 1) != 0)
		{
			return true;
		}
		if ((configLayer & 2) != 0 && (collisionLayer & 2) != 0)
		{
			return true;
		}
		if ((configLayer & 4) != 0 && (collisionLayer & 4) != 0)
		{
			return true;
		}
		if ((configLayer & 8) != 0 && (collisionLayer & 8) != 0)
		{
			return true;
		}
		if ((configLayer & 0x10) != 0 && (collisionLayer & 0x10) != 0)
		{
			return true;
		}
		if ((configLayer & 0x20) != 0 && (collisionLayer & 0x20) != 0)
		{
			return true;
		}
		if ((configLayer & 0x40) != 0 && (collisionLayer & 0x40) != 0)
		{
			return true;
		}
		if ((configLayer & 0x80) != 0 && (collisionLayer & 0x80) != 0)
		{
			return true;
		}
		if ((configLayer & 0x100) != 0 && (collisionLayer & 0x100) != 0)
		{
			return true;
		}
		if ((configLayer & 0x200) != 0 && (collisionLayer & 0x200) != 0)
		{
			return true;
		}
		return false;
	}

	public static bool GetTargetPos(EntityHandle owner, out Vector3 targetPos)
	{
		targetPos = Vector3.zero;
		if (owner == null || !owner.IsValid() || owner.entity.data.lockTarget == null || !owner.entity.data.lockTarget.IsValid())
		{
			return false;
		}
		AliveEntity entity = owner.entity.data.lockTarget.GetEntity<AliveEntity>();
		TDUnit unitConfig = entity.data.unitConfig;
		if (unitConfig == null)
		{
			return false;
		}
		List<string> beHitPoint = unitConfig.GetBeHitPoint();
		if (beHitPoint == null || beHitPoint.Count == 0)
		{
			beHitPoint = defaultHitPoint;
		}
		Transform transform = entity.model.GetTransform(beHitPoint.get_Item(0))?.transform;
		if (transform != null)
		{
			targetPos = transform.position;
		}
		else
		{
			targetPos = entity.transform.position;
		}
		return true;
	}

	public static void PlayEffect(EntityHandle bulletEntity, ConfigActionPlayEffect actionPlayEffect)
	{
		if (CheckGmBlockBulletEffect(bulletEntity))
		{
			return;
		}
		int effectId = EffectManager.GetEffectId();
		using EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
		effectTransmitArgs.id = effectId;
		effectTransmitArgs.effectSourceInfo = EffectSourceInfo.Create(EffectSourceType.Bullet);
		if (actionPlayEffect.effectBindType == EEffectBindType.Local)
		{
			effectTransmitArgs.offset = actionPlayEffect.offset;
		}
		else
		{
			effectTransmitArgs.offset = bulletEntity.entity.data.transform.rotation * actionPlayEffect.offset;
		}
		if (actionPlayEffect.onGround)
		{
			float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(bulletEntity.entity.data.transform.position + bulletEntity.entity.transform.rotation * actionPlayEffect.offset + Vector3.up * 5f);
			if (positionHeightIgnoreWaterDepth > float.MinValue)
			{
				effectTransmitArgs.offset.y = positionHeightIgnoreWaterDepth - bulletEntity.entity.data.transform.position.y;
			}
		}
		effectTransmitArgs.euler = actionPlayEffect.dir;
		effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
		effectTransmitArgs.bindType = actionPlayEffect.effectBindType;
		effectTransmitArgs.duration = actionPlayEffect.duration;
		effectTransmitArgs.mediaPackName = actionPlayEffect.effectMediaPackName;
		if (!string.IsNullOrEmpty(actionPlayEffect.effectAudioPackName))
		{
			effectTransmitArgs.overrideAudio = true;
			effectTransmitArgs.audioPackName = actionPlayEffect.effectAudioPackName;
		}
		effectTransmitArgs.freezeRotX = actionPlayEffect.freezeEffectRotX;
		effectTransmitArgs.freezeRotY = actionPlayEffect.freezeEffectRotY;
		effectTransmitArgs.freezeRotZ = actionPlayEffect.freezeEffectRotZ;
		effectTransmitArgs.scale = actionPlayEffect.effectScaleOfRoot;
		effectTransmitArgs.noRemoveWithEntity = actionPlayEffect.noRemoveWithEntity;
		effectTransmitArgs.audioRemoveDelay = actionPlayEffect.audioRemoveDelay;
		effectTransmitArgs.playSpeedRatio = actionPlayEffect.playSpeedRatio;
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(effectTransmitArgs.mediaPackName);
		if (mediaPack != null && !string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
		{
			effectTransmitArgs.path = mediaPack.GetVfxPrefab(0);
			effectTransmitArgs.resourceId = effectTransmitArgs.path.GetHashCode();
			bulletEntity.entity.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
		}
		else
		{
			MJLog.LogError("[特效配置错误] 媒体包内特效为空{0}", effectTransmitArgs.mediaPackName, ELogModule.Effect);
		}
	}

	public static Matrix4x4 GetBulletShootMatrix(ConfigBulletShootDataConfig bulletShootDataConfig, EntityHandle owner, int skillId)
	{
		Vector3 pos = bulletShootDataConfig.shootOffset;
		Quaternion quaternion = Quaternion.Euler(bulletShootDataConfig.shootDir);
		if (bulletShootDataConfig.bindBone || bulletShootDataConfig.positionType == EPositionType.Self)
		{
			return Matrix4x4.TRS(pos, quaternion, Vector3.one);
		}
		RelativeTransform transform = owner.GetEntity<AliveEntity>().data.transform;
		AliveEntity aliveEntity = owner.GetEntity<AliveEntity>()?.data.lockTarget?.GetEntity<AliveEntity>();
		bool ignoreScale = bulletShootDataConfig.ignoreScale;
		TransformData value;
		if (bulletShootDataConfig.positionType == EPositionType.SkillLockTarget)
		{
			if (aliveEntity != null)
			{
				Vector3 vector = aliveEntity.transform.position + bulletShootDataConfig.shootOffset;
				pos = (ignoreScale ? (Quaternion.Inverse(transform.worldRotation) * (vector - transform.position)) : transform.InverseTransformPoint(vector));
			}
		}
		else if (bulletShootDataConfig.positionType == EPositionType.SkillTargetPosition)
		{
			SkillProperty.Skill skill = owner.GetEntity<AliveEntity>().data.skillProperty.GetSkill(skillId);
			if (skill.hasLockTarget)
			{
				Vector3 vector2 = (Vector3)skill.lockTargetPosition + Quaternion.LookRotation(skill.lockTargetForward) * bulletShootDataConfig.shootOffset;
				if (!bulletShootDataConfig.worldCenter)
				{
					pos = (ignoreScale ? (Quaternion.Inverse(transform.worldRotation) * (vector2 - transform.position)) : transform.InverseTransformPoint(vector2));
					quaternion = Quaternion.Inverse(transform.rotation) * Quaternion.LookRotation(skill.lockTargetForward) * quaternion;
				}
				else
				{
					pos = vector2;
					quaternion = Quaternion.Euler(skill.lockTargetForward) * quaternion;
				}
			}
		}
		else if (bulletShootDataConfig.positionType == EPositionType.SkillLockTargetBeHitPoint)
		{
			if (aliveEntity != null)
			{
				List<string> beHitPoint = aliveEntity.data.unitConfig.GetBeHitPoint();
				Transform transform2 = aliveEntity.model.transform;
				transform2 = ((beHitPoint != null && beHitPoint.Count != 0) ? aliveEntity.model.GetTransform(beHitPoint.get_Item(0))?.transform : aliveEntity.model.GetTransform("HitPoint"));
				Vector3 vector3 = transform2.position + bulletShootDataConfig.shootOffset;
				pos = (ignoreScale ? (Quaternion.Inverse(transform.worldRotation) * (vector3 - transform.position)) : transform.InverseTransformPoint(vector3));
			}
		}
		else if (bulletShootDataConfig.positionType == EPositionType.RecordPosition && owner.GetEntity<AliveEntity>().data.positionRecord.TryGetValue(bulletShootDataConfig.recordPositionIndex, out value))
		{
			Vector3 vector4 = value.localPosition + bulletShootDataConfig.shootOffset;
			pos = (ignoreScale ? (Quaternion.Inverse(transform.worldRotation) * (vector4 - transform.position)) : transform.InverseTransformPoint(vector4));
		}
		return Matrix4x4.TRS(pos, quaternion, Vector3.one);
	}

	public static BoxRaycast CalculateSweptBoxWithMoveAxis(BoxRaycast startBox, Vector3 targetCenter, Quaternion targetRot)
	{
		BoxRaycast result = new BoxRaycast
		{
			center = targetCenter,
			rot = targetRot,
			halfExtents = startBox.halfExtents
		};
		Vector3 vector = targetCenter - startBox.center;
		float magnitude = vector.magnitude;
		if (magnitude < 0.001f)
		{
			return result;
		}
		Vector3 normalized = (Quaternion.Inverse(targetRot) * vector).normalized;
		Vector3 vector2 = new Vector3(Mathf.Abs(normalized.x), Mathf.Abs(normalized.y), Mathf.Abs(normalized.z));
		float num = Vector3.Dot(vector2, startBox.halfExtents);
		float num2 = magnitude - 2f * num;
		if (num2 <= 0f)
		{
			return result;
		}
		result.halfExtents = startBox.halfExtents + 0.5f * num2 * vector2;
		result.center = targetCenter - vector / magnitude * (0.5f * num2);
		return result;
	}
}
