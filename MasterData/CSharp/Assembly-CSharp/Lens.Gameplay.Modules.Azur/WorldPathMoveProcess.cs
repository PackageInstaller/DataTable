using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Graph.BevTree;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldPathMoveProcess : BaseProcess
{
	private int m_EntityId;

	private Vector3 m_OriginalDestination;

	private Vector3 m_Destination;

	private bool m_DestinationGroundAttach;

	private bool m_EnablePreciseArrival;

	private float m_Precision;

	private float m_MoveLimitTime;

	private float m_StuckMaxTime;

	private float m_MoveSpeedValue;

	private EWorldMoveSpeedType m_MoveSpeedType;

	private EStuckProcess m_FailActionType;

	private float m_DirChangeSlerpTime;

	private DoMoveHandler m_MoveHandler;

	protected MovePostPipeline m_MovePostPipeline;

	private float m_ElapsedTime;

	private bool m_IsSteeringSuccess;

	private bool m_IsWaitintSpeedZero;

	public static WorldPathMoveProcess GetProcess(int entityId, Vector3 destination, bool destinationGroundAttach, float precision, EWorldMoveSpeedType speedType, float speedValue, float moveLimitTime, float stuckMaxTime, EStuckProcess failActionType, float dirChangeSlerpTime = 0f, Action endCallBack = null)
	{
		WorldPathMoveProcess worldPathMoveProcess = ClassManager.Get<WorldPathMoveProcess>();
		worldPathMoveProcess.m_EntityId = entityId;
		worldPathMoveProcess.m_OriginalDestination = destination;
		worldPathMoveProcess.m_DestinationGroundAttach = destinationGroundAttach;
		worldPathMoveProcess.m_Precision = precision;
		worldPathMoveProcess.m_MoveSpeedType = speedType;
		worldPathMoveProcess.m_MoveSpeedValue = speedValue;
		worldPathMoveProcess.m_MoveLimitTime = moveLimitTime;
		worldPathMoveProcess.m_StuckMaxTime = stuckMaxTime;
		worldPathMoveProcess.m_FailActionType = failActionType;
		worldPathMoveProcess.m_DirChangeSlerpTime = dirChangeSlerpTime;
		worldPathMoveProcess.Init(endCallBack);
		return worldPathMoveProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_MoveHandler?.Kill();
		m_MoveHandler = null;
		m_EnablePreciseArrival = false;
		m_MovePostPipeline?.ResetPreciseCorrection();
		m_MovePostPipeline = null;
		m_ElapsedTime = 0f;
		m_IsSteeringSuccess = false;
		m_IsWaitintSpeedZero = false;
		m_EntityId = 0;
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_ElapsedTime = 0f;
		m_IsSteeringSuccess = false;
		m_IsWaitintSpeedZero = false;
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		DoMoveSystem.PostPipelineType ppType = ((entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air) ? DoMoveSystem.PostPipelineType.Air : DoMoveSystem.PostPipelineType.World);
		if (m_DestinationGroundAttach)
		{
			GroundCheckPos(m_OriginalDestination, out m_Destination);
		}
		else
		{
			m_Destination = m_OriginalDestination;
		}
		m_MoveHandler = entity.DoMoveToWorldPoint(m_Destination, isCloseRVO: false, null, ppType);
		m_MoveHandler.WithHandlerAutoFinish(autoFinish: false);
		m_MoveHandler.WithAutoFinish(autoFinish: true);
		m_MoveHandler.WithSpeedAcceleration(0f);
		m_MoveHandler.WithAngularVelocity(360f);
		m_MoveHandler.WithDirChangeSlerpTime(m_DirChangeSlerpTime);
		if (m_DestinationGroundAttach)
		{
			m_EnablePreciseArrival = true;
			m_MovePostPipeline = m_MoveHandler.GetPostPipeline();
			if (m_MovePostPipeline != null)
			{
				m_MovePostPipeline.requirePreciseDestination = true;
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionTarget", m_Destination);
				float num = m_Precision + 1f;
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionDistance", num);
				float num2 = 5f;
				if (m_MoveHandler.GetSteeringBehavior<WorldMoveBehavior>() is WorldMoveBehavior worldMoveBehavior)
				{
					num2 = Mathf.Max(worldMoveBehavior.GetSpeed(), 1f);
				}
				float value = 2f * num / num2;
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionDuration", value);
				m_MovePostPipeline.SetPipeLineParam("precisePosCorrectionCurve", AnimationCurve.Linear(0f, 0f, 1f, 1f));
			}
			else
			{
				m_EnablePreciseArrival = false;
			}
		}
		else
		{
			m_EnablePreciseArrival = false;
		}
		if (m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
		{
			worldPathMoveBehavior.NearWaypointThresh = m_Precision;
			worldPathMoveBehavior.FindPathInternalTime = 3000f;
			worldPathMoveBehavior.StuckMaxTime = m_StuckMaxTime;
			worldPathMoveBehavior.AutoChangeThreshold = true;
			worldPathMoveBehavior.SetWorldMoveSpeed(m_MoveSpeedType, m_MoveSpeedValue);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		if (entity == null)
		{
			End();
			return;
		}
		if (ShouldCheckPreciseCorrection())
		{
			if (CheckPreciseCorrection() || m_IsWaitintSpeedZero)
			{
				return;
			}
		}
		else if (m_IsWaitintSpeedZero)
		{
			CheckSpeedZero();
			return;
		}
		m_ElapsedTime += deltaTime;
		if (!m_MoveHandler.IsValid || m_MoveHandler.IsFinish())
		{
			if (m_MoveHandler.IsValid && m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
			{
				if (worldPathMoveBehavior.FindPathState == WorldPathMoveBehavior.EFindPathState.Fail)
				{
					OnSteeringFail();
				}
				else
				{
					Vector3 vector = entity.data.GetPosition() - m_Destination;
					vector.y = 0f;
					float num = m_Precision;
					if (entity.characterMovement.collider is CapsuleCollider { center: var center } capsuleCollider)
					{
						center.y = 0f;
						num += center.magnitude + capsuleCollider.radius + 0.5f;
					}
					if (vector.sqrMagnitude > num * num)
					{
						OnSteeringFail();
					}
					else
					{
						OnSteeringSuccess();
					}
				}
			}
			else
			{
				OnSteeringSuccess();
			}
			TryEndAction();
		}
		else if (m_MoveLimitTime > 0f && m_ElapsedTime > m_MoveLimitTime)
		{
			m_MoveHandler.Kill();
			OnSteeringFail();
			TryEndAction();
		}
		else if (m_MoveHandler.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior2 && worldPathMoveBehavior2.IsInStuck())
		{
			EventAdapter<EGraphEvent>.instance.Dispatch(EGraphEvent.OnMoveFailStuck, VarList.Get() < entity.data.entityId);
			m_MoveHandler.Kill();
			OnSteeringFail();
			TryEndAction();
		}
	}

	protected override void OnEnd()
	{
		m_MoveHandler?.Kill();
		m_MoveHandler = null;
		m_MovePostPipeline?.ResetPreciseCorrection();
		m_MovePostPipeline = null;
		m_IsSteeringSuccess = false;
		m_IsWaitintSpeedZero = false;
	}

	private void TryEndAction()
	{
		m_IsWaitintSpeedZero = true;
		if (ShouldCheckPreciseCorrection())
		{
			CheckPreciseCorrection();
			return;
		}
		m_MoveHandler?.Kill();
		m_MoveHandler = null;
		CheckSpeedZero();
	}

	private void CheckSpeedZero()
	{
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		if (entity == null)
		{
			End();
		}
		else if (entity.data.moveProperty.CurMoveSpeed < 0.01f)
		{
			End();
		}
	}

	private void OnSteeringSuccess()
	{
		m_IsSteeringSuccess = true;
	}

	private void OnSteeringFail()
	{
		m_IsSteeringSuccess = false;
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		if (m_FailActionType == EStuckProcess.TransferImmediately)
		{
			Vector3 nearest;
			if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				entity.SetWorldPosition(m_Destination);
			}
			else if (NavmeshHelper.SamplePosition(m_Destination, out nearest, 2f))
			{
				entity.SafeSetPosition(nearest);
			}
			m_EnablePreciseArrival = false;
			m_MovePostPipeline?.ResetPreciseCorrection();
		}
	}

	private void GroundCheckPos(Vector3 oldPos, out Vector3 newPos)
	{
		newPos = oldPos;
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		LayerMask layerMask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("Terrain"));
		float num = 5f;
		CharacterMovement characterMovement = entity.characterMovement;
		float radius = characterMovement.radius;
		float height = characterMovement.height;
		Vector3 footOffset = characterMovement.GetFootOffset();
		float num2 = height * 0.5f;
		Vector3 vector = oldPos - footOffset + num2 * Vector3.up + Vector3.up * (num2 + radius);
		Vector3 direction = -1f * Vector3.up;
		if (Physics.CapsuleCast(vector, vector, radius, direction, out var hitInfo, 2f * height + num, layerMask))
		{
			newPos.y = hitInfo.point.y;
			newPos += footOffset;
		}
	}

	private bool ShouldCheckPreciseCorrection()
	{
		if (m_EnablePreciseArrival)
		{
			return m_MovePostPipeline != null;
		}
		return false;
	}

	private bool CheckPreciseCorrection()
	{
		if (m_MovePostPipeline.precisePosCorrectionState == MovePostPipeline.EPrecisePosCorrectionState.Finished)
		{
			End();
			return true;
		}
		return false;
	}
}
