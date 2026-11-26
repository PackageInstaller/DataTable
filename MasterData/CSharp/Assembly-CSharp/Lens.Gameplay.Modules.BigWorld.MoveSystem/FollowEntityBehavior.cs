using System.Collections.Generic;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CanvasNodes;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class FollowEntityBehavior : MoveBehavior
{
	private enum FindPathState
	{
		None,
		Finding,
		Succ,
		Fail
	}

	private enum StuckType
	{
		None,
		Falling,
		CollisionStuck
	}

	private int _targetId;

	private float _catchUpTime;

	private float _followDistance;

	private float _offsetAngle;

	private float _followRadius;

	private float _shiftingTime;

	private float _targetSpeed;

	private bool _canFollow;

	private float _nearWaypointThresh = 0.1f;

	private bool _findPathAir;

	private const float CheckStuckInternalTime = 1000f;

	private float _curCheckStuckTime;

	private Vector3 _posRecord;

	private List<Vector3> _wayPoints = new List<Vector3>();

	private List<Vector3> _wayPointsCopy = new List<Vector3>();

	private int _wayPointIdx;

	private float _curFindPathTime;

	private bool _wayPointChange;

	private float _disNear = 1.5f;

	private FindPathState _findPathState;

	private bool _reachAllWayPoint;

	private float _continueStuckTime;

	private float _continueStuckFlashTime = 6f;

	private int _findPathId = -1;

	private bool _isStuckFindNearestPos;

	private float _flashMinDis = 6f;

	private float _findNearestNavPointRadius = 5f;

	private Vector3 _canFollowFlashOffset = new Vector3(0f, 0f, -3f);

	private float _canFollowMaxSpeed = 8f;

	private float _chaseMinDis = 6f;

	private float _chasedMaxDis = 2f;

	private float _overStepSlowDownDis = 3f;

	private float _chasingMaxSpeed = 16f;

	private float _chasedDirSlerpWeight = 0.2f;

	private float _flashMinYDis = 3f;

	private float _fallingCheckDis = 20f;

	private float _continueUnStuckTime;

	private float _continueUnStuckCheckTime = 0.5f;

	private float _noneStuckMaxMoveDis;

	private float _noneStuckMaxMoveCheckDis = 3f;

	private HeroEntity _heroEntity;

	private float _circlingAccumTime;

	private bool _isCircleStopped;

	private Vector3 _lockedOffDes;

	private bool _isOffDesLocked;

	private float _stopSpeedThreshold = 0.5f;

	private int _lastOffsetSide;

	private bool _arrivedWhileTargetStopped;

	private bool _insideFollowSphere;

	private const float CircleDetectTime = 0.3f;

	private const float CircleCheckDis = 3f;

	private const float PipelineMaxDirSharpness = 4f;

	private const float PipelineDirSharpnessDenominator = 25f;

	private float _chaseStartDist = -1f;

	public int targetEntityId
	{
		get
		{
			return _targetId;
		}
		set
		{
			_targetId = value;
		}
	}

	public float CatchUpTime
	{
		get
		{
			return _catchUpTime;
		}
		set
		{
			_catchUpTime = value;
		}
	}

	public float FollowDistance
	{
		get
		{
			return _followDistance;
		}
		set
		{
			_followDistance = value;
		}
	}

	public float OffsetAngle
	{
		get
		{
			return _offsetAngle;
		}
		set
		{
			_offsetAngle = value;
		}
	}

	public float FollowRadius
	{
		get
		{
			return _followRadius;
		}
		set
		{
			_followRadius = value;
		}
	}

	public float ShiftingTime
	{
		get
		{
			return _shiftingTime;
		}
		set
		{
			_shiftingTime = value;
		}
	}

	public float TargetSpeed
	{
		get
		{
			return _targetSpeed;
		}
		set
		{
			_targetSpeed = value;
		}
	}

	public bool CanFollow
	{
		get
		{
			return _canFollow;
		}
		set
		{
			_canFollow = value;
		}
	}

	public float NearWaypointThresh
	{
		get
		{
			return _nearWaypointThresh;
		}
		set
		{
			_nearWaypointThresh = value;
		}
	}

	public bool FindPathAir
	{
		get
		{
			return _findPathAir;
		}
		set
		{
			_findPathAir = value;
		}
	}

	public bool IsFindPath { get; set; }

	public bool IsDrawPath { get; set; }

	private static bool ShowWayPoint => false;

	public float FindPathInternalTime { get; set; }

	public override void OnReset()
	{
		_noneStuckMaxMoveDis = 0f;
		_continueUnStuckTime = 0f;
		_isStuckFindNearestPos = false;
		_findPathId = -1;
		_continueStuckTime = 0f;
		_reachAllWayPoint = false;
		_findPathState = FindPathState.None;
		_wayPointChange = false;
		_curFindPathTime = 0f;
		_wayPointIdx = 0;
		_wayPointsCopy.Clear();
		_wayPoints.Clear();
		_curCheckStuckTime = 0f;
		_findPathAir = false;
		_heroEntity = null;
		_circlingAccumTime = 0f;
		_isCircleStopped = false;
		_isOffDesLocked = false;
		_arrivedWhileTargetStopped = false;
		_insideFollowSphere = false;
		_chaseStartDist = -1f;
		base.OnReset();
	}

	public override void Init(EntityHandle entity, DoMoveSystem system)
	{
		base.Init(entity, system);
		Priority = 10;
	}

	public override void Decorate(DoMoveState state)
	{
		if (_heroEntity == null)
		{
			_heroEntity = EntityManager.GetEntity(_targetId).entity as HeroEntity;
		}
		AliveData data = _heroEntity.data;
		Vector3 vector = data.moveProperty.moveDirection;
		bool flag = vector == Vector3.zero;
		AliveEntity aliveEntity = _heroEntity?.data.mountPetEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			vector = aliveEntity.data.moveProperty.moveDirection;
			flag = vector == Vector3.zero;
		}
		if (vector != Vector3.zero)
		{
			vector = vector.normalized;
		}
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		Vector3 vector2 = CalculateTargetPos(data);
		float num = Vector3.Distance(position, CalculateTargetPos(data, isIncludeLandPos: false));
		Vector3 vector3 = CalOffsetDestination(position, vector2);
		StuckType stuckType = CheckIsStuck(position, vector2);
		if ((_targetSpeed < _stopSpeedThreshold) | flag)
		{
			if (!_isOffDesLocked)
			{
				_lockedOffDes = vector3;
				_isOffDesLocked = true;
				vector3 = _lockedOffDes;
			}
			else if (Vector3.Distance(vector3, _lockedOffDes) >= _chaseMinDis)
			{
				_isOffDesLocked = false;
			}
			else
			{
				vector3 = _lockedOffDes;
			}
		}
		else
		{
			_isOffDesLocked = false;
		}
		bool flag2 = IsNearPoint(position, vector3);
		UpdateCircleDetection(position, vector3, flag2, state);
		bool flag3 = flag2 || _isCircleStopped;
		if (!_canFollow)
		{
			if (m_entity.GetEntity<AliveEntity>().data.moveProperty.CurMoveSpeed == 0)
			{
				return;
			}
			if (flag3)
			{
				state.TargetSpeed = 0f;
				Vector3 forward = m_entity.GetEntity<AliveEntity>().transform.forward;
				if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
				{
					forward.y = 0f;
				}
				forward.Normalize();
				state.TargetDirection = forward;
				state.TargetVelocity = Vector3.zero;
				return;
			}
			if (_isStuckFindNearestPos)
			{
				return;
			}
		}
		if (_continueStuckTime > _continueStuckFlashTime)
		{
			StuckFlashToPos(state, data);
			return;
		}
		if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.restrictMoveType == CharacterControlProperty.RestrictMoveType.Water || num > 30f)
		{
			StuckFlashToPos(state, data);
			return;
		}
		if (stuckType != StuckType.None)
		{
			if (stuckType == StuckType.Falling || !IsFindPath)
			{
				StuckFlashToPos(state, data);
				return;
			}
			if (stuckType == StuckType.CollisionStuck && _findPathState != FindPathState.Finding)
			{
				if (_findPathState == FindPathState.Fail)
				{
					StuckFlashToPos(state, data);
					_findPathState = FindPathState.None;
					return;
				}
				if (_findPathState == FindPathState.Succ)
				{
					_findPathState = FindPathState.None;
				}
				if (_findPathState == FindPathState.None)
				{
					NavMeshFindPath(vector3);
				}
			}
		}
		if (!flag)
		{
			_arrivedWhileTargetStopped = false;
		}
		else if (flag3)
		{
			_arrivedWhileTargetStopped = true;
		}
		if (flag && _arrivedWhileTargetStopped)
		{
			state.TargetSpeed = 0f;
			Vector3 forward2 = m_entity.GetEntity<AliveEntity>().transform.forward;
			state.TargetDirection = forward2;
			state.TargetVelocity = Vector3.zero;
			DrawDesPosLine(vector3);
			return;
		}
		state.FsmStateType = EFsmStateType.Run;
		float num2 = 0f;
		Vector3 zero = Vector3.zero;
		if (IsFindPath && !_reachAllWayPoint && _wayPoints.Count > 0)
		{
			if (_wayPoints == null || _wayPoints.Count == 0)
			{
				return;
			}
			if (_wayPointChange)
			{
				_wayPointsCopy.Clear();
				_wayPointsCopy.AddRange(_wayPoints);
				_wayPointChange = false;
				_wayPointIdx = 0;
			}
			if (!CheckWayPointReach())
			{
				_reachAllWayPoint = true;
				return;
			}
			_reachAllWayPoint = false;
			_isStuckFindNearestPos = false;
			float num3 = 0f;
			for (int i = _wayPointIdx + 1; i < _wayPointsCopy.Count; i++)
			{
				int value = i + 1;
				value = Mathf.Clamp(value, 0, _wayPointsCopy.Count - 1);
				num3 += Vector3.Distance(_wayPointsCopy.get_Item(i), _wayPointsCopy.get_Item(value));
			}
			num3 += Vector3.Distance(_wayPointsCopy.get_Item(_wayPointsCopy.Count - 1), vector3) + Vector3.Distance(position, _wayPointsCopy.get_Item(_wayPointIdx));
			Vector3 normalized = (_wayPointsCopy.get_Item(_wayPointIdx) - position).normalized;
			float alignedTargetSpeed = ((vector.sqrMagnitude > 0.001f) ? (Mathf.Max(0f, Vector3.Dot(vector, normalized)) * _targetSpeed) : 0f);
			num2 = CalcCatchUpSpeed(num3, alignedTargetSpeed);
			if (num3 >= _chaseMinDis)
			{
				zero = _wayPointsCopy.get_Item(_wayPointIdx) - position;
			}
			else
			{
				zero = _wayPointsCopy.get_Item(_wayPointIdx) - position;
				if (vector != Vector3.zero)
				{
					float t = Mathf.Clamp01(num3 / _chaseMinDis);
					zero = Vector3.Slerp(vector, zero, t);
				}
			}
			if (zero.x == 0f && zero.z == 0f && zero.y != 0f)
			{
				_reachAllWayPoint = true;
				_wayPoints.Clear();
				_wayPointsCopy.Clear();
			}
		}
		else
		{
			_isStuckFindNearestPos = false;
			if (flag3)
			{
				Vector3 rhs = vector3 - position;
				float num4 = Vector3.Distance(position, vector3);
				if (Vector3.Dot(m_entity.GetEntity<AliveEntity>().transform.forward, rhs) <= 0f && _targetSpeed > 0f)
				{
					float t2 = Mathf.Clamp01(num4 / _nearWaypointThresh);
					num2 = _targetSpeed * Mathf.Lerp(0.9f, 0.2f, t2);
					zero = ((vector != Vector3.zero) ? vector.normalized : m_entity.GetEntity<AliveEntity>().transform.forward);
				}
				else
				{
					num2 = _targetSpeed;
					if (vector != Vector3.zero)
					{
						float t3 = Mathf.Lerp(0.5f, 0.15f, Mathf.Clamp01(_targetSpeed / _canFollowMaxSpeed));
						zero = ((!(rhs.sqrMagnitude > 0.01f)) ? vector.normalized : Vector3.Slerp(vector.normalized, rhs.normalized, t3));
					}
					else
					{
						zero = m_entity.GetEntity<AliveEntity>().transform.forward;
					}
				}
			}
			else
			{
				Vector3 rhs2 = vector3 - position;
				float num5 = Vector3.Distance(position, vector3);
				if (Vector3.Dot(m_entity.GetEntity<AliveEntity>().transform.forward, rhs2) <= 0f && _targetSpeed > 0f)
				{
					float t4 = Mathf.Clamp01(num5 / _overStepSlowDownDis);
					num2 = _targetSpeed * Mathf.Lerp(0.2f, 0.1f, t4);
					_ = vector3 - position;
					zero = ((!(vector != Vector3.zero)) ? m_entity.GetEntity<AliveEntity>().transform.forward : vector.normalized);
				}
				else
				{
					Vector3 normalized2 = (vector3 - position).normalized;
					float alignedTargetSpeed2 = ((vector.sqrMagnitude > 0.001f) ? (Mathf.Max(0f, Vector3.Dot(vector, normalized2)) * _targetSpeed) : 0f);
					if (num5 >= _chaseMinDis)
					{
						num2 = CalcCatchUpSpeed(num5, alignedTargetSpeed2);
						zero = vector3 - position;
					}
					else
					{
						num2 = CalcCatchUpSpeed(num5, alignedTargetSpeed2);
						zero = vector3 - position;
						if (vector != Vector3.zero)
						{
							float t5 = Mathf.Clamp01(num5 / _chaseMinDis);
							zero = Vector3.Slerp(vector, zero, t5);
						}
					}
				}
			}
		}
		DrawDesPosLine(vector3);
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			zero.y = 0f;
		}
		if (zero.sqrMagnitude < 0.0001f)
		{
			zero = m_entity.GetEntity<AliveEntity>().transform.forward;
		}
		else
		{
			zero.Normalize();
		}
		num2 = Mathf.Clamp(num2, 0f, _chasingMaxSpeed);
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air && state.CurrentDirection != Vector3.zero && !flag)
		{
			float t6 = 1f - Mathf.Exp(-3f * TimeManager.globalDeltaTime);
			zero = Vector3.Slerp(state.CurrentDirection, zero, t6).normalized;
		}
		if (_isOffDesLocked)
		{
			float num6 = Vector3.Distance(position.toXZ(), vector3.toXZ());
			if (num6 < _overStepSlowDownDis)
			{
				num2 *= Mathf.Clamp01(num6 / _overStepSlowDownDis);
			}
			if (num2 < 0.1f)
			{
				num2 = 0f;
			}
		}
		state.TargetSpeed = num2;
		state.TargetDirection = zero;
		if (flag & flag3)
		{
			state.TargetVelocity = Vector3.zero;
		}
		else
		{
			state.TargetVelocity = zero * state.TargetSpeed;
		}
	}

	private Vector3 CalculateTargetPos(AliveData targetData, bool isIncludeLandPos = true)
	{
		if (isIncludeLandPos)
		{
			Vector3 landPos = m_entity.GetEntity<AliveEntity>().data.aiProperty.LandPos;
			if (landPos != Vector3.zero && m_entity.GetEntity<AliveEntity>().data.aiProperty.LandType != CheckEntityIsChangeMoveType.MoveTypeTransition.None)
			{
				return landPos;
			}
		}
		AliveEntity aliveEntity = _heroEntity?.data.mountPetEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || (aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air && aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Glide && aliveEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.HookAir))
		{
			return aliveEntity?.data.transform.position ?? targetData.transform.position;
		}
		Vector3 position = aliveEntity.data.transform.position;
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			return position;
		}
		position.y += 8f;
		WorldSceneManager.GetPositionHeight(position, out var height, out var waterDepth);
		if (height > float.MinValue)
		{
			float num = height;
			if (waterDepth > float.MinValue && waterDepth > 0f)
			{
				num += waterDepth;
			}
			position.y = num;
			return position;
		}
		position.y -= 8f;
		return position;
	}

	private bool IsNearPoint(Vector3 a, Vector3 b)
	{
		return (a - b).ToVector2XZ().sqrMagnitude < _nearWaypointThresh * _nearWaypointThresh;
	}

	private float CalcCatchUpSpeed(float currentDist, float alignedTargetSpeed)
	{
		if (_catchUpTime <= 0f)
		{
			return alignedTargetSpeed + currentDist;
		}
		if (currentDist <= _nearWaypointThresh)
		{
			_chaseStartDist = -1f;
			return alignedTargetSpeed;
		}
		if (_chaseStartDist < 0f || currentDist > _chaseStartDist * 1.5f)
		{
			_chaseStartDist = currentDist;
		}
		float num = Mathf.Log(_chaseStartDist / _nearWaypointThresh) / _catchUpTime;
		float num2 = currentDist * num;
		return alignedTargetSpeed + num2;
	}

	private void NavMeshFindPath(Vector3 tarPos)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 position = entity.transform.position;
		float radius = entity.characterMovement.radius;
		_findPathState = FindPathState.Finding;
		if (_findPathAir)
		{
			_findPathId = NavMeshManager.CalculatePath(position, tarPos, OnPathFinded, OnPathFindFail, radius, 1f, PathFinder.GraphType.Air);
			return;
		}
		float agentWadeDepth = entity.data.characterControlProperty.MinSwimmingDepth();
		PathFinder.ETagFlag eTagFlag = PathFinder.ETagFlag.None;
		if (entity.data.controlProperty.CanGround)
		{
			eTagFlag |= PathFinder.ETagFlag.Ground;
		}
		if (entity.data.controlProperty.CanWaterSurface)
		{
			eTagFlag |= PathFinder.ETagFlag.Water;
		}
		_findPathId = NavMeshManager.CalculatePath(position, tarPos, OnPathFinded, OnPathFindFail, radius, agentWadeDepth, PathFinder.GraphType.World, eTagFlag, optimizedPath: false);
	}

	private void OnPathFinded(List<Vector3> path)
	{
		_findPathId = -1;
		_wayPoints.Clear();
		_wayPoints.AddRange(path);
		_wayPointChange = true;
		_findPathState = FindPathState.Succ;
		_reachAllWayPoint = false;
		DrawFindPath(_wayPoints);
	}

	private void OnPathFindFail()
	{
		_findPathId = -1;
		_reachAllWayPoint = true;
		_findPathState = FindPathState.Fail;
	}

	private bool CheckWayPointReach()
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		Vector3 b = _wayPointsCopy.get_Item(_wayPointIdx);
		float num = Vector3.Distance(position, b);
		float num2 = m_entity.GetEntity<AliveEntity>().data.moveProperty.CurMoveSpeed / 10 + _disNear;
		if (num < num2)
		{
			int wayPointIdx = _wayPointIdx + 1;
			_wayPointIdx = wayPointIdx;
			if (_wayPointIdx >= _wayPointsCopy.Count)
			{
				return false;
			}
		}
		return true;
	}

	private StuckType CheckIsStuck(Vector3 curPos, Vector3 tarPos)
	{
		Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement = m_entity.GetEntity<AliveEntity>().characterMovement;
		if (characterMovement.collisionFlags == CollisionFlags.None)
		{
			_continueUnStuckTime += TimeManager.globalDeltaTime;
			if (_continueUnStuckTime > _continueUnStuckCheckTime)
			{
				_continueStuckTime = 0f;
			}
			if (_curCheckStuckTime == 0f)
			{
				_curCheckStuckTime = TimeManager.globalTime;
				_posRecord = curPos;
			}
			if ((TimeManager.globalTime - _curCheckStuckTime) * 1000f > 1000f)
			{
				_curCheckStuckTime = TimeManager.globalTime;
				_posRecord = curPos;
				if (m_entity.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.JumpLoop && Mathf.Abs(curPos.y - tarPos.y) > _fallingCheckDis)
				{
					return StuckType.Falling;
				}
				if (m_entity.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.Run && m_entity.GetEntity<AliveEntity>().data.moveProperty.CurMoveSpeed > 0 && _noneStuckMaxMoveDis < _noneStuckMaxMoveCheckDis && _targetSpeed == 0f && tarPos.y - curPos.y > _flashMinYDis)
				{
					_noneStuckMaxMoveDis = 0f;
					return StuckType.CollisionStuck;
				}
				_noneStuckMaxMoveDis = 0f;
			}
			else
			{
				float num = Vector3.Distance(curPos.toXZ(), _posRecord.toXZ());
				if (num > _noneStuckMaxMoveDis)
				{
					_noneStuckMaxMoveDis = num;
				}
			}
			return StuckType.None;
		}
		float num2 = 1000f;
		if (_findPathAir)
		{
			num2 = 3000f;
			if (characterMovement.collisionFlags != CollisionFlags.Below)
			{
				_continueStuckTime += TimeManager.globalDeltaTime;
			}
			else
			{
				_continueStuckTime = 0f;
			}
		}
		else
		{
			_continueStuckTime += TimeManager.globalDeltaTime;
		}
		_curCheckStuckTime = TimeManager.globalTime;
		_posRecord = curPos;
		if (_continueStuckTime * 1000f > num2)
		{
			_continueUnStuckTime = 0f;
			return StuckType.CollisionStuck;
		}
		return StuckType.None;
	}

	private void StuckFlashToPos(DoMoveState state, AliveData target)
	{
		if (_findPathId != -1)
		{
			NavMeshManager.StopFind(_findPathId);
			_findPathId = -1;
			_findPathState = FindPathState.None;
		}
		_continueStuckTime = 0f;
		if (m_entity.GetEntity<AliveEntity>().data.aiProperty.LandPos != Vector3.zero && m_entity.GetEntity<AliveEntity>().data.aiProperty.LandType != CheckEntityIsChangeMoveType.MoveTypeTransition.None)
		{
			m_entity.GetEntity<AliveEntity>().data.aiProperty.LandPos = Vector3.zero;
			m_entity.GetEntity<AliveEntity>().data.aiProperty.LandType = CheckEntityIsChangeMoveType.MoveTypeTransition.None;
		}
		Vector3 vector = CalculateTargetPos(target, isIncludeLandPos: false);
		if (Vector3.Distance(m_entity.GetEntity<AliveEntity>().transform.position, vector) > _flashMinDis)
		{
			PetEntity.CalculateEnterPosAndMoveType(m_entity.entity as PetEntity, vector, BattleConfigManager.Data.petEnterOffset, StuckFlashToPosSuccCB, StuckFlashToPosFailCB);
		}
		state.CurrentSpeed = 0f;
		state.CurrentDirection = Vector3.zero;
		state.TargetSpeed = 0f;
		state.TargetDirection = Vector3.zero;
		_isStuckFindNearestPos = true;
		_wayPointsCopy.Clear();
		_wayPointIdx = 0;
		_wayPoints.Clear();
		_wayPointChange = true;
		_curCheckStuckTime = TimeManager.globalTime;
	}

	private void StuckFlashToPosFailCB()
	{
		m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(_heroEntity.transform.forward));
	}

	private void StuckFlashToPosSuccCB(Vector3 pos)
	{
		string mediaPackName = BattleConfigManager.Data.petSwitchEnterEffectName;
		if (BattleManager.IsInBattle(m_entity))
		{
			mediaPackName = BattleConfigManager.Data.petSwitchEnterEffectNameInBattle;
		}
		m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.LookRotation(_heroEntity.transform.forward));
		m_entity.GetEntity<AliveEntity>().SetPosition(pos, forceMovement: true);
		MediaPackUtility.MediaPackPlay(mediaPackName, m_entity, BattleConfigManager.Data.petFlashEffectDuration, EEffectBindType.Local, "HitPoint", Vector3.zero, EEffectBindTarget.Self, isUseWorldEffectScale: true);
	}

	private Vector3 CalOffsetDestination(Vector3 start, Vector3 end)
	{
		Vector3 landPos = m_entity.GetEntity<AliveEntity>().data.aiProperty.LandPos;
		if (landPos != Vector3.zero && m_entity.GetEntity<AliveEntity>().data.aiProperty.LandType != CheckEntityIsChangeMoveType.MoveTypeTransition.None)
		{
			return landPos;
		}
		Vector3 zero = Vector3.zero;
		Vector3 normalized = (start - end).normalized;
		AliveData aliveData = EntityManager.GetEntity(_targetId).entity.data as AliveData;
		if (Vector3.Dot(aliveData.transform.right.toXZ(), normalized.toXZ()) > 0f)
		{
			Vector3 vector = Quaternion.Euler(0f, 0f - _offsetAngle, 0f) * aliveData.transform.right.toXZ() * _followRadius;
			zero = end + vector;
		}
		else
		{
			Vector3 vector2 = Quaternion.Euler(0f, _offsetAngle, 0f) * -aliveData.transform.right.toXZ() * _followRadius;
			zero = end + vector2;
		}
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
		{
			return zero;
		}
		zero.y += 8f;
		WorldSceneManager.GetPositionHeight(zero, out var height, out var waterDepth);
		if (height > float.MinValue)
		{
			float num = height;
			if (waterDepth > float.MinValue && waterDepth > 0f)
			{
				num += waterDepth;
			}
			zero.y = num;
			return zero;
		}
		zero.y -= 8f;
		return zero;
	}

	private void UpdateCircleDetection(Vector3 curPos, Vector3 offDes, bool isNearTarget, DoMoveState state)
	{
		float num = Vector3.Distance(curPos.toXZ(), offDes.toXZ());
		if (isNearTarget || num >= 3f)
		{
			_circlingAccumTime = 0f;
			_isCircleStopped = false;
			return;
		}
		float currentSpeed = state.CurrentSpeed;
		if (currentSpeed < 0.1f)
		{
			_circlingAccumTime = 0f;
			return;
		}
		float dirChangeSlerpTime = m_system.MMovePipeLine.DirChangeSlerpTime;
		float value = Mathf.Max((dirChangeSlerpTime != 0f) ? dirChangeSlerpTime : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.moveDirAngularVelocity), currentSpeed * currentSpeed / 25f);
		value = Mathf.Clamp(value, 0f, 4f);
		if (value <= 0f || currentSpeed / num > value)
		{
			_circlingAccumTime += TimeManager.globalDeltaTime;
		}
		else
		{
			_circlingAccumTime = Mathf.Max(0f, _circlingAccumTime - TimeManager.globalDeltaTime * 2f);
		}
		if (_circlingAccumTime > 0.3f)
		{
			_isCircleStopped = true;
			_circlingAccumTime = 0f;
		}
	}

	private void DrawDesPosLine(Vector3 desPos)
	{
	}

	private void DrawFindPath(List<Vector3> wayPoints)
	{
	}
}
