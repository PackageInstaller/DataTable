using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletShootOwner : IShootOwner, IClass
{
	private EntityHandle m_shootOwner;

	private EntityHandle m_skillOwner;

	private Matrix4x4 m_localToWorldMatrix = Matrix4x4.identity;

	public EntityHandle ShootOwner => m_shootOwner;

	public EntityHandle SkillOwner => m_skillOwner;

	public int shootTargetEntityId { get; set; }

	public bool CanShoot
	{
		get
		{
			AliveEntity entity = m_skillOwner.GetEntity<AliveEntity>();
			if (entity != null)
			{
				return entity.data.aliveState == EEntityAliveState.Alive;
			}
			return false;
		}
	}

	public int skillId { get; set; }

	public int skillIndex { get; set; }

	public Vector3 skillTargetPosition { get; set; }

	public Quaternion skillTargetRotation { get; set; }

	public int damageEffectId { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public Matrix4x4 GetShootMatrix4x4()
	{
		AliveEntity entity = m_shootOwner.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid())
		{
			return Matrix4x4.identity;
		}
		RelativeTransform transform = entity.data.transform;
		return Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
	}

	public Matrix4x4 GetShotPointMatrix4x4(ConfigBulletShootDataConfig bulletShootDataConfig)
	{
		if (!m_shootOwner.IsValid() || !bulletShootDataConfig.followBinePos)
		{
			return m_localToWorldMatrix;
		}
		return CalculateShotPointMatrix4x4(bulletShootDataConfig);
	}

	private Matrix4x4 CalculateShotPointMatrix4x4(ConfigBulletShootDataConfig bulletShootDataConfig, bool isInit = false)
	{
		AliveEntity entity = m_shootOwner.GetEntity<AliveEntity>();
		Matrix4x4 result = m_localToWorldMatrix;
		if (!entity.IsValid())
		{
			return result;
		}
		Matrix4x4 bulletShootMatrix = BulletUtility.GetBulletShootMatrix(bulletShootDataConfig, ShootOwner, skillId);
		RelativeTransform transform = entity.data.transform;
		bool ignoreScale = bulletShootDataConfig.ignoreScale;
		Matrix4x4 matrix4x = (ignoreScale ? Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one) : transform.localToWorldMatrix);
		if (entity is BulletEntity bulletEntity)
		{
			matrix4x = Matrix4x4.TRS(bulletEntity.data.curPos, bulletEntity.data.curRotation, Vector3.one);
		}
		if (!bulletShootDataConfig.bindBone)
		{
			result = ((!bulletShootDataConfig.worldCenter) ? (matrix4x * bulletShootMatrix) : bulletShootMatrix);
		}
		else if (entity.model != null)
		{
			if (entity.model.HasModifyPoint(bulletShootDataConfig.boneName))
			{
				Transform transformContainModifyPoint = entity.model.GetTransformContainModifyPoint(bulletShootDataConfig.boneName);
				if (transformContainModifyPoint != null)
				{
					result = ((!bulletShootDataConfig.followBindRot) ? (Matrix4x4.TRS(transformContainModifyPoint.position, transform.rotation, Vector3.one) * bulletShootMatrix) : ((ignoreScale ? Matrix4x4.TRS(transformContainModifyPoint.position, transformContainModifyPoint.rotation, Vector3.one) : transformContainModifyPoint.localToWorldMatrix) * bulletShootMatrix));
				}
			}
			else if ((Macro.OPEN_BAKE_EFFECT_BONE_OFFEST && bulletShootDataConfig.isBakeBones) & isInit)
			{
				result = ((!bulletShootDataConfig.followBindRot) ? (Matrix4x4.TRS(transform.position + transform.rotation * bulletShootDataConfig.boneOffsetPosition, transform.rotation, Vector3.one) * bulletShootMatrix) : (Matrix4x4.TRS(transform.position + transform.rotation * bulletShootDataConfig.boneOffsetPosition, transform.rotation * bulletShootDataConfig.boneOffsetRotation, Vector3.one) * bulletShootMatrix));
			}
			else
			{
				Transform transform2 = entity.model.GetTransform(bulletShootDataConfig.boneName);
				if (transform2 != null)
				{
					result = ((!bulletShootDataConfig.followBindRot) ? (Matrix4x4.TRS(transform2.position, transform.rotation, Vector3.one) * bulletShootMatrix) : ((ignoreScale ? Matrix4x4.TRS(transform2.position, transform2.rotation, Vector3.one) : transform2.localToWorldMatrix) * bulletShootMatrix));
				}
			}
		}
		Vector3 targetPos;
		if (shootTargetEntityId > 0)
		{
			EntityHandle entity2 = EntityManager.GetEntity(shootTargetEntityId);
			if (entity2.IsValid())
			{
				AliveEntity entity3 = entity2.GetEntity<AliveEntity>();
				TDUnit unitConfig = entity3.data.unitConfig;
				if (unitConfig != null)
				{
					Vector3 zero = Vector3.zero;
					List<string> list = unitConfig.GetBeHitPoint();
					if (list == null || list.Count == 0)
					{
						list = BulletUtility.defaultHitPoint;
					}
					Transform transform3 = entity3.model.GetTransform(list.get_Item(0))?.transform;
					zero = ((!(transform3 != null)) ? entity3.transform.position : transform3.position);
					Vector3 eulerAngles = Quaternion.LookRotation((zero - result.GetPosition()).normalized).eulerAngles;
					Vector3 eulerAngles2 = result.rotation.eulerAngles;
					switch (bulletShootDataConfig.lookAtType)
					{
					case EBulletShootLookAtType.XYZLookAt:
						eulerAngles2 = eulerAngles;
						result.SetTRS(result.GetPosition(), Quaternion.Euler(eulerAngles2), Vector3.one);
						break;
					case EBulletShootLookAtType.YLookAt:
						eulerAngles2.y = eulerAngles.y;
						result.SetTRS(result.GetPosition(), Quaternion.Euler(eulerAngles2), Vector3.one);
						break;
					}
				}
			}
		}
		else if (BulletUtility.GetTargetPos(m_shootOwner, out targetPos))
		{
			Vector3 eulerAngles3 = Quaternion.LookRotation((targetPos - result.GetPosition()).normalized).eulerAngles;
			Vector3 eulerAngles4 = result.rotation.eulerAngles;
			switch (bulletShootDataConfig.lookAtType)
			{
			case EBulletShootLookAtType.XYZLookAt:
				eulerAngles4 = eulerAngles3;
				result.SetTRS(result.GetPosition(), Quaternion.Euler(eulerAngles4), Vector3.one);
				break;
			case EBulletShootLookAtType.YLookAt:
				eulerAngles4.y = eulerAngles3.y;
				result.SetTRS(result.GetPosition(), Quaternion.Euler(eulerAngles4), Vector3.one);
				break;
			}
		}
		return result;
	}

	public void Init(ConfigBulletShootDataConfig bulletShootDataConfig, EntityHandle _skillOwner, EntityHandle _shootOwner)
	{
		m_shootOwner = _shootOwner;
		m_skillOwner = _skillOwner;
		m_localToWorldMatrix = CalculateShotPointMatrix4x4(bulletShootDataConfig, isInit: true);
	}

	public void OnReset()
	{
		skillTargetPosition = Vector3.zero;
		skillTargetRotation = Quaternion.identity;
		shootTargetEntityId = 0;
		damageEffectId = 0;
	}
}
