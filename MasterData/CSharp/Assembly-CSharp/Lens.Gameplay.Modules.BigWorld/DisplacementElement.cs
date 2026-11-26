using System;
using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class DisplacementElement : BaseElement
{
	private TDisplacementElementParams.EDisplacementType m_displacementType;

	private TDisplacementElementParams.EPositionType m_positionType;

	private TDisplacementElementParams.ERayCastType m_rayCastType;

	private List<CollisionInfo> m_collisionInfos;

	private TDisplacementElementParams.ELineMoveType m_moveType;

	private float m_speed;

	private ConfigMyCurve m_displacementCurve;

	private Vector3 m_lineDir;

	private bool m_isFollowTarget;

	private Vector3 m_offsetPos;

	private float m_radius;

	private Vector3 m_size;

	private Vector3 m_euler;

	private ETargetType m_targetType;

	private EEntityTypeFilter m_entityType;

	private int m_interruptPriority;

	private float m_time;

	private int m_collisionType;

	private ConfigArray<ConfigDisplacementElementKeyFrameData> m_keyFrameDatas;

	private bool m_isFollowDirection;

	private Matrix4x4 m_localToWorldMatrix = Matrix4x4.identity;

	private Matrix4x4 m_worldToLocalMatrix = Matrix4x4.identity;

	private float m_slideDisplacement;

	private bool m_useBindPoint;

	private string m_bindPoint;

	private Transform bindTrans;

	private float m_maxDistance;

	private Vector3 m_center;

	private Vector3 m_boxEuler;

	private float m_entityRadius = 1f;

	private float m_entityHalfHeight = 1f;

	private bool hadSetMoveProperty;

	private Vector3 m_startPos;

	private ConfigTDisplacementElementParams m_displacementConfig;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		TDisplacementElementParams.EDisplacementType displacementType = m_displacementType;
		if (displacementType == TDisplacementElementParams.EDisplacementType.Target || displacementType == TDisplacementElementParams.EDisplacementType.KeyFrame)
		{
			if (!IsEntityValid(p_executor.entity.data.entityType))
			{
				return false;
			}
			if (((uint)LockUtility.GetTargetCampType(p_attacker.entity.data.campType, m_targetType) & (uint)(1 << (int)p_executor.entity.data.campType)) == 0)
			{
				return false;
			}
			if (m_entityType != EEntityTypeFilter.NONE && !EntityUtility.CheckAffectedEntityType(p_executor.entity.data.entityType, m_entityType))
			{
				return false;
			}
		}
		return true;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (m_time + deltaTime > totalTime)
		{
			deltaTime = totalTime - m_time;
		}
		m_time += deltaTime;
		if (deltaTime <= 0f)
		{
			return;
		}
		if (m_displacementType == TDisplacementElementParams.EDisplacementType.Line)
		{
			if (p_executor == null || !(p_executor.entity is AliveEntity aliveEntity))
			{
				return;
			}
			float battlePropertyCurrentValue = aliveEntity.data.aliveProperty.GetBattlePropertyCurrentValue(113);
			if (KiboDuelAPI.IsInKiBoDuel() || !((float)m_interruptPriority < battlePropertyCurrentValue))
			{
				if (m_isFollowDirection)
				{
					m_lineDir = (p_executor.entity.transform.position - GetLineStartPos()).normalized;
				}
				if (m_moveType == TDisplacementElementParams.ELineMoveType.UniformMotion)
				{
					Vector3 force = m_lineDir * m_speed;
					aliveEntity.characterMovement?.AddForce(force, ForceMode.VelocityChange);
				}
				else if (m_moveType == TDisplacementElementParams.ELineMoveType.CurveMotion)
				{
					Vector3 force2 = m_lineDir * m_displacementCurve.Evaluate(m_time) * m_speed;
					aliveEntity.characterMovement?.AddForce(force2, ForceMode.VelocityChange);
				}
			}
		}
		else if (m_displacementType == TDisplacementElementParams.EDisplacementType.Target)
		{
			if (p_executor == null || p_attacker == null)
			{
				return;
			}
			if (m_isFollowTarget)
			{
				BuildRayCast();
			}
			AliveEntity entity = p_executor.GetEntity<AliveEntity>();
			if (entity == null)
			{
				return;
			}
			float battlePropertyCurrentValue2 = entity.data.aliveProperty.GetBattlePropertyCurrentValue(113);
			if (!KiboDuelAPI.IsInKiBoDuel() && (float)m_interruptPriority < battlePropertyCurrentValue2)
			{
				return;
			}
			if (m_rayCastType == TDisplacementElementParams.ERayCastType.Sphere)
			{
				if (!IsCapsuleOverLapSphere(m_center, m_radius, entity.transform.position, m_entityRadius, m_entityHalfHeight))
				{
					return;
				}
			}
			else if (!IsCapsuleOverLapBox(m_center, m_size, m_boxEuler.y * (MathF.PI / 180f), entity.transform.position, m_entityRadius, m_entityHalfHeight))
			{
				return;
			}
			Vector3 force3 = (entity.transform.position - m_center).normalized * m_speed;
			entity.characterMovement?.AddForce(force3, ForceMode.VelocityChange);
			if (!hadSetMoveProperty)
			{
				SetMoveProperty(p_executor);
				hadSetMoveProperty = true;
			}
		}
		else
		{
			if (m_displacementType != TDisplacementElementParams.EDisplacementType.KeyFrame || executor == null)
			{
				return;
			}
			if (m_isFollowTarget)
			{
				BuildRayCast();
			}
			AliveEntity entity2 = p_executor.GetEntity<AliveEntity>();
			if (entity2 == null)
			{
				return;
			}
			float battlePropertyCurrentValue3 = entity2.data.aliveProperty.GetBattlePropertyCurrentValue(113);
			if (!KiboDuelAPI.IsInKiBoDuel() && (float)m_interruptPriority < battlePropertyCurrentValue3)
			{
				return;
			}
			if (m_rayCastType == TDisplacementElementParams.ERayCastType.Sphere)
			{
				if (!IsCapsuleOverLapSphere(m_center, m_radius, entity2.transform.position, m_entityRadius, m_entityHalfHeight))
				{
					return;
				}
			}
			else if (!IsCapsuleOverLapBox(m_center, m_size, m_boxEuler.y * (MathF.PI / 180f), entity2.transform.position, m_entityRadius, m_entityHalfHeight))
			{
				return;
			}
			Vector3 zero = Vector3.zero;
			if (!hadSetMoveProperty)
			{
				Vector3 vector = entity2.transform.position - m_center;
				m_startPos = m_worldToLocalMatrix.MultiplyVector(vector);
				SetMoveProperty(p_executor, setGravity: true);
			}
			zero = ((!m_isFollowDirection) ? (m_center + m_localToWorldMatrix.MultiplyVector(GetFrameDataOffset(m_startPos, !hadSetMoveProperty))) : (m_center + p_attacker.entity.transform.localToWorldMatrix.MultiplyVector(GetFrameDataOffset(m_startPos, !hadSetMoveProperty))));
			hadSetMoveProperty = true;
			Vector3 vector2 = zero - entity2.transform.position;
			if (m_maxDistance > 0f)
			{
				vector2 = Vector3.ClampMagnitude(vector2, m_maxDistance);
			}
			Vector3 velocity = vector2 * entity2.data.timeScale / TimeManager.fixedDeltaTime;
			if (velocity.y > 0f)
			{
				entity2.characterMovement?.PauseGroundConstraint(0.03f);
			}
			entity2.Translate(velocity, TimeManager.fixedDeltaTime, accumulatedVelocity: false);
		}
	}

	public override void Execute()
	{
		m_time = 0f;
		if (m_displacementType == TDisplacementElementParams.EDisplacementType.Line)
		{
			if (p_attacker == null || p_executor == null || !IsEntityValid(p_executor.entity.data.entityType))
			{
				return;
			}
			if (p_executor.entity is AliveEntity aliveEntity)
			{
				aliveEntity.data.moveProperty.SetCantPush(_cantPush: true);
			}
			m_lineDir = (p_executor.entity.transform.position - GetLineStartPos()).normalized;
		}
		else if (m_displacementType == TDisplacementElementParams.EDisplacementType.Target)
		{
			if (p_source == null || p_attacker == null || p_executor == null)
			{
				return;
			}
			if (p_attacker.entity is AliveEntity aliveEntity2)
			{
				if (!aliveEntity2.data.moveProperty.cantPushCounter)
				{
					aliveEntity2.data.moveProperty.SetCantPush(_cantPush: true);
				}
				if (m_useBindPoint)
				{
					bindTrans = aliveEntity2.model.GetTransform(m_bindPoint);
				}
			}
			if (p_executor.entity is AliveEntity aliveEntity3)
			{
				if (aliveEntity3.characterMovement != null)
				{
					m_entityRadius = aliveEntity3.characterMovement.radius;
					m_entityHalfHeight = aliveEntity3.characterMovement.height / 2f;
				}
				else if (aliveEntity3.model is ICollider collider)
				{
					Vector3 extents = collider.GetCollider(0).bounds.extents;
					m_radius = Math.Min(extents.x, extents.z);
					m_entityHalfHeight = extents.y;
				}
			}
			BuildRayCast();
		}
		else if (m_displacementType == TDisplacementElementParams.EDisplacementType.KeyFrame)
		{
			if (p_attacker == null || p_executor == null)
			{
				return;
			}
			BuildRayCast();
		}
		base.Execute();
	}

	private void BuildRayCast()
	{
		if (m_rayCastType == TDisplacementElementParams.ERayCastType.Sphere)
		{
			BuildSphereRaycast();
		}
		else if (m_rayCastType == TDisplacementElementParams.ERayCastType.Box)
		{
			BuildBoxRaycast();
		}
	}

	private void BuildSphereRaycast()
	{
		switch (m_positionType)
		{
		case TDisplacementElementParams.EPositionType.Self:
			if (m_useBindPoint && bindTrans != null)
			{
				m_center = bindTrans.position + p_attacker.entity.transform.rotation * m_offsetPos;
				break;
			}
			m_center = p_attacker.entity.transform.position + p_attacker.entity.transform.rotation * m_offsetPos;
			m_localToWorldMatrix = p_attacker.entity.transform.localToWorldMatrix;
			m_worldToLocalMatrix = p_attacker.entity.transform.worldToLocalMatrix;
			break;
		case TDisplacementElementParams.EPositionType.SkillLockTarget:
		{
			EntityHandle entityHandle = p_attacker.entity.data.lockTarget ?? p_attacker;
			m_center = entityHandle.entity.transform.position + p_attacker.entity.transform.rotation * m_offsetPos;
			m_localToWorldMatrix = Matrix4x4.TRS(entityHandle.entity.transform.position, p_attacker.entity.transform.rotation, Vector3.one);
			m_worldToLocalMatrix = m_localToWorldMatrix.inverse;
			break;
		}
		case TDisplacementElementParams.EPositionType.SkillTargetPosition:
		{
			SkillProperty.Skill skill = (p_attacker.entity as AliveEntity).data.skillProperty.GetSkill(skillId);
			if (skill.hasLockTarget)
			{
				m_center = (Vector3)skill.lockTargetPosition + p_attacker.entity.transform.rotation * m_offsetPos;
				m_localToWorldMatrix = Matrix4x4.TRS(skill.lockTargetPosition, p_attacker.entity.transform.rotation, Vector3.one);
				m_worldToLocalMatrix = m_localToWorldMatrix.inverse;
			}
			break;
		}
		case TDisplacementElementParams.EPositionType.SkillLockTargetBeHitPoint:
		{
			Vector3 vector = Vector3.zero;
			if (EntityManager.GetPlayer(p_attacker.entity.data.playerId)?.entity?.data?.lookAtLockTarget != null)
			{
				vector = CameraManager.GetLookAtNode().transform.position;
			}
			else
			{
				AliveEntity entity = p_attacker.entity.data.lockTarget.GetEntity<AliveEntity>();
				if (entity != null)
				{
					List<string> beHitPoint = entity.data.unitConfig.GetBeHitPoint();
					vector = ((beHitPoint != null && beHitPoint.Count != 0) ? (entity.model.GetTransform(beHitPoint.get_Item(0))?.transform).position : entity.model.GetTransform("HitPoint").position);
				}
			}
			m_center = vector + p_attacker.entity.transform.rotation * m_offsetPos;
			m_localToWorldMatrix = Matrix4x4.TRS(vector, p_attacker.entity.transform.rotation, Vector3.one);
			m_worldToLocalMatrix = m_localToWorldMatrix.inverse;
			break;
		}
		default:
			m_center = p_attacker.entity.transform.position + p_attacker.entity.transform.rotation * m_offsetPos;
			m_localToWorldMatrix = p_attacker.entity.transform.localToWorldMatrix;
			m_worldToLocalMatrix = p_attacker.entity.transform.worldToLocalMatrix;
			break;
		}
	}

	private void BuildBoxRaycast()
	{
		Quaternion quaternion = Quaternion.Euler(m_euler) * p_attacker.entity.transform.rotation;
		m_boxEuler = quaternion.eulerAngles;
		switch (m_positionType)
		{
		case TDisplacementElementParams.EPositionType.Self:
			if (m_useBindPoint && bindTrans != null)
			{
				m_center = bindTrans.position + quaternion * m_offsetPos;
				break;
			}
			m_center = p_attacker.entity.transform.position + quaternion * m_offsetPos;
			m_localToWorldMatrix = p_attacker.entity.transform.localToWorldMatrix;
			m_worldToLocalMatrix = p_attacker.entity.transform.worldToLocalMatrix;
			break;
		case TDisplacementElementParams.EPositionType.SkillLockTarget:
		{
			Entity entity2 = p_attacker.entity.data.lockTarget.entity;
			m_center = entity2.transform.position + quaternion * m_offsetPos;
			m_localToWorldMatrix = Matrix4x4.TRS(entity2.transform.position, quaternion, Vector3.one);
			m_worldToLocalMatrix = m_localToWorldMatrix.inverse;
			break;
		}
		case TDisplacementElementParams.EPositionType.SkillTargetPosition:
		{
			SkillProperty.Skill skill = (p_attacker.entity as AliveEntity).data.skillProperty.GetSkill(skillId);
			if (skill.hasLockTarget)
			{
				m_center = (Vector3)skill.lockTargetPosition + quaternion * m_offsetPos;
				m_localToWorldMatrix = Matrix4x4.TRS(skill.lockTargetPosition, quaternion, Vector3.one);
				m_worldToLocalMatrix = m_localToWorldMatrix.inverse;
			}
			break;
		}
		case TDisplacementElementParams.EPositionType.SkillLockTargetBeHitPoint:
		{
			Vector3 vector = Vector3.zero;
			if (EntityManager.GetPlayer(p_attacker.entity.data.playerId).entity?.data.lookAtLockTarget != null)
			{
				vector = CameraManager.GetLookAtNode().transform.position;
			}
			else
			{
				AliveEntity entity = p_executor.entity.data.lockTarget.GetEntity<AliveEntity>();
				if (entity != null)
				{
					List<string> beHitPoint = entity.data.unitConfig.GetBeHitPoint();
					vector = ((beHitPoint != null && beHitPoint.Count != 0) ? (entity.model.GetTransform(beHitPoint.get_Item(0))?.transform).position : entity.model.GetTransform("HitPoint").position);
				}
			}
			m_center = vector + quaternion * m_offsetPos;
			m_localToWorldMatrix = Matrix4x4.TRS(vector, quaternion, Vector3.one);
			m_worldToLocalMatrix = m_localToWorldMatrix.inverse;
			break;
		}
		default:
			m_center = p_attacker.entity.transform.position + quaternion * m_offsetPos;
			m_localToWorldMatrix = p_attacker.entity.transform.localToWorldMatrix;
			m_worldToLocalMatrix = p_attacker.entity.transform.worldToLocalMatrix;
			break;
		}
	}

	private Vector3 GetLineStartPos()
	{
		if (m_positionType == TDisplacementElementParams.EPositionType.Self)
		{
			return p_creator.entity.transform.position;
		}
		if (m_positionType == TDisplacementElementParams.EPositionType.SkillLockTarget)
		{
			return p_attacker.entity.data.lockTarget.entity.data.transform.position;
		}
		if (m_positionType == TDisplacementElementParams.EPositionType.SkillTargetPosition)
		{
			SkillProperty.Skill skill = (p_attacker.entity as AliveEntity).data.skillProperty.GetSkill(skillId);
			if (skill.hasLockTarget)
			{
				return skill.lockTargetPosition;
			}
		}
		if (m_positionType == TDisplacementElementParams.EPositionType.SkillLockTargetBeHitPoint)
		{
			Vector3 result = Vector3.zero;
			if (EntityManager.GetPlayer(p_attacker.entity.data.playerId).entity?.data.lookAtLockTarget != null)
			{
				result = CameraManager.GetLookAtNode().transform.position;
			}
			else
			{
				AliveEntity entity = p_attacker.entity.data.lockTarget.GetEntity<AliveEntity>();
				if (entity != null)
				{
					List<string> beHitPoint = entity.data.unitConfig.GetBeHitPoint();
					result = ((beHitPoint != null && beHitPoint.Count != 0) ? (entity.model.GetTransform(beHitPoint.get_Item(0))?.transform).position : entity.model.GetTransform("HitPoint").position);
				}
			}
			return result;
		}
		return p_creator.entity.transform.position;
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		m_displacementConfig = param.ReadAs<ConfigTDisplacementElementParams>();
		ParseBase(m_displacementConfig, source, verifyInfo);
		ConfigTDisplacementElementParams displacementConfig = m_displacementConfig;
		isLasting = true;
		m_displacementType = displacementConfig.displacementType;
		m_positionType = displacementConfig.positionType;
		m_rayCastType = displacementConfig.rayCastType;
		m_size = displacementConfig.size;
		m_euler = displacementConfig.euler;
		m_moveType = displacementConfig.moveType;
		m_speed = displacementConfig.speed;
		m_displacementCurve = displacementConfig.displacementCurve;
		m_isFollowTarget = displacementConfig.isFollowTarget;
		m_targetType = displacementConfig.targetType;
		if (displacementConfig.entityFilterData != 0L)
		{
			m_entityType = (EEntityTypeFilter)displacementConfig.entityFilterData;
		}
		else
		{
			m_entityType = displacementConfig.entityType;
		}
		m_offsetPos = displacementConfig.offsetPos;
		m_interruptPriority = displacementConfig.interruptPriority;
		m_radius = displacementConfig.radius;
		m_useBindPoint = displacementConfig.useBindPoint;
		m_bindPoint = displacementConfig.bindPoint;
		m_keyFrameDatas = displacementConfig.KeyFrameDatas;
		m_isFollowDirection = displacementConfig.followDirection;
		m_maxDistance = displacementConfig.maxDistance;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_displacementConfig.durationTime) / 1000.ToFloat();
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		DisplacementElement obj = element as DisplacementElement;
		obj.m_displacementType = m_displacementType;
		obj.totalTime = totalTime;
		obj.m_moveType = m_moveType;
		obj.m_speed = m_speed;
		obj.m_displacementCurve = m_displacementCurve;
		obj.m_isFollowTarget = m_isFollowTarget;
		obj.m_targetType = m_targetType;
		obj.m_entityType = m_entityType;
		obj.m_interruptPriority = m_interruptPriority;
		obj.m_offsetPos = m_offsetPos;
		obj.m_radius = m_radius;
		obj.m_keyFrameDatas = m_keyFrameDatas;
		obj.m_isFollowDirection = m_isFollowDirection;
		obj.m_useBindPoint = m_useBindPoint;
		obj.m_bindPoint = m_bindPoint;
		obj.m_maxDistance = m_maxDistance;
	}

	protected override void OnReset_Internal()
	{
		if (m_displacementType == TDisplacementElementParams.EDisplacementType.Line || m_displacementType == TDisplacementElementParams.EDisplacementType.Target)
		{
			if (p_attacker.entity is AliveEntity aliveEntity && aliveEntity.data.moveProperty.cantPushCounter)
			{
				aliveEntity.data.moveProperty.SetCantPush(_cantPush: false);
			}
			ResetMoveProperty(p_executor);
		}
		if (m_displacementType == TDisplacementElementParams.EDisplacementType.KeyFrame)
		{
			ResetMoveProperty(p_executor, setGravity: true);
		}
		m_time = 0f;
		m_collisionType = 0;
		hadSetMoveProperty = false;
	}

	private Vector3 GetFrameDataOffset(Vector3 startOffset, bool isFirstTime)
	{
		if (m_keyFrameDatas.Count == 0)
		{
			return Vector3.zero;
		}
		float num = m_time * 1000f;
		ref ConfigArray<ConfigDisplacementElementKeyFrameData> keyFrameDatas = ref m_keyFrameDatas;
		if (num >= (float)keyFrameDatas[keyFrameDatas.Length - 1].time)
		{
			ref ConfigArray<ConfigDisplacementElementKeyFrameData> keyFrameDatas2 = ref m_keyFrameDatas;
			return keyFrameDatas2[keyFrameDatas2.Length - 1].movePos;
		}
		int num2 = -1;
		for (int i = 0; i < m_keyFrameDatas.Count; i++)
		{
			if (m_time * 1000f >= (float)m_keyFrameDatas[i].time && m_time * 1000f < (float)m_keyFrameDatas[i + 1].time)
			{
				num2 = i;
				break;
			}
		}
		int num3 = 0;
		int time = m_keyFrameDatas[0].time;
		Vector3 a = startOffset;
		Vector3 movePos = m_keyFrameDatas[0].movePos;
		if (num2 >= 0)
		{
			num3 = m_keyFrameDatas[num2].time;
			time = m_keyFrameDatas[num2 + 1].time;
			a = (isFirstTime ? startOffset : m_keyFrameDatas[num2].movePos);
			movePos = m_keyFrameDatas[num2 + 1].movePos;
		}
		return Vector3.Lerp(a, movePos, (m_time * 1000f - (float)num3) / (float)(time - num3));
	}

	private void SetMoveProperty(EntityHandle handle, bool setGravity = false)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (!entity.IsValid())
		{
			return;
		}
		entity.data.moveProperty.SetCantPush(_cantPush: true);
		entity.data.controlProperty.SetCanMove(canMove: true);
		if (entity.characterMovement != null)
		{
			m_slideDisplacement = entity.characterMovement.slideMaxDisplacementWithUnit;
			entity.characterMovement.slideMaxDisplacementWithUnit = 0.3f;
			if (setGravity)
			{
				entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
			}
		}
	}

	private void ResetMoveProperty(EntityHandle handle, bool setGravity = false)
	{
		if (!hadSetMoveProperty)
		{
			return;
		}
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (!entity.IsValid())
		{
			return;
		}
		entity.data.moveProperty.SetCantPush(_cantPush: false);
		entity.data.controlProperty.SetCanMove(canMove: false);
		if (entity.characterMovement != null)
		{
			entity.characterMovement.slideMaxDisplacementWithUnit = m_slideDisplacement;
			if (setGravity)
			{
				entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
			}
		}
	}

	private bool IsEntityValid(EEntityType entityType)
	{
		if (entityType != EEntityType.Hero && entityType != EEntityType.Monster && entityType != EEntityType.Item && entityType != EEntityType.Pet && entityType != EEntityType.ControllableEntity && entityType != EEntityType.KiBo)
		{
			return entityType == EEntityType.KiBoMonster;
		}
		return true;
	}

	private bool IsCapsuleOverLapSphere(Vector3 sphereCenter, float sphereRadius, Vector3 origin, float capsuleRadius, float capslueHalfHeight)
	{
		Vector3 up = Vector3.up;
		Vector3 vector = origin + up * (capsuleRadius + capslueHalfHeight);
		float num = Vector3.Dot(sphereCenter - vector, up);
		float b2;
		if (num < 0f - capslueHalfHeight)
		{
			Vector3 b = vector - up * capslueHalfHeight;
			b2 = Vector3.Distance(sphereCenter, b) - capsuleRadius;
		}
		else if (num > capslueHalfHeight)
		{
			Vector3 b3 = vector + up * capslueHalfHeight;
			b2 = Vector3.Distance(sphereCenter, b3) - capsuleRadius;
		}
		else
		{
			Vector3 vector2 = vector + up * num;
			Vector3 vector3 = sphereCenter - vector2;
			vector3.y = 0f;
			b2 = vector3.magnitude - capsuleRadius;
		}
		return Mathf.Max(0f, b2) <= sphereRadius;
	}

	private bool IsCapsuleOverLapBox(Vector3 boxCenter, Vector3 boxSize, float boxYRot, Vector3 capsuleCenter, float capsuleRadius, float capsuleHalfHeight)
	{
		float cosY = Mathf.Cos(boxYRot);
		float sinY = Mathf.Sin(boxYRot);
		Vector3 up = Vector3.up;
		Vector3 sphereCenter = capsuleCenter - up * capsuleHalfHeight;
		if (IsSphereIntersectingBoxYRot(sphereCenter, capsuleRadius, boxCenter, boxSize, cosY, sinY))
		{
			return true;
		}
		Vector3 sphereCenter2 = capsuleCenter + up * capsuleHalfHeight;
		if (IsSphereIntersectingBoxYRot(sphereCenter2, capsuleRadius, boxCenter, boxSize, cosY, sinY))
		{
			return true;
		}
		if (IsCylinderIntersectingBoxYRot(capsuleCenter, up, capsuleHalfHeight, capsuleRadius, boxCenter, boxSize, cosY, sinY))
		{
			return true;
		}
		return false;
	}

	private bool IsSphereIntersectingBoxYRot(Vector3 sphereCenter, float radius, Vector3 boxCenter, Vector3 boxSize, float cosY, float sinY)
	{
		Vector3 vector = new Vector3(cosY * (sphereCenter.x - boxCenter.x) + sinY * (sphereCenter.z - boxCenter.z), sphereCenter.y - boxCenter.y, (0f - sinY) * (sphereCenter.x - boxCenter.x) + cosY * (sphereCenter.z - boxCenter.z));
		Vector3 vector2 = boxSize * 0.5f;
		Vector3 vector3 = new Vector3(Mathf.Clamp(vector.x, 0f - vector2.x, vector2.x), Mathf.Clamp(vector.y, 0f - vector2.y, vector2.y), Mathf.Clamp(vector.z, 0f - vector2.z, vector2.z));
		return (vector - vector3).sqrMagnitude <= radius * radius;
	}

	private bool IsCylinderIntersectingBoxYRot(Vector3 cylCenter, Vector3 cylUp, float halfH, float radius, Vector3 boxCenter, Vector3 boxSize, float cosY, float sinY)
	{
		float num = cylCenter.y - halfH;
		float num2 = cylCenter.y + halfH;
		float num3 = boxCenter.y - boxSize.y * 0.5f;
		float num4 = boxCenter.y + boxSize.y * 0.5f;
		if (num2 < num3 || num > num4)
		{
			return false;
		}
		Vector3 vector = new Vector3(cosY * (cylCenter.x - boxCenter.x) + sinY * (cylCenter.z - boxCenter.z), 0f, (0f - sinY) * (cylCenter.x - boxCenter.x) + cosY * (cylCenter.z - boxCenter.z));
		Vector3 vector2 = new Vector3(boxSize.x * 0.5f, 0f, boxSize.z * 0.5f);
		Vector3 vector3 = new Vector3(Mathf.Clamp(vector.x, 0f - vector2.x, vector2.x), 0f, Mathf.Clamp(vector.z, 0f - vector2.z, vector2.z));
		return (vector - vector3).sqrMagnitude <= radius * radius;
	}
}
