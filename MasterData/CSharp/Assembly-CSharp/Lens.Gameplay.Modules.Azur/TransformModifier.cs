using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class TransformModifier : IClass
{
	private EntityHandle m_Handle;

	public ItemMoveConst.ETransformModifyType ModifyType { get; private set; }

	private AliveEntity m_Entity => m_Handle?.GetEntity<AliveEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		ModifyType = ItemMoveConst.ETransformModifyType.SetPosition;
		m_Handle = null;
	}

	public void OnMainMoveStop()
	{
		if (m_Entity is MonsterEntity)
		{
			MonsterEntityAnimMatch(Vector3.zero);
		}
	}

	public void Init(ItemMoveConst.ETransformModifyType modifyType, EntityHandle entity)
	{
		ModifyType = modifyType;
		m_Handle = entity;
	}

	public void ApplyMoveVector(Vector3 moveVector, float dtime)
	{
		if (m_Entity != null && m_Entity.transform.GetRawTransform() != null && moveVector != Vector3.zero)
		{
			m_Entity.SetDeltaPos(moveVector, dtime);
		}
	}

	public void ApplyRotation(Quaternion rotation)
	{
		if (m_Entity != null && m_Entity.transform.GetRawTransform() != null && rotation != Quaternion.identity)
		{
			m_Entity.SetRotation(rotation);
		}
	}

	public void WithAnimMatch(Vector3 velocity)
	{
		if (m_Entity.isAlive && m_Entity.data.active && m_Entity.data.controlProperty.canMove && m_Entity is MonsterEntity)
		{
			MonsterEntityAnimMatch(velocity);
		}
	}

	private void MonsterEntityAnimMatch(Vector3 velocity)
	{
		Vector3 vector = velocity;
		vector.toXZ();
		float y = vector.y;
		EFsmStateType currentFsmStateType = m_Entity.state.currentFsmStateType;
		EFsmStateType eFsmStateType = currentFsmStateType;
		if (m_Entity.state.IsMonsterFlying())
		{
			if (m_Entity.data.characterControlProperty.IsOnGround())
			{
				eFsmStateType = ((!m_Entity.data.controlProperty.CanGround) ? DoFlyMove(vector) : DoLandOn(vector));
			}
			else
			{
				eFsmStateType = DoFlyMove(vector);
			}
		}
		else if (m_Entity.state.IsIdleOrMoving())
		{
			if (m_Entity.data.characterControlProperty.IsOnGround())
			{
				eFsmStateType = DoGroundRun(vector);
			}
			else if (m_Entity.data.controlProperty.CanAir)
			{
				eFsmStateType = DoTakeOff(vector);
			}
			else if (m_Entity.data.controlProperty.canJump)
			{
				if (y < -2f)
				{
					eFsmStateType = ((currentFsmStateType != EFsmStateType.Fall) ? EFsmStateType.JumpLoop : EFsmStateType.Fall);
				}
			}
			else
			{
				eFsmStateType = DoGroundRun(vector);
			}
		}
		switch (eFsmStateType)
		{
		case EFsmStateType.RunAir:
			m_Entity.state.SetBool(m_Entity.state.globalData.Run, v: true);
			m_Entity.state.globalData.movementDirection = velocity.normalized;
			m_Entity.data.animator.SetFloat(AnimParamHash.RunSpeedRate, 1f);
			m_Entity.data.animator.SetFloat(AnimParamHash.SpeedRate, 1f);
			break;
		case EFsmStateType.IdleAir:
			m_Entity.state.SetBool(m_Entity.state.globalData.Run, v: false);
			m_Entity.state.globalData.movementDirection = Vector3.zero;
			m_Entity.data.animator.SetFloat(AnimParamHash.RunSpeedRate, 0f);
			m_Entity.data.animator.SetFloat(AnimParamHash.SpeedRate, 0f);
			break;
		}
	}

	private EFsmStateType DoGroundRun(Vector3 velocity)
	{
		if (velocity.sqrMagnitude > 0.0005f)
		{
			if (velocity.sqrMagnitude > 3.25f)
			{
				return EFsmStateType.FastRun;
			}
			return EFsmStateType.Run;
		}
		return EFsmStateType.Idle;
	}

	private EFsmStateType DoFlyMove(Vector3 velocity)
	{
		Vector3 vector = velocity.toXZ();
		float y = velocity.y;
		if (y * y > vector.sqrMagnitude * 2f)
		{
			_ = 0f;
			return EFsmStateType.RunAir;
		}
		if (velocity.sqrMagnitude > 0.0005f)
		{
			_ = velocity.sqrMagnitude;
			_ = 3.25f;
			return EFsmStateType.RunAir;
		}
		return EFsmStateType.RunAir;
	}

	private EFsmStateType DoLandOn(Vector3 velocity)
	{
		return EFsmStateType.LandOn;
	}

	private EFsmStateType DoTakeOff(Vector3 velocity)
	{
		return EFsmStateType.TakeOff;
	}
}
