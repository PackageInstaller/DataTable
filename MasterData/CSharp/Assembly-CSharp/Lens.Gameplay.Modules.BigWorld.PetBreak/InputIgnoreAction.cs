namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class InputIgnoreAction : EntityAction
{
	public override void OnEnter()
	{
		PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
		int value = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreMove);
		int value2 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreJump);
		int value3 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreAttack);
		int value4 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreEvade);
		int value5 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreSkill);
		int value6 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignoreUltimateSkill);
		int value7 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignorePetSkill);
		int value8 = entity.data.AddPlayerSkillInputIgnore(EPlayerInputType.ignorePetCatch);
		p_blackBoard.SetIntParameter("ignoreMoveHandle", value);
		p_blackBoard.SetIntParameter("ignoreJumpHandle", value2);
		p_blackBoard.SetIntParameter("ignoreAttackHandle", value3);
		p_blackBoard.SetIntParameter("ignoreEvadeHandle", value4);
		p_blackBoard.SetIntParameter("ignoreSkillHandle", value5);
		p_blackBoard.SetIntParameter("ignoreUltimateSkillHandle", value6);
		p_blackBoard.SetIntParameter("ignorePetSkillHandle", value7);
		p_blackBoard.SetIntParameter("ignorePetCatchHandle", value8);
	}

	public override bool IsFinished()
	{
		return true;
	}
}
