using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Npc;

public class RunState : BaseState
{
	private int m_npcMoveInteger;

	protected override void EnterDefaultPose()
	{
		if (m_entity.entity is NpcEntity npcEntity && npcEntity.worldData.worldType == EWorldObjectType.Npc)
		{
			m_npcMoveInteger = blackBoard.npcMoveInteger;
			npcEntity.SetAnimatorInteger(AnimParamHash.MoveStateEnum, m_npcMoveInteger);
			if (CheckIsHero())
			{
				npcEntity.data.animator.SetFloat(AnimParamHash.RunSpeedRate, 1f);
				npcEntity.data.animator.SetBool(AnimParamHash.Running, value: true);
			}
		}
		else if (m_entity.entity is NpcEntity npcEntity2 && npcEntity2.worldData.worldType == EWorldObjectType.NpcKiBo)
		{
			m_entity.GetEntity<AliveEntity>().SetAnimatorInteger(AnimParamHash.MoveStateEnum, 2);
			m_entity.GetEntity<AliveEntity>().SetAnimatorFloat(AnimParamHash.SpeedRate, (blackBoard.npcMoveInteger == 3) ? 1f : 0.2f);
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().SetAnimatorInteger(AnimParamHash.MoveStateEnum, 2);
		}
	}

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
		if (m_entity.entity is NpcEntity npcEntity && (npcEntity.worldData.worldType == EWorldObjectType.Npc || npcEntity.worldData.worldType == EWorldObjectType.NpcKiBo))
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = npcEntity.data.animator;
			bool flag = npcEntity.worldData.worldType == EWorldObjectType.Npc && animator != null && animator.blackBoard != null && animator.blackBoard.HasIntegerParameter(AnimParamHash.MoveStateEnum) && animator.GetInteger(AnimParamHash.MoveStateEnum) != blackBoard.npcMoveInteger;
			if ((m_npcMoveInteger != blackBoard.npcMoveInteger) | flag)
			{
				m_npcMoveInteger = blackBoard.npcMoveInteger;
				npcEntity.SetAnimatorInteger(AnimParamHash.MoveStateEnum, m_npcMoveInteger);
			}
		}
		if (CheckIsHero())
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = entity.data.animator.GetCurrentAnimatorStateInfo(0);
			entity.data.animator.SetFloat(AnimParamHash.RunTimeProperty, (float)currentAnimatorStateInfo.normalizedTime);
			if (entity.data.animator.GetBool(AnimParamHash.Running))
			{
				float num = entity.data.animator.GetFloat(AnimParamHash.SpeedRate);
				num = Mathf.Clamp(num + 0.05f, 0f, 1f);
				entity.data.animator.SetFloat(AnimParamHash.SpeedRate, num);
			}
		}
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		if (CheckIsHero())
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.data.animator.SetBool(AnimParamHash.Running, value: false);
			entity.data.animator.SetFloat(AnimParamHash.SpeedRate, 0.02f);
		}
		base.Leave(toStateId);
	}

	private bool CheckIsHero()
	{
		if (m_entity == null)
		{
			return false;
		}
		string[] fsmconfig = m_entity.GetEntity<AliveEntity>().data.unitConfig.fsmconfig;
		for (int i = 0; i < fsmconfig.Length; i++)
		{
			if (fsmconfig[i].Contains("PlayerFsm"))
			{
				return true;
			}
		}
		return false;
	}

	public override void LateFixedUpdate()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.characterControlProperty.enableMovement)
		{
			blackBoard.gravityvelocity = Vector3.zero;
		}
		else if (entity.data.controlProperty.movementDirectionType == EMovementDirectionType.AI)
		{
			if (calculationVelocityType == EFsmCharacterVelocityType.RootMotion)
			{
				base.LateFixedUpdate();
			}
			else if (blackBoard.accumulatedVelocity && entity.characterMovement.cMovementLod != EcMovementLod.CloseAll)
			{
				if (entity.data.controlProperty.useGravity && !entity.data.characterControlProperty.IsGrounded())
				{
					Falling(Vector3.zero);
					entity.characterMovement.Move(blackBoard.deltaTime);
				}
				if (entity.data.characterControlProperty.IsGrounded())
				{
					blackBoard.gravityvelocity = Vector3.zero;
				}
			}
		}
		else
		{
			base.LateFixedUpdate();
		}
	}
}
