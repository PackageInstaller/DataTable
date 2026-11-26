using Azur.Gameplay.Core;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public class WorldInstanceMoveSetter : BaseMoveSetter
{
	private DoMoveState m_EntityMoveState = new DoMoveState();

	private LogicSetter m_EntityLogicSetter = new LogicSetter();

	private float m_SmoothedY;

	private float m_SmoothedYVelocity;

	private bool m_HasSmoothedY;

	private const float kYSmoothTime = 0.1f;

	public override void RecordMoveParam(LogicMoveDataManager logicMoveData, UnitMoveState moveState, float deltaTime)
	{
		if (!(Owner is WorldNpc { MoveTrack: var moveTrack }))
		{
			return;
		}
		if (moveState.CurrentSpeed <= 0f)
		{
			if (!IsLogicPosInitialized)
			{
				ResetLogicTransform(moveState.CurrentPosition, moveState.CurrentRotation);
			}
			Vector3 position = (LogicPosition = moveState.CurrentPosition);
			LogicRotation = moveState.CurrentRotation;
			logicMoveData.Record(ELogicMoveType.Idle, position, moveState.CurrentRotation, moveState.CurrentVelocity, 0, 0f, chaseFrame: false);
			return;
		}
		if (!IsLogicPosInitialized)
		{
			ResetLogicTransform(moveState.CurrentPosition, moveState.CurrentRotation);
		}
		if (SceneComponent.TryGetCurrentTransform(out var transform))
		{
			Vector3 vector = moveState.CurrentVelocity * deltaTime;
			Vector3 vector2 = LogicPosition + vector;
			Vector3 position2 = transform.position;
			switch (moveTrack)
			{
			case EMoveTrack.VATInstance:
				vector2 = RecordMove_VATInstance(vector2, transform, moveState);
				break;
			case EMoveTrack.VATEntity:
				vector2 = RecordMove_VATEntity(vector2, transform);
				break;
			}
			transform.position = position2;
			LogicPosition = vector2;
			LogicRotation = moveState.CurrentRotation;
			logicMoveData.Record(ELogicMoveType.Move, vector2, moveState.CurrentRotation, moveState.CurrentVelocity, 0, 0f, chaseFrame: false);
		}
	}

	private Vector3 RecordMove_VATInstance(Vector3 newPos, Transform currentTransform, UnitMoveState _moveState)
	{
		if (!(Owner.WorldInstance is VATInstance vATInstance))
		{
			return newPos;
		}
		vATInstance.PredictGroundYAlongSlope(ref newPos, LogicPosition);
		vATInstance.SetPosition(newPos);
		return currentTransform.position;
	}

	private Vector3 RecordMove_VATEntity(Vector3 newPos, Transform currentTransform)
	{
		if (!(Owner.WorldInstance is WorldEntity worldEntity))
		{
			return newPos;
		}
		worldEntity.SetPosition(newPos);
		Vector3 position = currentTransform.position;
		if (worldEntity.worldData == null || worldEntity.worldData.MovementHighLODSource > 0)
		{
			return position;
		}
		newPos.y = position.y;
		return newPos;
	}

	public override void EvaluateLastIdleState(LogicMoveDataManager logicMoveData)
	{
		LogicMoveData lastRecordData = logicMoveData.GetLastRecordData();
		if (lastRecordData != null && lastRecordData.type != ELogicMoveType.Move && SceneComponent.TryGetCurrentTransform(out var transform))
		{
			m_SmoothedY = lastRecordData.position.y;
			m_SmoothedYVelocity = 0f;
			m_HasSmoothedY = true;
			transform.position = lastRecordData.position;
			transform.rotation = lastRecordData.rotation;
		}
	}

	public override void EvaluateMoveParam(LogicMoveDataManager logicMoveData, UnitMoveState moveState, float deltaTime, bool force = false)
	{
		if (moveState.CurrentSpeed <= 0f && !force)
		{
			return;
		}
		Vector3 _position = Vector3.zero;
		Quaternion _rotation = Quaternion.identity;
		ELogicMoveType _type = ELogicMoveType.Idle;
		if (!logicMoveData.Evaluate(logicMoveData.lastEvaluateTime = Mathf.Max(TimeManager.globalTime - LogicUpdateCtrl.Instance.LogicUpdateCtrlUpdateAveDeltaTime, logicMoveData.lastEvaluateTime), ref _position, ref _rotation, ref _type) || !SceneComponent.TryGetCurrentTransform(out var transform))
		{
			return;
		}
		if (_type == ELogicMoveType.Teleport || _type == ELogicMoveType.Idle)
		{
			m_SmoothedY = _position.y;
			m_SmoothedYVelocity = 0f;
			m_HasSmoothedY = true;
			transform.position = _position;
			transform.rotation = _rotation;
			return;
		}
		float y = _position.y;
		if (!m_HasSmoothedY)
		{
			m_SmoothedY = y;
			m_SmoothedYVelocity = 0f;
			m_HasSmoothedY = true;
		}
		else
		{
			m_SmoothedY = Mathf.SmoothDamp(m_SmoothedY, y, ref m_SmoothedYVelocity, 0.1f, float.PositiveInfinity, deltaTime);
		}
		_position.y = m_SmoothedY;
		transform.position = _position;
		transform.rotation = _rotation;
	}

	public override void ApplyMoveParam(UnitMoveState moveState, float deltaTime)
	{
		if (!(moveState.CurrentSpeed <= 0f) && Owner is WorldNpc { MoveTrack: var moveTrack })
		{
			switch (moveTrack)
			{
			case EMoveTrack.VATInstance:
				ApplyMove_VATInstance(moveState, deltaTime);
				break;
			case EMoveTrack.VATEntity:
				ApplyMove_VATEntity(moveState, deltaTime);
				break;
			}
		}
	}

	private void ApplyMove_VATInstance(UnitMoveState moveState, float deltaTime)
	{
		if (Owner.WorldInstance is VATInstance vATInstance)
		{
			Vector3 vector = moveState.CurrentVelocity * deltaTime;
			Vector3 pos = vATInstance.transform.position + vector;
			vATInstance.SetPosition(pos);
			vATInstance.SetRotation(moveState.CurrentRotation);
		}
	}

	private void ApplyMove_VATEntity(UnitMoveState moveState, float deltaTime)
	{
		if (Owner.WorldInstance is WorldEntity worldEntity)
		{
			moveState.CopyToEntityMoveState(m_EntityMoveState);
			m_EntityLogicSetter.ClearData();
			m_EntityLogicSetter.Init(worldEntity.BindHandle);
			m_EntityLogicSetter.SetPosition(m_EntityMoveState, deltaTime);
			m_EntityLogicSetter.SetRotation(m_EntityMoveState);
		}
	}
}
