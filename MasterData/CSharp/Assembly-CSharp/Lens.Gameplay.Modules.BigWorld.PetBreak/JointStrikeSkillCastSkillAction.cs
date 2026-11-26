using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class JointStrikeSkillCastSkillAction : EntityAction
{
	public EntityHandle heroEntity;

	public EntityHandle petEntity;

	public override void OnEnter()
	{
		base.OnEnter();
		Vector3 vector3Parameter = p_blackBoard.GetVector3Parameter("targetWorldPosition");
		CastPetSkill(601, (vector3Parameter - petEntity.entity.data.transform.worldPosition).ToVector2XZ());
		CastPlayerSkill(208, (vector3Parameter - heroEntity.entity.data.transform.worldPosition).ToVector2XZ());
	}

	private void CastPetSkill(int slot, MyVector2 dir)
	{
		SkillProperty.Skill skillBySlot = petEntity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillBySlot.id;
		skillTransmitArgs.slot = slot;
		skillTransmitArgs.direction = dir;
		petEntity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	private void CastPlayerSkill(int slot, MyVector2 dir)
	{
		SkillProperty.Skill skillBySlot = heroEntity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(slot);
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillBySlot.id;
		skillTransmitArgs.slot = slot;
		skillTransmitArgs.direction = dir;
		heroEntity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	public override bool IsFinished()
	{
		SkillProperty.Skill skillBySlot = petEntity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(601);
		if (petEntity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId != skillBySlot.id)
		{
			return true;
		}
		return false;
	}
}
