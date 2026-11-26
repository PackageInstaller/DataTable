using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.World.PerformAction;
using Pathfinding.RVO;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.World;

public class PerformState : BaseState
{
	private EntityHandle m_EntityHandle;

	private bool m_HasLeave;

	private bool m_HaveHideHud;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		m_EntityHandle = entityHandle;
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			if (entity.worldData.PerformProperty != null)
			{
				MJLog.LogError("{0}的PerformState初始化错误", entity);
			}
			else
			{
				entity.worldData.PerformProperty = ClassManager.Get<PerformProperty>();
			}
		}
	}

	protected override void EnterDefaultPose()
	{
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity.state.GetPreviousState() == EFsmStateType.Skill && !entity.worldData.animator.GetCurrentStateName(0).Contains("Idle"))
		{
			entity.CrossFade(WorldConst.AnimationStateName.GetIdleStateName(entity.data.controlProperty.currentMoveType));
		}
		entity.worldData.animator.SetFloat(AnimParamHash.SpeedRate, 0f);
		blackBoard.rootRot = Quaternion.identity;
		m_HasLeave = false;
		m_EntityHandle.entity.data.animator.SetInteger(AnimParamHash.MoveStateEnum, 0);
		RefreshPerformAction();
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		OnLeave();
		base.Leave(toStateId);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			entity.worldData.PerformProperty.CurrentPerformAction?.Update(blackBoard.deltaTime);
			RefreshPerformAction();
		}
	}

	public override void Move(bool addVelocity = false)
	{
		bool flag = false;
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity != null && entity.worldData.PerformProperty != null && entity.worldData.PerformProperty.CurrentPerformAction != null && entity.worldData.PerformProperty.CurrentPerformAction.UseRootMotion)
		{
			flag = (calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion;
		}
		if (flag)
		{
			Vector3 vector = CalcDesiredVelocity();
			if (entity.data.controlProperty.useGravity && !entity.data.characterControlProperty.IsGrounded())
			{
				Falling(vector);
			}
			else if (!vector.isZero())
			{
				RVOController rVOCtrl = entity.data.RVOCtrl;
				if ((bool)(Object)(object)rVOCtrl)
				{
					Vector3 updatedPosition = entity.characterMovement.updatedPosition;
					Vector3 vector2 = updatedPosition + vector * blackBoard.deltaTime;
					rVOCtrl.SetTarget(vector2, vector.magnitude, vector.magnitude, vector2);
					Vector3 target = rVOCtrl.CalculateMovementDelta(updatedPosition, blackBoard.deltaTime) / blackBoard.deltaTime;
					vector = Vector3.RotateTowards(vector, target, blackBoard.deltaTime, 0f);
				}
				entity.characterMovement.velocity = vector;
			}
			else
			{
				entity.characterMovement.velocity = Vector3.zero;
			}
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
		else if (entity.data.controlProperty.useGravity && !entity.data.characterControlProperty.IsGrounded())
		{
			Falling(Vector3.zero);
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		Vector3 zero = Vector3.zero;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			Vector3 rootMotionVelocity = entity.GetRootMotionVelocity(blackBoard.deltaTime);
			zero += entity.transform.rotation * Quaternion.Inverse(blackBoard.rootRot) * rootMotionVelocity;
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += entity.data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += entity.data.transform.forward * GetMaxSpeed();
		}
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		entity.rootMotionController.FlushAccumulatedDeltas();
		return entity.characterMovement.ConstrainVectorToPlane(zero);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_EntityHandle = null;
		m_HaveHideHud = false;
		m_HasLeave = false;
	}

	protected void OnLeave()
	{
		if (m_HasLeave)
		{
			return;
		}
		m_HasLeave = true;
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity != null)
		{
			if (!Macro.USE_NAV_MOVE_FOR_NPC)
			{
				entity.SetMovementHighLevel(isHighLevel: false, WorldConst.EWorldEntityMovementHighLODSourceType.Perform);
			}
			RecyclePerformAction();
			if (m_HaveHideHud)
			{
				m_HaveHideHud = false;
				entity.Transmit(ETransmitType.ShowAllHud, null);
			}
			entity.characterMovement.ClearAccumulatedForces();
		}
	}

	private void RefreshPerformAction()
	{
		WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
		if (entity == null)
		{
			return;
		}
		PerformProperty performProperty = entity.worldData.PerformProperty;
		if (performProperty == null || performProperty.CurrentPerformAction == null || performProperty.CurrentPerformAction.IsEnd)
		{
			switch (entity.data.controlProperty.currentMoveType)
			{
			case ControlProperty.EMoveType.Air:
				entity.state.ChangeState(EFsmStateType.IdleAir);
				break;
			case ControlProperty.EMoveType.WaterSurface:
				entity.state.ChangeState(EFsmStateType.IdleWater);
				break;
			default:
				entity.state.ChangeState(EFsmStateType.Idle);
				break;
			}
			return;
		}
		BasePerformAction currentPerformAction = performProperty.CurrentPerformAction;
		int iD = currentPerformAction.ID;
		if (!currentPerformAction.IsInited)
		{
			currentPerformAction.Init(entity);
			if (performProperty.CurrentPerformAction != currentPerformAction || currentPerformAction.ID != iD || currentPerformAction.IsEnd)
			{
				return;
			}
		}
		if (currentPerformAction.IsRunning)
		{
			return;
		}
		currentPerformAction.Start();
		if (performProperty.CurrentPerformAction != currentPerformAction || currentPerformAction.ID != iD || currentPerformAction.IsEnd || !currentPerformAction.IsRunning)
		{
			return;
		}
		if (currentPerformAction.NeedHideHud)
		{
			m_HaveHideHud = true;
			entity.Transmit(ETransmitType.HideAllHud, null);
			if (performProperty.CurrentPerformAction != currentPerformAction || currentPerformAction.ID != iD || currentPerformAction.IsEnd || !currentPerformAction.IsRunning)
			{
				return;
			}
		}
		if (currentPerformAction.UseRootMotion && !Macro.USE_NAV_MOVE_FOR_NPC)
		{
			entity.SetMovementHighLevel(isHighLevel: true, WorldConst.EWorldEntityMovementHighLODSourceType.Perform);
		}
	}

	private void RecyclePerformAction()
	{
		m_EntityHandle.GetEntity<WorldEntity>()?.worldData.PerformProperty?.Clear();
	}
}
