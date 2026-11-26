using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class FloatGunBehavior : MoveBehavior
{
	private Vector3 m_lastPos;

	private float m_continueStuckTime;

	private const float ControllingMountStationarySqr = 2.5E-05f;

	private const float ControllingMountResumeDistance = 0.5f;

	private const float StationaryAnchorMaxSpeed = 2.5f;

	private const float MovingAnchorMaxSpeed = 30f;

	private const float DestinationChangeEpsilonSqr = 1E-06f;

	private const float MountedTraceLogInterval = 0.1f;

	private const float BlockedCheckInterval = 0.4f;

	private const float BlockedCheckGunStepSqr = 0.0025f;

	private const float BlockedCheckDestDriftSqr = 0.01f;

	private const float BlockedStopMinDistance = 0.5f;

	private const float BlockedStopResumeDestMoveSqr = 0.09f;

	private const float StopDecelSharpness = 8f;

	private const float StopDecelSpeedEpsilon = 0.05f;

	private Vector3 m_lastDestination;

	private Vector3 m_lastControllingMountPosition;

	private Vector3 m_mountStationaryAnchor;

	private Vector3 m_smoothedAnchor;

	private Vector3 m_lastTraceGunPos;

	private Vector3 m_lastTraceOwnerPos;

	private Vector3 m_lastTraceMountPos;

	private Vector3 m_lastTraceDestination;

	private float m_mountedTraceLogElapsed;

	private float m_mountStationaryMoveAccum;

	private bool m_hasLastDestination;

	private bool m_hasLastControllingMountPosition;

	private bool m_mountStationaryAnchorActive;

	private bool m_hasSmoothedAnchor;

	private bool m_hasMountedTraceSample;

	private float m_blockedCheckElapsed;

	private Vector3 m_blockedCheckGunPos;

	private Vector3 m_blockedCheckDestPos;

	private bool m_hasBlockedCheckSample;

	private bool m_blockedStopActive;

	private Vector3 m_blockedStopAnchor;

	private bool m_stopDecelActive;

	private float m_stopDecelSpeed;

	private Vector3 m_stopDecelDirection;

	private const float Epsilon = 0.0001f;

	private const float kLogNegligibleResidual = -4.6051702f;

	public int targetEntityId { get; set; }

	public int skillTargetEntityId { get; set; }

	public float CatchUpTime { get; set; }

	public float FlashDistance { get; set; }

	public float BackDistance { get; set; }

	public float OffsetAngle { get; set; }

	public float FollowHeight { get; set; }

	public float FollowRadius { get; set; }

	public float Damper { get; set; }

	public FloatGunMove.FollowPosType FollowPosType { get; set; }

	public Vector3 RelativeScreenPos { get; set; }

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		Priority = 10;
		m_lastPos = m_entity.GetEntity<AliveEntity>().transform.position;
		m_continueStuckTime = 0f;
		m_mountedTraceLogElapsed = 0.1f;
		m_hasLastDestination = false;
		ResetMountStopAnchorStabilization();
		ResetBlockedStopProtection();
		m_hasMountedTraceSample = false;
	}

	public override void Decorate(DoMoveState state)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 position = entity.transform.position;
		float deltaTimeFrame = entity.deltaTimeFrame;
		AliveData aliveData = EntityManager.GetEntity(targetEntityId)?.entity.data as AliveData;
		_ = EntityManager.GetEntity(targetEntityId)?.entity;
		Vector3 position2 = aliveData.transform.position;
		Vector3 vector = Vector3.zero;
		_ = Vector3.zero;
		if (FollowPosType == FloatGunMove.FollowPosType.Owner)
		{
			vector = CalOffsetDestination(position, position2);
			ResetMountStopAnchorStabilization();
		}
		if (FollowPosType == FloatGunMove.FollowPosType.Camera)
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			if (tactics != null && !tactics.CanFlotGunFollow())
			{
				vector = position;
				ResetMountStopAnchorStabilization();
			}
			else
			{
				Vector3 currentCameraDestination = CameraManager.mainCamera.ViewportToWorldPoint(RelativeScreenPos);
				vector = GetMountStopStabilizedDestination(currentCameraDestination, deltaTimeFrame);
			}
		}
		float height = float.MinValue;
		float waterDepth = 0f;
		if (WorldSceneManager.HaveHeightInfoFile())
		{
			WorldSceneManager.GetPositionHeight(vector, out height, out waterDepth);
			if (height > float.MinValue)
			{
				float num = height;
				if (waterDepth > 0f)
				{
					num += waterDepth;
				}
				vector.y = Mathf.Max(vector.y, num);
			}
		}
		float num2 = Vector3.Distance(position, vector);
		state.FsmStateType = EFsmStateType.Run;
		if (!IsFlashToPos(num2) && !IsFlashToPosAfterUltimate(vector))
		{
			float num3 = deltaTimeFrame;
			Vector3 initial = vector - position;
			Vector3 detalPos = Damp(initial, new Vector3(Damper, Damper, Damper), num3);
			float num4 = Mathf.Max(0.008f, num3);
			if (num3 <= 0f)
			{
				state.TargetSpeed = 0f;
				state.TargetDirection = Vector3.zero;
			}
			else
			{
				state.TargetSpeed = detalPos.magnitude / num4;
				state.TargetDirection = detalPos.normalized;
			}
			bool flag = m_hasLastDestination && (vector - m_lastDestination).sqrMagnitude > 1E-06f;
			if ((position - m_lastPos).sqrMagnitude < 0.001f && !flag)
			{
				m_continueStuckTime += TimeManager.globalDeltaTime;
			}
			else
			{
				m_continueStuckTime = 0f;
			}
			bool flag2 = m_continueStuckTime > 1f && num2 < 2f;
			UpdateBlockedStopProtection(position, vector, num2);
			UpdateStopDeceleration(state, flag2 || m_blockedStopActive, detalPos, num3);
			m_lastPos = position;
		}
		else
		{
			state.CurrentSpeed = 0f;
			state.CurrentDirection = Vector3.zero;
			state.TargetSpeed = 0f;
			state.TargetDirection = Vector3.zero;
			ResetBlockedStopProtection();
		}
		m_lastDestination = vector;
		m_hasLastDestination = true;
		Vector3 zero = Vector3.zero;
		Entity entity2 = EntityManager.GetEntity(skillTargetEntityId)?.entity;
		if (entity2 != null && entity2 is AliveEntity aliveEntity)
		{
			zero = (aliveEntity.transform.position - position).toXZ().normalized;
		}
		else
		{
			zero = aliveData.transform.forward.toXZ();
			if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount)
			{
				zero = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<AliveEntity>().data.transform.forward.toXZ();
			}
		}
		Quaternion targetRotation = Quaternion.LookRotation(zero);
		state.TargetRotation = targetRotation;
	}

	private bool IsFlashToPos(float dis)
	{
		if (dis >= FlashDistance)
		{
			AliveData data = EntityManager.GetEntity(targetEntityId).GetEntity<AliveEntity>().data;
			Vector3 position = data.transform.position + -data.transform.forward * BackDistance;
			position.y += FollowHeight;
			m_entity.GetEntity<AliveEntity>().transform.position = position;
			return true;
		}
		return false;
	}

	private bool IsFlashToPosAfterUltimate(Vector3 offDes)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 position = EntityManager.GetEntity(targetEntityId).GetEntity<AliveEntity>().transform.position;
		if (entity.data.aiProperty.isFloatGunAfterPetUltimateFlash)
		{
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(position, offDes, entity.characterMovement.collider as CapsuleCollider, entity.data.characterControlProperty.MinSwimmingDepth(), (EColliderDefinitionType)entity.data.collisionType);
			param.SetCheckConnectivityInfo(position, EColliderDefinitionType.Default | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall | EColliderDefinitionType.AirWall);
			FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
			if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
			{
				entity.transform.position = findPointResult.point;
			}
			else
			{
				entity.transform.position = position;
			}
			entity.data.aiProperty.SetFloatGunAfterPetUltimateFlash(isFlash: false);
			return true;
		}
		return false;
	}

	private void DrawDesPosLine(Vector3 desPos)
	{
	}

	private Vector3 GetMountStopStabilizedDestination(Vector3 currentCameraDestination, float deltaTime)
	{
		if (!UpdateControllingMountStationaryState())
		{
			m_mountStationaryAnchorActive = false;
			return LimitAnchorSpeed(currentCameraDestination, 30f, deltaTime);
		}
		if (!m_mountStationaryAnchorActive)
		{
			m_mountStationaryAnchorActive = true;
			m_mountStationaryAnchor = currentCameraDestination;
			m_mountStationaryMoveAccum = 0f;
		}
		return LimitAnchorSpeed(m_mountStationaryAnchor, 2.5f, deltaTime);
	}

	private bool UpdateControllingMountStationaryState()
	{
		AliveEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.data.entityType != EEntityType.Mount)
		{
			ResetMountStopAnchorStabilization();
			return false;
		}
		Vector3 position = entity.transform.position;
		bool flag = false;
		if (m_hasLastControllingMountPosition)
		{
			float num = Vector3.Distance(position, m_lastControllingMountPosition);
			if (m_mountStationaryAnchorActive)
			{
				if (num * num <= 2.5E-05f)
				{
					m_mountStationaryMoveAccum = Mathf.Max(0f, m_mountStationaryMoveAccum - num);
				}
				else
				{
					m_mountStationaryMoveAccum += num;
				}
				flag = m_mountStationaryMoveAccum <= 0.5f;
				if (!flag)
				{
					m_mountStationaryMoveAccum = 0f;
				}
			}
			else
			{
				flag = num * num <= 2.5E-05f;
			}
		}
		m_lastControllingMountPosition = position;
		m_hasLastControllingMountPosition = true;
		return flag;
	}

	private Vector3 LimitAnchorSpeed(Vector3 targetAnchor, float maxSpeed, float deltaTime)
	{
		if (!m_hasSmoothedAnchor)
		{
			m_hasSmoothedAnchor = true;
			m_smoothedAnchor = targetAnchor;
		}
		else if (deltaTime > 0f)
		{
			m_smoothedAnchor = Vector3.MoveTowards(m_smoothedAnchor, targetAnchor, maxSpeed * deltaTime);
		}
		return m_smoothedAnchor;
	}

	private void ResetMountStopAnchorStabilization()
	{
		m_hasLastControllingMountPosition = false;
		m_mountStationaryAnchorActive = false;
		m_mountStationaryMoveAccum = 0f;
		m_hasSmoothedAnchor = false;
	}

	private void UpdateBlockedStopProtection(Vector3 curPos, Vector3 offDes, float dis)
	{
		m_blockedCheckElapsed += TimeManager.globalDeltaTime;
		if (m_blockedCheckElapsed >= 0.4f)
		{
			m_blockedCheckElapsed = 0f;
			if (m_hasBlockedCheckSample)
			{
				bool flag = (offDes.toXZ() - m_blockedCheckDestPos.toXZ()).sqrMagnitude <= 0.01f;
				bool flag2 = (curPos.toXZ() - m_blockedCheckGunPos.toXZ()).sqrMagnitude <= 0.0025f;
				if ((flag & flag2) && dis >= 0.5f)
				{
					if (!m_blockedStopActive)
					{
						m_blockedStopActive = true;
						m_blockedStopAnchor = offDes;
					}
				}
				else
				{
					m_blockedStopActive = false;
				}
			}
			m_blockedCheckGunPos = curPos;
			m_blockedCheckDestPos = offDes;
			m_hasBlockedCheckSample = true;
		}
		if (m_blockedStopActive && (offDes.toXZ() - m_blockedStopAnchor.toXZ()).sqrMagnitude > 0.09f)
		{
			m_blockedStopActive = false;
		}
	}

	private void ResetBlockedStopProtection()
	{
		m_blockedCheckElapsed = 0f;
		m_blockedStopActive = false;
		m_hasBlockedCheckSample = false;
		m_stopDecelActive = false;
	}

	private void UpdateStopDeceleration(DoMoveState state, bool stopRequested, Vector3 detalPos, float deltaTime)
	{
		if (stopRequested)
		{
			if (!m_stopDecelActive)
			{
				m_stopDecelActive = true;
				m_stopDecelSpeed = state.TargetSpeed;
				m_stopDecelDirection = state.TargetDirection;
			}
			if (deltaTime > 0f)
			{
				m_stopDecelSpeed *= Mathf.Exp(-8f * deltaTime);
				if (m_stopDecelSpeed < 0.05f)
				{
					m_stopDecelSpeed = 0f;
				}
			}
			if (m_stopDecelDirection.sqrMagnitude < 0.0001f && detalPos.sqrMagnitude > 0.0001f)
			{
				m_stopDecelDirection = detalPos.normalized;
			}
			state.TargetSpeed = m_stopDecelSpeed;
			state.TargetDirection = m_stopDecelDirection;
		}
		else
		{
			m_stopDecelActive = false;
		}
	}

	private void LogMountedFollowTrace(AliveEntity floatGun, AliveEntity owner, Vector3 gunPos, Vector3 rawDestination, Vector3 destination, float terrainHeight, float waterDepth, float distance, Vector3 dampedDelta, DoMoveState state, float deltaTime, bool stuckProtectionEnabled)
	{
		AliveEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.controllingEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.data.entityType != EEntityType.Mount)
		{
			m_hasMountedTraceSample = false;
			return;
		}
		m_mountedTraceLogElapsed += TimeManager.globalDeltaTime;
		if (!m_hasMountedTraceSample || !(m_mountedTraceLogElapsed < 0.1f))
		{
			Vector3 position = owner.transform.position;
			Vector3 position2 = entity.transform.position;
			Vector3 value = (m_hasMountedTraceSample ? (gunPos - m_lastTraceGunPos) : Vector3.zero);
			Vector3 value2 = (m_hasMountedTraceSample ? (position - m_lastTraceOwnerPos) : Vector3.zero);
			Vector3 value3 = (m_hasMountedTraceSample ? (position2 - m_lastTraceMountPos) : Vector3.zero);
			Vector3 value4 = (m_hasMountedTraceSample ? (destination - m_lastTraceDestination) : Vector3.zero);
			Vector3 value5 = rawDestination - destination;
			Vector3 forward = entity.transform.forward;
			Vector3 forward2 = floatGun.transform.forward;
			float num = Vector3.SignedAngle(forward.toXZ(), forward2.toXZ(), Vector3.up);
			Camera mainCamera = CameraManager.mainCamera;
			Vector3 vector = ((mainCamera == null) ? Vector3.zero : mainCamera.WorldToViewportPoint(gunPos));
			Vector3 value6 = ((mainCamera == null) ? Vector3.zero : mainCamera.WorldToViewportPoint(destination));
			Vector3 value7 = vector - RelativeScreenPos;
			value7.z = 0f;
			_ = $"[FloatGunTrace] gun:{floatGun.data.entityId} owner:{owner.data.entityId} mount:{entity.data.entityId} follow:{FollowPosType} dt:{deltaTime:F4} gunPos:{FormatVector(gunPos)} gunStep:{FormatVector(value)} gunVelocity:{FormatVector(floatGun.characterMovement.velocity)} ownerPos:{FormatVector(position)} ownerStep:{FormatVector(value2)} ownerVelocity:{FormatVector(owner.characterMovement.velocity)} mountPos:{FormatVector(position2)} mountStep:{FormatVector(value3)} mountVelocity:{FormatVector(entity.characterMovement.velocity)} rawDestination:{FormatVector(rawDestination)} destination:{FormatVector(destination)} destinationStep:{FormatVector(value4)} rawFilterDelta:{FormatVector(value5)} terrainHeight:{terrainHeight:F4} waterDepth:{waterDepth:F4} distance:{distance:F4} dampedDelta:{FormatVector(dampedDelta)} damper:{Damper:F4} targetSpeed:{state.TargetSpeed:F4} targetDirection:{FormatVector(state.TargetDirection)} currentSpeed:{state.CurrentSpeed:F4} stuckTime:{m_continueStuckTime:F4} stuckProtect:{stuckProtectionEnabled} mountForward:{FormatVector(forward)} gunForward:{FormatVector(forward2)} mountGunYaw:{num:F4} relativeScreen:{FormatVector(RelativeScreenPos)} gunViewport:{FormatVector(vector)} destinationViewport:{FormatVector(value6)} screenError:{FormatVector(value7)} anchorFrozen:{m_mountStationaryAnchorActive}";
			m_lastTraceGunPos = gunPos;
			m_lastTraceOwnerPos = position;
			m_lastTraceMountPos = position2;
			m_lastTraceDestination = destination;
			m_mountedTraceLogElapsed = 0f;
			m_hasMountedTraceSample = true;
		}
	}

	private static string FormatVector(Vector3 value)
	{
		return $"({value.x:F4}, {value.y:F4}, {value.z:F4})";
	}

	private Vector3 CalOffsetDestination(Vector3 start, Vector3 end)
	{
		Vector3 zero = Vector3.zero;
		Vector3 normalized = (start - end).normalized;
		AliveData data = EntityManager.GetEntity(targetEntityId).GetEntity<AliveEntity>().data;
		if (Vector3.Dot(data.transform.right.toXZ(), normalized.toXZ()) >= 0f)
		{
			Vector3 vector = Quaternion.Euler(0f, 0f - OffsetAngle, 0f) * data.transform.right.toXZ() * FollowRadius;
			zero = end + vector;
		}
		else
		{
			Vector3 vector2 = Quaternion.Euler(0f, OffsetAngle, 0f) * -data.transform.right.toXZ() * FollowRadius;
			zero = end + vector2;
		}
		zero.y += FollowHeight;
		return zero;
	}

	private Vector3 Damp(Vector3 initial, Vector3 dampTime, float deltaTime)
	{
		for (int i = 0; i < 3; i++)
		{
			initial.set_Item(i, Damp(initial.get_Item(i), dampTime.get_Item(i), deltaTime));
		}
		return initial;
	}

	private float Damp(float initial, float dampTime, float deltaTime)
	{
		if (dampTime < 0.0001f || Mathf.Abs(initial) < 0.0001f)
		{
			return initial;
		}
		if (deltaTime < 0.0001f)
		{
			return 0f;
		}
		float num = 4.6051702f / dampTime;
		return initial * (1f - Mathf.Exp((0f - num) * deltaTime));
	}
}
