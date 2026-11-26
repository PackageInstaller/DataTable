using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class NpcAnimatorSetter : IAnimatorSetter
{
	private EntityHandle m_entity;

	private AliveData m_data;

	public void Init(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
	}

	public void SetAnimatorParam(DoMoveState state)
	{
		SetAnimatorParam(state, requireGrounded: true);
	}

	public void SetAnimatorParam(DoMoveState state, bool requireGrounded)
	{
		if (m_entity.GetEntity<AliveEntity>().data.animator == null)
		{
			return;
		}
		Vector3 vector = Vector3.ClampMagnitude(state.CurrentDirection.normalized, 1f);
		Vector3 forward = m_data.transform.forward;
		if (NeedStayTurn(state) && m_entity.GetEntity<AliveEntity>().state.currentFsmStateType != EFsmStateType.Turn && vector != Vector3.zero && Vector3.Dot(forward.toXZ(), vector.toXZ()) < 0.866f)
		{
			using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("TargetDirection", vector);
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.Turn, commonArgs);
		}
		if (m_entity.GetEntity<AliveEntity>().state.currentFsmStateType == EFsmStateType.Turn)
		{
			state.CurrentVelocity = Vector3.zero;
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			state.FsmStateType = EFsmStateType.Turn;
		}
		bool flag = !requireGrounded || m_data.characterControlProperty.IsGrounded();
		if ((state.FsmStateType != EFsmStateType.None && state.FsmStateType != m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType()) & flag)
		{
			if (state.FsmStateType == EFsmStateType.Run)
			{
				AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
				entity2.state.SetBool(entity2.state.globalData.Run, v: true);
			}
		}
		else if (((state.FsmStateType == EFsmStateType.None && m_entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.Run) & flag) && m_entity.GetEntity<AliveEntity>().state.currentState.calculationVelocityType != EFsmCharacterVelocityType.RootMotion && Vector3.Distance(state.CurrentVelocity, Vector3.zero) < 1f)
		{
			AliveEntity entity3 = m_entity.GetEntity<AliveEntity>();
			entity3.state.SetBool(entity3.state.globalData.Run, v: false);
		}
	}

	private bool NeedStayTurn(DoMoveState state)
	{
		if (m_entity.GetEntity<AliveEntity>().GetSystem<DoMoveSystem>()?.MMovePipeLine is WorldMovePipeline worldMovePipeline)
		{
			return worldMovePipeline.needCornerTurnAnim;
		}
		return false;
	}
}
