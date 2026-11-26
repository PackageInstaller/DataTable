using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BulletMoveSystem : ISystem, IClass, IUpdate, IBulletMoveAgent, ITransmit, IBulletChasingFrames
{
	private struct TargetPositionInfo
	{
		public Vector3 targetPosition;

		public bool hasTarget;
	}

	private struct TargetMatrix4x4Info
	{
		public Matrix4x4 targetMatrix4X4;

		public bool hastTarget;
	}

	private EntityHandle m_entity;

	private BulletData m_bulletData;

	private BulletBaseMove m_curveMove;

	private Transform m_target;

	private Collider m_collider;

	private TargetPositionInfo m_targetPositionInfo;

	private TargetMatrix4x4Info m_targetMatrix4X4Info;

	private bool m_init;

	private static List<string> defaultHitPoint = new List<string> { "HitPoint" };

	public uint objIndex { get; set; }

	public int version { get; set; }

	private bool hasTarget
	{
		get
		{
			if (m_bulletData.curBulletTargetType == EBulletTargetType.SkillTargetPosition)
			{
				return m_bulletData.skillTargetPosition != Vector3.zero;
			}
			if (m_bulletData.curBulletTargetType == EBulletTargetType.BulletCreator)
			{
				if (m_bulletData.owner != null)
				{
					return m_bulletData.owner.entity.IsValid();
				}
				return false;
			}
			if (m_bulletData.curBulletTargetType == EBulletTargetType.Custom)
			{
				return true;
			}
			if (m_bulletData.lockTarget != null && m_bulletData.lockTarget.IsValid())
			{
				AliveEntity entity = m_bulletData.lockTarget.GetEntity<AliveEntity>();
				if (entity.data.controlProperty.isStealth)
				{
					return false;
				}
				if (entity.data.kiBoCardProperty.state == KiBoCardProperty.State.Card)
				{
					return false;
				}
				return entity.data.aliveState == EEntityAliveState.Alive;
			}
			return false;
		}
	}

	private Vector3 lockTargetPosition
	{
		get
		{
			if (m_bulletData.curBulletTargetType == EBulletTargetType.SkillTargetPosition)
			{
				m_bulletData.SetBulletTargetPosition(m_bulletData.skillTargetPosition);
				return m_bulletData.skillTargetPosition;
			}
			if (m_bulletData.curBulletTargetType == EBulletTargetType.BulletCreator)
			{
				AliveEntity aliveEntity = m_bulletData.owner?.GetEntity<AliveEntity>();
				if (aliveEntity == null)
				{
					return Vector3.zero;
				}
				if (aliveEntity.IsValid())
				{
					Collider collider = (aliveEntity.model as ICollider)?.GetCollider(0);
					if (collider != null)
					{
						m_bulletData.SetBulletTargetPosition(collider.bounds.center);
						return collider.bounds.center;
					}
				}
				return Vector3.zero;
			}
			if (m_bulletData.curBulletTargetType == EBulletTargetType.Custom)
			{
				if (m_bulletData.customTargetPosition == Vector3.zero)
				{
					InitCustomTargetInfo();
				}
				if (m_bulletData.bulletTargetPosition == Vector3.zero)
				{
					m_bulletData.SetBulletTargetPosition(m_bulletData.customTargetPosition);
				}
				return m_bulletData.bulletTargetPosition;
			}
			if (m_bulletData.lockTarget != null && m_bulletData.lockTarget.IsValid() && m_target != null)
			{
				if (m_bulletData.catchKey != 0)
				{
					AliveEntity entity = m_bulletData.lockTarget.GetEntity<AliveEntity>();
					if (entity != null && entity.data.entityType == EEntityType.Hero)
					{
						EntityHandle controllingEntity = EntityManager.ControllingEntity;
						if (controllingEntity != null && controllingEntity.IsValid())
						{
							AliveEntity entity2 = controllingEntity.GetEntity<AliveEntity>();
							if (entity2.data.entityType == EEntityType.Mount)
							{
								AliveEntity aliveEntity2 = controllingEntity.GetEntity<MountEntity>().data.rider?.GetEntity<AliveEntity>();
								Transform transform = null;
								if (aliveEntity2 != null)
								{
									transform = aliveEntity2.model.GetTransform("HitPoint");
								}
								if (transform != null)
								{
									m_bulletData.SetBulletTargetPosition(transform.position);
								}
								else
								{
									m_bulletData.SetBulletTargetPosition(entity2.model.transform.position);
								}
								return m_bulletData.bulletTargetPosition;
							}
							if (entity2 != null)
							{
								Transform transform2 = entity2.model.GetTransform("HitPoint");
								if (transform2 != null)
								{
									m_bulletData.SetBulletTargetPosition(transform2.position);
								}
								else
								{
									m_bulletData.SetBulletTargetPosition(entity2.model.transform.position);
								}
								return m_bulletData.bulletTargetPosition;
							}
						}
					}
				}
				m_bulletData.SetBulletTargetPosition(m_target.position);
				return m_target.position;
			}
			return Vector3.zero;
		}
	}

	public string className { get; set; } = "BulletMoveSystem";

	public bool isUpdateFrameAble { get; private set; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		m_init = false;
		FreeMove();
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_bulletData = m_entity.GetEntity<BulletEntity>().data;
		InitMoveControl();
		InitCustomTargetInfo();
		if (m_bulletData.curBulletTargetType == EBulletTargetType.Custom)
		{
			m_bulletData.SetBulletTargetPosition(m_bulletData.customTargetPosition);
		}
		isUpdateFrameAble = false;
	}

	private void FreeMove()
	{
		if (m_curveMove != null)
		{
			ClassManager.Free(m_curveMove);
			m_curveMove = null;
		}
	}

	private void InitMoveControl()
	{
		SetTarget();
		FreeMove();
		ModifyBornInfo();
		m_curveMove = BulletMoveFactory.CreateMoveControl(m_bulletData, this);
		m_bulletData.SetBulletMoveState(EBulletMoveState.Move);
		m_bulletData.SetInitMoveRotation(m_bulletData.GetRotation());
		m_init = true;
	}

	private void ModifyBornInfo()
	{
		if (m_bulletData.curBulletTargetType != EBulletTargetType.None && GetTarget(out var _targetPos) && m_bulletData.curBulletMoveType == EBulletMoveType.Line)
		{
			Vector3 normalized = (_targetPos - m_bulletData.bornPosition).normalized;
			m_bulletData.SetBornDir(normalized);
			m_bulletData.SetBornRotation(Quaternion.LookRotation(normalized));
			m_bulletData.SetCurDir(normalized.normalized);
		}
	}

	public bool GetTarget(out Vector3 _targetPos)
	{
		UpdateTargetPositionInfo();
		_targetPos = m_targetPositionInfo.targetPosition;
		return m_targetPositionInfo.hasTarget;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("skillUpdate.BulletUpdate.MoveUpdate"))
		{
			if (m_bulletData.IsMoving() && m_bulletData.owner.IsValid())
			{
				m_bulletData.SetMoveFrame(m_bulletData.moveFrame + 1);
				m_bulletData.SetCurMoveLifeTime(m_bulletData.curMoveLifeTime + deltaTime);
				if (m_curveMove != null)
				{
					m_curveMove.Update(deltaTime);
				}
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void SetPosition(Vector3 _position)
	{
		if (Macro.displayBulletMovePath)
		{
			VisualizeDebugManager.DrawLine(m_bulletData.transform.position, _position, Color.red, 20f);
		}
		m_bulletData.SetCurPos(_position);
	}

	private void SetTarget()
	{
		if (!hasTarget)
		{
			return;
		}
		m_target = null;
		m_collider = null;
		AliveEntity aliveEntity = m_bulletData.lockTarget?.GetEntity<AliveEntity>();
		if (m_bulletData.curBulletTargetType == EBulletTargetType.BulletCreator)
		{
			aliveEntity = m_bulletData.owner?.GetEntity<AliveEntity>();
		}
		if (aliveEntity == null)
		{
			return;
		}
		if (aliveEntity.data.entityType == EEntityType.Item || aliveEntity.data.entityType == EEntityType.PuzzleItem)
		{
			m_target = aliveEntity.model.GetTransform(defaultHitPoint.get_Item(0));
			if (m_target == null)
			{
				m_target = aliveEntity.model.transform;
			}
			return;
		}
		TDUnit unitConfig = aliveEntity.data.unitConfig;
		if (unitConfig == null)
		{
			return;
		}
		List<string> beHitPoint = unitConfig.GetBeHitPoint();
		if (beHitPoint == null || beHitPoint.Count == 0)
		{
			beHitPoint = defaultHitPoint;
		}
		m_target = aliveEntity.model.GetTransform(beHitPoint.get_Item(0))?.transform;
		if (!aliveEntity.model.GetCollisionSeparation())
		{
			return;
		}
		float minDistance = float.MaxValue;
		(aliveEntity.model as ICollider)?.GetAllCollider((Collider c) =>
		{
			if (c.bounds.Contains(lockTargetPosition))
			{
				Vector3 vector = c.ClosestPoint(m_bulletData.shootMatrix4x4.GetPosition());
				float num = Vector3.SqrMagnitude(lockTargetPosition - vector);
				if (num < minDistance)
				{
					minDistance = num;
					m_collider = c;
				}
			}
		});
	}

	public void SetRotation(Quaternion _rotation)
	{
		m_bulletData.SetCurRot(_rotation);
	}

	public void SetCurDir(Vector3 dir)
	{
		m_bulletData.SetCurDir(dir);
	}

	public void SetMoveDistance(float distance)
	{
		m_bulletData.SetMoveDistance(distance);
	}

	private void UpdateTargetPositionInfo()
	{
		m_targetPositionInfo.targetPosition = lockTargetPosition;
		m_targetPositionInfo.hasTarget = hasTarget;
	}

	public void InitCustomTargetInfo()
	{
		switch (m_bulletData.curCustomInfo.bulletTargetLocateType)
		{
		case EBulletTargetLocateType.Parent:
		{
			BulletEntity bulletEntity = m_bulletData.shotOwner?.GetEntity<BulletEntity>();
			if (bulletEntity != null)
			{
				m_bulletData.SetCustomTargetPosition(bulletEntity.data.bulletTargetPosition);
				return;
			}
			break;
		}
		case EBulletTargetLocateType.LocateID:
		{
			if (m_bulletData.positionRecord.TryGetValue(m_bulletData.curCustomInfo.bulletTargetLocationID, out var value))
			{
				m_bulletData.SetCustomTargetPosition(value.localPosition);
				return;
			}
			break;
		}
		case EBulletTargetLocateType.Caster:
		{
			AliveEntity aliveEntity = m_bulletData.owner?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				m_bulletData.SetCustomTargetPosition(aliveEntity.transform.TransformPoint(m_bulletData.curCustomInfo.bulletTargetPosition));
				return;
			}
			break;
		}
		case EBulletTargetLocateType.Shoot:
			m_bulletData.SetCustomTargetPosition(m_bulletData.shootMatrix4x4.MultiplyPoint3x4(m_bulletData.curCustomInfo.bulletTargetPosition));
			return;
		case EBulletTargetLocateType.Self:
		{
			Vector3 vector = (m_init ? m_bulletData.curPos : m_bulletData.bornPosition);
			Quaternion quaternion2 = (m_init ? m_bulletData.curRotation : m_bulletData.bornRotation);
			switch (m_bulletData.curCustomInfo.bulletTargetRotateType)
			{
			case EBulletTargetRotateType.Self:
				m_bulletData.SetCustomTargetPosition(vector + quaternion2 * m_bulletData.curCustomInfo.bulletTargetPosition);
				break;
			case EBulletTargetRotateType.SelfYaw:
			{
				Quaternion quaternion3 = Quaternion.LookRotation((quaternion2 * Vector3.forward).toXZ(), Vector3.up);
				m_bulletData.SetCustomTargetPosition(vector + quaternion3 * m_bulletData.curCustomInfo.bulletTargetPosition);
				break;
			}
			case EBulletTargetRotateType.Target:
				m_bulletData.SetCustomTargetPosition(vector + m_target.rotation * m_bulletData.curCustomInfo.bulletTargetPosition);
				break;
			}
			return;
		}
		case EBulletTargetLocateType.SkillTarget:
			if (m_bulletData.lockTarget != null && m_bulletData.lockTarget.IsValid() && m_target != null)
			{
				Vector3 position = m_target.position;
				switch (m_bulletData.curCustomInfo.bulletTargetRotateType)
				{
				case EBulletTargetRotateType.Self:
					m_bulletData.SetCustomTargetPosition(position + m_bulletData.curRotation * m_bulletData.curCustomInfo.bulletTargetPosition);
					break;
				case EBulletTargetRotateType.SelfYaw:
				{
					Quaternion quaternion = Quaternion.LookRotation((m_bulletData.curRotation * Vector3.forward).toXZ(), Vector3.up);
					m_bulletData.SetCustomTargetPosition(position + quaternion * m_bulletData.curCustomInfo.bulletTargetPosition);
					break;
				}
				case EBulletTargetRotateType.Target:
					m_bulletData.SetCustomTargetPosition(position + m_target.rotation * m_bulletData.curCustomInfo.bulletTargetPosition);
					break;
				}
				return;
			}
			break;
		}
		m_bulletData.SetCustomTargetPosition(Vector3.zero);
	}

	private void UpdateTargetMatrix4x4()
	{
		m_targetMatrix4X4Info.targetMatrix4X4 = Matrix4x4.identity;
		m_targetMatrix4X4Info.hastTarget = false;
		if (m_bulletData.curBulletTargetType == EBulletTargetType.SkillTargetPosition)
		{
			m_targetMatrix4X4Info.hastTarget = hasTarget;
			m_targetMatrix4X4Info.targetMatrix4X4 = Matrix4x4.TRS(lockTargetPosition, m_bulletData.skillTargetRotation, Vector3.one);
		}
		if (m_bulletData.curBulletTargetType == EBulletTargetType.BulletCreator)
		{
			m_targetMatrix4X4Info.hastTarget = hasTarget;
			AliveEntity aliveEntity = m_bulletData.owner?.GetEntity<AliveEntity>();
			Quaternion q = Quaternion.identity;
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				q = aliveEntity.transform.rotation;
			}
			m_targetMatrix4X4Info.targetMatrix4X4 = Matrix4x4.TRS(lockTargetPosition, q, Vector3.one);
			return;
		}
		if (m_bulletData.curBulletTargetType == EBulletTargetType.Custom)
		{
			m_targetMatrix4X4Info.hastTarget = hasTarget;
			return;
		}
		AliveEntity aliveEntity2 = m_bulletData.GetLockTarget()?.GetEntity<AliveEntity>();
		if (aliveEntity2 != null && aliveEntity2.IsValid())
		{
			if (aliveEntity2.model.GetCollisionSeparation() && m_collider != null)
			{
				Vector3 pos = m_collider.ClosestPoint(m_bulletData.shootMatrix4x4.GetPosition());
				m_targetMatrix4X4Info.targetMatrix4X4 = Matrix4x4.TRS(pos, aliveEntity2.transform.rotation, Vector3.one);
			}
			else
			{
				m_targetMatrix4X4Info.targetMatrix4X4 = Matrix4x4.TRS(lockTargetPosition, aliveEntity2.transform.rotation, Vector3.one);
			}
			m_targetMatrix4X4Info.hastTarget = true;
		}
	}

	public bool GetTargetMatrix4x4(out Matrix4x4 _targetMatrix4x4, bool checkNearstSurface)
	{
		UpdateTargetMatrix4x4();
		_targetMatrix4x4 = m_targetMatrix4X4Info.targetMatrix4X4;
		return m_targetMatrix4X4Info.hastTarget;
	}

	public Vector3 GetShooterPosition(Vector3 _offset)
	{
		return m_bulletData.shootMatrix4x4.MultiplyPoint3x4(_offset);
	}

	public Vector3 GetShooterOwnerPosition(Vector3 _offset)
	{
		return m_bulletData.shootOwnerMatrix4x4.MultiplyPoint3x4(_offset);
	}

	public void SetBulletMoveState(EBulletMoveState _bulletMoveState)
	{
		m_bulletData.SetBulletMoveState(_bulletMoveState);
	}

	public void SetTrackPos(Vector3 pos)
	{
		m_bulletData.SetTrackPos(pos);
	}

	private void ChangeCustomTarget(ConfigActionSetCustomTargetParameter info)
	{
		m_bulletData.SetBulletTargetCustom(info.customTarget);
		InitCustomTargetInfo();
		if (info.useCustomTarget)
		{
			m_bulletData.SetBulletTargetPosition(m_bulletData.customTargetPosition);
			m_bulletData.SetBulletTargetType(EBulletTargetType.Custom);
		}
	}

	private void ChangeMoveType(ConfigActionChangeMoveParameter info)
	{
		m_bulletData.SetCurMoveLifeTime(0f);
		m_bulletData.SetBulletMoveType(info.bulletMoveType);
		m_bulletData.SetCurSpeedCurve(info.speedCurve.ToAnimationCurve());
		m_bulletData.SetCurSpeedType(info.speedType);
		m_bulletData.SetHorizontal(info.horizontal);
		if (info.bulletAdGroundParameter != null)
		{
			m_bulletData.SetAdhereGroundType(info.bulletAdGroundParameter.adhereGroundType);
			m_bulletData.SetGroundHeightUpRange(info.bulletAdGroundParameter.groundHeightUpRange);
			m_bulletData.SetGroundHeight(info.bulletAdGroundParameter.groundHeight);
			m_bulletData.SetGroundHeightDownRange(info.bulletAdGroundParameter.groundHeightDownRange);
			m_bulletData.SetAllowGroundHeightDifference(info.bulletAdGroundParameter.allowGroundHeightDifference);
			m_bulletData.SetAdhereToTheGroundVecSpeed(info.bulletAdGroundParameter.adhereToTheGroundVecSpeed);
			m_bulletData.SetForceAdGroundIgnoreRot(info.bulletAdGroundParameter.forceAdGroundIgnoreRot);
		}
		switch (info.bulletMoveType)
		{
		case EBulletMoveType.Line:
			m_bulletData.SetSpeed(info.speed);
			m_bulletData.SetFollowMainControl(followMainControl: false);
			break;
		case EBulletMoveType.Parabola:
			m_bulletData.SetG(info.g);
			m_bulletData.SetSpeed(info.speed);
			m_bulletData.SetParabolaHeight(info.parabolaHeight);
			m_bulletData.SetMinParabolaHeight(info.minParabolaHeight);
			m_bulletData.SetFollowMainControl(followMainControl: false);
			m_bulletData.SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType.None);
			break;
		case EBulletMoveType.Track:
			m_bulletData.SetSpeed(info.speed);
			m_bulletData.SetCaptureDistance(info.captureDistance);
			m_bulletData.SetRotateAcceleratedSpeed(info.rotateAcceleratedSpeed);
			m_bulletData.SetStartRotateSpeed(info.startRotateSpeed);
			m_bulletData.SetHorizontal(info.horizontal);
			m_bulletData.SetShooterOffset(info.shooterOffset);
			m_bulletData.SetBaseShooter(info.baseShooter);
			m_bulletData.SetFollowMainControl(info.followMainControl);
			m_bulletData.SetForceToDecoyTarget(info.forceToDecoyTarget);
			break;
		case EBulletMoveType.TransferToTargetPos:
			m_bulletData.SetTargetEur(info.targetEur);
			m_bulletData.SetTargetOffset(info.targetOffset);
			m_bulletData.SetShooterOffset(info.shooterOffset);
			m_bulletData.SetMaxTransferdistance(info.maxTransformDistance);
			m_bulletData.SetDecoyTargetDistance(info.decoyTargetDistance);
			m_bulletData.SetBulletTransformTargetType(info.bulletTransformTargetType);
			m_bulletData.SetBulletRotateTargetType(info.bulletRotateTargetType);
			m_bulletData.SetFollowMainControl(followMainControl: false);
			break;
		case EBulletMoveType.Rotation:
			m_bulletData.SetSpeed(info.speed);
			m_bulletData.SetCurAngularSpeedType(info.angularSpeedType);
			m_bulletData.SetCurAngularSpeedCurve(info.angularSpeedCurve.ToAnimationCurve());
			m_bulletData.SetCurRotationAxis(info.rotationAxis);
			m_bulletData.SetCurAngularSpeed(info.angularSpeed);
			m_bulletData.SetFollowMainControl(followMainControl: false);
			m_bulletData.SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType.None);
			break;
		case EBulletMoveType.Surround:
			m_bulletData.SetSurroundRadius(info.surroundInfo.surroundRadius);
			m_bulletData.SetSurroundOffset(info.surroundInfo.surroundOffset);
			m_bulletData.SetSurroundBoneName(info.surroundInfo.surroundBoneName);
			m_bulletData.SetSurroundRotationType(info.surroundInfo.surroundRotationType);
			m_bulletData.SetSurroundTargetType(info.surroundInfo.surroundTargetType);
			m_bulletData.SetSurroundRotationDir(info.surroundInfo.surroundRotationDir);
			m_bulletData.SetSurroundCenterType(info.surroundInfo.surroundCenterType);
			m_bulletData.SetSurroundEnterTrackSpeed(info.surroundInfo.surroundEnterTrackSpeed);
			m_bulletData.SetCurRotationAxis(info.rotationAxis);
			m_bulletData.SetCurAngularSpeedType(info.angularSpeedType);
			m_bulletData.SetCurAngularSpeedCurve(info.angularSpeedCurve.ToAnimationCurve());
			m_bulletData.SetCurAngularSpeed(info.angularSpeed);
			m_bulletData.SetBornToSurroundDir(info.surroundInfo.bornToSurroundDir);
			m_bulletData.SetFollowMainControl(info.followMainControl);
			m_bulletData.SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType.None);
			break;
		case EBulletMoveType.FollowTarget:
			m_bulletData.SetFollowOffset(info.followInfo.followOffset);
			m_bulletData.SetFollowRotation(info.followInfo.followRotation);
			m_bulletData.SetFollowMainControl(info.followMainControl);
			m_bulletData.SetAdhereGroundType(BulletAdGroundParameter.EAdhereGroundType.None);
			break;
		}
		m_bulletData.SetBulletTargetType(info.bulletTargetType);
		m_bulletData.SetBornPosition(m_bulletData.transform.position);
		m_bulletData.SetBornRotation(m_bulletData.transform.rotation);
		m_bulletData.SetBornDir(m_bulletData.curDir);
		if (m_bulletData.curBulletTargetType == EBulletTargetType.SkillTargetPosition && m_bulletData.owner.IsValid())
		{
			SkillProperty.Skill skill = m_bulletData.owner.GetEntity<AliveEntity>()?.data.skillProperty.GetSkill(m_bulletData.ownSkillId);
			if (skill != null)
			{
				m_bulletData.SetSkillTargetPosition(skill.lockTargetPosition);
				m_bulletData.SetSkillTargetRotation(Quaternion.LookRotation(skill.lockTargetForward));
			}
		}
		if (info.bulletTargetType == EBulletTargetType.Custom)
		{
			if (info.refreshCustomTarget)
			{
				InitCustomTargetInfo();
			}
			m_bulletData.SetBulletTargetCustom(info.bulletTargetCustomInfo);
			m_bulletData.SetBulletTargetPosition(m_bulletData.customTargetPosition);
		}
		InitMoveControl();
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.BulletChangeMoveType:
			if (args is BulletChangeMoveTypeTransmitArgs bulletChangeMoveTypeTransmitArgs)
			{
				ChangeMoveType(bulletChangeMoveTypeTransmitArgs.bulletMoveInfo);
			}
			break;
		case ETransmitType.BulletChangeCustomTarget:
			if (args is BulletSetCustomTargetTransmitArgs bulletSetCustomTargetTransmitArgs)
			{
				ChangeCustomTarget(bulletSetCustomTargetTransmitArgs.bulletCustomTargetInfo);
			}
			break;
		case ETransmitType.BulletChangeTarget:
			if (m_bulletData.lockTarget != null && m_bulletData.lockTarget.IsValid())
			{
				SetTarget();
				Vector3 normalized = (lockTargetPosition - m_bulletData.transform.position).normalized;
				m_bulletData.SetBornDir(normalized);
				m_bulletData.SetBornRotation(Quaternion.LookRotation(normalized));
				m_bulletData.SetBornPosition(m_bulletData.transform.position);
				m_bulletData.SetBornRotation(Quaternion.LookRotation(normalized));
				m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(normalized));
				m_bulletData.SetBornRotation(Quaternion.LookRotation(normalized));
				m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(normalized));
			}
			break;
		}
	}
}
