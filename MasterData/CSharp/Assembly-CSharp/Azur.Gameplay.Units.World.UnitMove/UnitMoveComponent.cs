using Azur.Gameplay.Core;
using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitMoveComponent : AzurUnitComponent, IUnitComponentLateUpdate, IWorldUnitInstanceLifeCycle, IWorldUnitSwitchViewType, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner, IUnitLateUpdate, IUnitBaseUpdate<IUnitLateUpdate>
{
	private BaseMoveSetter m_MoveSetter;

	private BaseAnimSetter m_AnimSetter;

	private UnitMoveState m_MoveState = new UnitMoveState();

	private UnitMovePostPipeline m_MovePipeline = new UnitMovePostPipeline();

	private LogicMoveDataManager m_LogicMoveData = new LogicMoveDataManager();

	private UnitMoveHandler m_CurrentMoveHandler;

	private int m_NextMoveHandlerID;

	private bool m_IsDialogBlocked;

	private bool m_HasPendingGroundCorrection;

	public Vector3 logicPosition
	{
		get
		{
			if (Macro.LOGIC_MAX_FRAMERATE == 0f)
			{
				return Target.GetCurrentPos();
			}
			if (m_MoveSetter != null && m_MoveSetter.IsLogicPosInitialized)
			{
				return m_MoveSetter.LogicPosition;
			}
			return m_LogicMoveData.GetLastRecordData()?.position ?? Target.GetCurrentPos();
		}
	}

	public Quaternion logicRotation
	{
		get
		{
			if (Macro.LOGIC_MAX_FRAMERATE == 0f)
			{
				return Target.GetCurrentRot();
			}
			if (m_MoveSetter != null && m_MoveSetter.IsLogicPosInitialized)
			{
				return m_MoveSetter.LogicRotation;
			}
			return m_LogicMoveData.GetLastRecordData()?.rotation ?? Target.GetCurrentRot();
		}
	}

	private bool IsVATAnimGroupLoading
	{
		get
		{
			if (Target?.WorldInstance is VATInstance vATInstance)
			{
				return vATInstance.IsAnimGroupLoading;
			}
			return false;
		}
	}

	public WorldUnit Target => m_Target as WorldUnit;

	public bool IsMoving => m_CurrentMoveHandler != null;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
		m_MoveState.CurrentSpeed = 0f;
		m_MoveState.CurrentVelocity = Vector3.zero;
		m_MoveState.CurrentRotation = Target.BornRot;
		m_MoveState.CurrentDirection = Target.BornRot * Vector3.forward;
		m_MoveSetter = ClassManager.Get<WorldInstanceMoveSetter>();
		m_MoveSetter.Bind(Target);
		m_AnimSetter = ClassManager.Get<VATAnimSetter>();
		m_AnimSetter.Bind(Target);
		m_MovePipeline.Bind(Target);
		if (Macro.LOGIC_MAX_FRAMERATE > 0f)
		{
			Teleport(Target.BornPos, Target.BornRot);
		}
	}

	protected override void OnDispose()
	{
		DeregisterLateTick();
		StopMove();
		m_LogicMoveData?.Clear();
		m_MovePipeline.Reset();
		m_NextMoveHandlerID = 0;
		m_IsDialogBlocked = false;
		m_HasPendingGroundCorrection = false;
		if (m_MoveSetter != null)
		{
			ClassManager.Free(m_MoveSetter);
			m_MoveSetter = null;
		}
		if (m_AnimSetter != null)
		{
			ClassManager.Free(m_AnimSetter);
			m_AnimSetter = null;
		}
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (!(Target is WorldNpc { MoveTrack: var moveTrack }) || (moveTrack != EMoveTrack.VATEntity && moveTrack != EMoveTrack.VATInstance))
		{
			return;
		}
		if (m_IsDialogBlocked || IsVATAnimGroupLoading)
		{
			m_MoveState.ResetTargetState();
			m_MoveState.CurrentSpeed = 0f;
			m_MoveState.CurrentVelocity = Vector3.zero;
			m_MoveState.CurrentRotation = logicRotation;
			m_MoveState.CurrentPosition = logicPosition;
			m_MoveState.CurrentDirection = m_MoveState.CurrentRotation * Vector3.forward;
			m_AnimSetter.ApplyMoveParam(m_MoveState, deltaTime);
			if (Macro.LOGIC_MAX_FRAMERATE > 0f)
			{
				m_MoveSetter.RecordMoveParam(m_LogicMoveData, m_MoveState, deltaTime);
			}
			else
			{
				m_MoveSetter.ApplyMoveParam(m_MoveState, deltaTime);
			}
		}
		else if (CheckCanMove())
		{
			m_MoveState.ResetTargetState();
			m_MoveState.CurrentRotation = logicRotation;
			m_MoveState.CurrentPosition = logicPosition;
			m_MoveState.CurrentDirection = m_MoveState.CurrentRotation * Vector3.forward;
			m_MoveState.CurrentVelocity = m_MoveState.CurrentDirection * m_MoveState.CurrentSpeed;
			if (m_CurrentMoveHandler != null)
			{
				m_CurrentMoveHandler.Update(m_MoveState, deltaTime);
			}
			m_MovePipeline.PostPipeLine(m_MoveState, deltaTime);
			m_AnimSetter.ApplyMoveParam(m_MoveState, deltaTime);
			if (Macro.LOGIC_MAX_FRAMERATE > 0f)
			{
				m_MoveSetter.RecordMoveParam(m_LogicMoveData, m_MoveState, deltaTime);
			}
			else
			{
				m_MoveSetter.ApplyMoveParam(m_MoveState, deltaTime);
			}
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		if (Target != null)
		{
			CheckRegisterLateTick();
		}
	}

	public void OnInstanceDestroy()
	{
		DeregisterLateTick();
		m_HasPendingGroundCorrection = false;
	}

	public void OnSwitchViewType(EWorldNpcInstanceType instanceType)
	{
		m_AnimSetter?.OnSwitchViewType(instanceType);
		if (Macro.LOGIC_MAX_FRAMERATE > 0f)
		{
			Move(Target.GetCurrentPos(), Target.GetCurrentRot());
		}
	}

	public void SetLogicFrameEnable(bool enable)
	{
		if (enable)
		{
			Teleport(Target.GetCurrentPos(), Target.GetCurrentRot());
			if (Target.WorldInstance != null)
			{
				CheckRegisterLateTick();
			}
		}
		else
		{
			m_LogicMoveData?.Clear();
			DeregisterLateTick();
		}
	}

	public void OnLateUpdate(float deltaTime)
	{
		if (m_HasPendingGroundCorrection && m_MoveState.CurrentSpeed <= 0f)
		{
			RecordSafe(ELogicMoveType.Teleport, logicPosition, logicRotation);
			m_MoveSetter?.EvaluateLastIdleState(m_LogicMoveData);
			m_HasPendingGroundCorrection = false;
		}
		else if (!IsVATAnimGroupLoading)
		{
			m_MoveSetter.EvaluateMoveParam(m_LogicMoveData, m_MoveState, deltaTime);
		}
	}

	public int MoveToPoint(Vector3 destination, EWorldMoveSpeedType speedType, float speedValue, float precision, float maxStuckTime)
	{
		StopMove();
		UnitMoveHandler unitMoveHandler = ClassManager.Get<UnitMoveHandler>();
		unitMoveHandler.Bind(GetNextHandlerID(), Target);
		unitMoveHandler.AddBehaviour<UnitPathMoveBehaviour>(VarList.Get() < (int)speedType < speedValue < destination < precision < maxStuckTime);
		unitMoveHandler.AddBehaviour<UnitRVOBehaviour>();
		unitMoveHandler.AddBehaviour<UnitStuckBehaviour>();
		m_CurrentMoveHandler = unitMoveHandler;
		return unitMoveHandler.ID;
	}

	public bool CheckInStuck()
	{
		if (m_IsDialogBlocked)
		{
			return false;
		}
		if (m_CurrentMoveHandler != null)
		{
			UnitPathMoveBehaviour behaviour = m_CurrentMoveHandler.GetBehaviour<UnitPathMoveBehaviour>();
			if (behaviour != null)
			{
				return behaviour.IsInStuck();
			}
		}
		return false;
	}

	public bool CheckInStuckByID(int moveHandlerID)
	{
		if (m_CurrentMoveHandler != null && m_CurrentMoveHandler.ID == moveHandlerID)
		{
			return CheckInStuck();
		}
		return false;
	}

	public void StopMove()
	{
		if (m_CurrentMoveHandler != null)
		{
			ClassManager.Free(m_CurrentMoveHandler);
			m_CurrentMoveHandler = null;
		}
	}

	public void SetDialogBlocked(bool blocked)
	{
		if (m_IsDialogBlocked != blocked)
		{
			m_IsDialogBlocked = blocked;
			if (blocked)
			{
				m_MoveState.CurrentSpeed = 0f;
				m_MoveState.CurrentVelocity = Vector3.zero;
				m_MoveState.ResetTargetState();
				m_MovePipeline.ResetPreciseCorrection();
			}
		}
	}

	public void StopMoveByID(int moveHandlerID)
	{
		if (m_CurrentMoveHandler != null && m_CurrentMoveHandler.ID == moveHandlerID)
		{
			StopMove();
		}
	}

	public bool CheckMoveEnd(int moveHandlerID)
	{
		if (m_IsDialogBlocked)
		{
			return false;
		}
		if (m_CurrentMoveHandler != null && m_CurrentMoveHandler.ID == moveHandlerID)
		{
			return m_CurrentMoveHandler.IsFinished();
		}
		return true;
	}

	public T GetMoveBehaviour<T>(int moveHandlerID) where T : BaseSteeringBehaviour
	{
		if (m_CurrentMoveHandler != null && m_CurrentMoveHandler.ID == moveHandlerID)
		{
			return m_CurrentMoveHandler.GetBehaviour<T>();
		}
		return null;
	}

	public float GetCurrentSpeed()
	{
		return m_MoveState.CurrentSpeed;
	}

	public void ActivatePrecisePosCorrection(Vector3 correctionTarget, float correctionDistance, float correctionDuration, AnimationCurve correctionCurve)
	{
		m_MovePipeline.requirePreciseDestination = true;
		m_MovePipeline.precisePosCorrectionTarget = correctionTarget;
		m_MovePipeline.precisePosCorrectionDistance = correctionDistance;
		m_MovePipeline.precisePosCorrectionDuration = correctionDuration;
		m_MovePipeline.precisePosCorrectionCurve = correctionCurve;
	}

	public void ResetPrecisePosCorrection()
	{
		m_MovePipeline.ResetPreciseCorrection();
	}

	public BaseMovePostPipeline.EPrecisePosCorrectionState GetPrecisePosCorrectionState()
	{
		return m_MovePipeline.precisePosCorrectionState;
	}

	public void Teleport(Vector3 pos, Quaternion rot)
	{
		m_HasPendingGroundCorrection = false;
		if (Macro.LOGIC_MAX_FRAMERATE == 0f)
		{
			Target?.SetCurrentPos(pos);
			Target?.SetCurrentRot(rot);
		}
		else
		{
			RecordSafe(ELogicMoveType.Teleport, pos, rot);
			m_MoveSetter?.ResetLogicTransform(pos, rot);
		}
	}

	public void Move(Vector3 pos, Quaternion rot)
	{
		if (Macro.LOGIC_MAX_FRAMERATE == 0f)
		{
			Target?.SetCurrentPos(pos);
			Target?.SetCurrentRot(rot);
		}
		else
		{
			RecordSafe(ELogicMoveType.Move, pos, rot);
			m_MoveSetter?.ResetLogicTransform(pos, rot);
		}
	}

	public void RecordGroundCorrection(Vector3 pos)
	{
		if (Macro.LOGIC_MAX_FRAMERATE == 0f)
		{
			if (Target?.WorldInstance is VATInstance vATInstance)
			{
				vATInstance.transform.position = pos;
			}
			else
			{
				Target?.SetCurrentPos(pos);
			}
			return;
		}
		m_HasPendingGroundCorrection = true;
		if (m_MoveState.CurrentSpeed <= 0f)
		{
			RecordSafe(ELogicMoveType.Teleport, pos, logicRotation);
			m_MoveSetter?.ResetLogicTransform(pos, logicRotation);
			m_MoveSetter?.EvaluateLastIdleState(m_LogicMoveData);
			m_HasPendingGroundCorrection = false;
		}
		else if (m_LogicMoveData != null && m_LogicMoveData.PatchLastRecordY(pos.y))
		{
			Vector3 pos2 = logicPosition;
			pos2.y = pos.y;
			m_MoveSetter?.ResetLogicTransform(pos2, logicRotation);
		}
		else
		{
			Move(pos, logicRotation);
		}
	}

	private int GetNextHandlerID()
	{
		m_NextMoveHandlerID++;
		return m_NextMoveHandlerID;
	}

	private void RecordSafe(ELogicMoveType type, Vector3 pos, Quaternion rot)
	{
		m_LogicMoveData?.Record(type, pos, rot, Vector3.zero, 0, 0f, chaseFrame: false);
	}

	private void CheckRegisterLateTick()
	{
		if (Target != null && Macro.LOGIC_MAX_FRAMERATE != 0f)
		{
			Target.RegisterLateUpdateComponent(this);
		}
	}

	private void DeregisterLateTick()
	{
		if (Target != null)
		{
			Target.DeregisterLateUpdateComponent(this);
		}
	}

	private bool CheckCanMove()
	{
		if (!(Target is WorldNpc { MoveTrack: var moveTrack }))
		{
			return true;
		}
		return moveTrack switch
		{
			EMoveTrack.VATInstance => CheckCanMove_VATInstance(), 
			EMoveTrack.VATEntity => CheckCanMove_VATEntity(), 
			_ => true, 
		};
	}

	private bool CheckCanMove_VATInstance()
	{
		if (!(Target.WorldInstance is VATInstance vATInstance))
		{
			return false;
		}
		if (vATInstance.UsesVATAnimator && !vATInstance.VATAnimator.IsInBaseLocomotionState())
		{
			return false;
		}
		return true;
	}

	private bool CheckCanMove_VATEntity()
	{
		if (!(Target.WorldInstance is WorldEntity worldEntity))
		{
			return false;
		}
		EFsmStateType currentStateType = worldEntity.state.GetCurrentStateType();
		if (currentStateType != EFsmStateType.Idle && currentStateType != EFsmStateType.Run)
		{
			return false;
		}
		string currentStateName = worldEntity.data.animator.GetCurrentStateName(0);
		if (string.IsNullOrEmpty(currentStateName))
		{
			return false;
		}
		if (Target.ObjectType == EWorldObjectType.NpcKiBo)
		{
			if (!currentStateName.Equals("Idle"))
			{
				return currentStateName.Equals("Run_World");
			}
			return true;
		}
		if (!currentStateName.Equals("Idle") && !currentStateName.Equals("Run"))
		{
			return currentStateName.Equals("Walk");
		}
		return true;
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitLateUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame();
	}

	void IUnitBaseUpdate<IUnitLateUpdate>.Update(in UpdateContext context)
	{
		OnLateUpdate(context.deltaTime);
	}
}
