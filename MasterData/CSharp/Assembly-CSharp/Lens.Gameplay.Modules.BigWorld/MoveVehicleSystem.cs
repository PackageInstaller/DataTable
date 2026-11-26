using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.STP;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MoveVehicleSystem : BaseManualUpdateSystem, ITransmit, IMoveVehicleExecutorContext
{
	private sealed class CachedControlData
	{
		public EMoveVehicleActionType actionType;

		private readonly VarList m_VarListCopy = new VarList();

		private bool m_HasVarList;

		public void CopyFrom(MoveVehicleControlData source)
		{
			actionType = source.actionType;
			m_VarListCopy.Clear();
			if (source.varList != null && source.varList.count > 0)
			{
				m_VarListCopy.AddVarList(source.varList);
				m_HasVarList = true;
			}
			else
			{
				m_HasVarList = false;
			}
		}

		public VarList GetVarList()
		{
			if (!m_HasVarList)
			{
				return null;
			}
			return m_VarListCopy;
		}

		public void Clear()
		{
			m_VarListCopy.Clear();
			m_HasVarList = false;
		}
	}

	private sealed class PathView
	{
		private readonly List<Vector3> _points;

		private readonly List<float> _angles;

		private readonly List<Quaternion> _rotations;

		private readonly List<int> _stpIds;

		public int CurrentStep { get; private set; }

		public int Count => _points?.Count ?? 0;

		public PathView(List<Vector3> points, List<float> angles, List<Quaternion> rotations, List<int> stpIds, int initialStep)
		{
			_points = points;
			_angles = angles;
			_rotations = rotations;
			_stpIds = stpIds;
			SetStep(initialStep);
		}

		public void SetStep(int step)
		{
			if (Count == 0)
			{
				CurrentStep = 0;
				return;
			}
			if (step < 0 || step >= Count)
			{
				step = 0;
			}
			CurrentStep = step;
		}

		private bool TryGetIndex(int stepOffset, out int index)
		{
			index = 0;
			if (Count == 0)
			{
				return false;
			}
			int num = CurrentStep + stepOffset;
			num %= Count;
			if (num < 0)
			{
				num += Count;
			}
			index = num;
			return true;
		}

		public bool TryGetTargetPosition(int stepOffset, out Vector3 pos)
		{
			pos = default;
			if (!TryGetIndex(stepOffset, out var index))
			{
				return false;
			}
			pos = _points.get_Item(index);
			return true;
		}

		public bool TryGetTargetRotation(int stepOffset, out Quaternion rot)
		{
			rot = Quaternion.identity;
			if (_rotations == null || _rotations.Count == 0)
			{
				return false;
			}
			if (!TryGetIndex(stepOffset, out var index))
			{
				return false;
			}
			if (index < 0 || index >= _rotations.Count)
			{
				return false;
			}
			rot = _rotations.get_Item(index);
			return true;
		}

		public bool TryGetTargetSTPId(int stepOffset, out int stpId)
		{
			stpId = 0;
			if (_stpIds == null || _stpIds.Count == 0)
			{
				return false;
			}
			if (!TryGetIndex(stepOffset, out var index))
			{
				return false;
			}
			if (index < 0 || index >= _stpIds.Count)
			{
				return false;
			}
			stpId = _stpIds.get_Item(index);
			return true;
		}
	}

	private sealed class MoveExecutor : IMoveVehicleExecutor
	{
		private readonly IMoveVehicleExecutorContext _ctx;

		private DoMoveHandler m_MoveHandle;

		private bool m_IsMoving;

		private float m_CurrentMoveSpeed = 5f;

		private float m_MoveRotationSpeed;

		private Action<int, Vector3> m_MoveReachTargetCallbackFromVarList;

		public bool IsRunning => m_IsMoving;

		public bool IsMovingTowardCurrentTarget => false;

		public bool ShouldAutoContinue => false;

		public MoveExecutor(IMoveVehicleExecutorContext ctx)
		{
			_ctx = ctx;
		}

		public void Enter(VarList varList, Rigidbody targetRigidbody)
		{
			m_MoveReachTargetCallbackFromVarList = null;
			m_MoveRotationSpeed = 0f;
			if (varList != null && varList.count >= 2 && varList.GetObject(1) is Action<int, Vector3> moveReachTargetCallbackFromVarList)
			{
				m_MoveReachTargetCallbackFromVarList = moveReachTargetCallbackFromVarList;
			}
			if (varList != null && varList.count > 0)
			{
				float num = varList.GetFloat(0);
				if (num > 0f)
				{
					m_CurrentMoveSpeed = num;
				}
			}
			if (varList != null && varList.count >= 3)
			{
				float num2 = varList.GetFloat(2);
				if (num2 > 0f)
				{
					m_MoveRotationSpeed = num2;
				}
			}
			if (_ctx.GetWaitingForCallback())
			{
				_ctx.SetWaitingForCallback(value: false);
			}
			if ((varList == null) ? GetTargetForCurrentStep(out var target) : _ctx.RequestMoveToNextStep(out target))
			{
				StartMoveToPosition(target);
			}
		}

		private bool GetTargetForCurrentStep(out Vector3 target)
		{
			target = default;
			IReadOnlyList<Vector3> pathPoints = _ctx.GetPathPoints();
			int currentStep = _ctx.GetCurrentStep();
			if (pathPoints == null || pathPoints.Count == 0 || currentStep < 0 || currentStep >= pathPoints.Count)
			{
				return false;
			}
			target = pathPoints.get_Item(currentStep);
			return true;
		}

		private void StartMoveToPosition(Vector3 targetPos)
		{
			WorldEntity worldEntity = _ctx.GetWorldEntity();
			if (worldEntity == null)
			{
				return;
			}
			if (m_MoveHandle != null)
			{
				m_MoveHandle.Kill();
				m_MoveHandle = null;
			}
			m_MoveHandle = worldEntity.DoMoveToWorldPoint(targetPos);
			if (m_MoveHandle != null)
			{
				if (m_MoveHandle.GetSteeringBehavior<WorldPathMoveBehavior>() is WorldPathMoveBehavior worldPathMoveBehavior)
				{
					worldPathMoveBehavior.SetWorldMoveSpeed(EWorldMoveSpeedType.Walk, m_CurrentMoveSpeed);
				}
				m_MoveHandle.WithAutoFinish(autoFinish: true);
				m_IsMoving = true;
			}
		}

		public void Update()
		{
			if (m_MoveHandle != null && m_IsMoving && (!m_MoveHandle.IsValid || m_MoveHandle.IsFinish()))
			{
				m_IsMoving = false;
				m_MoveHandle = null;
				int currentStep = _ctx.GetCurrentStep();
				IReadOnlyList<Vector3> pathPoints = _ctx.GetPathPoints();
				Vector3 arg = ((pathPoints != null && currentStep < pathPoints.Count) ? pathPoints.get_Item(currentStep) : Vector3.zero);
				Action<int, Vector3> moveReachTargetCallbackFromVarList = m_MoveReachTargetCallbackFromVarList;
				m_MoveReachTargetCallbackFromVarList = null;
				if (moveReachTargetCallbackFromVarList != null)
				{
					moveReachTargetCallbackFromVarList(currentStep, arg);
				}
				else
				{
					_ctx.OnMoveReachTarget?.Invoke(currentStep, arg);
				}
				if (_ctx.OnReachPathPoint != null)
				{
					_ctx.SetWaitingForCallback(value: true);
					_ctx.OnReachPathPoint(currentStep, arg);
				}
			}
		}

		public void UpdateDeltaTime(float deltaTime)
		{
			if (m_IsMoving && m_MoveHandle != null)
			{
				ApplyDoMoveRotation(deltaTime);
			}
		}

		private void ApplyDoMoveRotation(float deltaTime)
		{
			AliveEntity aliveEntity = _ctx.GetAliveEntity();
			if (aliveEntity == null)
			{
				return;
			}
			IReadOnlyList<Vector3> pathPoints = _ctx.GetPathPoints();
			if (pathPoints == null || pathPoints.Count == 0)
			{
				return;
			}
			int currentStep = _ctx.GetCurrentStep();
			if (currentStep < 0 || currentStep >= pathPoints.Count)
			{
				return;
			}
			Vector3 vector = pathPoints.get_Item(currentStep);
			Vector3 position = aliveEntity.data.transform.position;
			Vector3 normalized = (vector - position).normalized;
			if (!(normalized.sqrMagnitude < 0.01f))
			{
				Quaternion quaternion = Quaternion.LookRotation(normalized);
				if (m_MoveRotationSpeed <= 0f)
				{
					aliveEntity.SetRotation(quaternion);
					return;
				}
				Quaternion rotation = aliveEntity.data.transform.rotation;
				float maxDegreesDelta = m_MoveRotationSpeed * deltaTime;
				aliveEntity.SetRotation(Quaternion.RotateTowards(rotation, quaternion, maxDegreesDelta));
			}
		}

		public float GetCurrentSpeed(AliveEntity entity)
		{
			if (!m_IsMoving)
			{
				return 0f;
			}
			if (entity != null && entity.characterMovement != null)
			{
				return entity.characterMovement.velocity.magnitude;
			}
			return m_CurrentMoveSpeed;
		}

		public void Reset()
		{
			if (m_MoveHandle != null)
			{
				m_MoveHandle.Kill();
				m_MoveHandle = null;
			}
			m_IsMoving = false;
			m_MoveReachTargetCallbackFromVarList = null;
			m_MoveRotationSpeed = 0f;
		}
	}

	private sealed class AccelMoveExecutor : IMoveVehicleExecutor
	{
		private enum AccelPhase
		{
			Rotating,
			Moving,
			ArrivalRotating
		}

		private readonly IMoveVehicleExecutorContext _ctx;

		private AccelPhase m_Phase;

		private const float k_FacingThreshold = 5f;

		private const float k_DecelerateMinSpeed = 1f;

		private const float k_TranslateArriveThreshold = 0.001f;

		private Vector3 m_AccelVelocity = Vector3.zero;

		private float m_Acceleration = 5f;

		private float m_MaxSpeed = 10f;

		private float m_ArriveThreshold = 0.5f;

		private float m_AccelRotationSpeed;

		private float m_ApproachDistanceThreshold;

		private bool m_ShouldDecelerate;

		private float m_CurrentSegmentTotalDistance;

		private float m_CurrentSegmentStartSpeed;

		private EAirshipMoveType m_MoveType = EAirshipMoveType.NormalMove;

		private float m_TranslateAcceleration;

		private float m_TranslateMaxSpeed;

		private bool m_IsWingsDeploy;

		private float m_WingsStateChangeTime;

		private bool m_WingsStateChangeInvoked;

		private float m_ModeElapsedTime;

		private Action<int, Vector3> m_MoveReachTargetCallbackFromVarList;

		private bool m_IsAccelMoving;

		private Quaternion m_ArrivalTargetRotationXZ;

		private Rigidbody m_TargetRigidbody;

		public bool IsRunning => m_IsAccelMoving;

		public bool IsMovingTowardCurrentTarget => m_IsAccelMoving;

		public bool ShouldAutoContinue => true;

		public AccelMoveExecutor(IMoveVehicleExecutorContext ctx)
		{
			_ctx = ctx;
		}

		public void Enter(VarList varList, Rigidbody targetRigidbody)
		{
			AliveEntity aliveEntity = _ctx.GetAliveEntity();
			if (aliveEntity == null)
			{
				return;
			}
			IReadOnlyList<Vector3> pathPoints = _ctx.GetPathPoints();
			if (pathPoints == null || pathPoints.Count == 0)
			{
				return;
			}
			if (varList != null)
			{
				m_MoveReachTargetCallbackFromVarList = null;
				if (varList.count >= 3 && varList.GetObject(2) is Action<int, Vector3> moveReachTargetCallbackFromVarList)
				{
					m_MoveReachTargetCallbackFromVarList = moveReachTargetCallbackFromVarList;
				}
				if (varList.count >= 2)
				{
					float num = varList.GetFloat(0);
					float num2 = varList.GetFloat(1);
					if (num > 0f)
					{
						m_Acceleration = num;
					}
					if (num2 > 0f)
					{
						m_MaxSpeed = num2;
					}
				}
				bool num3 = varList.count >= 3 && varList.GetObject(2) is Action<int, Vector3>;
				m_AccelRotationSpeed = 0f;
				if (num3)
				{
					if (varList.count >= 4)
					{
						m_AccelRotationSpeed = varList.GetFloat(3);
					}
					m_ApproachDistanceThreshold = ((varList.count >= 5) ? varList.GetFloat(4) : 0f);
					m_ShouldDecelerate = varList.count >= 6 && varList.GetFloat(5) > 0.5f;
					int num4 = ((varList.count < 7) ? 1 : Mathf.RoundToInt(varList.GetFloat(6)));
					if (num4 < 1 || num4 > 3)
					{
						num4 = 1;
					}
					m_MoveType = (EAirshipMoveType)num4;
					m_TranslateAcceleration = ((varList.count >= 8) ? varList.GetFloat(7) : 0f);
					m_TranslateMaxSpeed = ((varList.count >= 9) ? varList.GetFloat(8) : 0f);
					m_IsWingsDeploy = varList.count >= 10 && varList.GetFloat(9) > 0.5f;
					m_WingsStateChangeTime = ((varList.count >= 11) ? varList.GetFloat(10) : 0f);
				}
				else
				{
					if (varList.count >= 3)
					{
						m_AccelRotationSpeed = varList.GetFloat(2);
					}
					m_ApproachDistanceThreshold = ((varList.count >= 4) ? varList.GetFloat(3) : 0f);
					m_ShouldDecelerate = varList.count >= 5 && varList.GetFloat(4) > 0.5f;
					int num5 = ((varList.count < 6) ? 1 : Mathf.RoundToInt(varList.GetFloat(5)));
					if (num5 < 1 || num5 > 3)
					{
						num5 = 1;
					}
					m_MoveType = (EAirshipMoveType)num5;
					m_TranslateAcceleration = ((varList.count >= 7) ? varList.GetFloat(6) : 0f);
					m_TranslateMaxSpeed = ((varList.count >= 8) ? varList.GetFloat(7) : 0f);
					m_IsWingsDeploy = varList.count >= 9 && varList.GetFloat(8) > 0.5f;
					m_WingsStateChangeTime = ((varList.count >= 10) ? varList.GetFloat(9) : 0f);
				}
			}
			int num6 = _ctx.GetCurrentStep() + 1;
			if (num6 >= pathPoints.Count)
			{
				num6 = 0;
			}
			Vector3 vector = pathPoints.get_Item(num6);
			Vector3 position = aliveEntity.data.transform.position;
			m_CurrentSegmentTotalDistance = Vector3.Distance(position, vector);
			m_ModeElapsedTime = 0f;
			m_WingsStateChangeInvoked = false;
			Vector3 vector2 = (vector - position).normalized;
			if (vector2.sqrMagnitude < 0.01f)
			{
				vector2 = aliveEntity.data.transform.forward;
			}
			float magnitude = _ctx.HandoffVelocity.magnitude;
			_ctx.HandoffVelocity = Vector3.zero;
			if (m_MoveType == EAirshipMoveType.NormalMove)
			{
				float a = Mathf.Max(m_AccelVelocity.magnitude, magnitude);
				a = Mathf.Min(a, m_MaxSpeed);
				m_CurrentSegmentStartSpeed = ((a > 0f) ? a : m_MaxSpeed);
				m_AccelVelocity = vector2 * a;
			}
			else
			{
				m_CurrentSegmentStartSpeed = 0f;
				m_AccelVelocity = Vector3.zero;
			}
			m_Phase = ((m_MoveType == EAirshipMoveType.TranslateMove) ? AccelPhase.Moving : AccelPhase.Rotating);
			m_IsAccelMoving = true;
			m_TargetRigidbody = targetRigidbody;
		}

		public void Update()
		{
		}

		public void UpdateDeltaTime(float deltaTime)
		{
			if (!m_IsAccelMoving)
			{
				return;
			}
			AliveEntity aliveEntity = _ctx.GetAliveEntity();
			if (aliveEntity == null)
			{
				m_IsAccelMoving = false;
				return;
			}
			int currentStep = _ctx.GetCurrentStep();
			if (!_ctx.TryGetCurrentTargetPathPoint(out var worldPos))
			{
				m_IsAccelMoving = false;
				return;
			}
			Vector3 position = aliveEntity.data.transform.position;
			Vector3 vector = worldPos - position;
			float magnitude = vector.magnitude;
			Vector3 vector2 = ((magnitude > 0.0001f) ? (vector / magnitude) : aliveEntity.data.transform.forward);
			m_ModeElapsedTime += deltaTime;
			if (m_MoveType == EAirshipMoveType.WingsStateChange)
			{
				UpdateWingsStateChangeOnly(currentStep, position);
				return;
			}
			if (m_MoveType == EAirshipMoveType.TranslateMove)
			{
				UpdateTranslateMove(aliveEntity, deltaTime, currentStep, worldPos, position, vector2);
				return;
			}
			if (m_Phase == AccelPhase.Moving && m_ApproachDistanceThreshold > 0f && magnitude < m_ApproachDistanceThreshold)
			{
				if (_ctx.TryGetCurrentTargetPathRotation(out var rotation))
				{
					Vector3 vector3 = rotation * Vector3.forward;
					vector3.y = 0f;
					m_ArrivalTargetRotationXZ = ((vector3.sqrMagnitude >= 1E-06f) ? Quaternion.LookRotation(vector3.normalized) : aliveEntity.data.transform.rotation);
				}
				else
				{
					m_ArrivalTargetRotationXZ = aliveEntity.data.transform.rotation;
				}
				m_Phase = AccelPhase.ArrivalRotating;
			}
			float num4;
			if (m_ShouldDecelerate && m_MaxSpeed > 0f)
			{
				float num = Mathf.Max(0.01f, m_CurrentSegmentTotalDistance);
				float num2 = Mathf.Clamp01(magnitude / num);
				float num3 = Mathf.Clamp(m_CurrentSegmentStartSpeed, 0f, m_MaxSpeed);
				if (num3 <= 0f)
				{
					num3 = m_MaxSpeed;
				}
				float min = Mathf.Min(1f, num3);
				num4 = Mathf.Clamp(num3 * num2, min, num3);
				m_AccelVelocity = vector2 * num4;
			}
			else
			{
				m_AccelVelocity += vector2 * (m_Acceleration * deltaTime);
				num4 = m_AccelVelocity.magnitude;
				if (num4 > m_MaxSpeed)
				{
					m_AccelVelocity = m_AccelVelocity.normalized * m_MaxSpeed;
				}
				num4 = m_AccelVelocity.magnitude;
			}
			Vector3 vector4 = position + m_AccelVelocity * deltaTime;
			SetEntityPosition(vector4);
			switch (m_Phase)
			{
			case AccelPhase.Rotating:
			{
				Vector3 vector5 = vector2;
				vector5.y = 0f;
				if (vector5.sqrMagnitude >= 1E-06f)
				{
					Quaternion quaternion = Quaternion.LookRotation(vector5.normalized);
					Quaternion rotation3 = aliveEntity.data.transform.rotation;
					float num7 = Quaternion.Angle(rotation3, quaternion);
					if (m_AccelRotationSpeed <= 0f)
					{
						SetEntityRotation(quaternion);
						m_Phase = AccelPhase.Moving;
						break;
					}
					SetEntityRotation(Quaternion.RotateTowards(rotation3, quaternion, m_AccelRotationSpeed * deltaTime));
					if (num7 <= 5f)
					{
						m_Phase = AccelPhase.Moving;
					}
				}
				else
				{
					m_Phase = AccelPhase.Moving;
				}
				break;
			}
			case AccelPhase.ArrivalRotating:
			{
				Quaternion rotation2 = aliveEntity.data.transform.rotation;
				float num5 = Quaternion.Angle(rotation2, m_ArrivalTargetRotationXZ);
				if (num5 > 0.01f && num4 > 0.01f)
				{
					float num6 = Vector3.Distance(vector4, worldPos) / num4;
					float maxDegreesDelta = ((num6 > 0.001f) ? (num5 / num6 * deltaTime) : num5);
					SetEntityRotation(Quaternion.RotateTowards(rotation2, m_ArrivalTargetRotationXZ, maxDegreesDelta));
				}
				break;
			}
			}
			if (Vector3.Distance(vector4, worldPos) <= m_ArriveThreshold || Vector3.Dot(vector2, worldPos - vector4) < 0f)
			{
				SetEntityPosition(worldPos);
				if (m_Phase == AccelPhase.ArrivalRotating)
				{
					SetEntityRotation(m_ArrivalTargetRotationXZ);
				}
				CompleteMoveToTarget(currentStep, worldPos);
			}
		}

		public float GetCurrentSpeed(AliveEntity entity)
		{
			if (!m_IsAccelMoving)
			{
				return 0f;
			}
			return m_AccelVelocity.magnitude;
		}

		private void UpdateTranslateMove(AliveEntity aliveEntity, float deltaTime, int currentStep, Vector3 targetPos, Vector3 currentPos, Vector3 dir)
		{
			float num = ((m_TranslateMaxSpeed > 0f) ? m_TranslateMaxSpeed : m_MaxSpeed);
			float magnitude = m_AccelVelocity.magnitude;
			float num2 = ((!(m_TranslateAcceleration > 0f) || !(num > 0f)) ? num : Mathf.MoveTowards(magnitude, num, m_TranslateAcceleration * deltaTime));
			m_AccelVelocity = dir * num2;
			float num3 = Vector3.Distance(currentPos, targetPos);
			float num4 = Mathf.Min(num2 * deltaTime, num3);
			int num5;
			Vector3 vector;
			if (!(num3 <= 0.001f))
			{
				num5 = ((num4 >= num3) ? 1 : 0);
				if (num5 == 0)
				{
					vector = currentPos + dir * num4;
					goto IL_009e;
				}
			}
			else
			{
				num5 = 1;
			}
			vector = targetPos;
			goto IL_009e;
			IL_009e:
			Vector3 entityPosition = vector;
			SetEntityPosition(entityPosition);
			if (num5 != 0)
			{
				CompleteMoveToTarget(currentStep, targetPos);
			}
		}

		private void UpdateWingsStateChangeOnly(int currentStep, Vector3 currentPos)
		{
			if (!m_WingsStateChangeInvoked)
			{
				TriggerWingsStateChangeStart(m_IsWingsDeploy);
				m_WingsStateChangeInvoked = true;
			}
			if (!(m_ModeElapsedTime < Mathf.Max(0f, m_WingsStateChangeTime)))
			{
				m_AccelVelocity = Vector3.zero;
				m_IsAccelMoving = false;
				Action<int, Vector3> moveReachTargetCallbackFromVarList = m_MoveReachTargetCallbackFromVarList;
				m_MoveReachTargetCallbackFromVarList = null;
				if (moveReachTargetCallbackFromVarList != null)
				{
					moveReachTargetCallbackFromVarList(currentStep, currentPos);
				}
				else
				{
					_ctx.OnMoveReachTarget?.Invoke(currentStep, currentPos);
				}
				_ctx.OnTargetReached(currentStep);
			}
		}

		private void TriggerWingsStateChangeStart(bool isDeploy)
		{
			_ctx.SetAirshipWingsDeployState(isDeploy);
		}

		private void CompleteMoveToTarget(int currentStep, Vector3 targetPos)
		{
			int num = _ctx.GetPathPoints()?.Count ?? 0;
			int num2 = ((num > 0) ? ((currentStep + 1) % num) : currentStep);
			_ctx.HandoffVelocity = m_AccelVelocity;
			m_AccelVelocity = Vector3.zero;
			m_IsAccelMoving = false;
			_ctx.SetCurrentStep(num2);
			Action<int, Vector3> moveReachTargetCallbackFromVarList = m_MoveReachTargetCallbackFromVarList;
			m_MoveReachTargetCallbackFromVarList = null;
			if (moveReachTargetCallbackFromVarList != null)
			{
				moveReachTargetCallbackFromVarList(num2, targetPos);
			}
			else
			{
				_ctx.OnMoveReachTarget?.Invoke(num2, targetPos);
			}
			_ctx.NotifyPathPointReached(num2, targetPos);
		}

		private void SetEntityPosition(Vector3 position)
		{
			AliveEntity aliveEntity = _ctx.GetAliveEntity();
			if (aliveEntity != null)
			{
				m_TargetRigidbody.position = position;
				aliveEntity.SetPosition(position);
			}
		}

		private void SetEntityRotation(Quaternion rotation)
		{
			AliveEntity aliveEntity = _ctx.GetAliveEntity();
			if (aliveEntity != null)
			{
				m_TargetRigidbody.rotation = rotation;
				aliveEntity.SetRotation(rotation);
			}
		}

		public void Reset()
		{
			m_IsAccelMoving = false;
			m_AccelVelocity = Vector3.zero;
			m_MoveReachTargetCallbackFromVarList = null;
			m_ShouldDecelerate = false;
			m_CurrentSegmentTotalDistance = 0f;
			m_CurrentSegmentStartSpeed = 0f;
			m_MoveType = EAirshipMoveType.NormalMove;
			m_TranslateAcceleration = 0f;
			m_TranslateMaxSpeed = 0f;
			m_IsWingsDeploy = false;
			m_WingsStateChangeTime = 0f;
			m_WingsStateChangeInvoked = false;
			m_ModeElapsedTime = 0f;
		}
	}

	private sealed class WaitExecutor : IMoveVehicleExecutor
	{
		private readonly IMoveVehicleExecutorContext _ctx;

		public bool IsRunning => true;

		public bool IsMovingTowardCurrentTarget => false;

		public bool ShouldAutoContinue => false;

		public WaitExecutor(IMoveVehicleExecutorContext ctx)
		{
			_ctx = ctx;
		}

		public void Enter(VarList varList, Rigidbody targetRigidbody)
		{
			_ctx.HandoffVelocity = Vector3.zero;
			_ctx.SetWaitingForCallback(value: true);
		}

		public void Update()
		{
		}

		public void UpdateDeltaTime(float deltaTime)
		{
		}

		public float GetCurrentSpeed(AliveEntity entity)
		{
			return 0f;
		}

		public void Reset()
		{
		}
	}

	private EntityHandle m_Entity;

	private List<Vector3> m_PathPoints = new List<Vector3>();

	private List<float> m_PathPointAngles = new List<float>();

	private List<Quaternion> m_PathPointRotations = new List<Quaternion>();

	private List<int> m_PathPointSTPIds = new List<int>();

	private int m_CurrentStep;

	private PathView m_PathView;

	private bool m_IsInitialized;

	private bool m_WaitingForCallback;

	private IMoveVehicleExecutor m_CurrentExecutor;

	private readonly Dictionary<EMoveVehicleActionType, IMoveVehicleExecutor> m_Executors = new Dictionary<EMoveVehicleActionType, IMoveVehicleExecutor>();

	private Animator m_AirshipAnimator;

	private bool m_IsAirshipAnimatorPaused;

	public const string C_AIRSHIP_ATOM_SFX = "Play_SFX_World_AMB_3D_FlyAirship_Atmo";

	public const string C_AIRSHIP_PROPELLER_START_SFX = "Play_SFX_World_AMB_3D_FlyAirship_Fan";

	public const string C_AIRSHIP_PROPELLER_STOP_SFX = "Stop_SFX_World_AMB_3D_FlyAirship_Fan";

	public ForbidInAirShip m_ForbidInAirShip;

	private readonly CachedControlData m_CachedControlData = new CachedControlData();

	private bool m_HasCachedControl;

	private Vector3 m_HandoffVelocity;

	public Action OnDriftEnd;

	public Action<int, Vector3> OnMoveReachTarget;

	public Action<int, Vector3> OnReachPathPoint;

	private Rigidbody m_TargetRigidbody;

	private bool m_IsAirshipSFXPlaying;

	private AudioSourceWrap m_AirshipAtomSFX;

	private bool m_IsAirshipPropellerStartSFXPlaying;

	public const string C_AIRSHIP_ATMO_SFX_SOURCE_NAME = "atmoSFXSource";

	public const string C_AIRSHIP_PROPELLER_SFX_SOURCE_NAME = "propellerSFXSource";

	private const string C_VEHICLE_PLATFORM_NAME = "vehiclePlatform";

	private const int C_VEHICLE_PLATFORM_COLLISION_LAYER = 260;

	private Action<ICollisionProbe> m_OnCollisionProbeEnter;

	private Action<ICollisionProbe> m_OnCollisionProbeExit;

	private Collider m_AirshipEnterTrigger;

	private bool m_CameraNoDampingEnabled;

	public override string className { get; set; } = "MoveVehicleSystem";

	private WorldEntity GetWorldEntity => m_Entity?.GetEntity<WorldEntity>();

	private AliveEntity GetAliveEntity => m_Entity?.GetEntity<AliveEntity>();

	private WorldEntityData GetWorldData => GetWorldEntity?.worldData;

	Action<int, Vector3> IMoveVehicleExecutorContext.OnMoveReachTarget => OnMoveReachTarget;

	Action<int, Vector3> IMoveVehicleExecutorContext.OnReachPathPoint => OnReachPathPoint;

	Action IMoveVehicleExecutorContext.OnDriftEnd => OnDriftEnd;

	Vector3 IMoveVehicleExecutorContext.HandoffVelocity
	{
		get
		{
			return m_HandoffVelocity;
		}
		set
		{
			m_HandoffVelocity = value;
		}
	}

	public override bool isUpdateFrameAble => false;

	public override bool staticBeforeUpdateCondition => true;

	public override bool staticLateUpdateCondition => false;

	public override bool staticUpdateCondition => true;

	public override bool ForceUpdateEveryFrame => true;

	public MoveVehicleSystem()
	{
		m_Executors.set_Item(EMoveVehicleActionType.AccelMove, (IMoveVehicleExecutor)new AccelMoveExecutor(this));
		m_Executors.set_Item(EMoveVehicleActionType.Wait, (IMoveVehicleExecutor)new WaitExecutor(this));
	}

	public void OnPathPointCallbackComplete()
	{
	}

	private bool RequestMoveToNextStepInternal(out Vector3 targetPos)
	{
		targetPos = default;
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return false;
		}
		m_CurrentStep++;
		if (m_CurrentStep >= m_PathPoints.Count)
		{
			m_CurrentStep = 0;
		}
		if (m_PathView != null)
		{
			m_PathView.SetStep(m_CurrentStep);
		}
		OnNextTargetStpChanged();
		targetPos = m_PathPoints.get_Item(m_CurrentStep);
		return true;
	}

	public override void OnReset()
	{
		StopAirshipSFX();
		RemoveCollisionProbeHandlers();
		m_Entity = null;
		m_TargetRigidbody = null;
		m_PathPoints.Clear();
		m_PathPointAngles.Clear();
		m_PathPointRotations.Clear();
		m_PathPointSTPIds.Clear();
		m_CurrentStep = 0;
		m_PathView = null;
		m_IsInitialized = false;
		m_WaitingForCallback = false;
		OnDriftEnd = null;
		OnMoveReachTarget = null;
		m_CurrentExecutor?.Reset();
		m_CurrentExecutor = null;
		foreach (IMoveVehicleExecutor value in m_Executors.Values)
		{
			value.Reset();
		}
		m_HasCachedControl = false;
		m_CachedControlData.Clear();
		m_HandoffVelocity = Vector3.zero;
		m_AirshipAnimator = null;
		m_IsAirshipAnimatorPaused = false;
		UnRegisterForbidTag();
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_Entity = entity;
		if (GetWorldEntity == null)
		{
			return;
		}
		m_TargetRigidbody = GetWorldEntity.model.Get<Rigidbody>();
		if (!(m_TargetRigidbody == null))
		{
			m_AirshipAnimator = GetWorldEntity.model.Get<Animator>();
			if (!(m_AirshipAnimator == null) && !m_IsInitialized && LoadPathNodeFromConfig() && LoadStepFromServerData())
			{
				SetEntityToStepPosition();
				m_PathView = new PathView(m_PathPoints, m_PathPointAngles, m_PathPointRotations, m_PathPointSTPIds, m_CurrentStep);
				OnNextTargetStpChanged();
				AddCollisionProbeHandlers();
				m_IsInitialized = true;
				PlayAirshipSFX();
			}
		}
	}

	private bool LoadPathNodeFromConfig()
	{
		if (GetWorldEntity == null)
		{
			return false;
		}
		WorldEntityData getWorldData = GetWorldData;
		if (getWorldData == null)
		{
			return false;
		}
		IReadOnlyList<int> readOnlyList = null;
		int worldMapId = getWorldData.worldMapId;
		if (worldMapId > 0)
		{
			TDWorldmap data = TDWorldmapTable.GetData(worldMapId, AzurWorld.proxyCenter.curWorldId);
			if (data != null)
			{
				readOnlyList = data.GetCommonTagList;
			}
		}
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return false;
		}
		List<STPUnit> list = AzurCollectionPool<List<STPUnit>, STPUnit>.Get();
		list.Clear();
		AzurWorld.STPMgr.GetFilterSTPObjects(readOnlyList, list);
		if (list == null || list.Count == 0)
		{
			AzurCollectionPool<List<STPUnit>, STPUnit>.Release(list);
			return false;
		}
		m_PathPoints.Clear();
		m_PathPointAngles.Clear();
		m_PathPointRotations.Clear();
		m_PathPointSTPIds.Clear();
		foreach (STPUnit item in list)
		{
			if (item != null)
			{
				m_PathPoints.Add(item.Position);
				m_PathPointAngles.Add(item.Rotation.eulerAngles.y);
				m_PathPointRotations.Add(item.Rotation);
				m_PathPointSTPIds.Add(item.ConfigID);
			}
		}
		list.Clear();
		AzurCollectionPool<List<STPUnit>, STPUnit>.Release(list);
		if (m_PathPoints.Count == 0)
		{
			return false;
		}
		return true;
	}

	private bool TryGetCurrentTargetPathRotation(out Quaternion rotation)
	{
		rotation = Quaternion.identity;
		if (m_PathView != null)
		{
			return m_PathView.TryGetTargetRotation(1, out rotation);
		}
		if (m_PathPointRotations == null || m_PathPointRotations.Count == 0 || m_PathPointRotations.Count != m_PathPoints.Count)
		{
			return false;
		}
		int index = (m_CurrentStep + 1) % m_PathPointRotations.Count;
		rotation = m_PathPointRotations.get_Item(index);
		return true;
	}

	private bool TryGetNextTargetPathPointInternal(out Vector3 worldPos)
	{
		worldPos = default;
		if (m_PathView != null)
		{
			return m_PathView.TryGetTargetPosition(2, out worldPos);
		}
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return false;
		}
		int num = (m_CurrentStep + 2) % m_PathPoints.Count;
		if (num < 0)
		{
			num += m_PathPoints.Count;
		}
		worldPos = m_PathPoints.get_Item(num);
		return true;
	}

	private bool TryGetNextTargetPathRotation(out Quaternion rotation)
	{
		rotation = Quaternion.identity;
		if (m_PathView != null)
		{
			return m_PathView.TryGetTargetRotation(2, out rotation);
		}
		if (m_PathPointRotations == null || m_PathPointRotations.Count == 0 || m_PathPointRotations.Count != m_PathPoints.Count)
		{
			return false;
		}
		int num = (m_CurrentStep + 2) % m_PathPointRotations.Count;
		if (num < 0)
		{
			num += m_PathPointRotations.Count;
		}
		rotation = m_PathPointRotations.get_Item(num);
		return true;
	}

	private bool LoadStepFromServerData()
	{
		if (GetWorldEntity == null)
		{
			return false;
		}
		WorldEntityData getWorldData = GetWorldData;
		if (getWorldData == null)
		{
			return false;
		}
		if (getWorldData.worldMapId <= 0)
		{
			return false;
		}
		m_CurrentStep = 0;
		return true;
	}

	private void SetEntityToStepPosition()
	{
		WorldEntity getWorldEntity = GetWorldEntity;
		if (getWorldEntity != null && m_PathPoints != null && m_PathPoints.Count != 0)
		{
			if (m_CurrentStep < 0 || m_CurrentStep >= m_PathPoints.Count)
			{
				m_CurrentStep = 0;
			}
			Vector3 pos = m_PathPoints.get_Item(m_CurrentStep);
			getWorldEntity.SetPosition(pos);
		}
	}

	WorldEntity IMoveVehicleExecutorContext.GetWorldEntity()
	{
		return GetWorldEntity;
	}

	AliveEntity IMoveVehicleExecutorContext.GetAliveEntity()
	{
		return GetAliveEntity;
	}

	IReadOnlyList<Vector3> IMoveVehicleExecutorContext.GetPathPoints()
	{
		return m_PathPoints;
	}

	IReadOnlyList<float> IMoveVehicleExecutorContext.GetPathPointAngles()
	{
		return m_PathPointAngles;
	}

	int IMoveVehicleExecutorContext.GetCurrentStep()
	{
		if (m_PathView == null)
		{
			return m_CurrentStep;
		}
		return m_PathView.CurrentStep;
	}

	void IMoveVehicleExecutorContext.SetCurrentStep(int step)
	{
		m_CurrentStep = step;
		if (m_PathView != null)
		{
			m_PathView.SetStep(step);
		}
		OnNextTargetStpChanged();
	}

	bool IMoveVehicleExecutorContext.GetWaitingForCallback()
	{
		return m_WaitingForCallback;
	}

	void IMoveVehicleExecutorContext.SetWaitingForCallback(bool value)
	{
		m_WaitingForCallback = value;
	}

	bool IMoveVehicleExecutorContext.RequestMoveToNextStep(out Vector3 targetPos)
	{
		return RequestMoveToNextStepInternal(out targetPos);
	}

	bool IMoveVehicleExecutorContext.TryGetCurrentTargetPathRotation(out Quaternion rotation)
	{
		return TryGetCurrentTargetPathRotation(out rotation);
	}

	void IMoveVehicleExecutorContext.RequestStopMove()
	{
		m_CurrentExecutor?.Reset();
	}

	bool IMoveVehicleExecutorContext.TryGetCurrentTargetPathPoint(out Vector3 worldPos)
	{
		return TryGetCurrentTargetPathPointInternal(out worldPos);
	}

	bool IMoveVehicleExecutorContext.TryGetNextTargetPathPoint(out Vector3 worldPos)
	{
		return TryGetNextTargetPathPointInternal(out worldPos);
	}

	bool IMoveVehicleExecutorContext.TryGetNextTargetPathRotation(out Quaternion rotation)
	{
		return TryGetNextTargetPathRotation(out rotation);
	}

	bool IMoveVehicleExecutorContext.TryGetCurrentTargetSTPId(out int stpId)
	{
		return TryGetCurrentTargetSTPId(out stpId);
	}

	void IMoveVehicleExecutorContext.OnTargetReached(int reachedStep)
	{
		OnTargetReached(reachedStep);
	}

	void IMoveVehicleExecutorContext.NotifyPathPointReached(int reachedStep, Vector3 point)
	{
		NotifyPathPointReached(reachedStep, point);
	}

	void IMoveVehicleExecutorContext.SetAirshipWingsDeployState(bool isDeploy)
	{
		SetAirshipWingsDeployState(isDeploy);
	}

	private void NotifyPathPointReached(int reachedStep, Vector3 point)
	{
		IMoveVehicleExecutor currentExecutor = m_CurrentExecutor;
		if (OnReachPathPoint != null)
		{
			m_WaitingForCallback = true;
			OnReachPathPoint(reachedStep, point);
		}
		OnTargetReached(reachedStep);
		if (m_CurrentExecutor == currentExecutor && currentExecutor != null && currentExecutor.ShouldAutoContinue)
		{
			currentExecutor.Enter(null, m_TargetRigidbody);
		}
	}

	private void OnTargetReached(int reachedStep)
	{
		if (m_HasCachedControl)
		{
			EMoveVehicleActionType actionType = m_CachedControlData.actionType;
			VarList varList = m_CachedControlData.GetVarList();
			m_HasCachedControl = false;
			if (!m_Executors.TryGetValue(actionType, out var value) || value == null)
			{
				m_CachedControlData.Clear();
				return;
			}
			m_CurrentExecutor?.Reset();
			m_CurrentExecutor = value;
			value.Enter(varList, m_TargetRigidbody);
			m_CachedControlData.Clear();
		}
	}

	private bool TryGetCurrentTargetPathPointInternal(out Vector3 worldPos)
	{
		worldPos = default;
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return false;
		}
		int index = (m_CurrentStep + 1) % m_PathPoints.Count;
		worldPos = m_PathPoints.get_Item(index);
		return true;
	}

	public bool TryGetCurrentTargetSTPId(out int stpId)
	{
		stpId = 0;
		if (m_PathView != null)
		{
			return m_PathView.TryGetTargetSTPId(1, out stpId);
		}
		if (m_PathPointSTPIds == null || m_PathPointSTPIds.Count == 0)
		{
			return false;
		}
		int index = (m_CurrentStep + 1) % m_PathPointSTPIds.Count;
		stpId = m_PathPointSTPIds.get_Item(index);
		return true;
	}

	private void PlayAirshipSFX()
	{
		if (m_IsAirshipSFXPlaying || GetAliveEntity == null)
		{
			return;
		}
		IModel model = GetAliveEntity.model;
		if (model != null)
		{
			GameObject gameObject = model.GetTransform("atmoSFXSource")?.gameObject;
			if (!gameObject)
			{
				gameObject = model.gameObject;
			}
			if ((bool)gameObject)
			{
				m_AirshipAtomSFX = AudioManager.Play("Play_SFX_World_AMB_3D_FlyAirship_Atmo", gameObject);
			}
			m_IsAirshipSFXPlaying = true;
		}
	}

	private void StopAirshipSFX()
	{
		if (m_IsAirshipSFXPlaying)
		{
			if (m_AirshipAtomSFX.IsValid())
			{
				m_AirshipAtomSFX.Stop();
			}
			m_IsAirshipSFXPlaying = false;
		}
	}

	private void PlayAirshipPropellerStartSFX(bool isStart)
	{
		if (m_IsAirshipPropellerStartSFXPlaying || GetAliveEntity == null)
		{
			return;
		}
		IModel model = GetAliveEntity.model;
		if (model != null)
		{
			GameObject gameObject = model.GetTransform("propellerSFXSource")?.gameObject;
			if (!gameObject)
			{
				gameObject = model.gameObject;
			}
			string eventName = (isStart ? "Play_SFX_World_AMB_3D_FlyAirship_Fan" : "Stop_SFX_World_AMB_3D_FlyAirship_Fan");
			if ((bool)gameObject)
			{
				AudioManager.Play(eventName, gameObject);
			}
		}
	}

	private void SetAirshipWingsDeployState(bool isDeploy)
	{
		if (!(m_AirshipAnimator == null))
		{
			m_AirshipAnimator.SetBool("wingsDeployed", isDeploy);
			if (isDeploy)
			{
				PlayAirshipPropellerStartSFX(isStart: true);
			}
			else
			{
				PlayAirshipPropellerStartSFX(isStart: false);
			}
		}
	}

	private void SetAirshipAnimatorPaused(bool isPaused)
	{
		if (!(m_AirshipAnimator == null) && m_IsAirshipAnimatorPaused != isPaused)
		{
			m_AirshipAnimator.speed = (isPaused ? 0f : 1f);
			m_IsAirshipAnimatorPaused = isPaused;
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		UpdateForControllingEntityInRange();
	}

	public override void OnLateUpdate()
	{
	}

	public override void OnBeforeUpdate()
	{
		if (!m_IsInitialized)
		{
			return;
		}
		float valueOrDefault = (m_Entity?.GetEntity<WorldEntity>()?.data.deltaTime).GetValueOrDefault();
		if (!(valueOrDefault <= 0f))
		{
			m_CurrentExecutor?.UpdateDeltaTime(valueOrDefault);
			if (m_CurrentExecutor != null && !m_CurrentExecutor.IsRunning)
			{
				m_CurrentExecutor = null;
			}
		}
	}

	public override bool CheckDirty()
	{
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.MoveVehicleControl && args is MoveVehicleControlData controlData)
		{
			HandleMoveVehicleControl(controlData);
			return;
		}
		switch (type)
		{
		case ETransmitType.Pause:
			SetAirshipAnimatorPaused(isPaused: true);
			StopAirshipSFX();
			break;
		case ETransmitType.Resume:
			SetAirshipAnimatorPaused(isPaused: false);
			PlayAirshipSFX();
			break;
		}
	}

	private void HandleMoveVehicleControl(MoveVehicleControlData controlData)
	{
		if (controlData == null || !m_Executors.TryGetValue(controlData.actionType, out var value) || value == null)
		{
			return;
		}
		if (controlData.actionType == EMoveVehicleActionType.AccelMove && controlData.varList != null && controlData.varList.count >= 7)
		{
			Mathf.RoundToInt(controlData.varList.GetFloat(6));
		}
		if (m_CurrentExecutor != null && m_CurrentExecutor.IsRunning && m_CurrentExecutor.IsMovingTowardCurrentTarget && controlData.actionType != EMoveVehicleActionType.DriftIn)
		{
			m_CachedControlData.CopyFrom(controlData);
			m_HasCachedControl = true;
			if (controlData.actionType == EMoveVehicleActionType.AccelMove && controlData.varList != null && controlData.varList.count >= 7)
			{
				Mathf.RoundToInt(controlData.varList.GetFloat(6));
			}
		}
		else
		{
			m_CurrentExecutor?.Reset();
			m_CurrentExecutor = value;
			value.Enter(controlData.varList, m_TargetRigidbody);
		}
	}

	private void OnNextTargetStpChanged()
	{
		int stpId = 0;
		TryGetCurrentTargetSTPId(out stpId);
		SyncNextTargetStpIdToMoveVehicleComponent(stpId);
	}

	private void SyncNextTargetStpIdToMoveVehicleComponent(int nextTargetStpId)
	{
		WorldEntity getWorldEntity = GetWorldEntity;
		if (getWorldEntity != null)
		{
			ulong worldUnitId = getWorldEntity.worldData.worldUnitId;
			AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId)?.GetComponent<MoveVehicleComponent>()?.SetNextTargetStpId(nextTargetStpId);
		}
	}

	private void AddCollisionProbeHandlers()
	{
		WorldEntity getWorldEntity = GetWorldEntity;
		if (getWorldEntity != null && getWorldEntity.model is ICollider collider)
		{
			m_AirshipEnterTrigger = collider.GetCollider("vehiclePlatform");
			if (m_OnCollisionProbeEnter == null)
			{
				m_OnCollisionProbeEnter = OnCollisionProbeEnter;
			}
			collider.AddCollisionProbeEnterHandler("vehiclePlatform", isTrigger: true, (ECollisionMask)260, m_OnCollisionProbeEnter);
			if (m_OnCollisionProbeExit == null)
			{
				m_OnCollisionProbeExit = OnCollisionProbeExit;
			}
			collider.AddCollisionProbeExitHandler("vehiclePlatform", isTrigger: true, (ECollisionMask)260, m_OnCollisionProbeExit);
		}
	}

	private void RemoveCollisionProbeHandlers()
	{
		TrySetCameraNoDamping(enabled: false);
		WorldEntity getWorldEntity = GetWorldEntity;
		if (getWorldEntity != null && getWorldEntity.model is ICollider collider)
		{
			if (m_OnCollisionProbeEnter != null)
			{
				collider.RemoveCollisionProbeEnterHandler("vehiclePlatform", (ECollisionMask)260, m_OnCollisionProbeEnter);
			}
			if (m_OnCollisionProbeExit != null)
			{
				collider.RemoveCollisionProbeExitHandler("vehiclePlatform", (ECollisionMask)260, m_OnCollisionProbeExit);
			}
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if (!m_TargetRigidbody)
		{
			return;
		}
		ECollisionMask eCollisionMask = (ECollisionMask)260;
		if ((probe.kMask & eCollisionMask) == 0 || !(probe is IEntityCollisionProbe { entityHandle: var entityHandle } entityCollisionProbe))
		{
			return;
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if ((bool)aliveEntity.characterMovement)
		{
			aliveEntity.characterMovement.SetPlatform(m_TargetRigidbody, Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.EMovingPlatformType.AirShip);
		}
		if (aliveEntity is HeroEntity heroEntity)
		{
			if (EntityManager.ControllingHeroEntity == entityCollisionProbe.entityHandle)
			{
				AzurWorld.WorldUnitGroupManager.RegisterPlayerPlatformTransform(m_TargetRigidbody.transform);
			}
			if (heroEntity.data.OnMount)
			{
				(heroEntity.data.mountPetEntity?.GetEntity<AliveEntity>())?.characterMovement?.SetPlatform(m_TargetRigidbody);
			}
			if (m_ForbidInAirShip == null)
			{
				m_ForbidInAirShip = new ForbidInAirShip();
			}
			Singleton<ForbidTagManager>.GetInstance().RegisterForbidTag(m_ForbidInAirShip, ForbidTagManager.EForbidTagType.KeyCodeQ);
			Singleton<ForbidTagManager>.GetInstance().RegisterForbidTag(m_ForbidInAirShip, ForbidTagManager.EForbidTagType.KeyCodeE);
			Singleton<ForbidTagManager>.GetInstance().RegisterForbidTag(m_ForbidInAirShip, ForbidTagManager.EForbidTagType.KeyCodeR);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe probe)
	{
		ECollisionMask eCollisionMask = (ECollisionMask)260;
		if ((probe.kMask & eCollisionMask) == 0 || !(probe is IEntityCollisionProbe { entityHandle: var entityHandle } entityCollisionProbe))
		{
			return;
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		if ((bool)aliveEntity.characterMovement)
		{
			aliveEntity.characterMovement.SetPlatform(null, Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.EMovingPlatformType.AirShip);
		}
		if (aliveEntity is HeroEntity heroEntity)
		{
			if (EntityManager.ControllingHeroEntity == entityCollisionProbe.entityHandle)
			{
				AzurWorld.WorldUnitGroupManager.UnregisterPlayerPlatformTransform(m_TargetRigidbody.transform);
			}
			if (heroEntity.data.OnMount)
			{
				(heroEntity.data.mountPetEntity?.GetEntity<AliveEntity>())?.characterMovement?.SetPlatform(null);
			}
			UnRegisterForbidTag();
		}
	}

	private void UnRegisterForbidTag()
	{
		if (m_ForbidInAirShip != null)
		{
			Singleton<ForbidTagManager>.GetInstance().UnRegisterForbidTag(m_ForbidInAirShip);
			m_ForbidInAirShip = null;
		}
	}

	private void UpdateForControllingEntityInRange()
	{
		if (!(m_AirshipEnterTrigger == null))
		{
			AliveEntity aliveEntity = EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				Vector3 position = aliveEntity.data.transform.position;
				bool enabled = m_AirshipEnterTrigger.bounds.Contains(position) && m_AirshipEnterTrigger.ClosestPoint(position) == position;
				TrySetCameraNoDamping(enabled);
			}
		}
	}

	private void TrySetCameraNoDamping(bool enabled)
	{
		if (enabled && !m_CameraNoDampingEnabled)
		{
			m_CameraNoDampingEnabled = true;
			AzurWorld.EngineFunctionWrapMgr.EnableEngineFunction(EEngineFunctionBoolean.CameraNoDamping);
		}
		else if (!enabled && m_CameraNoDampingEnabled)
		{
			m_CameraNoDampingEnabled = false;
			AzurWorld.EngineFunctionWrapMgr.DisableEngineFunction(EEngineFunctionBoolean.CameraNoDamping);
		}
	}
}
