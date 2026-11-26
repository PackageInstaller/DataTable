using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroFluentBehaviorSystem : FluentBehaviorSystem
{
	public override async UniTask Initialize(EntityHandle entity)
	{
		await base.Initialize(entity);
	}

	public override void OnReset()
	{
		base.OnReset();
	}

	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.FluentBehavior:
		{
			FluentBehaviorArgs fluentBehaviorArgs = args as FluentBehaviorArgs;
			if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.SwitchEnter)
			{
				OnSwitchEnter(fluentBehaviorArgs as HeroSwitchBehaviorArgs);
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.SwitchExit)
			{
				OnSwitchExit(fluentBehaviorArgs as HeroSwitchBehaviorArgs);
			}
			else if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.JointStrikeSkill)
			{
				ClearBehaviors();
				OnJointStrikeSkill(fluentBehaviorArgs as JointStrikeSkillBehaviorArgs);
			}
			break;
		}
		case ETransmitType.Dead:
		case ETransmitType.ClearFluentBehavior:
			ClearBehaviors();
			break;
		}
	}

	private void OnSwitchEnter(HeroSwitchBehaviorArgs arg)
	{
		SwitchEnterBehavior switchEnterBehavior = ClassManager.Get<SwitchEnterBehavior>();
		switchEnterBehavior.enterPosition = arg.position;
		switchEnterBehavior.isSvrSync = arg.isSvrSync;
		switchEnterBehavior.hasTarget = arg.hasTarget;
		switchEnterBehavior.freezeEnterSkill = arg.freezeEnterSkill;
		Vector3 direction = arg.direction;
		switchEnterBehavior.enterDirection = direction;
		switchEnterBehavior.offset = arg.offset;
		switchEnterBehavior.isGrounded = arg.isGrounded;
		AddBehavior(switchEnterBehavior);
	}

	private void OnSwitchExit(HeroSwitchBehaviorArgs arg)
	{
		SwitchExitBehavior switchExitBehavior = ClassManager.Get<SwitchExitBehavior>();
		switchExitBehavior.exitDirection = arg.direction;
		switchExitBehavior.isSvrSync = arg.isSvrSync;
		AddBehavior(switchExitBehavior);
	}

	private void OnJointStrikeSkill(JointStrikeSkillBehaviorArgs arg)
	{
		JointStrikeSkillBehavior jointStrikeSkillBehavior = ClassManager.Get<JointStrikeSkillBehavior>();
		jointStrikeSkillBehavior.petEntity = arg.petEntity;
		jointStrikeSkillBehavior.monsterEntity = arg.monsterEntity;
		AddBehavior(jointStrikeSkillBehavior);
		jointStrikeSkillBehavior.blackBoard.SetFloatParameter("useDirection", arg.useDirection);
		jointStrikeSkillBehavior.blackBoard.SetFloatParameter("targetColliderRadius", arg.targetColliderRadius);
		jointStrikeSkillBehavior.blackBoard.SetVector3Parameter("targetWorldPosition", arg.targetPos);
		jointStrikeSkillBehavior.blackBoard.SetVector3Parameter("playerWorldPosition", m_entity.entity.data.transform.worldPosition);
		jointStrikeSkillBehavior.blackBoard.SetVector3Parameter("petWorldPosition", arg.petEntity.entity.data.transform.worldPosition);
	}
}
